[![.NET nanoFramework, supported by the .NET Foundation](https://raw.githubusercontent.com/nanoframework/Home/main/resources/readme/nf-readme-header.png)](https://nanoframework.net/?ref=readme)

# nanoFramework.Test.Sdk

Write unit tests for .NET nanoFramework in C#, and run them with `dotnet test`, `vstest.console` or Visual Studio Test Explorer, on the nanoCLR emulator or on a real device.

[![NuGet downloads](https://img.shields.io/nuget/dt/nanoFramework.Test.Sdk?label=downloads)](https://www.nuget.org/packages/nanoFramework.Test.Sdk/) [![Discord](https://img.shields.io/discord/478725473862549535?logo=discord&logoColor=white&label=discord&color=7289DA)](https://discord.gg/gCyBu8T)

**[Documentation](https://docs.nanoframework.net/)** · [Report an issue](https://github.com/nanoframework/Home/issues/new/choose)

## Packages

The packages follow the same split as `Microsoft.NET.Test.Sdk` and `MSTest.TestFramework` on .NET. Reference `nanoFramework.Test.Sdk` in a test project, it brings `nanoFramework.TestFramework` along.

| Package | What it's for | Stable (main) | Preview (develop) |
|:--|:--|:--|:--|
| [nanoFramework.Test.Sdk](https://www.nuget.org/packages/nanoFramework.Test.Sdk/) | Build integration, test runner and test adapter (Windows, Linux and macOS) | [![NuGet](https://img.shields.io/nuget/v/nanoFramework.Test.Sdk?label=)](https://www.nuget.org/packages/nanoFramework.Test.Sdk/) [![Build](https://dev.azure.com/nanoframework/nanoframework.TestFramework/_apis/build/status/nanoFramework.TestFramework?repoName=nanoframework%2FnanoFramework.TestFramework&branchName=main)](https://dev.azure.com/nanoframework/nanoframework.TestFramework/_build/latest?definitionId=67&repoName=nanoframework%2FnanoFramework.TestFramework&branchName=main) | [![NuGet](https://img.shields.io/nuget/vpre/nanoFramework.Test.Sdk?label=&color=orange)](https://www.nuget.org/packages/nanoFramework.Test.Sdk/absoluteLatest) [![Build](https://dev.azure.com/nanoframework/nanoframework.TestFramework/_apis/build/status/{{DevPipeline}}?repoName=nanoframework%2FnanoFramework.TestFramework&branchName=develop)](https://dev.azure.com/nanoframework/nanoframework.TestFramework/_build/latest?definitionId={{DevDefId}}&repoName=nanoframework%2FnanoFramework.TestFramework&branchName=develop) |
| [nanoFramework.TestFramework](https://www.nuget.org/packages/nanoFramework.TestFramework/) | Attributes and `Assert` classes to write the tests | [![NuGet](https://img.shields.io/nuget/v/nanoFramework.TestFramework?label=)](https://www.nuget.org/packages/nanoFramework.TestFramework/) [![Build](https://dev.azure.com/nanoframework/nanoframework.TestFramework/_apis/build/status/nanoFramework.TestFramework?repoName=nanoframework%2FnanoFramework.TestFramework&branchName=main)](https://dev.azure.com/nanoframework/nanoframework.TestFramework/_build/latest?definitionId=67&repoName=nanoframework%2FnanoFramework.TestFramework&branchName=main) | [![NuGet](https://img.shields.io/nuget/vpre/nanoFramework.TestFramework?label=&color=orange)](https://www.nuget.org/packages/nanoFramework.TestFramework/absoluteLatest) [![Build](https://dev.azure.com/nanoframework/nanoframework.TestFramework/_apis/build/status/{{DevPipeline}}?repoName=nanoframework%2FnanoFramework.TestFramework&branchName=develop)](https://dev.azure.com/nanoframework/nanoframework.TestFramework/_build/latest?definitionId={{DevDefId}}&repoName=nanoframework%2FnanoFramework.TestFramework&branchName=develop) |

## Quick start

A test project is an SDK-style nanoFramework project. Add the package and you're good to go:

```xml
<Project Sdk="nanoFramework.NET.Sdk/1.0.0-preview.34">

  <ItemGroup>
    <PackageReference Include="nanoFramework.CoreLibrary" Version="2.0.0-preview.149" />
    <PackageReference Include="nanoFramework.Test.Sdk" Version="4.0.0-preview.*" />
  </ItemGroup>

</Project>
```

> **Migrating from a `.nfproj` test project?** Before version 4 a single `nanoFramework.TestFramework` package carried the attributes, the launcher and the adapter, and the project had two `<Reference>` entries (`nanoFramework.TestFramework.dll` and `nanoFramework.UnitTestLauncher.exe`). Now the project is SDK-style and has just the `nanoFramework.Test.Sdk` package reference, which brings `nanoFramework.TestFramework` along. Referencing only `nanoFramework.TestFramework` gives the `Assert` classes but no launcher, adapter or build integration.

```csharp
using nanoFramework.TestFramework;

namespace MyLibrary.Tests
{
    [TestClass]
    public class CalculatorTests
    {
        [TestMethod]
        public void Adds()
        {
            Assert.AreEqual(4, 2 + 2);
        }

        [DataRow(1, 2, 3)]
        [DataRow(5, 6, 11)]
        public void AddsRows(int a, int b, int expected)
        {
            Assert.AreEqual(expected, a + b);
        }
    }
}
```

Build and run the tests, on Windows, Linux or macOS, with:

```
dotnet test
```

## Usage

### How the project is set up

The package makes the project a test project, in the same way `Microsoft.NET.Test.Sdk` does on full .NET:

- The assembly name is `NFUnitTest`. The test runner finds the tests by that name, so don't change it.
- The test adapter is copied to the output folder, together with the files that the test host needs.
- When there is a `.runsettings` file in the project folder, or in any folder above it, it is used. If not, the settings that come with the package are used.

### Running and filtering

To report some of the tests only use a filter, for example `dotnet test --filter "FullyQualifiedName~MyNamespace.MyTestClass"`. The name of a test is `Namespace.Class.Method.Index`. The test runner always executes all the tests of the assembly: the filter selects the results that are reported, the tests that it leaves out still run.

In Visual Studio the tests are discovered once the project is built, and run from Test Explorer:

![test integration](https://raw.githubusercontent.com/nanoframework/nanoFramework.TestFramework/main/assets/test-integration-vs.jpg)

The integration points you to your code for successful or failed tests:

![test integration failed](https://raw.githubusercontent.com/nanoframework/nanoFramework.TestFramework/main/assets/test-integration-vs-failed.jpg)

### Settings

The settings are in a standard `.runsettings` file. The `nanoFrameworkAdapter` section has the settings that are specific of the adapter. Start from the [default settings](https://github.com/nanoframework/nanoFramework.TestFramework/blob/main/source/Test.Sdk/default.runsettings) that are in the package, and copy it as `.runsettings` to the folder of the project, or of the solution to share it with all the test projects.

The test adapter runs on .NET, so `RunConfiguration.TargetFrameworkVersion` has to be `net10.0` (`dotnet test` sets it for you).

By default the tests run on the nanoCLR, no hardware is needed. See the [test adapter documentation](https://github.com/nanoframework/nanoFramework.TestFramework/blob/main/source/TestAdapter/README.md) for all the settings, including how to run the tests on a real device.

For the detailed documentation of the framework, see the [Unit Test documentation](https://docs.nanoframework.net/content/unit-test/index.html). There is also a [sample pack](https://github.com/nanoframework/Samples/tree/main/samples/UnitTest) with projects demoing how to use it.

## Known limitations

- A .NET 10 SDK is required.
- Test projects using the previous `.nfproj` project format are not supported by this version of the Test Framework.

## Differences from .NET

The tests run on the nanoCLR (or a device), not on .NET. The project is a `netnano1.0` project, so only the APIs of .NET nanoFramework are available to the tests. The test adapter and the test host run on .NET 10.

The `Assert`, `CollectionAssert` and `StringAssert` classes follow the MSTest API (names, generic overloads, `Throws<T>`, `message` plus the compiler-filled argument expressions), with these differences:

- No regex asserts (`Matches`, `DoesNotMatch`).
- No async asserts (`ThrowsAsync`) and no async test methods yet.
- No `DynamicData`, `ExpectedException`, `TestInitialize`/`TestCleanup` and `TestContext`. Use `[Setup]` and `[Cleanup]`, which run once per test class.
- `Assert.DoesNotContains`, `Assert.ThrowsException` and `CollectionAssert.Empty`/`NotEmpty` were removed. Use `DoesNotContain`, `Throws<T>`/`ThrowsExactly<T>` and `Assert.IsEmpty`/`IsNotEmpty`.

[//]: # (BEGIN nf-footer: managed centrally, do not edit in this repo)
---

## Feedback and support

Ask questions and share what you're building on [Discord](https://discord.gg/gCyBu8T). Report bugs and request features in the [issue tracker](https://github.com/nanoframework/Home/issues/new/choose). For commercial support, talk to one of our [engineering partners](https://nanoframework.net/partner-program/?ref=readme).

## Contributing

Contributions are welcome, including first-timers. Start with the [contributing guide](https://docs.nanoframework.net/content/contributing/index.html). Everyone who has contributed is listed in [CONTRIBUTORS](https://github.com/nanoframework/Home/blob/main/CONTRIBUTORS.md).

## Support the project

.NET nanoFramework is maintained by a small team and its community. If it helps you or your company, please consider [sponsoring the project](https://nanoframework.net/support-nanoframework/?ref=readme).

## License

Licensed under the [MIT license](https://github.com/nanoframework/nanoFramework.TestFramework/blob/main/LICENSE.md).

## .NET Foundation and Code of Conduct

This project is supported by the [.NET Foundation](https://dotnetfoundation.org) and follows its [Code of Conduct](https://dotnetfoundation.org/code-of-conduct), based on the Contributor Covenant.

[//]: # (END nf-footer)
