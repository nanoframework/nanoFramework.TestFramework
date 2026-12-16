// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.VisualStudio.TestPlatform.ObjectModel.Adapter;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Logging;

namespace nanoFramework.TestAdapter
{
    internal class LogMessenger
    {
        private IFrameworkHandle _frameworkHandle = null;
        private IMessageLogger _logger = null;
        private Settings _settings = null;

        /// <summary>
        /// A log messenger to log during the discovery and executor process
        /// </summary>
        /// <param name="frameworkHandle">The framework handle</param>
        /// <param name="provider">The settings provider</param>
        public LogMessenger(
            IFrameworkHandle frameworkHandle,
            SettingsProvider provider)
        {
            _frameworkHandle = frameworkHandle;

            if (provider != null)
            {
                _settings = provider.Settings;
            }
        }
        /// <summary>
        /// A log messenger to log during the discovery and executor process
        /// </summary>
        /// <param name="logger">A platform logger</param>
        /// <param name="provider">The settings provider</param>

        public LogMessenger(
            IMessageLogger logger,
            SettingsProvider provider)
        {
            _logger = logger;

            if (provider != null)
            {
                _settings = provider.Settings;
            }
        }

        /// <summary>
        /// Log a panic message
        /// </summary>
        /// <param name="message">The message to log</param>
        public void LogPanicMessage(
            string message)
        {
            LogMessage(
                message,
                Settings.LogLevel.Error,
                true);
        }

        /// <summary>
        /// Log a message
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="logLevel">The log level</param>
        /// <param name="panicMessage">Is it a panic message</param>
        public void LogMessage(
            string message,
            Settings.LogLevel logLevel,
            bool panicMessage = false)
        {
            if (panicMessage)
            {
                _frameworkHandle?.SendMessage(
                    TestMessageLevel.Error,
                    $"[nanoTestAdapter] **PANIC**: {message}");

                _logger?.SendMessage(
                    TestMessageLevel.Error,
                    $"[nanoTestAdapter] **PANIC**: {message}");

                return;
            }

            if (logLevel != Settings.LogLevel.None
                && logLevel >= (_settings?.Logging ?? Settings.LogLevel.None))
            {
                TestMessageLevel messageLevel = ToTestMessageLevel(logLevel);

                _frameworkHandle?.SendMessage(
                    messageLevel,
                    $"[nanoTestAdapter]: {message}");

                _logger?.SendMessage(
                    messageLevel,
                    $"[nanoTestAdapter]: {message}");
            }
        }

        private static TestMessageLevel ToTestMessageLevel(Settings.LogLevel level)
        {
            if (level >= Settings.LogLevel.Error)
            {
                return TestMessageLevel.Error;
            }

            return level == Settings.LogLevel.Warning ? TestMessageLevel.Warning : TestMessageLevel.Informational;
        }
    }
}
