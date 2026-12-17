# Architecture

WinUI Expand is a toolkit, not a patcher. It never modifies other apps'
binaries. It spreads WinUI through the routes Microsoft actually supports:

| Component | What it does |
| --- | --- |
| `WinUIExpand.Core` | Read-only app inventory model, UI-technology classifier, migration planner, settings model, Markdown report builder. Pure .NET, unit-testable anywhere. |
| `WinUIExpand.Settings` | WinUI 3 app: dashboard, installed-app scan (registry + install-folder heuristics), per-app WinUI readiness and recommended path, preferences (theme/material), report export. |
| `WinUIExpand.Installer` | WinUI 3 per-user installer: system check (Windows 10 1809+), local payload or latest GitHub release download, shortcuts, first-run defaults. |
| `WinUIExpand.Islands` | Reusable WinUI controls (`ExpandCard`, `ExpandShell`) for XAML Islands hosting inside WPF, WinForms and Win32 apps. |
| `themes/` | Fluent/WinUI design-token packs for web/Electron (CSS) and WPF (XAML) so apps can look and feel like WinUI before they are WinUI. |

## Why not "convert" apps automatically?

WinUI is a UI framework an app is *built* with. There is no supported — or
safe — way to swap the UI toolkit inside a closed, already-compiled app.
Tools that inject code or patch binaries break signatures, updates and
trust. The honest ways to spread WinUI are:

1. **XAML Islands** — host real WinUI controls inside WPF/WinForms/Win32.
2. **Gradual rewrite** — new screens in WinUI 3, old screens retired over time.
3. **Theme packs** — Fluent design tokens for Electron/Qt/web/WPF today.
4. **Companion apps** — a WinUI settings/launcher/overlay next to an app
   whose core cannot move (games, JVM apps, closed-source tools).

WinUI Expand's scanner tells you which route fits each app on your PC.
