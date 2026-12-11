# Go2HDR guide

Everything that does not fit in the [README](../README.md). New here? Start with [Installation](../README.md#installation) and [Quick start](../README.md#quick-start).

**Use it:** [Every page](#using-go2hdr) · [Troubleshooting](#troubleshooting) · [Updates](#updates)<br>
**Go deeper:** [What was tested](#what-was-tested) · [How it works](#how-it-works) · [Development](#development) · [Credits](#credits)

## Using Go2HDR

With HDR on, Windows shows SDR content (most games, apps and the Windows desktop) at one fixed **SDR white level**, while the screen brightness can be anywhere from 0 to 100 %. SDR can then look washed out or too bright. Go2HDR runs in the background and, whenever HDR is active and the brightness changes, sets the SDR white level your curve gives for it through the Windows **DisplayConfig API**.

The pictures below are from version 2.0. The pages in 2.1 are the same apart from the changes listed here.

### Dashboard

<a href="../Screenshots/Go2HDR.png"><img src="../Screenshots/Go2HDR.png" alt="Dashboard in Go2HDR 2.0: HDR state, screen brightness, SDR white level, luminance and the active curve" width="760"></a>

The switch at the top turns the automatic adjustment on and off. Below it: whether HDR is active, the **Screen Brightness**, the **SDR White Level** and the **Luminance** in nits, and the **Active SDR Curve**. Since 2.1.1 a banner with **Open release page** appears here when a new version is out.

### SDR Curve

<a href="../Screenshots/Go2HDR_CurveEditor.png"><img src="../Screenshots/Go2HDR_CurveEditor.png" alt="SDR Curve in Go2HDR 2.0: the curve preview and the table of brightness, SDR level and luminance" width="760"></a>

Map every brightness level to an SDR white level. The table is edited row by row, and since 2.1.1 the **SDR Level** column has up and down buttons in every row. The graph updates live and every change is saved at once.

- **Minimum brightness** and **Apply**: at that brightness and below, the SDR level stays at 0 (80 nits).
- **Set All to 100** and **Reset to Default**. The default curve was tuned for the Legion Go 2 display in 2.1.1.
- **Import** and **Export** save the curve to a JSON file and load it again, also on another device.

### Settings

- **App Theme:** Light, Dark or the Windows setting.
- **Start with Windows**, **Minimize to Tray** (closing the window keeps Go2HDR in the tray) and **Start Minimized**.
- **Check for updates on startup** and **Check for Updates**.

The **HDR Poll Interval** setting in the 2.0 picture is gone since 2.1.1: HDR changes are now detected from system events.

<a href="../Screenshots/Go2HDR_Settings.png"><img src="../Screenshots/Go2HDR_Settings.png" alt="Settings in Go2HDR 2.0: theme, Start with Windows, Minimize to Tray, Start Minimized and the old HDR Poll Interval" width="760"></a>

## Troubleshooting

| What you see | What to do |
|---|---|
| The Dashboard shows HDR as not active | Switch **Use HDR** on for the built-in screen in **Settings → System → Display** |
| The SDR level does not change | Check that the switch at the top of the **Dashboard** is on |
| Windows' own SDR brightness slider moves by itself | That is Go2HDR at work. Turn the automatic adjustment off to set it by hand |
| Go2HDR keeps running after closing the window | **Minimize to Tray** is on. **Exit** in the tray icon's menu closes it, or turn the option off |
| Go2HDR does not start after sign-in | Turn **Start with Windows** off and on again in **Settings** |

**Reporting a problem:** open an [issue](https://github.com/Rayekkk/Go2HDR/issues) with the version, what you did and what you expected, and attach `crash.log` from `%LOCALAPPDATA%\Go2HDR` if it exists.

## Updates

With **Check for updates on startup** on, Go2HDR checks GitHub when it starts, shows a Windows notification and a banner on the **Dashboard** when a newer release is out. **Open release page** takes you to the download: run the new Setup over the installed version. Your curve and settings stay.

### Uninstalling

Uninstall **Go2HDR** in Windows **Settings → Apps**. The uninstaller offers to close a running Go2HDR and removes the whole install folder. Your curve and settings in `%LOCALAPPDATA%\Go2HDR` stay; delete that folder too for a full cleanup.

## What was tested

I tested Go2HDR 2.1.2 on my Legion Go 2 with Windows 11: HDR on and off, the brightness slider and the curve, **Start with Windows** (also in the Xbox full screen experience), sleep and wake, and the update check. Other devices with an HDR screen have not been tested.

The automated tests and CI build run on every change.

## How it works

#### SDR white level

Windows exposes the SDR white level through `DisplayConfigSetDeviceInfo` with the `DC_SET_SDR_WHITE_LEVEL` request. The raw value passed to the API is calculated as:

```
nits   = 80 + sdrLevel × 4
raw    = nits × 1000 / 80
```

Where `sdrLevel` is a 0–100 value read from the user-configured brightness curve.

#### Brightness detection

Screen brightness changes are detected via WMI (`WmiMonitorBrightness`). An event watcher fires immediately when the display driver reports a change — no polling delay.

#### HDR state detection

HDR activation is detected via Windows display messages — no polling timer is involved. The app hooks `WM_DISPLAYCHANGE`, which Windows broadcasts whenever the display configuration changes (HDR on/off, resolution change, new monitor). When waking from sleep, `WM_POWERBROADCAST` (`PBT_APMRESUMEAUTOMATIC`) triggers a re-check after a short delay to allow the driver to reinitialise. When the app starts with HDR already active, the SDR level is applied immediately. Since 2.1.2, Windows Advanced Color Management (ACM) in SDR is not treated as HDR.

#### Brightness curve

The SDR Curve page lets you define a piecewise linear mapping from screen brightness (%) to SDR level (0–100). The table is editable row by row; the graph updates live as you type. Changes are auto-saved.

## Development

#### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Windows 10 / 11

#### Build

```powershell
git clone https://github.com/Rayekkk/Go2HDR
cd Go2HDR
dotnet build -c Release
```

#### Build the installer

1. Install [Inno Setup 6](https://jrsoftware.org/isinfo.php)
2. Download [`VC_redist.x64.exe`](https://aka.ms/vs/17/release/vc_redist.x64.exe) into `Installer\redist\`
3. Run the build script:

```powershell
.\build-installer.ps1
```

The installer will appear in `Installer\Output\`.

### Project structure

```
Go2HDR/
├── Assets/                  Icons and images
├── Converters/              WPF value converters
├── Installer/               Inno Setup script and build output
│   └── redist/              Place VC_redist.x64.exe here (not tracked by git)
├── Models/                  AppSettings, CurvePoint
├── Properties/PublishProfiles/  dotnet publish profile (win-x64)
├── Services/
│   ├── AutostartService     Start with Windows through Task Scheduler
│   ├── BrightnessService    WMI brightness watcher
│   ├── DisplayConfigService DisplayConfig P/Invoke (HDR detection + SDR apply)
│   ├── HdrService           Coordinator: WM_DISPLAYCHANGE events, SDR refresh
│   ├── NotificationService  Windows toast notifications (AUMID + WinRT)
│   ├── SettingsService      JSON persistence + curve interpolation
│   └── UpdateService        GitHub releases update check
├── ViewModels/              MVVM ViewModels (CommunityToolkit.Mvvm)
├── Views/
│   ├── Controls/CurveEditor Interactive canvas curve editor
│   └── Pages/               Dashboard, SDR Curve, Settings pages
├── build-installer.ps1      Build script: dotnet publish → Inno Setup
└── Go2HDR.csproj
```

Pull requests are welcome. For significant changes, please open an issue first to discuss what you'd like to change.

## Credits

- [WPF UI](https://github.com/lepoco/wpfui) by lepo.co - the Fluent theme and controls
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) by the .NET Foundation - the view models
- [Inno Setup](https://jrsoftware.org/isinfo.php) by Jordan Russell and Martijn Laan - the installer
- [u/leeson865](https://www.reddit.com/user/leeson865/) - the default SDR curve since 2.1.1

Lenovo and Legion are trademarks of Lenovo; Windows is a trademark of Microsoft.
