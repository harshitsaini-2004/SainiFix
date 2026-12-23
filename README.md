# SainiFix — Your Desktop. Your Control.

Visible, user-controlled floating desktop utility overlay. Windows first, macOS later.

**Stack:** C# · .NET 10 · Avalonia UI 12 · XAML (.axaml) · MVVM · SQLite · Microsoft DI · Serilog.

> **Focus: Windows laptops first. macOS work is paused until Windows is complete.**
> Status: build and unit tests were verified (on a Mac); nothing has been run on Windows yet. See `docs/STATUS.md`, `docs/FEATURES.md` and `docs/WINDOWS_TEST_PLAN.md`.

## Prerequisites
- .NET 10 SDK (`dotnet --list-sdks` must show `10.0.x`) — https://dotnet.microsoft.com/download
- Git, and Rider or VS Code with C# Dev Kit

## Build, test, run
```powershell
dotnet restore SainiFix.sln
dotnet build SainiFix.sln
dotnet test SainiFix.sln
dotnet run --project src/SainiFix.App
```
Package versions in the `.csproj` files are floating (e.g. `Avalonia 12.*`) because they could not be resolved
offline. After the first successful restore run `dotnet list package` and pin the exact versions.
If the build fails on an Avalonia 12 API (for example `SystemDecorations`), fix it against the Avalonia 12 docs — do not downgrade.

## Solution layout
- `src/SainiFix.Core` — models, interfaces, validation, app paths (no UI or OS code)
- `src/SainiFix.Infrastructure` — SQLite settings repository (versioned schema via `PRAGMA user_version`)
- `src/SainiFix.App` — Avalonia UI, view models, DI composition root, theme tokens, logging
- `tests/SainiFix.Tests` — xUnit tests (validator, repository)
- `docs/` — architecture, features, setup, testing, status

User data lives in `%APPDATA%\SainiFix\` (`sainifix.db`, `logs\`).

## Using SainiFix
- Drag the header, resize from the edges. Header buttons: Settings, Hide, Exit.
- Hide keeps SainiFix running. Bring it back with the tray / menu bar icon, the shortcut (Windows: Alt+X by default), or by launching it again.
- Settings: General, Appearance (theme, opacity), Window (always on top, reset position), Shortcut, Startup (Windows), About.
- Global shortcut and launch at login are implemented for Windows only. macOS support is planned and untested.
- ok