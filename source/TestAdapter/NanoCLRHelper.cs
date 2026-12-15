// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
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
                    logger.LogMessage("Waiting for another test host to finish the nanoCLR setup...", Settings.LoggingLevel.Verbose);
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
            if (!NanoClrIsInstalled && !InstallNanoClr(settings.UsePreviewNanoClr, logger, cancellationToken))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(settings.PathToLocalCLRInstance))
            {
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
                    logger.LogMessage("nanoCLR instance update timed out.", Settings.LoggingLevel.Verbose);
                }

                if (attempt < UpdateAttempts)
                {
                    logger.LogMessage(
                        $"nanoCLR instance update failed (attempt {attempt} of {UpdateAttempts}). Retrying...",
                        Settings.LoggingLevel.Verbose);

                    cancellationToken.WaitHandle.WaitOne(s_updateRetryDelay);
                    cancellationToken.ThrowIfCancellationRequested();
                }
            }

            return false;
        }

        public static bool InstallNanoClr(
            bool usePreview,
            LogMessenger logger,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            logger.LogMessage("Install/update nanoclr tool", Settings.LoggingLevel.Verbose);

            string installedVersion = GetInstalledNanoClrVersion(cancellationToken) ?? UseDotnetToolsInstance(cancellationToken);

            NuGetPackage package;
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "nanoFramework-TestAdapter");
                using (HttpResponseMessage response = client.GetAsync(
                    "https://api.nuget.org/v3-flatcontainer/nanoclr/index.json",
                    cancellationToken).GetAwaiter().GetResult())
                {
                    response.EnsureSuccessStatusCode();
                    package = JsonConvert.DeserializeObject<NuGetPackage>(
                        response.Content.ReadAsStringAsync().GetAwaiter().GetResult());
                }
            }

            string latestVersion = package?.Versions?.LastOrDefault(version => usePreview || !version.Contains("-"));
            if (string.IsNullOrEmpty(latestVersion))
            {
                logger.LogPanicMessage("No matching nanoCLR CLI version was found on NuGet.");
                return false;
            }

            if (!string.Equals(installedVersion, latestVersion, StringComparison.OrdinalIgnoreCase))
            {
                string arguments = $"tool update -g nanoclr --version {latestVersion}";
                if (installedVersion != null
                    && NuGetVersion.Parse(installedVersion).CompareTo(NuGetVersion.Parse(latestVersion)) > 0)
                {
                    arguments += " --allow-downgrade";
                }

                using (CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
                {
                    cts.CancelAfter(TimeSpan.FromMinutes(1));
                    BufferedCommandResult result = Cli.Wrap("dotnet")
                        .WithArguments(arguments)
                        .WithValidation(CommandResultValidation.None)
                        .ExecuteBufferedAsync(cts.Token).Task.GetAwaiter().GetResult();

                    if (result.ExitCode != 0)
                    {
                        logger.LogPanicMessage($"Failed to install/update nanoCLR CLI. Exit code {result.ExitCode}. {result.StandardOutput} {result.StandardError}");
                        return false;
                    }
                }

                installedVersion = GetInstalledNanoClrVersion(cancellationToken) ?? UseDotnetToolsInstance(cancellationToken);
                if (!string.Equals(installedVersion, latestVersion, StringComparison.OrdinalIgnoreCase))
                {
                    logger.LogPanicMessage($"Expected nanoCLR CLI v{latestVersion}, but PATH resolves to v{installedVersion ?? "(not found)"}.");
                    return false;
                }
            }

            logger.LogMessage($"Running nanoCLR CLI v{latestVersion}", Settings.LoggingLevel.Detailed);
            NanoClrIsInstalled = true;
            return true;
        }

        private static string UseDotnetToolsInstance(CancellationToken cancellationToken)
        {
            string home = Environment.GetEnvironmentVariable("DOTNET_CLI_HOME");
            if (string.IsNullOrEmpty(home))
            {
                home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            }

            string toolPath = Path.Combine(
                home,
                ".dotnet",
                "tools",
                RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "nanoclr.exe" : "nanoclr");

            if (!File.Exists(toolPath))
            {
                return null;
            }

            string previous = NanoClrCommand;
            NanoClrCommand = toolPath;

            string version = GetInstalledNanoClrVersion(cancellationToken);
            if (version == null)
            {
                NanoClrCommand = previous;
            }

            return version;
        }

        private static string GetInstalledNanoClrVersion(CancellationToken cancellationToken)
        {
            try
            {
                using (CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
                {
                    cts.CancelAfter(TimeSpan.FromSeconds(10));
                    BufferedCommandResult result = Cli.Wrap(NanoClrCommand)
                        .WithArguments("--version")
                        .WithValidation(CommandResultValidation.None)
                        .ExecuteBufferedAsync(cts.Token).Task.GetAwaiter().GetResult();

                    Match version = Regex.Match(result.StandardOutput, @"(?im)^\.NET nanoFramework nanoCLR CLI v(?<version>\d+\.\d+\.\d+(?:-[0-9A-Za-z.-]+)?)(?:\+[0-9A-Za-z.-]+)?\s*$");
                    if (result.ExitCode != 0 || !version.Success)
                    {
                        throw new InvalidOperationException($"Failed to determine the installed nanoCLR CLI version: {result.StandardOutput} {result.StandardError}");
                    }

                    return version.Groups["version"].Value;
                }
            }
            catch (Win32Exception)
            {
                return null;
            }
        }

        public static bool UpdateNanoCLRInstance(
            string clrVersion,
            bool usePreview,
            LogMessenger logger,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            logger.LogMessage("Update nanoCLR instance", Settings.LoggingLevel.Verbose);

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

                logger.LogMessage($"nanoCLR instance updated to v{version.Groups["version"].Value}", Settings.LoggingLevel.Detailed);
                return true;
            }
        }

        internal class NuGetPackage
        {
            public string[] Versions { get; set; }
        }
    }
}
