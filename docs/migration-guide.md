# Migration guide: bringing an app to WinUI

## WPF / WinForms / Win32
1. Add the Windows App SDK NuGet package to the existing project.
2. Put new surfaces in a WinUI class library (see `WinUIExpand.Islands`).
3. Host them with XAML Islands (`DesktopWindowXamlSource`) in the old shell.
4. Replace screens one by one; when the shell is the only old part left,
   flip to a full WinUI 3 app.

Microsoft's guide:
https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/host-controls-existing-desktop-apps

## UWP
Move to WinUI 3 with the Windows App SDK. Most XAML carries over;
namespaces change from `Windows.UI.Xaml` to `Microsoft.UI.Xaml`.

## Electron / web
1. Apply `themes/web/winui-expand.css` for Fluent look and feel today.
2. Move settings, dialogs and other native-feeling windows to a WinUI 3
   companion app.
3. Decide per surface whether the web UI stays or becomes native.

## Qt / Flutter / Java / Unity
Use Fluent design tokens in the existing UI, and add a WinUI companion
(settings, launcher, updater, overlay). A full native front end is a
source-level rewrite — plan it as such.

## Closed-source apps you don't own
You cannot convert them, and WinUI Expand won't patch them. The realistic
options are a WinUI companion, a theme where the app supports one, or
asking the vendor for a WinUI update. The scanner still reports the best
theoretical path so you can see what's possible.
