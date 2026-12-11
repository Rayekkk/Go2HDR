# Go2HDR guide

Everything that does not fit in the [README](../README.md). New here? Start with [Installation](../README.md#installation) and [Quick start](../README.md#quick-start).

**Use it:** [Every page](#using-go2hdr) · [Troubleshooting](#troubleshooting) · [Updates](#updates)<br>
**Go deeper:** [What was tested](#what-was-tested) · [How it works](#how-it-works) · [Development](#development) · [Credits](#credits)

## Using Go2HDR

With HDR on, Windows shows SDR content (the desktop, most apps and games) at one fixed **SDR white level**, whatever
the screen brightness. At low brightness SDR looks too bright and washed out next to HDR; at high brightness it looks
dim. Windows has a slider for it, but it does not follow the brightness. Go2HDR does: each time the brightness
changes, it sets the SDR white level your curve gives for it.

The **Automatic adjustment** switch at the bottom of the rail on the left turns the adjustment on and off on every page. Above the pages, the rail shows the HDR state: **HDR active**, **HDR off** or **HDR unavailable**.

Closing the window leaves the adjustment running. **Exit** in the tray icon's menu stops Go2HDR completely.

### Overview

<a href="../.github/assets/overview.png"><img src="../.github/assets/overview.png" alt="Overview: HDR state, the curve, brightness, SDR level and luminance" width="760"></a>

The HDR state, the curve with the current level, and the live **Screen brightness**, **SDR white level** and **Luminance** in nits. A banner appears here when a new version is out.

### SDR curve

<a href="../.github/assets/curve.png"><img src="../.github/assets/curve.png" alt="SDR curve: the graph and the table side by side, one level selected" width="760"></a>

One SDR level (0–100, 80–480 nits) for every brightness from your minimum to 100 %, on a graph and in a table side by side. Every change is saved and applied within half a second. **Import** and **Export** save the curve to a JSON file and load it again; **Reset** goes back to the default curve or sets every level to 100.

#### Editing the curve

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

### Settings

<a href="../.github/assets/settings.png"><img src="../.github/assets/settings.png" alt="Settings: theme, Start with Windows and updates" width="760"></a>

- **App theme:** Light, Dark or the Windows setting.
- **Start with Windows:** the tray agent starts at sign-in, also in the Xbox full screen experience.
- **Check for updates on startup** and **Software updates → Check for updates**.

## Troubleshooting

| What you see | What to do |
|---|---|
| **HDR off** | Switch **Use HDR** on for the built-in screen in **Settings → System → Display** |
| **HDR unavailable**, "Waiting for the display" | Windows does not report an HDR-capable built-in screen right now, for example with the screen off or only an external display in use. Go2HDR checks again on every display change |
| Brightness shows "—" with HDR active | Move the brightness slider once. If it stays, report it with `agent.log` (see below) |
| The SDR level does not change | Check that **Automatic adjustment** is on; Go2HDR leaves the level alone while it is off |
| No tray icon in the Xbox full screen experience | Expected: that mode has no notification area. The tray agent still works; start Go2HDR from the library to open the settings |
| Windows' own SDR brightness slider moves by itself | That is Go2HDR at work. Switch **Automatic adjustment** off to set it by hand |
| The adjustment keeps running after closing the window | By design. **Exit** in the tray icon's menu stops it |

**Reporting a problem:** open an [issue](https://github.com/Rayekkk/Go2HDR/issues) with the version (**Settings →
About**), what you did and what you expected, and attach `agent.log` and `crash.log` from `%LOCALAPPDATA%\Go2HDR`
if they exist.

## Updates

With **Check for updates on startup** on, **Overview** shows a banner when a newer release is out; **Settings →
Software updates → Check for updates** checks by hand. **Open release page** takes you to the download: run the new
Setup over the installed version. Your curve and settings stay.

**From 2.1.x:** the tray agent moves **Start with Windows** to itself the first time it runs. **Minimize to tray** and
**Start minimized** are gone: the window no longer runs in the background, the tray agent does.

### Uninstalling

Uninstall **Go2HDR** in **Settings → Apps**. The uninstaller closes the tray agent and the window and removes the
autostart task. Your curve and settings in `%LOCALAPPDATA%\Go2HDR` stay; delete that folder too for a full cleanup.

## What was tested

I test Go2HDR on my own Legion Go 2 with Windows 11 before a release: HDR on and off, the brightness slider, the keys and adaptive brightness, sleep and wake, autostart, the Xbox full screen experience and an update over the previous version.

Go2HDR only drives a built-in HDR panel. Other PCs with one may work but have not been tested.

42 automated tests cover the settings and the curve, the display calls' maths, autostart, updates and the pipe protocol.

Go2HDR changes a Windows display setting while you use the device. It is provided as is, without warranty (see [LICENSE](../LICENSE)); use it at your own risk.

## How it works

### The tray agent and the settings window

Go2HDR is two programs that act as one:

- **Go2HDRAgent** does the work. It starts at sign-in through a Task Scheduler task, which the Xbox full screen
  experience does not hold back the way it holds back Run-key entries. A hidden window hears display changes, wake
  from sleep and brightness changes from Windows and applies the SDR level. It is plain Win32 compiled with
  NativeAOT: about 6 MB of memory, and no CPU while nothing changes.
- **Go2HDR** is the settings window (WPF with [WPF UI](https://github.com/lepoco/wpfui)). It starts the tray agent when it
  is not running, shows its live state and tells it to reload after every saved change. Closing it ends only the
  window.

They talk over a named pipe that only your own user account can open. **Exit** in the tray menu closes both.

### SDR white level, HDR and brightness

**SDR white level.** Windows sets it through `DisplayConfigSetDeviceInfo` with the `DC_SET_SDR_WHITE_LEVEL`
request. Go2HDR maps the curve's level (0–100) to nits and to the raw value Windows expects, then reads it back to
confirm:

```
nits = 80 + level × 4        (80–480 nits)
raw  = nits × 1000 / 80
```

Between two points of the curve the level is interpolated linearly.

**HDR state.** On every `WM_DISPLAYCHANGE` and after waking from sleep, the tray agent asks `DisplayConfigGetDeviceInfo`
(`GET_ADVANCED_COLOR_INFO_2`) about the built-in panel. External displays are left alone.

**Brightness.** The tray agent registers for Windows power-setting notifications of the panel's current brightness, which
also follows adaptive brightness. Windows sends the value at registration and on every change, so nothing is polled.
On a PC without a built-in panel it falls back to the power plan's brightness setting.

### Where your data lives

| Place | Contents |
|---|---|
| `%LOCALAPPDATA%\Go2HDR\settings.json` | The curve, the minimum brightness and the settings; a file that cannot be read is kept as `settings.invalid-<time>.json` and defaults are used |
| `%LOCALAPPDATA%\Go2HDR\agent.log`, `crash.log` | Problems the tray agent and the window ran into; each starts over after 1 MB |
| Task Scheduler, task `Go2HDR` | **Start with Windows**: runs `Go2HDRAgent.exe` at sign-in, without administrator rights |

## Development

Requires the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) and, for the installer, the Visual
Studio C++ build tools (NativeAOT) and [Inno Setup 7](https://jrsoftware.org/isinfo.php).

```powershell
git clone https://github.com/Rayekkk/Go2HDR
cd Go2HDR
dotnet build Go2HDR.slnx                                     # build everything
dotnet test --project Go2HDR.Tests/Go2HDR.Tests.csproj       # unit tests (xUnit v3)
dotnet publish Go2HDR.Agent -c Release -r win-x64            # the tray agent with NativeAOT, as CI checks it
.\build-installer.ps1                                        # Installer\Output\Go2HDR-Setup-<version>.exe
```

A debug build puts the tray agent next to the window, so running `Go2HDR.exe` from `bin\Debug` starts both. The tray agent
points the autostart task at its own folder when it starts, so on the device you use every day install with Setup.

| Project | Purpose |
|---|---|
| `Go2HDR.Core` | Shared and AOT-safe: settings and the curve, the DisplayConfig calls, HDR handling, autostart, the pipe protocol |
| `Go2HDR.Agent` | The tray agent: hidden window, tray icon, power notifications, the pipe server |
| `Go2HDR.csproj` | The settings window (WPF, MVVM with CommunityToolkit.Mvvm) |
| `Go2HDR.Tests` | xUnit tests |
| `Installer` | The Inno Setup script; `build-installer.ps1` publishes both programs and builds Setup |

GitHub Actions builds everything, runs the tests and publishes the tray agent with NativeAOT, so an AOT warning fails the
build.

## Credits

- [WPF UI](https://github.com/lepoco/wpfui) by lepo.co - the settings window's Fluent theme and controls
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) by the .NET Foundation - the window's view models
- [Inno Setup](https://jrsoftware.org/isinfo.php) by Jordan Russell and Martijn Laan - the installer

Lenovo and Legion are trademarks of Lenovo; Windows is a trademark of Microsoft.
