# Architecture

Dependency flow: `App → Infrastructure → Core`, `App → Core`. Core has no UI, SQLite or OS code.

## Layers
- **Core** — models (`AppSettings`, `ParsedShortcut`, `OperationResult`), interfaces (`ISettingsStore`, `ISettingsRepository`,
  `IShortcutService`, `IStartupService`, `IWindowService`, `INavigationService`, `ITrayService`, `IThemeService`,
  `IApplicationLifecycleService`), validation (`SettingsValidator`, `ShortcutParser`, `WindowPlacement`) and `SettingsStore`.
- **Infrastructure** — `SqliteSettingsRepository` (parameterized SQL, `PRAGMA user_version` migrations).
- **App** — Avalonia views, view models (`MainViewModel`, `SettingsViewModel`), services that wrap Avalonia
  (`AvaloniaWindowService`, `AvaloniaTrayService`, `AvaloniaNavigationService`, theme and lifecycle), `ShortcutManager`,
  `SingleInstanceGuard`, and `Platforms/Windows` adapters.

## Settings flow
`SettingsStore` is the single source of truth. Views/view models call `Update(...)`; every change is validated, raises
`Changed`, and is saved 300 ms after the last change. Exit flushes immediately. Window geometry is reported by the main window.

## Shortcuts
`ShortcutManager` parses the saved text, asks `IShortcutService` to register it, and toggles the window on press.
Windows: `RegisterHotKey` on a dedicated message-loop thread (`Platforms/Windows/WindowsShortcutService.cs`).
Other systems: `UnsupportedShortcutService` reports that the feature is not available. A new shortcut replaces the old one
only after it registers successfully. Only the one registered combination is received; nothing else is captured or logged.

## Lifecycle
Startup (`App.axaml.cs`): single-instance check → load settings → restore window placement → register shortcut → create tray icon.
Shutdown: flush settings → unregister shortcut → dispose tray → dispose services. Closing the main window exits the app; Hide keeps it running.
Platform selection happens only in `ConfigureServices`.

## Theme
Semantic brushes in `Styles/Tokens.axaml` (Dark/Light dictionaries, spec section 23), component styles in `Styles/Controls.axaml`.

## Decisions and deviations from the specification
- Default theme Dark (master prompt over guide); `Opacity` column instead of `IsTransparent`; scrim colors written `#AARRGGBB`.
- SQLite repository lives in `SainiFix.Infrastructure`.
- About is a page of the settings window, not a separate window. The settings window uses native window decorations.
- Shortcuts must include Ctrl or Alt, and the Windows/Command key is not allowed.
