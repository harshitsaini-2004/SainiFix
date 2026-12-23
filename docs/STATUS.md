# SainiFix Development Status

## Windows verification (owner-reported, windows-check-report.txt, Windows 11 build 22621, .NET SDK 10.0.405)
- restore, Release build, Release test: PASS. publish win-x64 single-file exe: PASS (100.4 MB before compression was enabled).
- Defect found in the log: startup code ran on every window Opened event (after each Hide/Show). Effects: duplicate single-instance
  listeners ("All pipe instances are busy", 54 rolled 5 MB log files) and the Alt+X handler attached repeatedly. FIXED in 0.5.1 (not yet re-verified on Windows).
- GUI behavior (tray, Alt+X, drag, resize, installer, launch at login) not yet reported: docs/WINDOWS_TEST_PLAN.md.

## Windows verification, round 3 (owner-reported report, Windows 11 build 22621)
- Release build and tests PASS again with Fix1. Exe is 48.1 MB with single-file compression.
- Log after cleaning old logs: 0 warnings, 0 errors. Confirmed in the log: settings loaded, global shortcut registered at startup (success),
  tray icon created, a second launch detected the running instance and asked it to show its window, clean stop.
- The "pipe instances busy" log flood did not reappear.
- NOT confirmed by the log: that Alt+X actually toggles the window once per press, tray menu actions, Hide/Show, drag/resize, Settings behavior.
  Version 0.5.2 adds log lines for these so the next report can prove them.

## Windows verification, round 5 (owner-reported: "everything is fine now")
- Round 4 log (Windows 11): startup, tray click, Hide/Show once per action, theme, opacity, always-on-top, shortcut change and reset, one
  "Global shortcut pressed" per press (tested with Alt+K), clean exit, 0 warnings/errors.
- Owner then reported everything fine after the follow-up test (default Alt+X press, tray menu items, second launch). Individual items were not itemized.
- NOT yet verified: installer, launch at login, visual spec compliance (screenshots), 125/150 % scaling, multi-monitor, Light theme readability.

## Written after the Windows round 5 (not yet built)
- 0.6.0 polish: see CHANGELOG. Includes schema v3 migration, which will upgrade the existing database on the Windows laptop.

## Direction
Windows laptops first; macOS is paused until the Windows version is fully complete.

## Current milestone
Milestone 7/8 work (polish, migration, release scripts) written on top of the verified M3–M6 build — NOT yet built.

## Previous milestone
Milestones 3–6: build and 28 unit tests VERIFIED (owner-reported); runtime behavior not yet verified.

## Verified (owner-reported, macOS, .NET SDK 10.0.405, Avalonia 12.2.2)
- Milestone 0/1: restore/build PASS, 7/7 unit tests PASS.

## Compiled and unit-tested (owner-reported: build OK, 28/28 tests), NOT yet run
- Milestone 3 (window behavior), Milestone 4 (shortcut), Milestone 5 (tray, hide/show, single instance), Milestone 6 (settings window, SQLite-backed settings store, startup option).
- New tests: ShortcutParserTests, SettingsStoreTests, WindowPlacementTests (expected total: 7 + 5 + 14 + 2 = 28; the exact count may differ because theory cases count individually).

## Known issues / not tested
- Two build warnings were fixed afterwards (CS8604, obsolete SystemDecorations → WindowDecorations); rebuild to confirm.
- Windows-only code (RegisterHotKey, Run key) cannot be exercised on macOS. NOT TESTED.
- macOS has no global shortcut or launch-at-login yet; the UI says so.
- Alt+key capture in the Settings window depends on how Avalonia reports Alt combinations. NOT TESTED.

## Next exact tasks
1. `dotnet build SainiFix.sln`, `dotnet test SainiFix.sln`, `dotnet run --project src/SainiFix.App`; report errors/behavior.
2. Manual checks (macOS): tray/menu bar icon and its 5 items, Hide/Show, Settings pages, theme switch, opacity, always-on-top, second launch shows the window.
3. Manual checks (Windows): Alt+X toggles, change/reset shortcut, conflict message, shortcut released on exit, launch at login with a published exe.
4. Then: visual polish pass (Milestone 2/7), accessibility, screenshots, Windows packaging, macOS port.

## Added after the last verified build (not yet compiled)
- Window and theme are applied before the window is shown (no jump/flash); settings are pre-read in Program.Main.
- Schema v2 migration (ReduceMotion column) with an upgrade test; Reduce motion setting; 120 ms hover transitions.
- Error-colored footer text, Esc closes Settings, Open log folder button (Explorer / Finder / xdg-open).
- scripts/publish-windows.ps1, scripts/publish-macos.sh, docs/PACKAGING.md (NOT TESTED).

## Windows work added (not yet built or run)
- app.manifest supported-OS entry, exe icon (Assets/sainifix.ico, applied only on Windows builds), 256 px app icon.
- installer/SainiFix.iss (Inno Setup), .github/workflows/windows.yml (build, test, publish on a Windows runner).
- docs/WINDOWS_TEST_PLAN.md: the manual checklist that must be run on a Windows laptop.

## Windows next tasks
1. Build and test on Windows (locally or via GitHub Actions) and fix anything that differs from the Mac result.
2. Run docs/WINDOWS_TEST_PLAN.md sections 1-3, fix defects.
3. Publish exe, test launch at login and the installer; decide on code signing.
