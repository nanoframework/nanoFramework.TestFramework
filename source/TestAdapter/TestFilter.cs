// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Adapter;

namespace nanoFramework.TestAdapter
{
    /// <summary>
    /// Handles the test filter of a run (for example "dotnet test --filter").
    /// </summary>
    internal static class TestFilter
    {
        private static readonly string[] s_supportedProperties = new[]
        {
            "FullyQualifiedName",
            "DisplayName",
            "Name",
            "ClassName",
            "Type"
        };

        /// <summary>
        /// Get the filter of the run.
        /// </summary>
        /// <returns>The filter, or <see langword="null"/> when there isn't one.</returns>
        public static ITestCaseFilterExpression GetFilter(IRunContext runContext)
        {
            return runContext?.GetTestCaseFilter(s_supportedProperties, FindProperty);
        }

        /// <summary>
        /// Checks if a test is selected by the filter.
        /// </summary>
        public static bool Matches(
            ITestCaseFilterExpression filter,
            TestCase testCase)
        {
            return filter.MatchTestCase(
                testCase,
                propertyName => GetPropertyValue(testCase, propertyName));
        }

        private static TestProperty FindProperty(string propertyName)
        {
            TestProperty property = TestProperty.Find(propertyName);

            if (property == null)
            {
                foreach (string supported in s_supportedProperties)
                {
                    if (string.Equals(supported, propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        property = TestProperty.Register("nanoFramework.TestAdapter." + supported, supported, typeof(string), typeof(TestCase));
                        break;
                    }
                }
            }

            return property;
        }

        private static object GetPropertyValue(TestCase testCase, string propertyName)
        {
            switch (propertyName.ToLowerInvariant())
            {
                case "fullyqualifiedname":
                    return testCase.FullyQualifiedName;

                case "displayname":
                    return testCase.DisplayName;

                case "name":
                    return GetMethodName(testCase.FullyQualifiedName);

                case "classname":
                    return GetClassName(testCase.FullyQualifiedName);

                case "type":
                    foreach (Trait trait in testCase.Traits)
                    {
                        if (trait.Name == "Type")
                        {
                            return trait.Value;
                        }
                    }

                    return null;

                default:
                    return null;
            }
        }

        private static string GetMethodName(string fullyQualifiedName)
        {
            string[] parts = fullyQualifiedName.Split('.');

            return parts.Length >= 2 ? parts[parts.Length - 2] : fullyQualifiedName;
        }

        private static string GetClassName(string fullyQualifiedName)
        {
            int methodStart = fullyQualifiedName.LastIndexOf('.', Math.Max(fullyQualifiedName.LastIndexOf('.') - 1, 0));

            return methodStart > 0 ? fullyQualifiedName.Substring(0, methodStart) : fullyQualifiedName;
        }
    }
}
