# Changelog

## Unreleased
- Settings: real **Expand** buttons — per app in Your apps, Expand selected
  app, and Expand all eligible apps on the Dashboard. Clicking generates the
  app's expansion kit under `Documents\WinUIExpand\expansions\<app>\`
  (XAML Islands host snippet, Fluent theme pack, or WinUI 3 scaffold, plus
  `expansion-plan.md`) and shows a result dialog with next steps. New
  `ExpansionEngine` in Core with smoke tests. Still no binary patching:
  closed apps get the supported route, not a fake conversion.

## 0.1.0
- First public foundation release.
- Core app classifier, migration planner and Markdown report builder.
- WinUI Expand Settings app with installed-app scanning and preferences.
- WinUI Expand Installer (per-user, Windows 10 1809+ / Windows 11).
- XAML Islands control library and Fluent theme packs for web and WPF.
