# Windows test plan

Everything here must be run on a Windows 10/11 laptop. Tick only what you actually ran. Record results in `docs/STATUS.md`.

## 0. Build and unit tests
Quickest way: `powershell -ExecutionPolicy Bypass -File scripts/windows-check.ps1 -Publish` — it writes `artifacts\windows-check-report.txt`; send that file.
Manual way:
```powershell
dotnet restore SainiFix.sln
dotnet build SainiFix.sln -c Release
dotnet test SainiFix.sln -c Release
```
Expected: 0 errors, all tests pass. (The GitHub Actions workflow `.github/workflows/windows.yml` runs the same on a Windows runner.)

## 1. Run from source
`dotnet run --project src/SainiFix.App`
- [ ] Borderless dark window opens, rounded corners, SainiFix icon in the taskbar and the tray (notification area).
- [ ] Drag by the header; resize from all edges and corners; min 340×420, max 720×900.
- [ ] Hide button hides it; tray icon click or tray "Show SainiFix" brings it back; Exit button / tray Exit closes it.
- [ ] Always on top: open Notepad over it, toggle in Settings, Window page; behavior changes.
- [ ] Opacity slider stays between 65 % and 100 %.
- [ ] Close and reopen: same size and position. Move it onto a second monitor, unplug it (or change display layout), reopen: window is back on the main screen.
- [ ] 125 % / 150 % display scaling: no clipped text.

## 2. Global shortcut (Alt+X)
- [ ] Alt+X hides and shows the panel from any application.
- [ ] Settings, Shortcut page, Change shortcut: press Ctrl+Alt+K; it works; Alt+X no longer does.
- [ ] Try a shortcut another app already uses: a clear message appears and the previous shortcut keeps working.
- [ ] Reset to default restores Alt+X.
- [ ] After Exit, Alt+X does nothing and the other app that owned it works again.
- [ ] Alt+X is captured correctly in the capture field (Avalonia Alt handling is unverified).

## 2b. Regression: repeated Hide / Show (found on Windows, fixed in 0.5.1)
- [ ] Press Hide, then Show from the tray, five times. Then Alt+X once: the window toggles exactly once each press.
- [ ] Afterwards the log has no repeated "Single-instance listener error" lines. Delete old logs in `%APPDATA%\SainiFix\logs` before this test.

## 3. Tray, single instance, settings
- [ ] Tray menu: Show, Hide, Settings, About, Exit all work. No duplicate tray icons after restart.
- [ ] Start a second copy: the first window appears, no second process stays running.
- [ ] Theme System / Dark / Light changes immediately and survives restart. Light theme text is readable everywhere.
- [ ] Reduce motion toggle; Reset to defaults asks for confirmation and keeps window size/position.
- [ ] Settings window narrower than 560 px shows the page selector instead of the sidebar.
- [ ] Tab/Shift+Tab reaches every control with a visible focus ring; Esc closes Settings.
- [ ] `%APPDATA%\SainiFix\sainifix.db` and `%APPDATA%\SainiFix\logs\` exist; no unhandled exception in the log.

## 4. Published exe and installer
```powershell
powershell -ExecutionPolicy Bypass -File scripts/publish-windows.ps1
```
- [ ] `artifacts\win-x64\SainiFix.exe` starts without administrator rights and without the .NET SDK installed.
- [ ] Settings, Startup: launch at login on; sign out and in: SainiFix starts. Off: it does not. (Does not work from `dotnet run`.)
- [ ] Installer (`iscc installer\SainiFix.iss`): installs per user, Start menu entry, uninstall removes the app and the login entry, and asks before deleting `%APPDATA%\SainiFix`.
- [ ] Windows SmartScreen will warn because nothing is code-signed. That is expected for now.
