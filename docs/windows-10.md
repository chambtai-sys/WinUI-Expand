# WinUI Expand on Windows 10

Windows 10 shipped with very few WinUI apps preinstalled — Microsoft Store
and the default Media Player are the familiar examples — and most of the
inbox experience stayed on older UI stacks.

WinUI 3, delivered through the Windows App SDK, is **not** Windows 11-only:
it supports **Windows 10 version 1809 (build 17763) and later**. That is
the floor WinUI Expand targets everywhere:

- `TargetPlatformMinVersion` is `10.0.17763.0` in every WinUI project.
- The installer refuses to run below build 17763 and says why.
- Window material adapts: **Mica on Windows 11, Acrylic on Windows 10**.
- Apps are unpackaged and Windows App SDK self-contained, so they run
  without MSIX or a separately installed runtime — important on Windows 10
  machines where Store deployment may not be an option.

So a Windows 10 PC can run the Settings app, the Installer, XAML Islands
surfaces inside older apps, and every theme pack in this repo.
