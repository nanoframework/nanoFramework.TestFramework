// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Xml;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Adapter;

namespace nanoFramework.TestAdapter
{
    /// <summary>
    /// An Executor class
    /// </summary>
    [ExtensionUri(TestsConstants.NanoExecutor)]
    internal class Executor : ITestExecutor
    {
        static Executor()
        {
            DependencyResolution.Initialize();
        }

        private Settings _settings;
        private LogMessenger _logger;
        private readonly object _cancellationLock = new object();
        private CancellationTokenSource _runCancellation;
        private volatile CancellationRequest _initializingRun;

        private sealed class CancellationRequest
        {
            public volatile bool IsRequested;
        }

        // test session timeout (from the runsettings file)
        private int _testSessionTimeout = 30_0000;

        /// <inheritdoc/>
        public void Cancel()
        {
            try
            {
                // Initialization can hold the lock before the hardware policy is known.
                CancellationRequest initializingRun = _initializingRun;

                if (initializingRun != null)
                {
                    initializingRun.IsRequested = true;
                }

                lock (_cancellationLock)
                {
                    if (_runCancellation != null && _settings?.IsRealHardware == false)
                    {
                        _runCancellation.Cancel();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogPanicMessage($"Exception thrown while canceling the test run: {ex}");
            }
        }

        /// <inheritdoc/>
        public void RunTests(
            IEnumerable<string> sources,
            IRunContext runContext,
            IFrameworkHandle frameworkHandle)
        {
            ExecuteTestRun(runContext, frameworkHandle, cancellationToken =>
            {
                foreach (string source in sources)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    List<TestCase> testsCases = TestDiscoverer.ComposeTestCases(source);
                    ITestCaseFilterExpression filter = TestFilter.GetFilter(runContext);

                    if (filter != null)
                    {
                        testsCases = testsCases.Where(t => TestFilter.Matches(filter, t)).ToList();
                    }

                    RunTests(testsCases, frameworkHandle, cancellationToken);
                }
            });
        }

        /// <inheritdoc/>
        public void RunTests(
            IEnumerable<TestCase> tests,
            IRunContext runContext,
            IFrameworkHandle frameworkHandle) => ExecuteTestRun(runContext, frameworkHandle, cancellationToken =>
                                                              RunTests(tests, frameworkHandle, cancellationToken));

        private void ExecuteTestRun(
            IRunContext runContext,
            IFrameworkHandle frameworkHandle,
            Action<CancellationToken> runTests)
        {
            using (var cancellation = new CancellationTokenSource())
            {
                try
                {
                    lock (_cancellationLock)
                    {
                        var request = new CancellationRequest();
                        _initializingRun = request;

                        try
                        {
                            InitializeLogger(runContext, frameworkHandle);

                            if (_runCancellation != null)
                            {
                                throw new InvalidOperationException("A test run is already in progress.");
                            }

                            _runCancellation = cancellation;

                            if (request.IsRequested && _settings?.IsRealHardware == false)
                            {
                                cancellation.Cancel();
                            }
                        }
                        finally
                        {
                            _initializingRun = null;
                        }
                    }

                    runTests(cancellation.Token);
                }
                catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
                {
                    _logger?.LogMessage("Test run canceled.", Settings.LogLevel.Information);
                }
                catch (Exception ex)
                {
                    _logger?.LogPanicMessage($"Exception raised in the process: {ex}");
                }
                finally
                {
                    lock (_cancellationLock)
                    {
                        if (_runCancellation == cancellation)
                        {
                            _runCancellation = null;
                        }
                    }
                }
            }
        }

        private void RunTests(
            IEnumerable<TestCase> tests,
            IFrameworkHandle frameworkHandle,
            CancellationToken cancellationToken)
        {
            try
            {
                var selectedTests = tests.ToList();

                _logger.LogMessage(
                    "Test sources enumerated",
                    Settings.LogLevel.Debug);

                foreach (string source in selectedTests.Select(m => m.Source).Distinct())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var groups = selectedTests.Where(m => m.Source == source).ToList();

                    _logger.LogMessage(
                        $"Test group is '{source}'",
                        Settings.LogLevel.Information);

                    List<TestCase> knownTests = TestDiscoverer.ComposeTestCases(source);

                    foreach (TestCase test in groups)
                    {
                        frameworkHandle.RecordStart(test);
                    }

                    List<TestResult> results;

                    try
                    {
                        if (_settings.IsRealHardware)
                        {
                            // we are connecting to a real device
                            results = new DeviceRunner(_settings, _logger, _testSessionTimeout)
                                .RunAsync(groups, knownTests)
                                .GetAwaiter().GetResult();
                        }
                        else
                        {
                            // we are connecting to nanoCLR CLI
                            results = new EmulatorRunner(_settings, _logger, _testSessionTimeout)
                                .RunAsync(groups, knownTests, cancellationToken)
                                .GetAwaiter().GetResult();
                        }
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        // the tests that were started don't have a result
                        foreach (TestCase test in groups)
                        {
                            frameworkHandle.RecordEnd(test, TestOutcome.None);
                        }

                        throw;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogPanicMessage($"Exception raised in the process: {ex}");

                        results = groups.Select(test => new TestResult(test)
                        {
                            Outcome = TestOutcome.Failed,
                            ErrorMessage = $"The test run failed: {ex.Message}"
                        }).ToList();
                    }

                    foreach (TestResult result in results)
                    {
                        frameworkHandle.RecordEnd(result.TestCase, result.Outcome);
                        frameworkHandle.RecordResult(result);
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger?.LogPanicMessage($"Exception raised in the process: {ex}");
            }
        }

        private void InitializeLogger(
            IRunContext runContext,
            IFrameworkHandle frameworkHandle)
        {
            if (_logger != null)
            {
                return;
            }

            var settingsProvider = runContext.RunSettings.GetSettings(TestsConstants.SettingsName) as SettingsProvider;

            _logger = new LogMessenger(frameworkHandle, settingsProvider);

            _settings = settingsProvider?.Settings ?? new Settings();

            // get TestSessionTimeout from runsettings
            if (!string.IsNullOrEmpty(runContext.RunSettings?.SettingsXml))
            {
                var xml = new XmlDocument();
                xml.LoadXml(runContext.RunSettings.SettingsXml);
                XmlNode timeout = xml.SelectSingleNode("RunSettings//RunConfiguration//TestSessionTimeout");

                if (timeout != null && timeout.NodeType == XmlNodeType.Element)
                {
                    _ = int.TryParse(timeout.InnerText, out _testSessionTimeout);
                }
            }

            _logger.LogMessage(
                "Getting ready to run tests...",
                Settings.LogLevel.Information);

            if (settingsProvider != null)
            {
                _logger.LogMessage(
                    "Settings parsed",
                    Settings.LogLevel.Debug);
            }
            else
            {
                _logger.LogMessage(
                    "No settings for nanoFramework adapter",
                    Settings.LogLevel.Debug);
            }
        }
    }
}
