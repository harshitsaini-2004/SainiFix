# Testing

Automated: `dotnet test SainiFix.sln` — validator, SQLite repository, window placement, shortcut parser, settings store.

Manual checklist (tick only what you actually ran):
- [ ] Drag by header; resize from all edges and corners; minimum/maximum size respected.
- [ ] Always on top toggle changes real behavior; opacity slider changes the window (never below 65 %).
- [ ] Close and reopen: size/position restored; drag window mostly off-screen, restart: it is brought back.
- [ ] Tray / menu bar icon: Show, Hide, Settings, About, Exit all work; Hide button hides, tray Show restores.
- [ ] Launch a second copy: the first window appears, no second icon.
- [ ] Settings: theme Dark/Light/System, reset to defaults confirmation, window info, About paths.
- [ ] Windows only: Alt+X toggles; change shortcut; conflicting shortcut shows a message and the old one still works; reset; shortcut stops after Exit.
- [ ] Windows only: launch at login on/off with the published exe; off by default.
- [ ] macOS: shortcut and startup pages say they are not available.
