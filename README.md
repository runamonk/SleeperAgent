# Sleeper Agent

Sits in the tray and puts Windows to sleep, or hibernates it, once nobody has touched the computer for a while. It used to be called zuul Sleep.

- **Idle means idle:** keyboard, mouse and game controllers all restart the wait. The window shows how long it's been idle and how long until it acts.
- **Keep awake:** while a window whose title contains one of your names is open (VMware, Chrome Remote Desktop and so on), it stays awake and says which one is holding it.
- **Sleep now:** one button, or the tray menu.
- **Monitoring:** the switch at the bottom (or the tray menu) turns it off and on, and it's remembered.
- **Closing the window** sends it to the tray. Quit is on the tray icon's menu.
- **Themes:** the same themes as the other apps, from the palette button. Open themes file edits `themes.json`; Reload themes picks up the changes.
- **Updates itself** from GitHub releases, once a day by default. Settings has the switch and a Check now button.

## Settings

Settings and themes live in `%LOCALAPPDATA%\SleeperAgent`. Start with Windows is kept in the registry. It always starts in the tray; starting it again, or clicking the tray icon, shows the window. The first start moves zuul Sleep's settings and startup entry over.

`--data <folder>` runs a separate copy with its own settings, which is handy for testing beside the installed one.

## Building

```
dotnet test tests/SleeperAgent.Tests
publish.cmd
```

Releases come from tags: push `v1.2.3` and the workflow builds, zips and publishes it.
