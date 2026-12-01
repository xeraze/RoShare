# RoShare

RoShare is a WPF interface prototype for a Robux exchange concept.

## Status

In Development

The current version focuses on the desktop interface and navigation. It does not connect to Roblox or perform real Robux purchases, sales, or transfers.

The Exchange action currently opens a visual BSOD-style simulation. It does not trigger a Windows crash, shutdown, or restart. Use `Ctrl+Shift+Q` to close the simulation.

The interface currently uses a text-based placeholder mark. No separate artwork or application icon is included yet.

## Requirements

- Windows
- .NET 10 SDK

## Run

```powershell
dotnet run
```

## Build

```powershell
.\build.ps1
```

The build script publishes a self-contained Windows x64 application.

## Project structure

- `App.xaml` — application resources and startup
- `MainWindow.xaml` — main interface
- `FakeBsodWindow.xaml` — visual simulation window
- `RoShare.csproj` — WPF project configuration
- `build.ps1` — release build script

