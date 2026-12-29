# DeskCare

A Windows troubleshooting assistant built with C#, .NET 10, WPF and SQLite.

## Features
- Dashboard: OS, RAM, disk space and top processes by memory
- Network checks: ping, DNS lookup and TCP port test
- Issue log: add, search, update status and record the fix

## Run
Requires Windows and the .NET 10 SDK.

    dotnet run

## Structure
- `Views`: screens (XAML)
- `ViewModels`: screen logic (MVVM)
- `Services`: system and network checks
- `Data`, `Models`: SQLite storage with Entity Framework Core
