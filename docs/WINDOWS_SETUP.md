# Windows setup
1. Windows 10 or 11. Install the .NET 10 SDK; confirm with `dotnet --list-sdks`.
2. Extract the project and open the folder in Rider or VS Code (C# Dev Kit).
3. `dotnet restore SainiFix.sln`, `dotnet build SainiFix.sln`, `dotnet test SainiFix.sln`, `dotnet run --project src/SainiFix.App`.
4. After the first run, check `%APPDATA%\SainiFix\sainifix.db` and `%APPDATA%\SainiFix\logs\`.
5. Follow `docs/WINDOWS_TEST_PLAN.md`.

Release build: `powershell -ExecutionPolicy Bypass -File scripts/publish-windows.ps1`, then optionally
`iscc installer\SainiFix.iss` (needs Inno Setup 6). Neither has been tested yet and nothing is code-signed.

Continuous check without a Windows laptop: push the repository to GitHub; `.github/workflows/windows.yml` restores, builds,
tests and publishes on a Windows runner and uploads the exe. It cannot test the GUI (tray, Alt+X, drag).
