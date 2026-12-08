# MET Graph (MAUI)

A .NET MAUI prototype that opens daily `.met` weather files and plots long-term monthly rainfall
and temperature.

## Requirements

- .NET 10 SDK
- The MAUI workload and platform SDK required by the target you want to build
- Visual Studio Code with the .NET MAUI extension and C# Dev Kit for the guided debug workflow

Restore the project workloads once after installing the SDK:

```sh
dotnet workload restore maui-met-graph-test.csproj
```

## Run in VS Code

Open this folder as the workspace. Select `maui-met-graph-test` as the startup project if prompted,
choose a debug target, then press F5. On Windows, choose **Local Machine**. On macOS, choose a
Mac Catalyst target or an available Android target.

## Build

Build the target supported by the current host and installed workloads:

```sh
# Windows
dotnet build maui-met-graph-test.csproj -f net10.0-windows10.0.19041.0

# macOS
dotnet build maui-met-graph-test.csproj -f net10.0-maccatalyst

# Android
dotnet build maui-met-graph-test.csproj -f net10.0-android
```

The project does not define a native Linux desktop target. The iOS platform files are present, but
iOS is not currently included in the project's target frameworks.

## Share a Windows build

For a demo, publish an unpackaged, self-contained Windows x64 build:

```powershell
dotnet publish maui-met-graph-test.csproj `
	-f net10.0-windows10.0.19041.0 `
	-c Release `
	-p:RuntimeIdentifierOverride=win-x64 `
	-p:WindowsPackageType=None `
	-p:WindowsAppSDKSelfContained=true `
	--self-contained true
```

Zip and share the entire `bin/Release/net10.0-windows10.0.19041.0/win-x64/publish/` folder, not
just the `.exe`. The published app includes its .NET and Windows App SDK runtime dependencies, but
is still a folder deployment rather than a single-file executable. This build is for Windows x64.

## Tests

Run the parser unit tests:

```sh
dotnet test tests/MetParser.Tests/MetParser.Tests.csproj
```

The test project compiles the production `MetParser.cs` as a linked source file. This keeps parser
tests independent of MAUI workloads and device SDKs.

## Project layout

- `MainPage.xaml` and `MainPage.xaml.cs`: file picker, status, and chart page
- `MetParser.cs`: whitespace-delimited `.met` parsing and monthly aggregation
- `ClimateChartDrawable.cs`: MAUI Graphics rendering for the rainfall and temperature chart
- `Platforms/`: platform entry points and configuration
- `tests/MetParser.Tests/`: platform-independent parser tests
- `.vscode/tasks.json`: build and test tasks

## Parser behavior

The parser requires `year`, `day`, `maxt`, `mint`, and `rain` columns, regardless of column order
or capitalization. Other columns and non-numeric rows are ignored. Rainfall is summed by month for
each year and averaged across years; temperatures are averaged across the observations for each
month.
