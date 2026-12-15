// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;

namespace nanoFramework.TestAdapter
{
    /// <summary>
    /// Parses the output of the test runner, from the nanoCLR or from a device, into test results.
    /// </summary>
    internal class TestResultParser
    {
        private const string TestPassed = "Test passed";
        private const string TestFailed = "Test failed";
        private const string TestSkipped = "Test skipped";

        private readonly LogMessenger _logger;

        public TestResultParser(LogMessenger logger)
        {
            _logger = logger;
        }

        public static List<TestResult> PrepareResults(List<TestCase> tests)
        {
            List<TestResult> results = new List<TestResult>();

            foreach (TestCase test in tests)
            {
                TestResult result = new TestResult(test) { Outcome = TestOutcome.None };

                foreach (Trait t in result.Traits)
                {
                    result.Traits.Add(new Trait(t.Name, ""));
                }

                results.Add(result);
            }

            return results;
        }

        /// <summary>
        /// Fills in the results from the output of the test runner.
        /// </summary>
        /// <param name="rawOutput">Output of the runner.</param>
        /// <param name="results">Results for the tests that were selected.</param>
        /// <param name="knownTests">Names of all the tests in the assembly. A result for a test that is not in <paramref name="results"/>, but is here, is ignored. Others are reported as errors. Can be <see langword="null"/>.</param>
        public void Parse(
            string rawOutput,
            List<TestResult> results,
            ICollection<string> knownTests)
        {
            var outputStrings = Regex.Replace(
                rawOutput,
                @"^\s+$[\r\n]*",
                "",
                RegexOptions.Multiline).Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            _logger.LogMessage(
                "Parsing test results...",
                Settings.LoggingLevel.Verbose);

            StringBuilder testOutput = new StringBuilder();

            bool readyFound = false;
            string method;
            TestResult testResult = new TestResult(new TestCase());
            string[] resultDataSet = default;

            foreach (string rawLine in outputStrings)
            {
                string line = rawLine;

                // Some tests write output without ending in a newline, so test result markers can be
                // concatenated at the end of the same output line.
                int markerIndex = GetResultMarkerIndex(line);

                if (markerIndex > 0)
                {
                    if (readyFound)
                    {
                        string outputPrefix = line.Substring(0, markerIndex);

                        if (!string.IsNullOrWhiteSpace(outputPrefix))
                        {
                            testOutput.AppendLine(outputPrefix);
                        }
                    }

                    line = line.Substring(markerIndex);
                }

                bool isResultLine = line.StartsWith($"{TestPassed},")
                    || line.StartsWith($"{TestFailed},")
                    || line.StartsWith($"{TestSkipped},");

                if (isResultLine)
                {
                    resultDataSet = line.Split(new char[] { ',' }, 3);

                    // sanity check for enough data
                    if (resultDataSet.Length != 3)
                    {
                        // something wrong!
                        _logger.LogPanicMessage($"*** ERROR: can't parse test result {line}");

                        continue;
                    }

                    method = resultDataSet[1].Trim();

                    // Find the test
                    testResult = results.FirstOrDefault(m => m.TestCase.FullyQualifiedName == method);

                    if (testResult is null)
                    {
                        if (knownTests != null && knownTests.Contains(method))
                        {
                            _logger.LogMessage($"Skipping result of test {method}, it wasn't selected", Settings.LoggingLevel.Verbose);
                        }
                        else
                        {
                            // something wrong!
                            _logger.LogPanicMessage($"*** ERROR: can't find test result for test {method}");
                        }

                        testOutput = new StringBuilder();

                        continue;
                    }
                }

                if (line.StartsWith($"{TestPassed},"))
                {
                    // Format is "Test passed,MethodName,ticks";

                    string ticks = resultDataSet[2];
                    _ = long.TryParse(ticks, out long ticksNum);

                    testResult.Duration = TimeSpan.FromTicks(ticksNum);
                    testResult.Outcome = TestOutcome.Passed;
                    testResult.Messages.Add(new TestResultMessage(
                        TestResultMessage.StandardOutCategory,
                        testOutput.ToString()));

                    // reset test output
                    testOutput = new StringBuilder();
                }
                else if (line.StartsWith($"{TestFailed},"))
                {
                    // Format is "Test failed,MethodName,Exception message";

                    testResult.ErrorMessage = resultDataSet[2];
                    testResult.Outcome = TestOutcome.Failed;
                    testResult.Messages.Add(new TestResultMessage(
                        TestResultMessage.StandardErrorCategory,
                        testOutput.ToString()));

                    // reset test output
                    testOutput = new StringBuilder();
                }
                else if (line.StartsWith($"{TestSkipped},"))
                {
                    // Format is "Test failed,MethodName,Exception message";

                    testResult.ErrorMessage = resultDataSet[2];
                    testResult.Outcome = TestOutcome.Skipped;
                    testResult.Messages.Add(new TestResultMessage(
                        TestResultMessage.StandardErrorCategory,
                        testOutput.ToString()));

                    // If this is a Steup Test, set all the other tests from the class to skipped as well
                    Trait trait = testResult.TestCase.Traits.FirstOrDefault();

                    if (trait != null)
                    {
                        if (trait.Value == "Setup" && trait.Name == "Type")
                        {
                            string setupName = testResult.TestCase.FullyQualifiedName;
                            string methodName = setupName.Substring(0, setupName.LastIndexOf('.'));
                            string classPrefix = methodName.Substring(0, methodName.LastIndexOf('.') + 1);

                            foreach (TestResult testToSkip in results)
                            {
                                string testName = testToSkip.TestCase.FullyQualifiedName;

                                if (testToSkip == testResult
                                    || !testName.StartsWith(classPrefix, StringComparison.Ordinal)
                                    || testName.Substring(classPrefix.Length).Split('.').Length != 2)
                                {
                                    continue;
                                }

                                testToSkip.Outcome = TestOutcome.Skipped;
                                testToSkip.ErrorMessage = $"Setup method '{testResult.TestCase.DisplayName}' has been skipped.";
                            }
                        }
                    }

                    // reset test output
                    testOutput = new StringBuilder();
                }
                else
                {
                    if (readyFound)
                    {
                        testOutput.AppendLine(line);

                        continue;
                    }

                    if (line.StartsWith("Ready."))
                    {
                        readyFound = true;
                    }
                }
            }

            int GetResultMarkerIndex(string content)
            {
                int passedIndex = content.IndexOf($"{TestPassed},", StringComparison.Ordinal);
                int failedIndex = content.IndexOf($"{TestFailed},", StringComparison.Ordinal);
                int skippedIndex = content.IndexOf($"{TestSkipped},", StringComparison.Ordinal);

                int markerIndex = -1;

                if (passedIndex >= 0)
                {
                    markerIndex = passedIndex;
                }

                if (failedIndex >= 0 && (markerIndex < 0 || failedIndex < markerIndex))
                {
                    markerIndex = failedIndex;
                }

                if (skippedIndex >= 0 && (markerIndex < 0 || skippedIndex < markerIndex))
                {
                    markerIndex = skippedIndex;
                }

                return markerIndex;
            }
        }
    }
}
