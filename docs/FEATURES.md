# Feature status (honest)

Verified by the project owner (macOS): `dotnet build` and 28 unit tests pass for Milestones 0–6. **Nothing below has been run as an app yet. "Written, unbuilt" now means compiled (and unit-tested where the logic is testable) but not run.**

| Feature | Status |
|---|---|
| Solution, DI, MVVM, SQLite settings, validation, logging, theme tokens | Built, 7 unit tests passed (Milestone 0/1) |
| Resize grips, always-on-top, opacity, window position/size save and off-screen recovery (M3) | Written, unbuilt |
| Global shortcut, default Alt+X, configurable (M4) — Windows only | Written, unbuilt; NOT TESTED on Windows |
| Shortcut capture UI, conflict message, reset to default, old shortcut kept on failure | Written, unbuilt |
| Tray icon / menu bar: Show, Hide, Settings, About, Exit (M5) | Written, unbuilt |
| Single instance: second launch shows the running window (M5) | Written, unbuilt |
| Hide button, Settings button in the header | Written, unbuilt |
| Settings window: General, Appearance, Window, Shortcut, Startup, About (M6) | Written, unbuilt |
| Launch at login — Windows only, opt-in, via per-user Run key | Written, unbuilt; NOT TESTED |
| Reset to defaults with confirmation (keeps window size/position) | Written, unbuilt |
| Global shortcut and launch at login on macOS/Linux | Not implemented: UI says so |
| macOS-native shortcut, permissions, packaging | Planned; nothing implemented or tested |
| Light theme visual check, DPI, multiple monitors, screenshots | NOT TESTED |
| Reduce motion setting + 120 ms hover transitions | Written, unbuilt |
| Schema migration v1 → v2 with upgrade test | Written, unbuilt |
| Open log folder, Esc closes Settings, red error footer text | Written, unbuilt |
| Publish scripts for Windows and macOS (.app, unsigned) | Written, NOT TESTED; no installer, no signing |
| Loading indicators, toasts, custom 40×22 toggle styling | Not implemented |

Known limitations: Settings uses native window chrome;
no "Start" onboarding button; General has no launch/hide behavior options beyond what is listed.

Windows installer definition, Windows CI workflow, exe icon: written, NOT TESTED. macOS is paused.

Added in 0.6.0 (written, NOT yet built): first-launch welcome card with a working "Get started" button (stored in schema v3),
scrolling main content so nothing clips at the 340×420 minimum size, toggle and slider colored from the design tokens,
"Saved" confirmation that disappears after 3 seconds, logging of unobserved background task errors.
Still not implemented: custom toggle geometry (40×22 exact), custom input focus rings, loading indicators, window shadow, code signing.
