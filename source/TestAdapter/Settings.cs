// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Xml;

namespace nanoFramework.TestAdapter
{
    /// <summary>
    /// Settings for .NET nanoFramework Test Adapter.
    /// </summary>
    public class Settings
    {
        /// <summary>
        /// True to run the tests on real hardware.
        /// </summary>
        public bool IsRealHardware { get; set; } = false;

        /// <summary>
        /// The serial port number to run the tests on a real hardware.
        /// </summary>
        public string RealHardwarePort { get; set; } = string.Empty;

        /// <summary>
        /// Path to a local nanoCLR instance to use to run Unit Tests.
        /// </summary>
        public string PathToLocalCLRInstance { get; set; } = string.Empty;

        /// <summary>
        /// Version of nanoCLR instance to use when running Unit Tests.
        /// </summary>
        public string CLRVersion { get; set; } = string.Empty;

        /// <summary>
        /// <see langword="true"/> to use a preview version of the nanoCLR instance.
        /// </summary>
        /// <remarks>
        /// Set to <see langword="false"/>, or don't set the property, to use the latest stable version.
        /// </remarks>
        public bool UsePreviewClr { get; set; } = false;

        /// <summary>
        /// True to install the latest nanoCLR CLI including preview versions.
        /// </summary>
        public bool UsePreviewNanoClr { get; set; } = false;

        /// <summary>
        /// Level of logging for Unit Test execution.
        /// </summary>
        public LogLevel Logging { get; set; } = LogLevel.None;

        /// <summary>
        /// Extra arguments to pass to the test runner.
        /// </summary>
        public string RunnerExtraArguments { get; set; } = string.Empty;

        /// <summary>
        /// Get settings from an XML node
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        public static Settings Extract(XmlNode node)
        {
            Settings settings = new Settings();

            if (node.Name == TestsConstants.SettingsName)
            {
                XmlNode isrealhard = node.SelectSingleNode(nameof(IsRealHardware))?.FirstChild;
                if (isrealhard != null && isrealhard.NodeType == XmlNodeType.Text)
                {
                    settings.IsRealHardware = isrealhard.Value.ToLower() == "true" ? true : false;
                }

                XmlNode realhardport = node.SelectSingleNode(nameof(RealHardwarePort))?.FirstChild;
                if (realhardport != null && realhardport.NodeType == XmlNodeType.Text)
                {
                    settings.RealHardwarePort = realhardport.Value;
                }

                XmlNode loggingLevel = node.SelectSingleNode(nameof(Logging))?.FirstChild;
                if (loggingLevel != null && loggingLevel.NodeType == XmlNodeType.Text)
                {
                    if (TryParseLogLevel(loggingLevel.Value, out LogLevel logging))
                    {
                        settings.Logging = logging;
                    }
                }

                XmlNode clrversion = node.SelectSingleNode(nameof(CLRVersion))?.FirstChild;
                if (clrversion != null && clrversion.NodeType == XmlNodeType.Text)
                {
                    settings.CLRVersion = clrversion.Value;
                }

                XmlNode pathtolocalclrinstance = node.SelectSingleNode(nameof(PathToLocalCLRInstance))?.FirstChild;
                if (pathtolocalclrinstance != null && pathtolocalclrinstance.NodeType == XmlNodeType.Text)
                {
                    settings.PathToLocalCLRInstance = pathtolocalclrinstance.Value;
                }

                XmlNode runnerExtraArguments = node.SelectSingleNode(nameof(RunnerExtraArguments))?.FirstChild;
                if (runnerExtraArguments != null && runnerExtraArguments.NodeType == XmlNodeType.Text)
                {
                    settings.RunnerExtraArguments = runnerExtraArguments.Value;
                }

                XmlNode usePreviewClr = node.SelectSingleNode(nameof(UsePreviewClr))?.FirstChild;
                if (usePreviewClr != null && usePreviewClr.NodeType == XmlNodeType.Text)
                {
                    settings.UsePreviewClr = usePreviewClr.Value.Equals("true", StringComparison.CurrentCultureIgnoreCase);
                }

                XmlNode usePreviewNanoClr = node.SelectSingleNode(nameof(UsePreviewNanoClr))?.FirstChild;
                if (usePreviewNanoClr != null && usePreviewNanoClr.NodeType == XmlNodeType.Text)
                {
                    settings.UsePreviewNanoClr = usePreviewNanoClr.Value.Equals("true", StringComparison.CurrentCultureIgnoreCase);
                }
            }

            return settings;
        }

        /// <summary>
        /// The log levels. Same names, order and meaning as <c>Microsoft.Extensions.Logging.LogLevel</c>: a message is
        /// logged when its level is greater than or equal to the configured one, and <see cref="None"/> logs nothing.
        /// </summary>
        public enum LogLevel
        {
            Trace = 0,

            Debug = 1,

            Information = 2,

            Warning = 3,

            Error = 4,

            Critical = 5,

            None = 6
        }

        internal static bool TryParseLogLevel(string value, out LogLevel level)
        {
            if (string.Equals(value, "Detailed", StringComparison.OrdinalIgnoreCase))
            {
                level = LogLevel.Information;
                return true;
            }

            if (string.Equals(value, "Verbose", StringComparison.OrdinalIgnoreCase))
            {
                level = LogLevel.Debug;
                return true;
            }

            return Enum.TryParse(value, true, out level);
        }
    }
}
