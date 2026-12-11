# Changelog

## 2.1.2 - 2026-09-09

### Fixed

- **Correct HDR detection:** Windows Advanced Color Management (ACM) in SDR is no longer treated as active HDR.
- **Non-blocking autostart changes:** turning Start with Windows on or off no longer freezes the app while Task Scheduler is updated.
- **Reliable brightness state:** the Dashboard no longer shows misleading fallback values when the screen brightness is briefly unavailable.
- **Better display recovery** after sleep, display configuration changes and restoring Go2HDR from the tray.
- **Safer app lifecycle:** single-instance handling, tray shutdown, service cleanup and crash logging.

### Improved

- The Dashboard tells active HDR, inactive HDR and a temporarily unavailable display apart.
- Hardened DisplayConfig calls and a read-back check of the SDR white level.
- Stricter curve import checks, safer import and export, and a toolbar that fits smaller windows.
- Settings are saved atomically, a file that cannot be read is kept for recovery, and loaded values are normalised.
- Update check: safer version comparison, trusted release links, clearer network errors and no duplicate checks.
- New app, tray, installer and project logo.
- Automated tests and CI, stricter analysers and dependency audits, repeatable installer builds.

## 2.1.1 - 2026-05-10

### Added

- **Update check:** optional on startup, with a Windows notification and a manual check under **Updates**.
- **Dashboard banner** with a link to the release page when a new version is out.
- **Import and export** of the SDR curve as a JSON file.

### Improved

- New default SDR curve, tuned for the Legion Go 2 display, thanks to [u/leeson865](https://www.reddit.com/user/leeson865/).
- Up and down buttons in the **SDR Level** column.
- Faster page switching and instant loading of the curve graph.
- Start with Windows also works in the Xbox full screen experience.

### Removed

- The **HDR Poll Interval** setting: HDR is detected from system events instead of a timer.

## 2.0.0 - 2026-05-08

A complete rewrite: the tray-only utility became a Fluent Design WPF app.

- **Dashboard** with HDR state, screen brightness, SDR level, luminance and the curve.
- **SDR Curve** editor with a graph and an editable table, saved automatically.
- **Settings:** theme, autostart, minimize to tray, start minimized and HDR poll interval.
- Tray icon: left click opens the window, right click for **Open** and **Exit**.
- Installer with a Start menu shortcut, an optional desktop shortcut, the Visual C++ 2022 runtime when missing, and uninstall from Windows Apps.
- The SDR level is applied when HDR turns on, when the app starts with HDR on and when the adjustment is turned back on.
- Crash log in `%LOCALAPPDATA%\Go2HDR\crash.log`.
- Published as a multi-file self-contained package, so antivirus software no longer blocks the start.

## 1.0 - 2026-05-07

First release for the Lenovo Legion Go 2: syncs the SDR brightness with HDR.
