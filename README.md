<p><img src="docs/banner.png" alt="Go2HDR: Automatic SDR white level on Legion Go 2" width="100%"></p>

<div align="center">

[![Release](https://img.shields.io/github/v/release/Rayekkk/Go2HDR?label=release&style=flat-square&logoColor=white&logo=github&color=C2410C)](https://github.com/Rayekkk/Go2HDR/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/Rayekkk/Go2HDR/total?label=downloads&style=flat-square&logoColor=white&color=15803D&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCIgZmlsbD0iI2ZmZiI%2BPHBhdGggZD0iTTkgMmg2djhoNWwtOCA4LTgtOGg1ek0zIDIwaDE4djJIM3oiLz48L3N2Zz4%3D)](https://github.com/Rayekkk/Go2HDR/releases)
[![Last commit](https://img.shields.io/github/last-commit/Rayekkk/Go2HDR?label=last%20commit&style=flat-square&logoColor=white&logo=git&color=0969DA)](https://github.com/Rayekkk/Go2HDR/commits/main)
[![License](https://img.shields.io/github/license/Rayekkk/Go2HDR?label=license&style=flat-square&logoColor=white&logo=opensourceinitiative&color=9A6700)](LICENSE)<br>
[![Tested on](https://img.shields.io/badge/tested_on-Legion_Go_2-6E40C9?style=flat-square&logoColor=white&logo=lenovo)](#requirements)
[![Windows 11 24H2 or newer](https://img.shields.io/badge/Windows-11_24H2%2B-0E7490?style=flat-square&logoColor=white&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCIgZmlsbD0iI2ZmZiI%2BPHBhdGggZD0iTTIgMmg5djlIMnpNMTMgMmg5djloLTl6TTIgMTNoOXY5SDJ6TTEzIDEzaDl2OWgtOXoiLz48L3N2Zz4%3D)](#requirements)

**Windows app for the Lenovo Legion Go 2 that keeps SDR content looking right in HDR.** It moves Windows' SDR white level with the screen brightness, along a curve you can tune, and leaves the display alone while HDR is off.

[Features](#features) · [Requirements](#requirements) · [Installation](#installation) · [Quick start](#quick-start) · [Common problems](#common-problems) · **[Full guide](docs/GUIDE.md)**

</div>

<table>
<tr>
<td align="center" width="50%"><a href="Screenshots/Go2HDR.png"><img src="Screenshots/Go2HDR.png" alt="Dashboard in Go2HDR 2.0: HDR state, screen brightness, SDR white level, luminance and the active curve"></a><br><a href="docs/GUIDE.md#dashboard">Dashboard</a></td>
<td align="center" width="50%"><a href="Screenshots/Go2HDR_CurveEditor.png"><img src="Screenshots/Go2HDR_CurveEditor.png" alt="SDR Curve in Go2HDR 2.0: the curve preview and the table of brightness, SDR level and luminance"></a><br><a href="docs/GUIDE.md#sdr-curve">SDR Curve</a></td>
</tr>
</table>

<sub>Pictures from version 2.0. What changed since then is in the [guide](docs/GUIDE.md#using-go2hdr).</sub>

## Features

- **[Automatic SDR level](docs/GUIDE.md#using-go2hdr):** follows HDR and every brightness change, with no manual step.
- **[Your own curve](docs/GUIDE.md#sdr-curve):** one SDR level for every brightness, on a graph and in a table.
- **[Import and export](docs/GUIDE.md#sdr-curve):** save the curve to a JSON file and load it on another device.
- **[Live dashboard](docs/GUIDE.md#dashboard):** brightness, SDR level and luminance at a glance.
- **[Runs in the tray](docs/GUIDE.md#settings):** starts with Windows, also in the Xbox full screen experience.
- **[Update check](docs/GUIDE.md#updates):** optional, with a notification and a banner on the dashboard.

## Requirements

| Requirement | Details |
|---|---|
| **System** | Windows 11 24H2 or newer, x64 |
| **Device** | **Lenovo Legion Go 2**, with **Use HDR** switched on for the built-in screen |
| **Installed by Setup** | The Visual C++ 2022 runtime, only when missing. .NET 10 is bundled |

Tested on my Legion Go 2. Other devices with an HDR screen have not been tested. [What was tested](docs/GUIDE.md#what-was-tested).

## Installation

1. Download `Go2HDR-Setup-<version>.exe` from [Releases](https://github.com/Rayekkk/Go2HDR/releases/latest).
2. Run it and follow Setup. It needs administrator rights once, to install to `C:\Program Files\Go2HDR`, and closes a running Go2HDR if needed.
3. Open **Go2HDR** from the Start menu.

Setup is not code-signed, so Windows SmartScreen may warn on the first run: choose **More info → Run anyway**.

### Updating and uninstalling

- **Update:** when **Settings → Check for Updates** or the dashboard banner shows a new version, choose **Open release page** and run the new Setup. Your curve and settings stay.
- **Uninstall:** remove **Go2HDR** in Windows **Settings → Apps**. Your curve and settings in `%LOCALAPPDATA%\Go2HDR` [stay](docs/GUIDE.md#uninstalling).

## Quick start

1. Switch **Use HDR** on for the built-in screen in **Settings → System → Display**.
2. Open **Go2HDR**. The **Dashboard** shows that HDR is active and the switch at the top is on.
3. Move the brightness slider: the **Dashboard** shows the SDR white level and the luminance it gives.
4. If SDR looks too bright or too dim at some brightness, change that row in **SDR Curve**.
5. Turn on **Start with Windows** in **Settings**.

## Common problems

| What you see | What to do |
|---|---|
| The Dashboard shows HDR as not active | Switch **Use HDR** on for the built-in screen |
| The SDR level does not change | Check that the switch at the top of the **Dashboard** is on |
| Windows' own SDR brightness slider moves by itself | That is Go2HDR at work. Turn the automatic adjustment off to set it by hand |
| Go2HDR keeps running after closing the window | **Minimize to Tray** is on. **Exit** in the tray icon's menu closes it |

More answers are in the [full guide](docs/GUIDE.md#troubleshooting). Still stuck? [Open an issue](https://github.com/Rayekkk/Go2HDR/issues) with the version and attach `crash.log` from `%LOCALAPPDATA%\Go2HDR` if it exists.

## AI disclosure

Most of this code was written by AI. What I tested, and what I haven't, is listed under [Requirements](#requirements), and every release is in the [changelog](CHANGELOG.md). I'm an IT engineer, I know what this code does, and I run it on my own hardware. Bugs are on me, not the AI.

## About this project

Released under the [MIT](LICENSE) license. Thanks to the [people and projects](docs/GUIDE.md#credits) it builds on. Not affiliated with or endorsed by Lenovo or Microsoft.
