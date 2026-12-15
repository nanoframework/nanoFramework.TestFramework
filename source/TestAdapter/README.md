# nanoFramework test adapter

## How it works

The test adapter is a .NET 10 library that runs in the test host of the .NET SDK, on Windows, Linux and macOS. Test projects are `netnano1.0` projects, which are not .NET assemblies, so:

- The tests are discovered by reading the test assembly with Mono.Cecil. Nothing is loaded. File names and line numbers come from the PDB (portable PDBs on any OS, Windows PDBs on Windows).
- The tests run on the nanoCLR (through the `nanoclr` tool) or on a device.
- `nanoFramework.Test.Sdk.props` and `.targets` (in the `nanoFramework.Test.Sdk` package, in `source/Test.Sdk`) write `NFUnitTest.deps.json` and `NFUnitTest.runtimeconfig.json` to the output folder, and copy `testhost.dll` from the .NET SDK to it. The rest of the test host is loaded from the .NET SDK folder. They also copy the adapter to the output folder, because that is where the .NET test host looks for adapters, and set `RunConfiguration.TargetFrameworkVersion=net10.0` for `dotnet test`.

## Settings

The `nanoFrameworkAdapter` section of the `.runsettings` file has these settings:

| Setting | Meaning |
|:-|:-|
| `Logging` | A .NET log level: `Trace`, `Debug`, `Information`, `Warning`, `Error`, `Critical` or `None` (the default). `Detailed` and `Verbose` are accepted as `Information` and `Debug` |
| `IsRealHardware` | `True` to run the tests on a device |
| `RealHardwarePort` | Serial port of the device. **Always set it**: without it, the first device that is found is used, and it is erased |
| `PathToLocalCLRInstance` | Folder with a local `nanoFramework.nanoCLR` library, passed to `nanoclr` with `--clrpath` |
| `CLRVersion` | nanoCLR version to use |
| `UsePreviewClr` | Use the preview nanoCLR |
| `UsePreviewNanoClr` | Install the preview `nanoclr` tool |
| `RunnerExtraArguments` | Extra arguments for `nanoclr run` |

`RunConfiguration.TestSessionTimeout` limits the execution of each test assembly. The adapter installs or updates the `nanoclr` global tool when the one in the `PATH` is not the latest version.

## Debugging Test Adapter

The `nanoFrameworkAdapter` runsettings option `UsePreviewNanoClr` selects the latest
nanoCLR CLI including preview versions; it defaults to `False` (stable CLI).
`UsePreviewClr` separately selects the published preview CLR instance.

The Test Adapter is loaded by the test host (`testhost.exe`), a child process of the test console. This makes it impossible to debug from a regular debug session in Visual Studio. The simplest way is to run the PoC with the environment variable `VSTEST_HOST_DEBUG=1`: the test host waits for a debugger, then attach to it from Visual Studio (Debug, Attach to Process) and set breakpoints in the adapter.

```
cd poc/NFUnitTest
set VSTEST_HOST_DEBUG=1
dotnet test
```

The `launchSettings.json` of the project has profiles that launch the test console on the PoC project.

## Canceling emulator tests

Canceling a test run also applies during initialization and emulator setup, stops the active setup or nanoCLR CLI process, and prevents remaining test groups from starting. Setup operations retain their existing timeouts, and the `TestSessionTimeout` runsettings value still limits each emulator execution. Cancellation does not interrupt tests running on real hardware.
