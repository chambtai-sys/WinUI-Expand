# WinUI Expand

**Bring WinUI to almost every app on Windows — including Windows 10.**

[![Build](https://github.com/chambtai-sys/WinUI-Expand/actions/workflows/build.yml/badge.svg)](https://github.com/chambtai-sys/WinUI-Expand/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%201809%2B%20%7C%20Windows%2011-0078d4.svg)](#windows-10-support)
[![WinUI 3](https://img.shields.io/badge/UI-WinUI%203%20%2F%20Windows%20App%20SDK-5c2d91.svg)](#whats-inside)

On Windows 10, almost nothing that ships in the box uses WinUI — Microsoft
Store and the default Media Player are the familiar exceptions. Everything
else is Win32, WPF, WinForms, Electron, Qt, or something older. WinUI Expand
exists to close that gap, app by app.

It scans the apps on your PC, works out what UI technology each one uses,
scores how ready it is for WinUI, and gives it a realistic expansion route:
**XAML Islands** inside the existing app, a **gradual rewrite**, a **Fluent
theme pack** for today, or a **WinUI companion app** when the core can't move.

> **The honest limit:** no tool can safely turn a closed-source app into
> WinUI by force, and WinUI Expand will never patch or inject into other
> people's binaries. It spreads WinUI the supported way — which is also the
> way that survives updates.

## What's inside

| Component | Description |
| --- | --- |
| **WinUI Expand Settings** | WinUI 3 dashboard: scan installed apps, see each app's detected UI technology, WinUI-readiness score and recommended path, then click **Expand** (per app, selected, or all eligible) to generate its real expansion kit — XAML Islands host, Fluent theme pack, or WinUI scaffold + plan — under `Documents\WinUIExpand\expansions`. Also exports a Markdown report and sets theme/material preferences (Mica on Windows 11, Acrylic on Windows 10). |
| **WinUI Expand Installer** | WinUI 3 per-user installer. Checks your Windows build, installs from a local payload or the latest GitHub release, creates shortcuts, and needs no admin rights. |
| **WinUIExpand.Core** | Pure-.NET classifier and migration planner: app inventory model, UI-technology detection (WinUI, UWP, WPF, WinForms, Win32, Electron, Qt, Flutter, Unity, Java), readiness scoring, report builder. |
| **WinUIExpand.Islands** | Reusable WinUI controls (`ExpandCard`, `ExpandShell`) to host inside WPF, WinForms and Win32 apps with XAML Islands. |
| **Theme packs** | Fluent/WinUI design tokens for [web & Electron](themes/web/winui-expand.css) (CSS, light + dark) and [WPF](themes/wpf/WinUIExpand.Fluent.xaml) (XAML), so apps can look like WinUI before they are WinUI. |

## Install

### Option 1 — Installer (recommended)

Download `WinUIExpand-win-x64.zip` (or `win-arm64`) from the
[latest release](https://github.com/chambtai-sys/WinUI-Expand/releases/latest),
extract it, and run `WinUIExpand.Installer.exe`.

### Option 2 — PowerShell

```powershell
irm https://raw.githubusercontent.com/chambtai-sys/WinUI-Expand/main/scripts/install.ps1 | iex
```

### Option 3 — Build from source

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download) on
Windows 10 version 1809+ or Windows 11.

```powershell
git clone https://github.com/chambtai-sys/WinUI-Expand.git
cd WinUI-Expand
.\scripts\build.ps1            # smoke tests + publish + zip
```

Or open `WinUIExpand.slnx` in Visual Studio and run
**WinUIExpand.Settings** or **WinUIExpand.Installer**.

## Windows 10 support

WinUI 3 is not Windows 11-only. Through the Windows App SDK it supports
**Windows 10 version 1809 (build 17763) and later**, and that is the floor
for every project here. The apps are unpackaged and self-contained, so they
run on Windows 10 without MSIX or a separately installed runtime. Details:
[docs/windows-10.md](docs/windows-10.md).

## How an app expands

1. **Already WinUI** — keep it updated with the Windows App SDK. ✅
2. **WPF / WinForms / Win32** — host new WinUI surfaces with
   [XAML Islands](src/WinUIExpand.Islands/README.md), replace screens
   gradually, then flip the shell.
3. **UWP** — migrate page by page to WinUI 3.
4. **Electron / Qt / Flutter / web** — apply a Fluent theme pack now, move
   native windows (settings, dialogs) to a WinUI companion over time.
5. **Unity / Java / closed-source** — a WinUI launcher, settings or overlay
   companion app; the core UI needs source access to move.

Full guide: [docs/migration-guide.md](docs/migration-guide.md) ·
Architecture: [docs/architecture.md](docs/architecture.md) ·
Roadmap: [docs/roadmap.md](docs/roadmap.md)

## Project layout

```text
src/
  WinUIExpand.Core/        classifier, planner, settings, reports
  WinUIExpand.Settings/    WinUI 3 settings & dashboard app
  WinUIExpand.Installer/   WinUI 3 installer app
  WinUIExpand.Islands/     WinUI controls for XAML Islands hosts
tests/
  WinUIExpand.Core.SmokeTests/
themes/                    Fluent packs for web/Electron and WPF
docs/                      architecture, migration, Windows 10, roadmap
scripts/                   build.ps1, install.ps1
```

## Status

v0.1.0 is the foundation release: scanner, planner, Settings, Installer,
Islands controls, theme packs, and CI/release packaging for win-x64 and
win-arm64. See the [roadmap](docs/roadmap.md) for what's next (packaged-app
inventory, island sample hosts, `dotnet new` template, signed releases,
Portuguese localization).

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Classifier heuristics, theme packs
for more frameworks, and island samples are especially welcome.

## License

[MIT](LICENSE) © 2026 Perseu.

WinUI Expand is an independent open-source project and is not affiliated
with or endorsed by Microsoft. Windows, WinUI and Microsoft Store are
trademarks of Microsoft.
