# WinUIExpand.Islands

Reusable WinUI 3 controls (`ExpandCard`, `ExpandShell`) designed to be hosted
inside existing WPF, Windows Forms or Win32 apps with **XAML Islands** — the
supported way to bring real WinUI surfaces into an app without rewriting it
all at once.

Microsoft's hosting guide:
https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/host-controls-existing-desktop-apps

## Sketch

```csharp
// In the existing desktop app, after initializing the Windows App SDK
// runtime and a DispatcherQueue on the UI thread:
var source = new Microsoft.UI.Xaml.Hosting.DesktopWindowXamlSource();
source.Initialize(Win32Interop.GetWindowIdFromWindow(hwnd));
source.Content = new WinUIExpand.Islands.ExpandCard
{
    Title = "Now with WinUI",
    Description = "This surface is real WinUI 3, hosted inside the old app."
};
```

A production host also needs an `Application` object that supplies XAML
metadata/resources (`IXamlMetadataProvider`, `XamlControlsResources`) — see
the Microsoft guide above for the full checklist per host type.
