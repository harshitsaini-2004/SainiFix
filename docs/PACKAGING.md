# Packaging and release

Status: Windows is the priority; macOS packaging is paused. Scripts and the installer definition are written but **NOT TESTED**. Nothing is code-signed.

## Windows
Run on Windows: `powershell -ExecutionPolicy Bypass -File scripts/publish-windows.ps1`
Installer: install Inno Setup 6, then `powershell -ExecutionPolicy Bypass -File scripts/build-installer.ps1` (output `artifacts\installer\SainiFix-Setup-0.1.0.exe`).
Produces `artifacts/win-x64/SainiFix.exe` (self-contained, single file, no .NET install needed, larger download).
Framework-dependent publish (`--self-contained false`) is much smaller but requires the .NET 10 runtime on the user's PC.
Launch at login only works from this published exe, not from `dotnet run`.
Installer: `installer/SainiFix.iss` (Inno Setup 6, per-user, no admin). Uninstall removes the launch-at-login entry and asks before deleting `%APPDATA%\SainiFix`. The exe carries `Assets/sainifix.ico`.
Still to do: test the installer, code signing (SmartScreen warns on unsigned files), optional MSIX.

## macOS (paused until Windows is complete)
Run on a Mac: `bash scripts/publish-macos.sh` (or `osx-x64` for Intel).
Produces `artifacts/osx-arm64/SainiFix.app`. It is unsigned: first launch via right-click > Open.
Still to do: `.dmg`, Developer ID signing and notarization if distributed outside your own Mac.
User data lives in `~/Library/Application Support/SainiFix`; deleting the app does not remove it.

## Release checklist
1. `dotnet build` and `dotnet test` pass in Release.
2. Run the manual checklist in `docs/TESTING.md` on the target OS.
3. Update `CHANGELOG.md` and the `<Version>` in `src/SainiFix.App/SainiFix.App.csproj`.
4. Publish, then launch the published build (not `dotnet run`) and repeat the smoke test.
