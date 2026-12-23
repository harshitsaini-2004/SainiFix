# Changelog
## 0.1.0 (unbuilt)
- Initial foundation: solution, Core/Infrastructure/App/Tests, SQLite settings, theme tokens, logging, basic window.

## 0.2.0 (Milestone 3, unbuilt)
- Resize grips, always-on-top, opacity, window geometry persistence with off-screen recovery, pinned package versions.

## 0.3.0 (unbuilt)
- Global shortcut (Windows), tray/menu bar icon, single instance, settings window, settings store, launch at login (Windows).

## 0.4.0 (unbuilt)
- Window/theme applied before first show, schema v2 (ReduceMotion), reduce-motion + transitions, Open log folder, Esc closes Settings, publish scripts and PACKAGING.md.

## 0.5.0 (Windows focus, unbuilt)
- Exe icon and manifest, Inno Setup installer, GitHub Actions Windows workflow, Windows test plan.

## 0.5.1
- Fix: startup (shortcut, tray, single-instance listener) ran after every Hide/Show; now runs once. Listener has backoff and gives up instead of flooding the log.
- Single-file exe compression enabled.

## 0.5.2
- Diagnostics: log window shown/hidden, shortcut presses, tray actions, settings requests and setting changes (names and values, never keystrokes).

## 0.6.0 (unbuilt)
- Welcome card with Get started (schema v3 WelcomeDismissed), scrollable main content, themed toggle/slider, auto-clearing 'Saved', unobserved task exception logging.
