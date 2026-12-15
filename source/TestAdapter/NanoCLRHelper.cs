// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using CliWrap;
using CliWrap.Buffered;
using Newtonsoft.Json;
using NuGet.Versioning;

namespace nanoFramework.TestAdapter
{
    internal class NanoCLRHelper
    {
        public static bool NanoClrIsInstalled { get; private set; } = false;

        public static string NanoClrCommand { get; private set; } = "nanoclr";

        private const int RequiredSdkMajorVersion = 10;
        private const string SdkDownloadUrl = "https://dotnet.microsoft.com/download/dotnet/10.0";
        private const string ManualInstallCommand = "dotnet tool update -g nanoclr";

        // Test hosts run in parallel (one process per test assembly) and all of them try to install/update the same
        // nanoCLR CLI tool and CLR instance. Concurrent updates collide on the same files, so the whole setup is
        // serialized across processes with a named mutex.
        private const string SetupMutexName = @"Global\nanoFramework.TestAdapter.nanoCLRSetup";
        private static readonly TimeSpan s_setupLockTimeout = TimeSpan.FromMinutes(5);
        private const int UpdateAttempts = 3;
        private static readonly TimeSpan s_updateRetryDelay = TimeSpan.FromSeconds(2);

        public static bool PrepareNanoClr(Settings settings, LogMessenger logger, CancellationToken cancellationToken)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                using (Mutex setupMutex = new Mutex(false, SetupMutexName))
                {
                    if (!AcquireSetupLock(setupMutex, logger, cancellationToken))
                    {
                        logger.LogPanicMessage($"Timed out after {s_setupLockTimeout.TotalMinutes} minutes waiting for another test host to finish the nanoCLR setup.");

                        return false;
                    }

                    try
                    {
                        return PrepareNanoClrCore(settings, logger, cancellationToken);
                    }
                    finally
                    {
                        setupMutex.ReleaseMutex();
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogPanicMessage($"nanoCLR setup failed: {ex}");

                return false;
            }
        }

        private static bool AcquireSetupLock(Mutex setupMutex,
                                             LogMessenger logger,
                                             CancellationToken cancellationToken)
        {
            DateTime deadline = DateTime.UtcNow + s_setupLockTimeout;
            bool logged = false;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    if (setupMutex.WaitOne(TimeSpan.FromSeconds(1)))
                    {
                        return true;
                    }
                }
                catch (AbandonedMutexException)
                {
                    // the previous owner died without releasing it; we own the mutex now
                    return true;
                }

                if (!logged)
                {
                    logger.LogMessage("Waiting for another test host to finish the nanoCLR setup...", Settings.LogLevel.Debug);
                    logged = true;
                }

                if (DateTime.UtcNow >= deadline)
                {
                    return false;
                }
            }
        }

        private static bool PrepareNanoClrCore(
            Settings settings,
            LogMessenger logger,
            CancellationToken cancellationToken)
        {
            if (!NanoClrIsInstalled && !EnsureNanoClrTool(settings.UsePreviewNanoClr, logger, cancellationToken))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(settings.PathToLocalCLRInstance))
            {
                return true;
            }

            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                logger.LogMessage("Using the nanoCLR library that comes with the nanoclr tool", Settings.LogLevel.Information);

                return true;
            }

            for (int attempt = 1; attempt <= UpdateAttempts; attempt++)
            {
                try
                {
                    if (UpdateNanoCLRInstance(settings.CLRVersion, settings.UsePreviewClr, logger, cancellationToken))
                    {
                        return true;
                    }
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    // the update timed out (not cancelled by the caller): treat it as a failed attempt
                    logger.LogMessage("nanoCLR instance update timed out.", Settings.LogLevel.Debug);
                }

                if (attempt < UpdateAttempts)
                {
                    logger.LogMessage(
                        $"nanoCLR instance update failed (attempt {attempt} of {UpdateAttempts}). Retrying...",
                        Settings.LogLevel.Debug);

                    cancellationToken.WaitHandle.WaitOne(s_updateRetryDelay);
                    cancellationToken.ThrowIfCancellationRequested();
                }
            }

            return false;
        }

        /// <summary>
        /// Makes sure that the nanoclr tool can be run: installs it when it isn't there, updates it when NuGet has a
        /// newer version, and keeps the installed one if the update fails.
        /// </summary>
        public static bool EnsureNanoClrTool(
            bool usePreview,
            LogMessenger logger,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            logger.LogMessage("Check nanoclr tool", Settings.LogLevel.Debug);

            string toolPath = FindTool();
            NuGetVersion installedVersion = GetVersion(toolPath, logger, cancellationToken);
            NuGetVersion latestVersion = GetLatestVersion(usePreview, logger, cancellationToken);

            if (installedVersion != null)
            {
                if (latestVersion != null
                    && latestVersion > installedVersion
                    && IsSdkInstalled(logger, cancellationToken))
                {
                    InstallOrUpdate(latestVersion, usePreview, logger, cancellationToken);

                    string updatedToolPath = FindTool();
                    NuGetVersion updatedVersion = GetVersion(updatedToolPath, logger, cancellationToken);

                    // the installed version is good enough if the update failed
                    if (updatedVersion != null)
                    {
                        toolPath = updatedToolPath;
                        installedVersion = updatedVersion;
                    }
                }
            }
            else
            {
                if (!IsSdkInstalled(logger, cancellationToken))
                {
                    logger.LogPanicMessage($"The nanoclr tool requires the .NET {RequiredSdkMajorVersion} SDK, which wasn't found. Get it from {SdkDownloadUrl}");

                    return false;
                }

                InstallOrUpdate(latestVersion, usePreview, logger, cancellationToken);

                toolPath = FindTool();
                installedVersion = GetVersion(toolPath, logger, cancellationToken);

                if (installedVersion == null)
                {
                    logger.LogPanicMessage($"The nanoclr tool couldn't be installed. To do it manually run: {ManualInstallCommand}");

                    return false;
                }
            }

            logger.LogMessage($"Running nanoCLR CLI v{installedVersion}", Settings.LogLevel.Information);
            NanoClrCommand = toolPath;
            NanoClrIsInstalled = true;
            return true;
        }

        private static string FindTool()
        {
            string executable = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "nanoclr.exe" : "nanoclr";

            // the global tools folders first: a tool installed in this run may not be on the PATH of this process
            IEnumerable<string> folders = new[]
                {
                    Environment.GetEnvironmentVariable("DOTNET_CLI_HOME"),
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
                }
                .Where(home => !string.IsNullOrWhiteSpace(home))
                .Select(home => Path.Combine(home.Trim().Trim('"'), ".dotnet", "tools"))
                .Concat((Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
                    .Split(new[] { Path.PathSeparator }, StringSplitOptions.RemoveEmptyEntries));

            foreach (string folder in folders)
            {
                try
                {
                    string candidate = Path.Combine(folder.Trim().Trim('"'), executable);

                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }
                }
                catch (ArgumentException)
                {
                    // invalid PATH entry
                }
            }

            return null;
        }

        // null if the tool isn't there or can't run
        private static NuGetVersion GetVersion(
            string toolPath,
            LogMessenger logger,
            CancellationToken cancellationToken)
        {
            if (toolPath == null)
            {
                return null;
            }

            BufferedCommandResult result = Execute(toolPath, "--version", TimeSpan.FromSeconds(30), logger, cancellationToken);

            if (result == null || result.ExitCode != 0)
            {
                logger.LogMessage($"nanoclr --version failed. {result?.StandardOutput} {result?.StandardError}", Settings.LogLevel.Debug);

                return null;
            }

            Match version = Regex.Match(result.StandardOutput + result.StandardError, @"(?im)^\.NET nanoFramework nanoCLR CLI v(?<version>\d+\.\d+\.\d+(?:-[0-9A-Za-z.-]+)?)(?:\+[0-9A-Za-z.-]+)?\s*$");

            return version.Success ? NuGetVersion.Parse(version.Groups["version"].Value) : null;
        }

        // latest version published on NuGet, null if it can't be read, e.g. when offline
        private static NuGetVersion GetLatestVersion(
            bool usePreview,
            LogMessenger logger,
            CancellationToken cancellationToken)
        {
            try
            {
                using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) })
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "nanoFramework-TestAdapter");

                    using (HttpResponseMessage response = client.GetAsync(
                        "https://api.nuget.org/v3-flatcontainer/nanoclr/index.json",
                        cancellationToken).GetAwaiter().GetResult())
                    {
                        response.EnsureSuccessStatusCode();

                        NuGetPackage package = JsonConvert.DeserializeObject<NuGetPackage>(
                            response.Content.ReadAsStringAsync().GetAwaiter().GetResult());

                        return package.Versions
                            .Select(NuGetVersion.Parse)
                            .Where(version => usePreview || !version.IsPrerelease)
                            .DefaultIfEmpty()
                            .Max();
                    }
                }
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogMessage($"Failed to check for a newer nanoclr version. {ex.Message}", Settings.LogLevel.Debug);

                return null;
            }
        }

        private static bool IsSdkInstalled(
            LogMessenger logger,
            CancellationToken cancellationToken)
        {
            BufferedCommandResult result = Execute("dotnet", "--list-sdks", TimeSpan.FromSeconds(30), logger, cancellationToken);

            return result != null
                && result.ExitCode == 0
                && Regex.Matches(result.StandardOutput, @"^(\d+)\.", RegexOptions.Multiline)
                    .Cast<Match>()
                    .Any(match => int.Parse(match.Groups[1].Value) >= RequiredSdkMajorVersion);
        }

        private static bool InstallOrUpdate(
            NuGetVersion version,
            bool usePreview,
            LogMessenger logger,
            CancellationToken cancellationToken)
        {
            logger.LogMessage("Install/update nanoclr tool", Settings.LogLevel.Debug);

            // "tool update" installs the tool when it isn't installed
            string arguments = "tool update -g nanoclr";
            if (version != null)
            {
                arguments += $" --version {version}";
            }
            else if (usePreview)
            {
                arguments += " --prerelease";
            }

            BufferedCommandResult result = Execute("dotnet", arguments, TimeSpan.FromMinutes(3), logger, cancellationToken);

            if (result != null && result.ExitCode == 0)
            {
                logger.LogMessage(result.StandardOutput.Trim(), Settings.LogLevel.Debug);

                return true;
            }

            logger.LogMessage($"Failed to install/update the nanoclr tool. Exit code {result?.ExitCode}. {result?.StandardOutput} {result?.StandardError}", Settings.LogLevel.Information);
            logger.LogMessage($"To do it manually run: {ManualInstallCommand}", Settings.LogLevel.Information);

            return false;
        }

        // null if the process can't be started or doesn't finish in time
        private static BufferedCommandResult Execute(
            string fileName,
            string arguments,
            TimeSpan timeout,
            LogMessenger logger,
            CancellationToken cancellationToken)
        {
            using (CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                cts.CancelAfter(timeout);

                try
                {
                    // run outside of the solution folder, so that its global.json and NuGet.Config don't apply
                    return Cli.Wrap(fileName)
                        .WithArguments(arguments)
                        .WithWorkingDirectory(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile))
                        .WithValidation(CommandResultValidation.None)
                        .ExecuteBufferedAsync(cts.Token).Task.GetAwaiter().GetResult();
                }
                catch (Exception ex) when (!cancellationToken.IsCancellationRequested
                    && (ex is Win32Exception || ex is OperationCanceledException))
                {
                    logger.LogMessage($"Failed to run '{fileName} {arguments}'. {ex.Message}", Settings.LogLevel.Debug);

                    return null;
                }
            }
        }

        public static bool UpdateNanoCLRInstance(
            string clrVersion,
            bool usePreview,
            LogMessenger logger,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            logger.LogMessage("Update nanoCLR instance", Settings.LogLevel.Debug);

            string arguments = "instance --update";
            if (usePreview)
            {
                arguments += " --preview";
            }
            else if (!string.IsNullOrEmpty(clrVersion))
            {
                arguments += $" --version {clrVersion}";
            }

            using (CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                cts.CancelAfter(TimeSpan.FromMinutes(1));
                BufferedCommandResult result = Cli.Wrap(NanoClrCommand)
                    .WithArguments(arguments)
                    .WithValidation(CommandResultValidation.None)
                    .ExecuteBufferedAsync(cts.Token).Task.GetAwaiter().GetResult();

                Match version = Regex.Match(result.StandardOutput, @"(?im)^\s*(?:Updated to|Already at|At)\s+v(?<version>\d+\.\d+\.\d+\.\d+)\b");
                if (result.ExitCode != 0 || !version.Success)
                {
                    logger.LogPanicMessage($"Failed to update nanoCLR instance. Exit code {result.ExitCode}. {result.StandardOutput} {result.StandardError}");
                    return false;
                }

                logger.LogMessage($"nanoCLR instance updated to v{version.Groups["version"].Value}", Settings.LogLevel.Information);
                return true;
            }
        }

        internal class NuGetPackage
        {
            public string[] Versions { get; set; }
        }
    }
}
