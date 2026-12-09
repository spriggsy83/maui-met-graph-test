# MET Graph (MAUI)

A .NET MAUI prototype that opens daily `.met` weather files and plots long-term monthly rainfall
and temperature.

## Requirements

- .NET 10 SDK
- The MAUI workload and platform SDK required by the target you want to build
- Visual Studio Code with the .NET MAUI extension and C# Dev Kit for the guided debug workflow

Restore the project workloads once after installing the SDK:

```sh
dotnet workload restore src/MauiMetGraphTest/MauiMetGraphTest.csproj
```

## Run in VS Code

Open this folder as the workspace. Select `src/MauiMetGraphTest/MauiMetGraphTest.csproj` as the startup project if prompted,
choose a debug target, then press F5. On Windows, choose **Local Machine**. On macOS, choose a
Mac Catalyst target.

## Build

Build the target supported by the current host and installed workloads:

```sh
# Windows
dotnet build src/MauiMetGraphTest/MauiMetGraphTest.csproj -f net10.0-windows10.0.19041.0

# macOS
dotnet build src/MauiMetGraphTest/MauiMetGraphTest.csproj -f net10.0-maccatalyst
```

The project targets Windows and Mac Catalyst only: there is no Android, iOS or native Linux desktop
target. On any other host the MAUI project has no target framework, so build and test the Core and
test projects directly instead.

## Share a Windows build

For a demo, publish an unpackaged, self-contained Windows x64 build:

```powershell
dotnet publish src/MauiMetGraphTest/MauiMetGraphTest.csproj `
	-f net10.0-windows10.0.19041.0 `
	-c Release `
	-p:RuntimeIdentifierOverride=win-x64 `
	-p:WindowsPackageType=None `
	-p:WindowsAppSDKSelfContained=true `
  -p:SatelliteResourceLanguages=en `
  -p:DebugType=None `
  -p:DebugSymbols=false `
  --self-contained true
```

Zip and share the entire `src/MauiMetGraphTest/bin/Release/net10.0-windows10.0.19041.0/win-x64/publish/` folder, not
just the `.exe`. The published app includes its .NET and Windows App SDK runtime dependencies, but
is still a folder deployment rather than a single-file executable. This build is for Windows x64.

## Tests

Run the parser unit tests:

```sh
dotnet test tests/MauiMetGraphTest.Tests/MauiMetGraphTest.Tests.csproj
```

The test project references `MauiMetGraphTest.Core`, keeping parser tests independent of MAUI
workloads and device SDKs.

## How the application fits together

1. [MainPage](src/MauiMetGraphTest/Features/Weather/Pages/MainPage.xaml) exposes the MAUI UI and delegates actions to `MainPageViewModel`.
2. `MainPageViewModel` selects a file, asks `MetParser` for a climatology, and exposes chart/status state.
3. `MetFileService` hides platform file-picker details from the ViewModel.
4. [MetParser](src/MauiMetGraphTest.Core/Parsing/MetParser.cs) is plain .NET Core code and has no MAUI dependency.
5. [ClimateChartDrawable](src/MauiMetGraphTest/Features/Weather/Drawing/ClimateChartDrawable.cs) translates the parsed model into a MAUI Graphics canvas.

## Project layout

- `src/MauiMetGraphTest/`: MAUI application and platform-specific entry points
- `src/MauiMetGraphTest/Features/Weather/Pages/`: weather page and ViewModel
- `src/MauiMetGraphTest/Features/Weather/Services/`: MAUI file-picker integration
- `src/MauiMetGraphTest/Features/Weather/Drawing/`: MAUI Graphics chart rendering
- `src/MauiMetGraphTest.Core/`: platform-independent models and `.met` parser
- `tests/MauiMetGraphTest.Tests/`: parser tests against the Core project
- `.vscode/tasks.json`: build and test tasks

## Parser behavior

The parser requires `year`, `day`, `maxt`, `mint`, and `rain` columns, regardless of column order
or capitalization. Other columns and non-numeric rows are ignored. Rainfall is summed by month for
each year and averaged across years; temperatures are averaged across the observations for each
month.
