<div align="center">
  <img src="Go2HDR.png" width="96" alt="Go2HDR"/>
  <h1>Go2HDR</h1>
  <p>Automatic SDR white level compensation for HDR displays on Lenovo Legion Go 2</p>

  ![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4?style=flat-square)
  ![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-0078D4?style=flat-square)
  ![License](https://img.shields.io/badge/license-MIT-22C55E?style=flat-square)
</div>

---

## The Problem

When HDR is enabled on the Lenovo Legion Go 2, SDR content (most games, apps, the Windows desktop) can appear washed out or incorrectly bright. This happens because Windows does not automatically adjust the **SDR white level** to match the display's current brightness setting — the value stays fixed while brightness can be anywhere from 0 to 100 %.

## What Go2HDR Does

Go2HDR runs in the background and continuously monitors your screen brightness. Whenever HDR is active and brightness changes, it immediately applies the correct SDR white level via the Windows **DisplayConfig API** — keeping SDR content looking natural at every brightness level, with no manual interaction required.

---

## Features

- **Automatic SDR adjustment** — reacts to HDR activation and brightness changes in real time
- **Custom brightness-to-SDR curve** — tune the mapping precisely to your display and preference
- **Import / Export curve** — save and restore custom SDR curves as JSON presets
- **Live dashboard** — shows current brightness, SDR level, and luminance at a glance
- **Update notifications** — optional startup check; shows a banner on the Overview page when a new version is available
- **Small background agent** — a NativeAOT tray agent (~6 MB of memory) does the work; the settings window runs only while it is open
- **Works in the Xbox full screen experience** — the agent needs no tray; starting Go2HDR from the Xbox library opens the settings window
- **Autostart with Windows** — optional, toggled from the Settings page
- **Tray icon** — click it to open the settings; Exit in its menu closes the window and the agent
- **Fluent design UI** — built with WPF-UI 4.3, respects your Windows accent colour and theme

---

## Screenshots
<div align="center">
  <img src="Screenshots/Go2HDR.png" width="960" alt="Go2HDR_Main"/>
  <img src="Screenshots/Go2HDR_CurveEditor.png" width="960" alt="Go2HDR_CurveEditor.png"/>
  <img src="Screenshots/Go2HDR_Settings.png" width="960" alt="Go2HDR_Settings.png"/>
</div>


---

## Requirements

| | |
|---|---|
| **Device** | Lenovo Legion Go 2 |
| **OS** | Windows 10 version 1903 or later; Windows 11 recommended |
| **Runtime** | .NET 11 is bundled — no separate installation required |
| **Architecture** | x64 |

---

## Installation

### Installer (recommended)

1. Download `Go2HDR-Setup-x.x.x.exe` from the [Releases](../../releases) page.
2. Run the installer — it will:
   - install Go2HDR to `C:\Program Files\Go2HDR\`
   - create a Start Menu shortcut
   - optionally create a Desktop shortcut
   - close any running instance automatically if needed

### Portable

Download and run `Go2HDR.exe` directly from the [Releases](../../releases) page. No installation needed, but autostart and uninstall require the installer version.

---

## Building from Source

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- Windows 10 / 11

### Build

```powershell
git clone https://github.com/Rayekkk/Go2HDR
cd Go2HDR
dotnet build -c Release
```

### Build the installer

1. Install [Inno Setup 7](https://jrsoftware.org/isinfo.php)
2. Run the build script:

```powershell
.\build-installer.ps1
```

The installer will appear in `Installer\Output\`.

---

## How It Works

### SDR white level

Windows exposes the SDR white level through `DisplayConfigSetDeviceInfo` with the `DC_SET_SDR_WHITE_LEVEL` request. The raw value passed to the API is calculated as:

```
nits   = 80 + sdrLevel × 4
raw    = nits × 1000 / 80
```

Where `sdrLevel` is a 0–100 value read from the user-configured brightness curve.

### Two processes

- **Go2HDRAgent.exe** — the tray agent, started at login. It watches HDR and brightness, applies the SDR white level and shows the tray icon. Plain Win32 and NativeAOT, so it stays at a few MB.
- **Go2HDR.exe** — the settings window (WPF-UI). It starts the agent when it is not running, shows its live state over a named pipe and tells it to reload after every saved change. Closing the window ends only the window.

### Brightness detection

The agent registers for Windows power-setting notifications: the panel's current brightness (`GUID_VIDEO_CURRENT_MONITOR_BRIGHTNESS`) and, on PCs without one, the power plan's brightness. Windows sends the current value at registration and every change after it — no polling.

### HDR state detection

HDR activation is detected instantly via Windows display messages — no polling timer is involved. The app hooks `WM_DISPLAYCHANGE`, which Windows broadcasts whenever the display configuration changes (HDR on/off, resolution change, new monitor). When waking from sleep, `WM_POWERBROADCAST` (`PBT_APMRESUMEAUTOMATIC`) triggers a re-check after a short delay to allow the driver to reinitialise. When the app starts with HDR already active, the SDR level is applied immediately.

### Brightness curve

The SDR Curve page lets you define a piecewise linear mapping from screen brightness (%) to SDR level (0–100). The table is editable row by row; the graph updates live as you type. Changes are auto-saved.

---

## Project Structure

```
Go2HDR/
├── Assets/                  Icons and images
├── Go2HDR.Agent/            Tray agent (NativeAOT): hidden window, tray icon, power notifications, status pipe
├── Go2HDR.Core/             Shared by the agent and the window (AOT-safe)
│   ├── Models/              AppSettings, CurvePoint
│   └── Services/            AgentPipe (protocol), AutostartService (Task Scheduler), DisplayConfigService
│                            (HDR detection + SDR apply), HdrService, SettingsService (JSON + curve interpolation)
├── Go2HDR.Tests/            xUnit tests
├── Installer/               Inno Setup script and build output
├── Properties/PublishProfiles/  dotnet publish profile (win-x64)
├── Themes/Shared.xaml       House styles on top of WPF-UI (cards, setting rows, nav rail)
├── Services/
│   ├── AgentLink            The window's connection to the agent
│   └── UpdateService        GitHub releases update check
├── ViewModels/              MVVM ViewModels (CommunityToolkit.Mvvm)
├── Views/
│   ├── Controls/            CurveEditor (canvas graph), SdrSpinner
│   ├── Pages/               Overview, SDR curve, Settings pages
│   └── RowPanel, SmoothScroll  Responsive setting rows, smooth wheel scrolling
├── build-installer.ps1      Build script: dotnet publish → Inno Setup
└── Go2HDR.csproj
```

---

## Contributing

Pull requests are welcome. For significant changes, please open an issue first to discuss what you'd like to change.

---

## License

[MIT](LICENSE)
