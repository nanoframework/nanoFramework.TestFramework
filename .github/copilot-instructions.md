# Copilot instructions

This file is the single place for build details, architecture, conventions and the reasoning and findings behind the design of this repository. The code, props, targets and project files carry only what the code does; the why is here. `CLAUDE.md` points to this file.

## What this repo is

The Unit Test framework of .NET nanoFramework. A test project is an SDK-style nanoFramework project (`nanoFramework.NET.Sdk`, TFM `netnano1.0`) that is run through vstest (`dotnet test`, `vstest.console`, Visual Studio Test Explorer), on the nanoCLR emulator or on a real device.

Two NuGet packages come out of it, modelled on the .NET ones:

| Package | .NET equivalent | Project | What it carries |
|:--|:--|:--|:--|
| `nanoFramework.Test.Sdk` | `Microsoft.NET.Test.Sdk` + `MSTest.TestAdapter` | `source/Test.Launcher` | `build/` props and targets, the adapter and its dependencies under `build/adapter`, `default.runsettings`, and the launcher in `lib/netnano1.0`. Depends on `nanoFramework.TestFramework` and `nanoFramework.CoreLibrary` |
| `nanoFramework.TestFramework` | `MSTest.TestFramework` | `source/TestFramework` | `lib/netnano1.0` with the assembly: attributes and `Assert` classes |

Both pack `docs/README.md` and `assets/readme.txt`.

## Layout

| Folder | What it is |
|:--|:--|
| `source/TestFramework` | `nanoFramework.TestFramework` assembly (netnano1.0). Includes `source/TestFrameworkShared` (shared project with the attributes and `Helper`) |
| `source/Test.Launcher` | `nanoFramework.Test.Launcher` (netnano1.0 exe). Runs on the nanoCLR or the device, finds the test classes in the `NFUnitTest` assembly by reflection, runs them and prints result markers. Its csproj also defines the `nanoFramework.Test.Sdk` package |
| `source/TestAdapter` | `nanoFramework.TestAdapter` (net10.0 only). The vstest discoverer and executor |
| `source/Test.Sdk` | `nanoFramework.Test.Sdk.props`, `.targets` and `default.runsettings`, packed under `build/` |
| `poc` | `NFUnitTest`, a test project that uses all of the above from the sources, with its own solution. The place to try changes |
| `nf-debugger` | git submodule, not part of this work |

Names follow .NET: `nanoFramework.Test.*` for the infrastructure, `nanoFramework.TestFramework` for the assert assembly, and `...TestAdapter.dll` for the adapter because vstest only loads adapters whose file name ends in `TestAdapter.dll`. Namespaces: `nanoFramework.TestFramework` (framework, shared), `nanoFramework.Test.Launcher`, `nanoFramework.TestAdapter`. MSBuild names keep the SDK conventions: public properties `NanoTest*`, internal ones and targets `_NanoTest*`, error codes `NFTEST00x`.

## Build and test

A .NET 10 SDK is required. Building works on Windows, Linux and macOS. Running the tests needs a native nanoCLR library, which the `nanoclr` tool can only download for Windows today (see the pipeline section), or a local one with `PathToLocalCLRInstance`. The solutions are `.slnx` (Visual Studio 2026 and the .NET 10 SDK): `nanoFramework.TestFramework.slnx`, `nanoFramework.TestAdapter.slnx` and `poc/NFUnitTest/NFUnitTest.slnx`.

```powershell
dotnet build nanoFramework.TestFramework.slnx -c Release
dotnet test poc/NFUnitTest/NFUnitTest.csproj
dotnet pack source/TestFramework/nanoFramework.TestFramework.csproj -c Release -o <folder>
dotnet pack source/Test.Launcher/nanoFramework.Test.Launcher.csproj -c Release -o <folder>
```

`dotnet test --filter` supports `FullyQualifiedName`, `DisplayName`, `Name`, `ClassName` and `Type`. A test is named `Namespace.Class.Method.Index`.

By default the tests run on the nanoCLR emulator, no hardware is needed. Never run the device path (`IsRealHardware` true) without an explicit `RealHardwarePort`: with none, the adapter takes the first device it finds and erases it.

### What a good verification covers

- The PoC with `dotnet test`, VS 18 `vstest.console.exe` and VS 2022 `vstest.console.exe`, Debug and Release. Expected: 67 results, 56 passed, 11 not executed (skipped), 0 failed.
- A throwaway consumer project that references only the packed `nanoFramework.Test.Sdk`, with no `.runsettings`, with one in the project folder and with one at solution level.
- `--filter` on a class, a method name, a no-match filter.
- File and line of the discovered tests, in Debug (Windows PDB) and Release (portable PDB).
- The CoreLibrary tests (`Tests/NFUnitTest*` in the CoreLibrary repo, about 3,550 tests in 26 projects) with this adapter.

### Running against a local nanoCLR

- Build the nanoCLR Win32 and its CLI from `nf-interpreter` (`targets/netcore/nanoFramework.nanoCLR.sln`, x64). A Release build needs the version properties that only Debug defines: `-p:NBGV_VersionMajor=9 -p:NBGV_VersionMinor=99 -p:NBGV_BuildNumber=999 -p:TARGET_BUILD_COUNTER=9999`. The CLI is `nanoFramework.nanoCLR.CLI.exe` under `build/bin/<Config>/net10.0`.
- Point the settings at it with `PathToLocalCLRInstance` (the folder with `nanoFramework.nanoCLR.dll`). The adapter passes `--clrpath` to the CLI.
- The adapter always checks the `nanoclr` global tool, and runs `dotnet tool update -g nanoclr` when NuGet has a newer stable version, even with a local CLR path. The global tools folders are searched before `PATH`, so a shim on `PATH` is only used when there is no real tool there; to test without touching the installed tool, make sure it can't update (an installed version that already is the latest) or run with `DOTNET_CLI_HOME` and the profile pointing to an empty folder on a machine where the tool isn't installed.
- The CoreLibrary tests can use the new props and targets without editing that repo: pass `-p:CustomAfterMicrosoftCommonProps=<file>`, `-p:CustomAfterMicrosoftCommonTargets=<file>` and `-p:NanoTestAdapterPath=<adapter bin folder>` on the command line. The files must import the props and targets only for the test projects (not for `CoreLibrary.csproj`, `Tests/TestFramework`, `Tests/UnitTestLauncher` or `NFUnitTestSystemLibReflection2Helper`, which has its own assembly name). A project that has `TestSessionTimeout` of 2 minutes is too short for `NFUnitTestThread`, use the 20 minutes of the CoreLibrary `.runsettings`.
- On a disk with little room, point `TEMP`, `TMP`, `NUGET_PACKAGES`, `DOTNET_CLI_HOME` and `NUGET_HTTP_CACHE_PATH` to another drive.

## Conventions

- File header on every `.cs`: `// Licensed to the .NET Foundation under one or more agreements.` and `// The .NET Foundation licenses this file to you under the MIT license.`
- 4-space indent, CRLF, UTF-8 with BOM for `.cs` and `.md`, `using` outside the namespace, always braces, no `var` (explicit types), `_camelCase` private fields, `s_camelCase` private statics.
- The adapter keeps `LangVersion` 8.0 (the existing setting), so no module initializers and other newer syntax: hook initialization to static constructors.
- Keep comments out of the code unless they say what the code does. Reasoning and findings go in this file.
- A new feature needs tests: add them to `poc/NFUnitTest`.
- The launch profiles of the adapter run the PoC output, which has a copy of the adapter. So `nanoFramework.TestAdapter.slnx` includes the PoC, and the PoC has `DisableFastUpToDateCheck`: Visual Studio would otherwise skip it when only the adapter changed, leaving the old copy.

## Why it is built this way

### Project format and packages

- The framework project has `PackageId` `nanoFramework.TestFramework` and the launcher project `nanoFramework.Test.Sdk`. When both had the same id as a project name NuGet failed with "Ambiguous project name"; keep the ids and the project names distinct per project.
- Both projects set `IncludeBuildOutput=false` and add their files to `_PackageFiles` in a target that runs before `_GetPackageFiles;GenerateNuspec`, because a netnano1.0 project's output (`.dll`, `.pe`, `.pdbx`, `.xml`) doesn't pack as a normal `lib` assembly. The target depends on `Build` so that the output exists.
- The launcher project references the framework project without `PrivateAssets`, so the Sdk package depends on `nanoFramework.TestFramework`.
- The adapter is not a reference of the launcher: `ReferenceOutputAssembly=false` and `SkipGetTargetFrameworkProperties=true` only make sure it is built before the package is packed, since its target framework (net10.0) can't be referenced from netnano1.0.
- Mono.Cecil.Mdb and Mono.Cecil.Rocks are never used and are left out of the package. `NU5100` and `NU5128` are muted: `build/adapter` holds assemblies outside `lib`, and the package has no `_._` placeholder for the target frameworks.
- The nanoFramework SDK writes no `AssemblyInfo`, so `GenerateAssemblyInfo` is false and each project has its own file where needed.
- The framework assembly is signed with `key.snk` and has an XML documentation file that is part of the package.

### Props and targets (`source/Test.Sdk`)

- **Assembly name `NFUnitTest`.** The launcher loads the tests with `Assembly.Load("NFUnitTest")` and nothing can pass it a different name, so the props default the name and the targets fail the build with `NFTEST001` for anything else. Renaming it means changing the launcher too.
- **Settings file.** `RunSettingsFilePath` is the nearest `.runsettings` from the project folder up (`GetPathOfFileAbove`), else the packaged `default.runsettings`. A project that sets `RunSettingsFilePath` keeps it.
- **`VSTestCLIRunSettings`.** `dotnet test` passes `--framework:.NETnanoFramework,Version=v1.0` to vstest, which no host accepts. Command line run settings are applied after it, so `RunConfiguration.TargetFrameworkVersion=net10.0` wins. The settings file has the same value for the other runners.
- **The adapter is copied to the output folder.** For the .NET host vstest ignores `/TestAdapterPath` and `VSTestTestAdapterPath`: `DotnetTestHostManager.GetTestPlatformExtensions` only enumerates `*TestAdapter.dll` in the folder of the test assembly. The adapter's whole folder is copied (error `NFTEST003` when it is empty) except:
  - `System.IO.Ports.dll` in the root. It is the stub that throws on every platform, the working ones are under `runtimes/<rid>`, and a copy next to the tests would be loaded by vstest's assembly resolver instead. It would also overwrite nanoFramework's own `System.IO.Ports.dll` in a project that has it.
  - `Mono.Cecil.Mdb.dll` and `Mono.Cecil.Rocks.dll`, not used.
  - `.pdb` and `.xml` files.
- **Host files.** vstest starts the host with `dotnet exec --depsfile <test>.deps.json --runtimeconfig <test>.runtimeconfig.json`. A netnano1.0 project makes neither, so the targets write them after `CopyFilesToOutputDirectory` (and delete them on Clean):
  - `deps.json` lists the test host assemblies (`testhost.dll`, the TestPlatform ones and Newtonsoft.Json) as one library with `path` `.`, resolved against `additionalProbingPaths`.
  - `runtimeconfig.json` is net10.0 with `rollForward` `Major` (a preview runtime is not picked just because it is the newest) and has `additionalProbingPaths` pointing at the `.NET SDK` folder (`$(NetCoreRoot)sdk\$(NETCoreSdkVersion)`), where the host assemblies are. They are not copied: the host runs from the SDK folder, away from the nanoFramework `mscorlib.dll` in the output folder (confirmed with `COREHOST_TRACE=1`: `mscorlib` resolves to the runtime's).
  - `testhost.dll` from that folder is copied next to the test assembly, and there must be no `runtimeconfig.dev.json` (stale ones from earlier versions are deleted). See the VS 2022 finding below.
  - `NFTEST002` when the SDK folder has no `testhost.dll`; `NanoTestHostDirectory` and `NanoTestHostAssemblies` can override the folder and the list. The folder is normalized into an internal property, so it works with or without a trailing separator, also when it comes from the command line (a global property can't be reassigned in a targets file).
- `TestContainer` is a project capability so that Visual Studio treats the project as a test container.
- `IsPackable` is false and `GenerateAssemblyInfo` false for test projects.

### Test discovery (`Discover.cs`)

- Discovery reads the assembly with Mono.Cecil, without loading it: a nanoFramework assembly can't be loaded by .NET. `[Category("managed")]`, `[DefaultExecutorUri]` and `[FileExtension]` for `.exe` and `.dll` make vstest hand the assemblies over.
- Assemblies that are not managed, or that don't reference `nanoFramework.TestFramework`, are skipped.
- Symbols are optional: file and line come from the first non-hidden sequence point of the method, and a test without symbols has none. A Windows PDB needs `Mono.Cecil.Pdb.dll`; a portable one needs nothing more. When symbols can't be read the assembly is read again without them.
- A test is named `Namespace.Class.Method.Index`. Nested types use `+` (Cecil gives `/`, reflection `+`) because the launcher gets the names from reflection and the adapter has to produce the same ones. The index counts only test attributes (Setup, TestMethod, Cleanup, DataRow), after dropping `[TestMethod]` from a method that also has `[DataRow]` (the data rows are the tests). Any other attribute on the method (even before `[TestMethod]`) doesn't shift it. The launcher's numbering (`IsTestAttribute` and `testIndex`) has to match.
- Public methods of the base types are tests of the class that inherits them, reported under the inheriting class (the launcher uses the test class, not the declaring type). An override hides the method it overrides. Abstract and attribute classes are not test classes.
- If the base type can't be resolved, the class is kept: dropping it silently was the "tests missing" problem fixed by #346. Only an attribute class (`System.Attribute` in the chain) is excluded.
- A `DataRow` becomes a test with the display name `Method (args)`, strings cut to 40 characters, so the rows can be told apart.

### Filtering (`TestFilter.cs`)

`IRunContext.GetTestCaseFilter` with the properties `FullyQualifiedName`, `DisplayName`, `Name`, `ClassName`, `Type`. Properties the platform doesn't know have to be registered with `TestProperty.Register`, or a filter that uses them matches nothing (`ClassName` and `Type` didn't work before). `Name` is the method name and `ClassName` the class, both derived from the fully qualified name; `Type` is the `Type` trait.

### Execution (`Executor.cs`, `EmulatorRunner.cs`, `DeviceRunner.cs`, `TestResultParser.cs`)

- `Executor` is plumbing: settings, cancellation, grouping the tests by source, `RecordStart`, `RecordEnd`, `RecordResult`. `EmulatorRunner` runs the nanoCLR CLI; `DeviceRunner` is the hardware code moved as it was.
- Settings: when the `nanoFrameworkAdapter` section is missing the defaults apply (it used to be a null reference).
- The runner always executes every test of the assembly, so a filter only selects the results that are reported (the README says so). Making the launcher run only the selected tests would need the names to travel through the runners and the launcher; not done. Results of tests that were not selected (a filter, or one test picked in Test Explorer) are ignored with a debug log: the parser gets the known test cases and doesn't treat the others as a panic. A skipped Setup that the filter left out still skips the selected tests of its class, which is why it needs the test cases and not only their names.
- When a runner throws, the tests of that group that were started get a failed result; on cancellation they end with no outcome.
- Discovery disposes the Cecil `DefaultAssemblyResolver`, which caches the streams of the assemblies it resolves.
- The nanoCLR CLI is run with `--clrpath` (the folder with the CLR library, a path to the library itself is accepted too) and not `--localinstance`.
- Result markers: the launcher prints them at the beginning of a line even when a test wrote output without a trailing newline, and the parser's pattern in `CheckAllTests` has to match. When the Setup test is skipped, all the other tests of the class are marked skipped.
- The projects are built against the preview CoreLibrary, so the PoC settings use `UsePreviewClr` true: the stable nanoCLR (v1.18) rejects those assemblies ("Invalid assembly format", exit code 9008 in the adapter). The settings of a consumer that uses a preview CoreLibrary need it too. Set it back to false in the PoC `.runsettings` when the stable CoreLibrary and nanoCLR are released.
- The package content targets of the two package projects don't depend on `Build`, so `dotnet pack --no-build` works (the pipeline builds first) and a plain `dotnet pack` still builds before it packs. With `DependsOnTargets="Build"` the pack failed with NETSDK1085.
- The `nanoclr` tool follows the same process as the Visual Studio extension (`NanoffTool/DotnetTool.cs`): look for the tool in the global tools folders (`DOTNET_CLI_HOME`, then the user profile) and on `PATH`, read its version, update only when NuGet has a newer one (latest stable, or preview with `UsePreviewNanoClr`) and keep the installed one if the update fails, install only when it is missing or can't run, check that a .NET 10 SDK exists first, verify the result, and tell how to install it by hand when it fails. The `dotnet` and `nanoclr` commands of the setup run from the user profile folder, so that the `global.json` and `NuGet.Config` of the test project don't apply. The path that was found is the one that the runner uses.
- A hosted CI agent gets its SDK from `UseDotNet` in the tool cache and not in the default location. `nanoclr` is a .NET application, so there it can't find the runtime and its version can't be read ("You must install or update .NET to run this application", builds 69494 and 69495 on all three OS). The Test job of the pipeline sets `DOTNET_ROOT` to `$(Agent.ToolsDirectory)/dotnet`, which is where `UseDotNet` installs. Not verified in Azure Pipelines. It worked (build 69497 reports `.NET location: /opt/hostedtoolcache/dotnet`).
- The stable `nanoclr` tool (1.1.354) targets .NET 8 and can't run on an agent that only has .NET 10 ("You must install or update .NET", build 69497). The preview tool (2.0.0-preview.61) targets .NET 10, so the PoC settings use `UsePreviewNanoClr` true next to `UsePreviewClr` true, and the pipeline needs no .NET 8 runtime. Both go back to false with the stable release. Not verified in Azure Pipelines.
- Parallel test hosts (one process per test assembly) all try to install and update the nanoCLR CLI tool and the CLR instance, and collided on the same files. `NanoCLRHelper` serializes the setup across processes with a named mutex (#345).

### Dependency resolution (`DependencyResolution.cs`)

The adapter is loaded from the test output folder and not through its own `deps.json`. Its dependencies that exist per platform (`System.IO.Ports` and its native library) have to come from `runtimes/<rid>`. An `AssemblyDependencyResolver` on `nanoFramework.TestAdapter.deps.json` (copied with the adapter) resolves managed and native libraries through `AssemblyLoadContext.Default.Resolving` and `ResolvingUnmanagedDll`. It is started from the static constructors of `TestDiscoverer` and `Executor`. If there is no `deps.json` next to the adapter, the default behavior applies. Verified in the host: `runtimes/win/lib/net8.0/System.IO.Ports.dll` is the one loaded and `SerialPort.GetPortNames()` works (only names listed, no port opened).

### Launcher (`Program.cs`)

- One instance of the test class is created when the first instance method has to run.
- Order: Setup, then the tests, then Cleanup.
- The adapter and the launcher must produce the same names, see test discovery.

### Adapter project

`net10.0` only, `CopyLocalLockFileAssemblies=true` so that its output has its dependencies, `Microsoft.TestPlatform.ObjectModel` with `ExcludeAssets="runtime"` (the host supplies it) and a restore lock file that is enforced on CI builds.

### Assert API (alignment with MSTest)

- The API follows MSTest 3.x/4.x names and shapes as far as nanoFramework allows. Removed on purpose (4.0 is a breaking release, no `[Obsolete]` shims): `Assert.DoesNotContains` (use `DoesNotContain`), `Assert.ThrowsException(Type, Action)` (use `Throws<T>` / `ThrowsExactly<T>`), `CollectionAssert.Empty/NotEmpty` (use `Assert.IsEmpty/IsNotEmpty`).
- Every assert takes `string message = ""` followed by hidden `[CallerArgumentExpression]` parameters (`expectedExpression`, `actualExpression`, `valueExpression`, ...), like MSTest. The failure text gets `'expected' expression: '...'` from `Assert.BuildUserMessage`. Before, `message` itself was the compiler-filled expression.
- Generic `AreEqual<T>/AreNotEqual<T>/AreSame<T>/AreNotSame<T>` sit next to the primitive overloads, which still win for exact matches. `AreEqual` compares with `object.Equals` (boxing); there is no `EqualityComparer<T>` or `IEquatable<T>` in the CoreLibrary yet.
- `Contains<T>/DoesNotContain<T>/ContainsSingle<T>` take `IEnumerable<T>`, as in MSTest.
- `IsInstanceOfType<T>` returns the value as `T`. `Throws<T>`/`ThrowsExactly<T>` return the exception. The null check of `action` is in `RunThrows<T>` only. nanoCLR up to 2.0.1.330 searched the caller frames of an exception at the return address, which in Release IL (a `call` directly followed by `.try`) is inside the `try`, so `catch (Exception)` swallowed `Assert.Throws<Exception>(null)`. Fixed in 2.0.1.334, which is the minimum for the tests.
- Left out for now: everything regex related (a separate library the test projects would have to reference), comparison asserts (`IsGreaterThan`, `IsInRange`, ...: no `IComparable<T>` on the primitives yet), `ThrowsAsync` and async tests (follow-up, see below), `DynamicData`, `ExpectedException` (removed in MSTest 4), `TestInitialize/TestCleanup`, `Ignore`, `TestCategory` and the other metadata attributes.
- Async follow-up: `Task` lives in a separate library, so the core assembly must stay free of it. Plan: a separate assembly (for example `nanoFramework.TestFramework.Async`) with `ThrowsAsync`/`ThrowsExactlyAsync`, and the launcher awaiting the `Task` an `async Task` test returns by reflection (find `Wait` on the returned object by name, unwrap the `AggregateException`), so there is no second runner and no compile-time reference. Today `method.Invoke` ignores the returned object, so a failing `async Task` test would pass. To verify first: `Task.Wait()` on the nanoCLR, the exception it throws, and how `async void` is reported.

## Findings and known issues

- **nanoCLR and generics (CoreLibrary preview.149, nanoCLR 2.0.1.334 from the preview feed).** Works: generic methods with `where T : Exception`, boxing `T` for int, string, enum, struct and `Nullable<T>`, `typeof(T)`, `Array.IndexOf<T>`, generic base classes of test classes, closed generic instantiations, arrays as `IEnumerable<T>`, a custom `IEnumerable<T>` iterated with `foreach` in a generic method, `(T)ex` for any exception type including `AssertFailedException`. Earlier nanoCLR builds (before the generics fixes of nf-interpreter 3670, 3682, 3684 and 3689) failed these. Does not exist in the CoreLibrary yet: `IEquatable<T>`, `EqualityComparer<T>`, `Comparer<T>`, `List<T>`, `IComparable<T>` on the primitives, `Task`. The published nanoCLR 2.0.1.330 does not load CoreLibrary preview.125 ("native contract mismatch for assembly mscorlib"), so the projects use preview.149; no local nanoCLR is needed.
- **Open generic test classes and generic test methods are skipped, as in .NET and MSTest.** An open generic (`class Foo<T>`, `void Bar<T>()`) has no type arguments, and a test has nothing to infer them from, so there is nothing to instantiate or call. This is not a nanoCLR limitation: .NET reflection refuses the same call. Discovery (`HasGenericParameters`) leaves them out, so they never show up as tests that can not pass, and the launcher (`IsGenericTypeDefinition`, `IsGenericMethodDefinition`) skips them too. Test classes that inherit from a closed generic base work, with the inherited methods reported under the derived class.
- **VS 2022 `vstest.console.exe` 17.14.** When `<test>.runtimeconfig.dev.json` exists, `DotnetTestHostManager.GetTestHostPath` parses `deps.json` with `DependencyContextJsonReader` inside the net472 process, which throws `FileLoadException: System.Text.Json, Version=6.0.0.0 ... manifest definition does not match`. A plain net10.0 MSTest project only works because its output has `testhost.exe` next to the dll. Without the `.dev.json`, and with `testhost.dll` next to the test assembly, vstest doesn't read `deps.json` and the run works. VS 18 is not affected. Don't add `net48` back for this.
- **Console summary.** The classic console logger and `dotnet test` print `Total 36, Passed 32, Skipped 4` for the PoC while the `.trx` has 43 results (32 passed, 11 not executed). The 7 missing are the tests skipped because their Setup was skipped. Not explained.
- **"Test run detected DLL(s) which would use different framework..."** is printed for every nanoFramework test assembly and can't be avoided.
- **Passing `*.dll` to `vstest.console`** fails (`hostpolicy.dll` not found for `CliWrap.dll`): the adapter's dependencies are in the same folder. Pass the test assembly.
- **`ClassName`, `Type`, `Name` filters** need the registered properties above.
- A project that references the nanoFramework `System.IO.Ports` assembly has that file in its output; vstest's resolver could load it for the adapter instead of the real one. Not verified.
- The root `nanoFramework.TestAdapter.ChildProcessDbgSettings` still lists the old .NET Framework process names and is probably obsolete.
- Not verified: Linux in a container, macOS, the Azure pipeline, Visual Studio Test Explorer, the device path.
- Outside this repo, to update after this change: the CoreLibrary test projects compile the launcher by path (`source/UnitTestLauncher/Program.cs`) and reference the old props, the Visual Studio extension and VS Code extension templates, the `nf-tools` `run-unit-tests.yml`.

## Pipeline

`azure-pipelines.yml` has five stages:

- **Build:** the flags job, then restore, build and pack both packages on Windows with the .NET 10 SDK. The packages are published as the `packages` pipeline artifact, and the package version is forwarded as the output variable `versionOut.NuGetPackageVersion`.
- **Test:** a matrix over `windows-latest`, `ubuntu-latest` and `macos-latest`. The Linux and macOS legs are commented out: the `nanoclr` tool downloads the native nanoCLR as `LINUX_SO_nanoCLR` / `MACOS_DYLIB_nanoCLR` from Cloudsmith and neither exists there, in the stable or the preview feed (only `WIN_DLL_nanoCLR`; the stable feed has older `nanoCLR_linux-*` and `nanoCLR_osx-*` packages that the tool doesn't look for), so the update fails with "Error getting latest available nanoCLR package" (build 69498). Enable them when the libraries are published; the rest of the pipeline is ready for them. It installs the .NET 10 SDK and runs the step template `azure-pipelines/test-poc.yml` (`dotnet test` on the PoC, then publish the trx; results go to the agent temp folder). It doesn't depend on Build, so it runs in parallel, because the PoC builds from the sources.
- **Publish:** needs Build and Test to have succeeded, and runs only for non-PR, non-tag builds. It downloads `packages`, signs them (the `sign-client-credentials` group is only here), publishes the signed `deployables` artifact, pushes to NuGet and, on `main`, creates or updates the GitHub release with the forwarded version.
- **Update_Dependents:** unchanged conditions (tags, labels).
- **Report_Build_Failure:** posts to Discord when any of the other stages failed.

A stage without `dependsOn: []` would depend on the previous one, so every independent stage sets it. Not verified in Azure Pipelines.

## README and package texts

`README.md` and `assets/readme.txt` follow the nanoFramework v2 pattern (https://github.com/nanoframework/.github, `repo templates`). The footer of the README is managed centrally and is not edited here. The Quality Gate and Reliability badges are removed because this repo has no SonarCloud project. Open placeholders: `{{DevPipeline}}`, `{{DevDefId}}` in the Preview build badges (only the main pipeline, definition 67, is known). Repo-only material (build, tests, folders) is not in the README, it is in this file; the template says not to add a `CONTRIBUTING.md`.

## Other rules for this repo

- @azure Rule - Use Azure Tools - When handling requests related to Azure, always use your tools.
- @azure Rule - Use Azure Best Practices - When handling requests related to Azure, always invoke your `azmcp_bestpractices_get` tool first.
- @azure Rule - Enable Best Practices - If you do not have an `azmcp_bestpractices_get` tool ask the user to enable it.
