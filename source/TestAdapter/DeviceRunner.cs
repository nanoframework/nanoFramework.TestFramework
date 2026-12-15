// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using nanoFramework.Tools.Debugger;
using nanoFramework.Tools.Debugger.Compatibility;
using nanoFramework.Tools.Debugger.Extensions;
using nanoFramework.Tools.Debugger.NFDevice;

namespace nanoFramework.TestAdapter
{
    /// <summary>
    /// Runs the tests on a real device connected through a serial port.
    /// </summary>
    internal class DeviceRunner
    {
        private const string Done = "Done.";

        // number of retries when performing a deploy operation
        private const int _numberOfRetries = 5;

        // timeout when performing a deploy operation
        private const int _timeoutMiliseconds = 1000;

        // timeout to get exclusive access to a device
        private const int _timeoutExclusiveAccess = 5000;

        private readonly Settings _settings;
        private readonly LogMessenger _logger;
        private readonly TestResultParser _parser;
        private readonly int _testSessionTimeout;

        public DeviceRunner(Settings settings, LogMessenger logger, int testSessionTimeout)
        {
            _settings = settings;
            _logger = logger;
            _testSessionTimeout = testSessionTimeout;
            _parser = new TestResultParser(logger);
        }

        public async Task<List<TestResult>> RunAsync(
            List<TestCase> tests,
            ICollection<string> knownTests)
        {
            _logger.LogMessage(
                "Setting up test runner in *** CONNECTED DEVICE ***",
                Settings.LoggingLevel.Detailed);

            List<TestResult> results = TestResultParser.PrepareResults(tests);
            List<byte[]> assemblies = new List<byte[]>();
            int retryCount = 0;
            NanoDeviceBase device = null;
            GlobalExclusiveDeviceAccess exclusiveAccess = null;
            PortBase serialDebugClient = null;
            nanoFramework.Tools.Debugger.MessageEventHandler messageHandler = null;

            EventHandler<StringEventArgs> debuggerLogHandler = (sender, e) => _logger.LogMessage(e.EventText, Settings.LoggingLevel.Verbose);

            try
            {

                bool realHardwarePortSet = !string.IsNullOrEmpty(_settings.RealHardwarePort);

                if (realHardwarePortSet)
                {
                    serialDebugClient = PortBase.CreateInstanceForSerial(false);
                    serialDebugClient.LogMessageAvailable += debuggerLogHandler;

                    _logger.LogMessage($"Checking device on port {_settings.RealHardwarePort}.", Settings.LoggingLevel.Verbose);

                    exclusiveAccess = GlobalExclusiveDeviceAccess.TryGet(_settings.RealHardwarePort, _timeoutExclusiveAccess);

                    if (exclusiveAccess is null)
                    {
                        results.First().Outcome = TestOutcome.Skipped;
                        results.First().ErrorMessage = $"Couldn't access the device @ {_settings.RealHardwarePort}. Another application is using the device. If the situation persists reboot the device and/or disconnect and connect it again.";

                        _logger.LogMessage($"Couldn't get exclusive access to the nanoDevice @ {_settings.RealHardwarePort}.", Settings.LoggingLevel.Verbose);

                        return results;
                    }

                    try
                    {
                        serialDebugClient.AddDevice(_settings.RealHardwarePort);

                        device = serialDebugClient.NanoFrameworkDevices[0];

                        // all good here, proceed to execute tests
                        goto executeTests;
                    }
                    catch (Exception)
                    {
                        results.First().Outcome = TestOutcome.Failed;
                        results.First().ErrorMessage = $"Couldn't find any valid nanoDevice @ {_settings.RealHardwarePort}. Maybe try to disable the device watchers in Visual Studio Extension! If the situation persists reboot the device and/or disconnect and connect it again.";

                        _logger.LogMessage($"Couldn't find any valid nanoDevice @ {_settings.RealHardwarePort}.", Settings.LoggingLevel.Verbose);

                        return results;
                    }
                }
                else
                {
                    serialDebugClient = PortBase.CreateInstanceForSerial(true,
                                                                         2000);
                    serialDebugClient.LogMessageAvailable += debuggerLogHandler;
                }

            retryConnection:

                if (string.IsNullOrEmpty(_settings.RealHardwarePort))
                {
                    _logger.LogMessage($"Waiting for device enumeration to complete.", Settings.LoggingLevel.Verbose);
                }

                DateTime enumerationTimeout = DateTime.UtcNow.AddSeconds(30);

                while (!serialDebugClient.IsDevicesEnumerationComplete
                       && DateTime.UtcNow < enumerationTimeout)
                {
                    await Task.Delay(10);
                }

                DateTime deviceTimeout = DateTime.UtcNow.AddMilliseconds(_timeoutExclusiveAccess);

                while (serialDebugClient.NanoFrameworkDevices.Count == 0
                       && DateTime.UtcNow < deviceTimeout)
                {
                    await Task.Delay(50);
                }

                _logger.LogMessage($"Found: {serialDebugClient.NanoFrameworkDevices.Count} devices", Settings.LoggingLevel.Verbose);

                if (serialDebugClient.NanoFrameworkDevices.Count == 0)
                {
                    if (retryCount > _numberOfRetries)
                    {
                        results.First().Outcome = TestOutcome.Failed;
                        results.First().ErrorMessage = "Couldn't find any valid nanoDevice. Maybe try to disable the device watchers in Visual Studio Extension! If the situation persists reboot the device and/or disconnect and connect it again.";

                        _logger.LogMessage("Couldn't find any valid nanoDevice.", Settings.LoggingLevel.Verbose);

                        return results;
                    }
                    else
                    {
                        // add retry counter before trying again
                        retryCount++;

                        // give it some time before re-scanning
                        await Task.Delay(TimeSpan.FromMilliseconds(_timeoutMiliseconds * retryCount));

                        serialDebugClient.ReScanDevices();

                        await Task.Delay(200);

                        goto retryConnection;
                    }
                }

                retryCount = 0;

                // grab the 1st device available
                device = serialDebugClient.NanoFrameworkDevices[0];

                if (exclusiveAccess is null)
                {
                    exclusiveAccess = GlobalExclusiveDeviceAccess.TryGet(device, _timeoutExclusiveAccess);
                    if (exclusiveAccess is null)
                    {
                        results.First().Outcome = TestOutcome.Skipped;
                        results.First().ErrorMessage = $"Couldn't access the device {device.Description}. Another application is using the device. If the situation persists reboot the device and/or disconnect and connect it again.";

                        _logger.LogMessage($"Couldn't get exclusive access to the nanoDevice @ {device.Description}.", Settings.LoggingLevel.Verbose);

                        return results;
                    }
                }

            executeTests:

                _logger.LogMessage(
                    $"Getting things ready with {device.Description}",
                    Settings.LoggingLevel.Detailed);

                // check if debugger engine exists
                if (device.DebugEngine == null)
                {
                    device.CreateDebugEngine();
                    _logger.LogMessage($"Debug engine created.", Settings.LoggingLevel.Verbose);
                }

                bool deviceIsInInitializeState = false;

            retryDebug:
                bool connectResult = device.DebugEngine.Connect(5000, true, true);
                _logger.LogMessage($"Device connect result is {connectResult}. Attempt {retryCount}/{_numberOfRetries}", Settings.LoggingLevel.Verbose);

                if (!connectResult)
                {
                    if (retryCount < _numberOfRetries)
                    {
                        // Give it a bit of time
                        await Task.Delay(100);
                        retryCount++;

                        goto retryDebug;
                    }
                    else
                    {
                        results.First().Outcome = TestOutcome.Failed;
                        results.First().ErrorMessage = $"Couldn't connect to the device, please try to disable the device scanning in the Visual Studio Extension! If the situation persists reboot the device as well.";
                        return results;
                    }
                }

                retryCount = 0;

                // read and check the PEs to deploy before erasing the device
                // build a list with the full path for each PE file to deploy
                List<DeploymentAssembly> assemblyList = new List<DeploymentAssembly>();

                string source = tests.First().Source;
                string workingDirectory = Path.GetDirectoryName(source);
                string[] allPeFiles = Directory.GetFiles(workingDirectory, "*.pe");

                CompatibilityCheckResult compatibility;

                try
                {
                    foreach (string peFile in allPeFiles)
                    {
                        PeAssemblyInfo peAssembly = PeFileReader.ReadFile(peFile)[0];

                        assemblyList.Add(new DeploymentAssembly(peFile, peAssembly.Version.ToString(4)));
                    }

                    compatibility = DeploymentCompatibility.Check(allPeFiles, device);
                }
                catch (InvalidDataException ex)
                {
                    _logger.LogMessage(ex.Message, Settings.LoggingLevel.Error);

                    results.First().Outcome = TestOutcome.Failed;
                    results.First().ErrorMessage = $"Invalid PE file in {workingDirectory}. {ex.Message} Please rebuild the test project.";
                    return results;
                }

                if (!compatibility.IsCompatible)
                {
                    foreach (CompatibilityIssue issue in compatibility.Issues)
                    {
                        _logger.LogMessage(issue.Description, Settings.LoggingLevel.Error);
                    }

                    // can't deploy!!
                    results.First().Outcome = TestOutcome.Failed;
                    results.First().ErrorMessage = compatibility.FormatMessage();
                    return results;
                }

            retryErase:
                // erase the device
                _logger.LogMessage($"Erase deployment block storage. Attempt {retryCount}/{_numberOfRetries}.", Settings.LoggingLevel.Verbose);

                bool eraseResult = device.Erase(
                        EraseOptions.Deployment,
                        null,
                        null);

                _logger.LogMessage($"Erase result is {eraseResult}.", Settings.LoggingLevel.Verbose);

                if (!eraseResult)
                {
                    if (retryCount < _numberOfRetries)
                    {
                        // Give it a bit of time
                        await Task.Delay(400);
                        retryCount++;

                        goto retryErase;
                    }
                    else
                    {
                        results.First().Outcome = TestOutcome.Failed;
                        results.First().ErrorMessage = $"Couldn't erase the device, please try to disable the device scanning in the Visual Studio Extension! If the situation persists reboot the device as well.";

                        return results;
                    }
                }

                retryCount = 0;

                // initial check 
                if (device.DebugEngine.IsDeviceInInitializeState())
                {
                    _logger.LogMessage($"Device status verified as being in initialized state. Requesting to resume execution. Attempt {retryCount}/{_numberOfRetries}.", Settings.LoggingLevel.Error);
                    // set flag
                    deviceIsInInitializeState = true;

                    // device is still in initialization state, try resume execution
                    device.DebugEngine.ResumeExecution();
                }

                // handle the workflow required to try resuming the execution on the device
                // only required if device is not already there
                // retry 5 times with a 500ms interval between retries
                while (retryCount++ < _numberOfRetries && deviceIsInInitializeState)
                {
                    if (!device.DebugEngine.IsDeviceInInitializeState())
                    {
                        _logger.LogMessage($"Device has completed initialization.", Settings.LoggingLevel.Verbose);

                        // done here
                        deviceIsInInitializeState = false;

                        break;
                    }

                    _logger.LogMessage($"Waiting for device to report initialization completed ({retryCount}/{_numberOfRetries}).", Settings.LoggingLevel.Verbose);

                    // provide feedback to user on the 1st pass
                    if (retryCount == 0)
                    {
                        _logger.LogMessage($"Waiting for device to initialize.", Settings.LoggingLevel.Verbose);
                    }

                    if (device.DebugEngine.IsConnectedTonanoBooter)
                    {
                        _logger.LogMessage($"Device reported running nanoBooter. Requesting to load nanoCLR.", Settings.LoggingLevel.Verbose);

                        // request nanoBooter to load CLR
                        device.DebugEngine.ExecuteMemory(0);
                    }
                    else if (device.DebugEngine.IsConnectedTonanoCLR)
                    {
                        _logger.LogMessage($"Device reported running nanoCLR. Requesting to reboot nanoCLR.", Settings.LoggingLevel.Error);

                        await Task.Run(delegate
                        {
                            // already running nanoCLR try rebooting the CLR
                            device.DebugEngine.RebootDevice(RebootOptions.ClrOnly);
                        });
                    }

                    // wait before next pass
                    // use a back-off strategy of increasing the wait time to accommodate slower or less responsive targets (such as networked ones)
                    await Task.Delay(TimeSpan.FromMilliseconds(_timeoutMiliseconds * (retryCount + 1)));

                    await Task.Yield();
                }

                // check if device is still in initialized state
                if (!deviceIsInInitializeState)
                {
                    // device has left initialization state
                    _logger.LogMessage($"Device is initialized and ready!", Settings.LoggingLevel.Verbose);

                    await Task.Yield();

                    //////////////////////////////////////////////////////////
                    // sanity check for devices without native assemblies ?!?!
                    if (device.DeviceInfo.NativeAssemblies.Count == 0)
                    {
                        _logger.LogMessage($"Device reporting no assemblies loaded. This can not happen. Sanity check failed.", Settings.LoggingLevel.Error);

                        // there are no assemblies deployed?!
                        results.First().Outcome = TestOutcome.Failed;
                        results.First().ErrorMessage = $"Couldn't find any native assemblies deployed in {device.Description}, {device.TargetName} on {device.SerialNumber}! If the situation persists reboot the device.";

                        return results;
                    }

                    _logger.LogMessage($"Computing deployment blob.", Settings.LoggingLevel.Verbose);
                    _logger.LogMessage($"Added {assemblyList.Count} assemblies to deploy.", Settings.LoggingLevel.Verbose);

                    await Task.Yield();

                    // Keep track of total assembly size
                    long totalSizeOfAssemblies = 0;

                    // now we will re-deploy all system assemblies
                    foreach (DeploymentAssembly peItem in assemblyList)
                    {
                        // append to the deploy blob the assembly
                        using (FileStream fs = File.Open(peItem.Path, FileMode.Open, FileAccess.Read))
                        {
                            int payloadLength = checked((int)fs.Length);
                            long length = ((long)payloadLength + 3) / 4 * 4;
                            _logger.LogMessage($"Adding {Path.GetFileNameWithoutExtension(peItem.Path)} v{peItem.Version} ({length} bytes) to deployment bundle", Settings.LoggingLevel.Verbose);
                            byte[] buffer = new byte[length];

                            await Task.Yield();

                            await ReadExactlyAsync(fs, buffer, payloadLength);
                            assemblies.Add(buffer);

                            // Increment totalizer
                            totalSizeOfAssemblies += length;
                        }
                    }

                    _logger.LogMessage($"Deploying {assemblyList.Count:N0} assemblies to device... Total size in bytes is {totalSizeOfAssemblies}.", Settings.LoggingLevel.Verbose);

                    // need to keep a copy of the deployment blob for the second attempt (if needed)
                    var assemblyCopy = new List<byte[]>(assemblies);

                    await Task.Yield();

                    var deploymentLogger = new Progress<string>((m) => _logger.LogMessage(m, Settings.LoggingLevel.Detailed));

                    await Task.Run(async delegate
                    {
                        // OK to skip erase as we just did that
                        // no need to reboot device
                        if (!device.DebugEngine.DeploymentExecute(
                            assemblyCopy,
                            false,
                            false,
                            null,
                            deploymentLogger))
                        {
                            // if the first attempt fails, give it another try

                            // wait before next pass
                            await Task.Delay(TimeSpan.FromSeconds(1));

                            await Task.Yield();

                            _logger.LogMessage("Deploying assemblies. Second attempt.", Settings.LoggingLevel.Verbose);

                            // !! need to use the deployment blob copy
                            assemblyCopy = new List<byte[]>(assemblies);

                            // can't skip erase as we just did that
                            // no need to reboot device
                            if (!device.DebugEngine.DeploymentExecute(
                                assemblyCopy,
                                false,
                                false,
                                null,
                                deploymentLogger))
                            {
                                _logger.LogMessage("Deployment failed.", Settings.LoggingLevel.Error);

                                // throw exception to signal deployment failure
                                results.First().Outcome = TestOutcome.Failed;
                                results.First().ErrorMessage = $"Deployment failed in {device.Description}, {device.TargetName} on {device.SerialNumber}! If the situation persists reboot the device.";
                            }
                        }
                    });

                    await Task.Yield();

                    // If there has been an issue before, the first test is marked as failed
                    if (results.First().Outcome == TestOutcome.Failed)
                    {
                        return results;
                    }

                    StringBuilder output = new StringBuilder();
                    ManualResetEvent testExecutionCompleted = new ManualResetEvent(false);

                    // attach listener for messages
                    messageHandler = (message, text) =>
                    {
                        _logger.LogMessage(text, Settings.LoggingLevel.Verbose);
                        output.Append(text);
                        if (text.Contains(Done))
                        {
                            // signal test execution completed
                            testExecutionCompleted.Set();
                        }
                    };

                    device.DebugEngine.OnMessage += messageHandler;

                    device.DebugEngine.RebootDevice(RebootOptions.ClrOnly);

                    if (testExecutionCompleted.WaitOne(_testSessionTimeout))
                    {
                        _logger.LogMessage($"Tests finished.", Settings.LoggingLevel.Verbose);

                        _parser.Parse(output.ToString(), results, knownTests);
                    }
                    else
                    {
                        _logger.LogMessage($"Tests timed out.", Settings.LoggingLevel.Error);

                        results.First().Outcome = TestOutcome.Failed;
                        results.First().ErrorMessage = $"Tests timed out in {device.Description}";
                    }
                }
                else
                {
                    _logger.LogMessage("Failed to initialize device.", Settings.LoggingLevel.Error);
                }
            }
            finally
            {
                try
                {
                    if (device?.DebugEngine != null)
                    {
                        if (messageHandler != null)
                        {
                            device.DebugEngine.OnMessage -= messageHandler;
                        }

                        device.DebugEngine.Stop(true);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogMessage($"Exception stopping debug engine: {ex.Message}", Settings.LoggingLevel.Verbose);
                }

                try
                {
                    if (serialDebugClient != null)
                    {
                        serialDebugClient.LogMessageAvailable -= debuggerLogHandler;

                        serialDebugClient.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogMessage($"Exception disposing device watchers: {ex.Message}", Settings.LoggingLevel.Verbose);
                }

                exclusiveAccess?.Dispose();
            }

            return results;
        }

        private static async Task ReadExactlyAsync(Stream stream,
                                                   byte[] buffer,
                                                   int count)
        {
            int offset = 0;

            while (offset < count)
            {
                int bytesRead = await stream.ReadAsync(buffer, offset, count - offset);

                if (bytesRead == 0)
                {
                    throw new EndOfStreamException("The deployment assembly ended before it could be read completely.");
                }

                offset += bytesRead;
            }
        }
    }
}
