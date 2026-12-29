# DeskCare

A Windows troubleshooting assistant built with C#, .NET 10, WPF and SQLite.
[Download DeskCare for Windows](https://github.com/codingmishra4-eng/DeskCare/releases/latest)

Note: DeskCare is not code-signed, so Windows SmartScreen may warn you. If you trust this source, click More info, then Run anyway.

## Features
- Dashboard: OS, RAM, disk space and top processes by memory
- Network checks: ping, DNS lookup and TCP port test
- Email domain checks: MX, SPF, DKIM and DMARC
- Recent Critical and Error events from the Windows Event Log
- Text report export
- Issue log: add, search, update status and record the fix

## Screenshots

### Dashboard
![Dashboard](docs/dashboard.png)

### Network checks
![Network checks](docs/network.png)

### Email domain checks
![Email domain checks](docs/email.png)

### Event log and report
![Event log and report](docs/events.png)

### Issue log
![Issue log](docs/issues.png)

## Run
Requires Windows and the .NET 10 SDK.

    dotnet run

## Test

    dotnet test tests/DeskCare.Tests

## Build an .exe

    dotnet publish DeskCare.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish

## Structure
- `Views`: screens (XAML)
- `ViewModels`: screen logic (MVVM)
- `Services`: system, network, email and event checks
- `Data`, `Models`: SQLite storage with Entity Framework Core
- `tests`: xUnit tests
