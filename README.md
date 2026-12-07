<div align="center">

<img src="Go2HDR.png" alt="Go2HDR" width="128">

[![Release](https://img.shields.io/github/v/release/Rayekkk/Go2HDR?style=for-the-badge&label=release&color=C2410C&labelColor=141417)](https://github.com/Rayekkk/Go2HDR/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/Rayekkk/Go2HDR/total?style=for-the-badge&label=downloads&color=15803D&labelColor=141417)](https://github.com/Rayekkk/Go2HDR/releases)
[![Device](https://img.shields.io/badge/device-Legion_Go_2-6E40C9?style=for-the-badge&labelColor=141417)](#requirements)
[![Platform](https://img.shields.io/badge/platform-Windows_11_x64-0969DA?style=for-the-badge&labelColor=141417)](#requirements)
[![License](https://img.shields.io/badge/license-MIT-424A53?style=for-the-badge&labelColor=141417)](#license)

**SDR content that looks right in HDR, at every screen brightness.**
Go2HDR moves Windows' SDR white level with the brightness of your Legion Go 2, along a curve you can tune level by level.

[Features](#features) · [Screenshots](#screenshots) · [Requirements](#requirements) · [Installation](#installation) · [Quick start](#quick-start) · [Troubleshooting](#troubleshooting) · [How it works](#how-it-works) · [AI disclaimer](#ai-disclaimer)

</div>

---

## Features

With HDR on, Windows shows SDR content (the desktop, most apps and games) at one fixed **SDR white level**, whatever
the screen brightness. At low brightness SDR looks too bright and washed out next to HDR; at high brightness it looks
dim. Windows has a slider for it, but it does not follow the brightness. Go2HDR does: each time the brightness
changes, it sets the SDR white level your curve gives for it.

| Feature | What you get |
|---|---|
| **Automatic SDR level** | Follows the brightness slider, the brightness keys and adaptive brightness while HDR is on, and leaves the display alone while HDR is off |
| **Your own curve** | One SDR level (0–100, 80–480 nits) for every brightness from your minimum to 100%, edited on a graph and in a table side by side |
| **Precise editing** | Pick a level on the graph or in the table, drag it or use the arrow keys; **Go to current brightness** jumps to the level the screen is at now |
| **Undo and redo** | Every saved change is a step (**Ctrl+Z**, **Ctrl+Y**), up to 100 steps |
| **Presets** | Export the curve to a JSON file and import it again; reset to the default curve or set every level to 100 |
| **Small in the background** | A native tray agent of about 6 MB does the work; the settings window runs only while it is open |
| **Xbox full screen experience** | The agent starts at sign-in and needs no tray; starting Go2HDR from the Xbox library opens the settings window |
| **Live overview** | HDR state, screen brightness, the SDR level and the luminance it gives, with the curve and the current level |
| **Fluent design** | Mica, light and dark mode following Windows, your accent colour |
| **Update check** | Checks GitHub for a new release when the window opens (optional) and shows it as a banner on **Overview** |

## Screenshots

<a href=".github/assets/curve.png"><img src=".github/assets/curve.png" alt="SDR curve: the graph and the table side by side, one level selected"></a>

<table>
  <tr>
    <td width="50%"><a href=".github/assets/overview.png"><img src=".github/assets/overview.png" alt="Overview: HDR state, the curve, brightness, SDR level and luminance"></a><br><sub><b>Overview</b>: HDR state and the live reading</sub></td>
    <td width="50%"><a href=".github/assets/settings.png"><img src=".github/assets/settings.png" alt="Settings: autostart, theme and updates"></a><br><sub><b>Settings</b>: autostart, theme, updates</sub></td>
  </tr>
</table>

## Requirements

| Requirement | Details |
|---|---|
| Device | Lenovo Legion Go 2. Go2HDR only drives a **built-in** HDR panel; other PCs with one may work but are untested |
| System | Windows 11 24H2 or newer, x64 |
| HDR | **Use HDR** switched on for the built-in screen in **Settings → System → Display** |
| Runtime | Nothing to install: .NET 11 comes with the window, and the agent is a native program |

## Installation

1. Download `Go2HDR-Setup-<version>.exe` from [Releases](https://github.com/Rayekkk/Go2HDR/releases/latest).
2. Run it and follow Setup. It needs administrator rights once, to install to `Program Files`.
3. Setup starts the Go2HDR agent; its icon appears in the notification area. Leave **Open Go2HDR** ticked on the
   last page to see the settings window.

Setup is not code-signed, so Windows SmartScreen may warn on the first run: choose **More info → Run anyway**.

### Updating

With **Check for updates on startup** on, **Overview** shows a banner when a newer release is out; **Settings →
Software updates → Check for updates** checks by hand. **Open release page** takes you to the download: run the new
Setup over the installed version. Your curve and settings stay.

**From 2.1.x:** the agent moves **Start with Windows** to itself the first time it runs. **Minimize to tray** and
**Start minimized** are gone: the window no longer runs in the background, the agent does.

### Uninstalling

Uninstall **Go2HDR** in **Settings → Apps**. The uninstaller closes the agent and the window and removes the
autostart task. Your curve and settings in `%LOCALAPPDATA%\Go2HDR` stay; delete that folder too for a full cleanup.

## Quick start

1. Switch **Use HDR** on for the built-in screen. The rail on the left of the Go2HDR window shows **HDR active**.
2. Leave **Automatic adjustment** at the bottom of the rail on. Move the brightness slider: **Overview** shows the
   brightness, the SDR level it gives and the luminance in nits.
3. If SDR looks too bright or too dim at some brightness, open **SDR curve**, press **Go to current brightness** and
   raise or lower that level. The change is saved and applied within half a second.
4. Turn on **Start with Windows** in **Settings** so the agent runs after every sign-in.

Closing the window leaves the adjustment running. **Exit** in the tray icon's menu stops Go2HDR completely.

### Editing the curve

| To | Do |
|---|---|
| Pick a level | Click the graph near it, or click its row in the table |
| Change it | Drag up or down on the graph, use the arrows in its row, or type the value |
| Fine steps | On the graph, **↑ / ↓** change the level by 1, with **Shift** by 5; **← / →** move to the next brightness |
| See any level | Point at the graph: the level under the pointer is marked with its brightness and value |
| Start at a brightness | **Min. brightness** and **Apply**: at that brightness and below, the SDR level stays at 0 (80 nits) |
| Go back | **Undo** and **Redo** next to **Import** (**Ctrl+Z**, **Ctrl+Y**) |

The graph's vertical axis is in SDR levels, the values the table edits; the table also shows the nits each level
gives. The green dot in the table marks the level the screen is at now.

## Troubleshooting

| What you see | What to do |
|---|---|
| **HDR off** | Switch **Use HDR** on for the built-in screen in **Settings → System → Display** |
| **HDR unavailable**, "Waiting for the display" | Windows does not report an HDR-capable built-in screen right now, for example with the screen off or only an external display in use. Go2HDR checks again on every display change |
| Brightness shows "—" with HDR active | Move the brightness slider once. If it stays, report it with `agent.log` (see below) |
| The SDR level does not change | Check that **Automatic adjustment** is on; Go2HDR leaves the level alone while it is off |
| No tray icon in the Xbox full screen experience | Expected: that mode has no notification area. The agent still works; start Go2HDR from the library to open the settings |
| Windows' own SDR brightness slider moves by itself | That is Go2HDR at work. Switch **Automatic adjustment** off to set it by hand |
| The adjustment keeps running after closing the window | By design. **Exit** in the tray icon's menu stops it |

**Reporting a problem:** open an [issue](https://github.com/Rayekkk/Go2HDR/issues) with the version (**Settings →
About**), what you did and what you expected, and attach `agent.log` and `crash.log` from `%LOCALAPPDATA%\Go2HDR`
if they exist.

## How it works

<details>
<summary><b>The agent and the settings window</b></summary>

Go2HDR is two programs that act as one:

- **Go2HDRAgent** does the work. It starts at sign-in through a Task Scheduler task, which the Xbox full screen
  experience does not hold back the way it holds back Run-key entries. A hidden window hears display changes, wake
  from sleep and brightness changes from Windows and applies the SDR level. It is plain Win32 compiled with
  NativeAOT: about 6 MB of memory, and no CPU while nothing changes.
- **Go2HDR** is the settings window (WPF with [WPF UI](https://github.com/lepoco/wpfui)). It starts the agent when it
  is not running, shows its live state and tells it to reload after every saved change. Closing it ends only the
  window.

They talk over a named pipe that only your own user account can open. **Exit** in the tray menu closes both.

</details>

<details>
<summary><b>SDR white level, HDR and brightness</b></summary>

**SDR white level.** Windows sets it through `DisplayConfigSetDeviceInfo` with the `DC_SET_SDR_WHITE_LEVEL`
request. Go2HDR maps the curve's level (0–100) to nits and to the raw value Windows expects, then reads it back to
confirm:

```
nits = 80 + level × 4        (80–480 nits)
raw  = nits × 1000 / 80
```

Between two points of the curve the level is interpolated linearly.

**HDR state.** On every `WM_DISPLAYCHANGE` and after waking from sleep, the agent asks `DisplayConfigGetDeviceInfo`
(`GET_ADVANCED_COLOR_INFO_2`) about the built-in panel. External displays are left alone.

**Brightness.** The agent registers for Windows power-setting notifications of the panel's current brightness, which
also follows adaptive brightness. Windows sends the value at registration and on every change, so nothing is polled.
On a PC without a built-in panel it falls back to the power plan's brightness setting.

</details>

<details>
<summary><b>Where your data lives</b></summary>

| Place | Contents |
|---|---|
| `%LOCALAPPDATA%\Go2HDR\settings.json` | The curve, the minimum brightness and the settings; a file that cannot be read is kept as `settings.invalid-<time>.json` and defaults are used |
| `%LOCALAPPDATA%\Go2HDR\agent.log`, `crash.log` | Problems the agent and the window ran into; each starts over after 1 MB |
| Task Scheduler, task `Go2HDR` | **Start with Windows**: runs `Go2HDRAgent.exe` at sign-in, without administrator rights |

</details>

## Development

<details>
<summary><b>Build, test and package from source</b></summary>

Requires the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) and, for the installer, the Visual
Studio C++ build tools (NativeAOT) and [Inno Setup 7](https://jrsoftware.org/isinfo.php).

```powershell
git clone https://github.com/Rayekkk/Go2HDR
cd Go2HDR
dotnet build Go2HDR.slnx                                     # build everything
dotnet test --project Go2HDR.Tests/Go2HDR.Tests.csproj       # unit tests (xUnit v3)
dotnet publish Go2HDR.Agent -c Release -r win-x64            # the agent with NativeAOT, as CI checks it
.\build-installer.ps1                                        # Installer\Output\Go2HDR-Setup-<version>.exe
```

A debug build puts the agent next to the window, so running `Go2HDR.exe` from `bin\Debug` starts both. The agent
points the autostart task at its own folder when it starts, so on the device you use every day install with Setup.

| Project | Purpose |
|---|---|
| `Go2HDR.Core` | Shared and AOT-safe: settings and the curve, the DisplayConfig calls, HDR handling, autostart, the pipe protocol |
| `Go2HDR.Agent` | The tray agent: hidden window, tray icon, power notifications, the pipe server |
| `Go2HDR.csproj` | The settings window (WPF, MVVM with CommunityToolkit.Mvvm) |
| `Go2HDR.Tests` | xUnit tests |
| `Installer` | The Inno Setup script; `build-installer.ps1` publishes both programs and builds Setup |

GitHub Actions builds everything, runs the tests and publishes the agent with NativeAOT, so an AOT warning fails the
build.

</details>

---

## Credits

- [WPF UI](https://github.com/lepoco/wpfui) by lepo.co - the settings window's Fluent theme and controls
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) by the .NET Foundation - the window's view models
- [Inno Setup](https://jrsoftware.org/isinfo.php) by Jordan Russell and Martijn Laan - the installer

---

## License

MIT - see [LICENSE](LICENSE). Not affiliated with or endorsed by Lenovo or Microsoft. Lenovo and Legion are
trademarks of Lenovo; Windows is a trademark of Microsoft.

---

## AI disclaimer

This project was built with substantial help from an AI coding assistant. Most of the code, tests and documentation
were written by an AI agent (Anthropic's Claude Code) working under my direction: I set the goal and the requirements
(change only the built-in panel's SDR white level and nothing else on the display; keep the background part small
enough to forget about; every level of the curve reachable and precisely editable), made the design decisions,
reviewed the results and chose what was released.

The AI was used to:

- write the agent, the settings window, the curve editor and the installer;
- rebuild the interface after my Vader5 Hub app and split the program into a native agent and a settings window;
- build the automated tests (42 tests: settings and the curve, the display calls' maths, autostart, updates, the pipe
  protocol) and measure memory and CPU use;
- audit the code for bugs, leaks and wasted work, and write this documentation.

Nothing here is untested AI output. I test Go2HDR on my own Legion Go 2 before a release: HDR on and off, the
brightness slider, the keys and adaptive brightness, sleep and wake, autostart, the Xbox full screen experience and
an update over the previous version. Features are held back until they behave correctly on the real device.

Even so, Go2HDR changes a Windows display setting while you use the device. It is provided as is, without warranty
(see [License](#license)); use it at your own risk.
