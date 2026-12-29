# DeskCare

A Windows troubleshooting assistant built with C#, .NET 10, WPF and SQLite.

## Features
- Dashboard: OS, RAM, disk space and top processes by memory
- Network checks: ping, DNS lookup and TCP port test
- Email domain checks: MX, SPF, DKIM and DMARC
- Recent Critical and Error events from the Windows Event Log
- Text report export
- Issue log: add, search, update status and record the fix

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
