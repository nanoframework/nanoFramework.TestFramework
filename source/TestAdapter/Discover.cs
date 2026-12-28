// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Adapter;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Logging;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace nanoFramework.TestAdapter
{
    /// <summary>
    /// A Test Discoverer class
    /// </summary>
    /// <remarks>
    /// The test assembly is a .NET nanoFramework assembly, it can't be loaded by .NET. It is read with Mono.Cecil, without loading it.
    /// </remarks>
    [Category("managed")]
    [DefaultExecutorUri(TestsConstants.NanoExecutor)]
    [FileExtension(".exe")]
    [FileExtension(".dll")]
    public class TestDiscoverer : ITestDiscoverer
    {
        static TestDiscoverer()
        {
            DependencyResolution.Initialize();
        }

        private const string TestFrameworkAssemblyName = "nanoFramework.TestFramework";
        private const string TestFrameworkNamespace = "nanoFramework.TestFramework.";
        private const string TestClassAttributeName = TestFrameworkNamespace + "TestClassAttribute";
        private const string TestMethodAttributeName = TestFrameworkNamespace + "TestMethodAttribute";
        private const string DataRowAttributeName = TestFrameworkNamespace + "DataRowAttribute";
        private const string SetupAttributeName = TestFrameworkNamespace + "SetupAttribute";
        private const string CleanupAttributeName = TestFrameworkNamespace + "CleanupAttribute";

        /// <inheritdoc/>
        public void DiscoverTests(
            IEnumerable<string> sources,
            IDiscoveryContext discoveryContext,
            IMessageLogger logger,
            ITestCaseDiscoverySink discoverySink)
        {
            var settingsProvider = discoveryContext.RunSettings?.GetSettings(TestsConstants.SettingsName) as SettingsProvider;

            var messenger = new LogMessenger(
                logger,
                settingsProvider);

            messenger.LogMessage(
                "Getting ready to discover tests...",
                Settings.LogLevel.Information);

            if (settingsProvider == null)
            {
                messenger.LogMessage(
                    "No settings for nanoFramework adapter",
                    Settings.LogLevel.Debug);
            }

            foreach (string sourceFile in sources)
            {
                messenger.LogMessage(
                    $"  New file processed: {sourceFile}",
                    Settings.LogLevel.Information);

                if (!File.Exists(sourceFile))
                {
                    messenger.LogMessage(
                        $"  File doesn't exist: {sourceFile}",
                        Settings.LogLevel.Information);

                    continue;
                }

                List<TestCase> cases;

                try
                {
                    cases = ComposeTestCases(sourceFile);
                }
                catch (Exception ex)
                {
                    messenger.LogPanicMessage($"Failed to discover tests in '{sourceFile}': {ex}");

                    continue;
                }

                if (cases.Count > 0)
                {
                    messenger.LogMessage(
                        $"  Adding {cases.Count} new tests",
                        Settings.LogLevel.Information);
                }

                foreach (TestCase testCase in cases)
                {
                    discoverySink.SendTestCase(testCase);
                }
            }

            messenger.LogMessage(
                "Finished adding files",
                Settings.LogLevel.Information);
        }

        /// <summary>
        /// Compose tests cases for the Unit Test assembly.
        /// </summary>
        /// <param name="sourceFile">Path to the assembly file containing the Unit Tests.</param>
        /// <returns>A list of <see cref="TestCase"/>.</returns>
        public static List<TestCase> ComposeTestCases(string sourceFile)
        {
            List<TestCase> collectionOfTestCases = new List<TestCase>();

            using (var resolver = new DefaultAssemblyResolver())
            {
                resolver.AddSearchDirectory(Path.GetDirectoryName(Path.GetFullPath(sourceFile)));

                ModuleDefinition module = ReadModule(sourceFile, resolver, true) ?? ReadModule(sourceFile, resolver, false);

                if (module == null)
                {
                    return collectionOfTestCases;
                }

                using (module)
                {
                    if (!module.AssemblyReferences.Any(r => r.Name == TestFrameworkAssemblyName))
                    {
                        return collectionOfTestCases;
                    }

                    foreach (TypeDefinition type in module.GetTypes())
                    {
                        if (!IsTestClass(type))
                        {
                            continue;
                        }

                        foreach (MethodDefinition method in GetPublicMethods(type))
                        {
                            List<CustomAttribute> testAttributes = GetTestAttributes(method);

                            for (int i = 0; i < testAttributes.Count; i++)
                            {
                                CustomAttribute attribute = testAttributes[i];

                                string className = GetClassName(type);

                                var testCase = new TestCase(
                                    $"{className}.{method.Name}.{i}",
                                    new Uri(TestsConstants.NanoExecutor),
                                    sourceFile)
                                {
                                    DisplayName = GetDisplayName(method, attribute)
                                };

                                testCase.Traits.Add(new Trait("Type", attribute.AttributeType.Name.Replace("Attribute", "")));

                                SetCodeLocation(testCase, method);

                                collectionOfTestCases.Add(testCase);
                            }
                        }
                    }
                }
            }

            return collectionOfTestCases;
        }

        private static ModuleDefinition ReadModule(
            string sourceFile,
            IAssemblyResolver resolver,
            bool readSymbols)
        {
            try
            {
                var parameters = new ReaderParameters { AssemblyResolver = resolver };

                if (readSymbols)
                {
                    parameters.ReadSymbols = true;
                    parameters.SymbolReaderProvider = new DefaultSymbolReaderProvider(false);
                    parameters.ThrowIfSymbolsAreNotMatching = false;
                }

                return ModuleDefinition.ReadModule(sourceFile, parameters);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static string GetClassName(TypeReference type)
        {
            return type.FullName.Replace('/', '+');
        }

        private static bool IsTestClass(TypeDefinition type)
        {
            if (type.IsInterface || type.IsValueType || type.HasGenericParameters)
            {
                return false;
            }

            if (IsAttributeType(type))
            {
                return false;
            }

            return type.CustomAttributes.Any(a => GetAttributeTypeName(a) == TestClassAttributeName);
        }

        private static bool IsAttributeType(TypeDefinition type)
        {
            TypeReference current = type;

            while (current != null)
            {
                if (current.FullName == "System.Attribute")
                {
                    return true;
                }

                try
                {
                    current = current.Resolve()?.BaseType;
                }
                catch (Exception)
                {
                    return false;
                }
            }

            return false;
        }

        private static string GetAttributeTypeName(CustomAttribute attribute)
        {
            return attribute.AttributeType.FullName;
        }

        /// <summary>
        /// Public methods of the type and of its base types, the same ones that reflection gives.
        /// </summary>
        private static IEnumerable<MethodDefinition> GetPublicMethods(TypeDefinition type)
        {
            var seen = new HashSet<string>();
            TypeDefinition current = type;

            while (current != null && current.FullName != "System.Object")
            {
                foreach (MethodDefinition method in current.Methods)
                {
                    if (!method.IsPublic || method.IsConstructor || method.HasGenericParameters)
                    {
                        continue;
                    }

                    string signature = method.Name + "(" + string.Join(",", method.Parameters.Select(p => p.ParameterType.FullName)) + ")";

                    if (seen.Add(signature))
                    {
                        yield return method;
                    }
                }

                try
                {
                    current = current.BaseType?.Resolve();
                }
                catch (Exception)
                {
                    current = null;
                }
            }
        }

        /// <summary>
        /// The attributes that make a test of the method. The numbering of the tests is the one the test runner has to use.
        /// </summary>
        private static List<CustomAttribute> GetTestAttributes(MethodDefinition method)
        {
            var attributes = method.CustomAttributes.ToList();

            if (attributes.Any(a => GetAttributeTypeName(a) == DataRowAttributeName))
            {
                attributes.RemoveAll(a => GetAttributeTypeName(a) == TestMethodAttributeName);
            }

            return attributes.Where(a =>
            {
                string name = GetAttributeTypeName(a);

                return name == SetupAttributeName
                    || name == TestMethodAttributeName
                    || name == CleanupAttributeName
                    || name == DataRowAttributeName;
            }).ToList();
        }

        private static string GetDisplayName(
            MethodDefinition method,
            CustomAttribute attribute)
        {
            if (GetAttributeTypeName(attribute) != DataRowAttributeName)
            {
                return method.Name;
            }

            var arguments = new List<string>();

            if (attribute.ConstructorArguments.Count > 0
                && attribute.ConstructorArguments[0].Value is CustomAttributeArgument[] values)
            {
                foreach (CustomAttributeArgument value in values)
                {
                    arguments.Add(FormatArgument(value));
                }
            }

            return $"{method.Name} ({string.Join(", ", arguments)})";
        }

        private static string FormatArgument(CustomAttributeArgument argument)
        {
            object value = argument.Value is CustomAttributeArgument inner
                ? inner.Value
                : argument.Value;

            if (value == null)
            {
                return "null";
            }

            if (value is string text)
            {
                const int maxLength = 40;

                if (text.Length > maxLength)
                {
                    text = text.Substring(0, maxLength) + "...";
                }

                return "\"" + text + "\"";
            }

            if (value is char c)
            {
                return "'" + c + "'";
            }

            if (value is IFormattable formattable)
            {
                return formattable.ToString(null, System.Globalization.CultureInfo.InvariantCulture);
            }

            return value.ToString();
        }

        private static void SetCodeLocation(
            TestCase testCase,
            MethodDefinition method)
        {
            try
            {
                SequencePoint point = method.DebugInformation?.SequencePoints
                    .FirstOrDefault(p => !p.IsHidden);

                if (point?.Document != null)
                {
                    testCase.CodeFilePath = point.Document.Url;
                    testCase.LineNumber = point.StartLine;
                }
            }
            catch
            {
                // If the PDB file is not valid, we don't set the code location.
            }
        }
    }
}
