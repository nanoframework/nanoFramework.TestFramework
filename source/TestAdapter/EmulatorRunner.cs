// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CliWrap;
using CliWrap.Buffered;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;

namespace nanoFramework.TestAdapter
{
    /// <summary>
    /// Runs the tests on the nanoCLR, through the nanoCLR CLI.
    /// </summary>
    internal class EmulatorRunner
    {
        private const string Done = "Done.";

        private readonly Settings _settings;
        private readonly LogMessenger _logger;
        private readonly TestResultParser _parser;
        private readonly int _testSessionTimeout;

        public EmulatorRunner(
            Settings settings,
            LogMessenger logger,
            int testSessionTimeout)
        {
            _settings = settings;
            _logger = logger;
            _testSessionTimeout = testSessionTimeout;
            _parser = new TestResultParser(logger);
        }

        public async Task<List<TestResult>> RunAsync(
            List<TestCase> tests,
            ICollection<string> knownTests,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            List<TestResult> results = TestResultParser.PrepareResults(tests);

            _logger.LogMessage(
                "Setting up test runner in *** nanoCLR CLI ***",
                Settings.LoggingLevel.Detailed);

            _logger.LogMessage(
                $"Timeout set to {_testSessionTimeout}ms",
                Settings.LoggingLevel.Verbose);

            if (!NanoCLRHelper.PrepareNanoClr(_settings, _logger, cancellationToken))
            {
                results.First().Outcome = TestOutcome.Failed;
                results.First().ErrorMessage = "Failed to prepare nanoCLR. Check log for details.";

                return results;
            }

            _logger.LogMessage(
                "Processing assemblies to load into test runner...",
                Settings.LoggingLevel.Verbose);

            string source = tests.First().Source;
            string workingDirectory = Path.GetDirectoryName(source);
            string[] allPeFiles = Directory.GetFiles(workingDirectory, "*.pe");

            // prepare launch of nanoCLR CLI
            StringBuilder arguments = new StringBuilder();

            // assemblies to load
            arguments.Append("run --assemblies ");

            foreach (string pe in allPeFiles)
            {
                arguments.Append($" \"{Path.Combine(workingDirectory, pe)}\"");
            }

            // should we use a local nanoCLR instance?
            if (!string.IsNullOrEmpty(_settings.PathToLocalCLRInstance))
            {
                string clrPath = _settings.PathToLocalCLRInstance;

                if (File.Exists(clrPath))
                {
                    clrPath = Path.GetDirectoryName(clrPath);
                }

                arguments.Append($" --clrpath \"{clrPath}\"");
            }

            // if requested, set diagnostic output
            if (_settings.Logging > Settings.LoggingLevel.None)
            {
                arguments.Append(" -v diag");
            }

            // add any extra arguments
            if (!string.IsNullOrEmpty(_settings.RunnerExtraArguments))
            {
                arguments.Append($" {_settings.RunnerExtraArguments} ");
            }

            _logger.LogMessage(
                $"Launching nanoCLR with these arguments: '{arguments}'",
                Settings.LoggingLevel.Verbose);

            // launch nanoCLR
            Command cmd = Cli.Wrap(NanoCLRHelper.NanoClrCommand)
                 .WithArguments(arguments.ToString())
                 .WithValidation(CommandResultValidation.None);

            // setup cancellation token with the timeout from settings
            cancellationToken.ThrowIfCancellationRequested();
            using (var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                cts.CancelAfter(_testSessionTimeout);
                BufferedCommandResult cliResult = await cmd.ExecuteBufferedAsync(cts.Token);
                int exitCode = cliResult.ExitCode;

                // read standard output
                string output = cliResult.StandardOutput;

                try
                {
                    // process output to gather tests results
                    _parser.Parse(output, results, knownTests);

                    _logger.LogMessage(output, Settings.LoggingLevel.Verbose);

                    if (!output.Contains(Done))
                    {
                        TestResult firstNoneTest = results.FirstOrDefault(t => t.Outcome == TestOutcome.None);

                        if (firstNoneTest != null)
                        {
                            firstNoneTest.Outcome = TestOutcome.Failed;
                            firstNoneTest.ErrorMessage = output;
                        }
                    }

                    IEnumerable<TestResult> notPassedOrFailed = results.Where(m => m.Outcome != TestOutcome.Failed
                                                                && m.Outcome != TestOutcome.Passed
                                                                && m.Outcome != TestOutcome.Skipped);

                    if (notPassedOrFailed.Any())
                    {
                        notPassedOrFailed.Last().ErrorMessage = output;
                    }

                }
                catch (Exception ex)
                {
                    _logger.LogMessage(
                        $"Fatal exception when processing test results: >>>{ex.Message}\r\n{output}",
                        Settings.LoggingLevel.Detailed);

                    TestResult firstNoneTest = results.FirstOrDefault(t => t.Outcome == TestOutcome.None);

                    if (firstNoneTest != null)
                    {
                        firstNoneTest.Outcome = TestOutcome.Failed;
                    }
                }

                if (exitCode != 0)
                {
                    _logger.LogPanicMessage($"nanoCLR ended with '{exitCode}' exit code.\r\n>>>>>>>>>>>>>\r\n{output}\r\n>>>>>>>>>>>>>");

                    // Check if there are any tests without results
                    var testsWithoutResult = results.Where(t => t.Outcome == TestOutcome.None).ToList();

                    if (testsWithoutResult.Count > 0)
                    {
                        foreach (TestResult testWithoutResult in testsWithoutResult)
                        {
                            testWithoutResult.Outcome = TestOutcome.Failed;
                            testWithoutResult.ErrorMessage = $"nanoCLR execution ended with exit code: {exitCode}. Check log for details.";
                        }
                    }
                    else
                    {
                        // All tests have results, but nanoCLR crashed after completion
                        // Log warning but don't fail the test run since tests actually completed
                        _logger.LogMessage(
                            $"Warning: nanoCLR process crashed (exit code: {exitCode}) after all tests completed. This may indicate a cleanup/disposal issue.",
                            Settings.LoggingLevel.Detailed);
                    }

                    return results;
                }
            }

            return results;
        }
    }
}
