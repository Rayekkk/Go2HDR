<p><img src="docs/banner.png" alt="Go2HDR: Automatic SDR white level on Legion Go 2" width="100%"></p>

<div align="center">

[![Release](https://img.shields.io/github/v/release/Rayekkk/Go2HDR?label=release&style=flat-square&logoColor=white&logo=github&color=C2410C)](https://github.com/Rayekkk/Go2HDR/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/Rayekkk/Go2HDR/total?label=downloads&style=flat-square&logoColor=white&color=15803D&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCIgZmlsbD0iI2ZmZiI%2BPHBhdGggZD0iTTkgMmg2djhoNWwtOCA4LTgtOGg1ek0zIDIwaDE4djJIM3oiLz48L3N2Zz4%3D)](https://github.com/Rayekkk/Go2HDR/releases)
[![Last commit](https://img.shields.io/github/last-commit/Rayekkk/Go2HDR?label=last%20commit&style=flat-square&logoColor=white&logo=git&color=0969DA)](https://github.com/Rayekkk/Go2HDR/commits/main)
[![License](https://img.shields.io/github/license/Rayekkk/Go2HDR?label=license&style=flat-square&logoColor=white&logo=opensourceinitiative&color=9A6700)](LICENSE)<br>
[![Tested on](https://img.shields.io/badge/tested_on-Legion_Go_2-6E40C9?style=flat-square&logoColor=white&logo=lenovo)](#requirements)
[![Windows 11 24H2 or newer](https://img.shields.io/badge/Windows-11_24H2%2B-0E7490?style=flat-square&logoColor=white&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCIgZmlsbD0iI2ZmZiI%2BPHBhdGggZD0iTTIgMmg5djlIMnpNMTMgMmg5djloLTl6TTIgMTNoOXY5SDJ6TTEzIDEzaDl2OWgtOXoiLz48L3N2Zz4%3D)](#requirements)

**Windows app for the Lenovo Legion Go 2 that keeps SDR content looking right in HDR.** It moves Windows' SDR white level with the screen brightness, along a curve you can tune level by level, and leaves the display alone while HDR is off.

[Features](#features) · [Requirements](#requirements) · [Installation](#installation) · [Quick start](#quick-start) · [Common problems](#common-problems) · **[Full guide](docs/GUIDE.md)**

</div>

<p><a href=".github/assets/curve.png"><img src=".github/assets/curve.png" alt="SDR curve: the graph and the table side by side, one level selected" width="100%"></a></p>

<table>
<tr>
<td align="center" width="50%"><a href=".github/assets/overview.png"><img src=".github/assets/overview.png" alt="Overview: HDR state, the curve, brightness, SDR level and luminance"></a><br><a href="docs/GUIDE.md#overview">Overview</a></td>
<td align="center" width="50%"><a href=".github/assets/settings.png"><img src=".github/assets/settings.png" alt="Settings: theme, Start with Windows and updates"></a><br><a href="docs/GUIDE.md#settings">Settings</a></td>
</tr>
</table>

## Features

- **[Automatic SDR level](docs/GUIDE.md#using-go2hdr):** follows the brightness slider, the brightness keys and adaptive brightness while HDR is on.
- **[Your own curve](docs/GUIDE.md#sdr-curve):** one SDR level for every brightness, on a graph and in a table side by side.
- **[Precise editing](docs/GUIDE.md#editing-the-curve):** drag a level or use the arrow keys, jump to the current brightness, undo and redo.
- **[Presets](docs/GUIDE.md#sdr-curve):** export the curve to a JSON file and import it again.
- **[Small in the background](docs/GUIDE.md#the-tray-agent-and-the-settings-window):** a native tray agent of about 6 MB does the work; the window runs only while it is open.
- **[Xbox full screen experience](docs/GUIDE.md#settings):** the tray agent starts at sign-in and needs no tray.
- **[Update check](docs/GUIDE.md#updates):** optional, shown as a banner on **Overview**.

## Requirements

| Requirement | Details |
|---|---|
| **System** | Windows 11 24H2 or newer, x64 |
| **Device** | **Lenovo Legion Go 2**, with **Use HDR** switched on for the built-in screen |
| **Installed by Setup** | Nothing extra: .NET 11 comes with the window, and the tray agent is a native program |

Tested on my Legion Go 2. Go2HDR only drives a built-in HDR panel; other PCs with one may work but have not been tested. [What was tested](docs/GUIDE.md#what-was-tested).

## Installation

1. Download `Go2HDR-Setup-<version>.exe` from [Releases](https://github.com/Rayekkk/Go2HDR/releases/latest).
2. Run it and follow Setup. It needs administrator rights once, to install to `Program Files`.
3. Setup starts the Go2HDR agent; its icon appears in the notification area. Leave **Open Go2HDR** ticked on the last page to see the settings window.

Setup is not code-signed, so Windows SmartScreen may warn on the first run: choose **More info → Run anyway**.

### Updating and uninstalling

- **Update:** when **Overview** shows a new version, or **Settings → Software updates → Check for updates** finds one, choose **Open release page** and run the new Setup. Your curve and settings stay. [Coming from 2.1.x?](docs/GUIDE.md#updates)
- **Uninstall:** remove **Go2HDR** in Windows **Settings → Apps**. Your curve and settings in `%LOCALAPPDATA%\Go2HDR` [stay](docs/GUIDE.md#uninstalling).

## Quick start

1. Switch **Use HDR** on for the built-in screen. The rail on the left of the Go2HDR window shows **HDR active**.
2. Leave **Automatic adjustment** at the bottom of the rail on. Move the brightness slider: **Overview** shows the
   brightness, the SDR level it gives and the luminance in nits.
3. If SDR looks too bright or too dim at some brightness, open **SDR curve**, press **Go to current brightness** and
   raise or lower that level. The change is saved and applied within half a second.
4. Turn on **Start with Windows** in **Settings** so the tray agent runs after every sign-in.

## Common problems

| What you see | What to do |
|---|---|
| **HDR off** | Switch **Use HDR** on for the built-in screen in **Settings → System → Display** |
| **HDR unavailable**, "Waiting for the display" | Windows does not see an HDR-capable built-in screen right now. Go2HDR checks again on every display change |
| The SDR level does not change | Check that **Automatic adjustment** is on |
| No tray icon in the Xbox full screen experience | Expected: that mode has no notification area. Start Go2HDR from the library to open the settings |
| The adjustment keeps running after closing the window | By design. **Exit** in the tray icon's menu stops it |

More answers are in the [full guide](docs/GUIDE.md#troubleshooting). Still stuck? [Open an issue](https://github.com/Rayekkk/Go2HDR/issues) with the version from **Settings → About** and attach `agent.log` and `crash.log` from `%LOCALAPPDATA%\Go2HDR` if they exist.

## AI disclosure

Most of this code was written by AI. What I tested, and what I haven't, is listed under [Requirements](#requirements), and every release is in the [changelog](CHANGELOG.md). I'm an IT engineer, I know what this code does, and I run it on my own hardware. Bugs are on me, not the AI.

## About this project

Released under the [MIT](LICENSE) license. Thanks to the [people and projects](docs/GUIDE.md#credits) it builds on. Not affiliated with or endorsed by Lenovo or Microsoft.
