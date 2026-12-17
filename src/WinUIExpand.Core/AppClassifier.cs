namespace WinUIExpand.Core;

/// <summary>
/// Best-effort, read-only classification of an installed desktop app.
/// It never modifies the app being inspected.
/// </summary>
public static class AppClassifier
{
    private static readonly string[] KnownWinUiApps =
    [
        "microsoft store",
        "windows media player",
        "media player"
    ];

    public static AppAssessment Assess(InstalledApp app)
    {
        ArgumentNullException.ThrowIfNull(app);

        var technology = DetectTechnology(app);
        var (path, recommendation, readiness) = technology switch
        {
            UiTechnology.WinUi3 => (
                ExpansionPath.AlreadyWinUi,
                "Already using WinUI. Keep it updated with the Windows App SDK.",
                100),
            UiTechnology.UwpOrPackaged => (
                ExpansionPath.GradualRewrite,
                "Packaged/UWP app. Migrate page by page to WinUI 3 with the Windows App SDK.",
                80),
            UiTechnology.Wpf => (
                ExpansionPath.XamlIslands,
                "Host new WinUI controls with XAML Islands, then replace WPF screens gradually.",
                75),
            UiTechnology.WinForms => (
                ExpansionPath.XamlIslands,
                "Host WinUI islands inside WinForms for new surfaces, then plan a WinUI shell.",
                65),
            UiTechnology.Win32 => (
                ExpansionPath.XamlIslands,
                "Add WinUI through XAML Islands in HWND-hosted regions; a full shell rewrite is the long-term path.",
                55),
            UiTechnology.Electron => (
                ExpansionPath.ThemePackFirst,
                "Use the WinUI Expand web theme pack now; move native windows/settings to WinUI 3 over time.",
                45),
            UiTechnology.Qt => (
                ExpansionPath.ThemePackFirst,
                "Match Fluent/WinUI design tokens first. A native WinUI front end requires source-level migration.",
                35),
            UiTechnology.Flutter => (
                ExpansionPath.ThemePackFirst,
                "Use Fluent design tokens in Flutter, or build a separate WinUI companion/settings app.",
                35),
            UiTechnology.Unity => (
                ExpansionPath.NeedsSourceAccess,
                "Keep the game/rendering surface and add a WinUI launcher, settings or overlay companion app.",
                25),
            UiTechnology.Java => (
                ExpansionPath.NeedsSourceAccess,
                "A WinUI companion app or a source-level rewrite is required; the JVM UI cannot be converted in place.",
                20),
            _ => (
                ExpansionPath.NeedsSourceAccess,
                "Technology could not be identified confidently. Inspect the app or its source before choosing a path.",
                10)
        };

        return new AppAssessment(app, technology, path, recommendation, readiness);
    }

    public static UiTechnology DetectTechnology(InstalledApp app)
    {
        var name = Normalize(app.Name);
        var location = Normalize(app.InstallLocation);
        var files = (app.Files ?? [])
            .Select(Normalize)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (KnownWinUiApps.Contains(name) ||
            files.Contains("microsoft.ui.xaml.dll") ||
            files.Any(f => f.Contains("winui", StringComparison.OrdinalIgnoreCase) && f.EndsWith(".dll")))
        {
            return UiTechnology.WinUi3;
        }

        if (location.Contains("\\windowsapps\\") || files.Contains("appxmanifest.xml"))
            return UiTechnology.UwpOrPackaged;

        if (files.Contains("app.asar") || files.Contains("electron.exe") ||
            location.Contains("\\resources\\app"))
            return UiTechnology.Electron;

        if (files.Any(f => f.StartsWith("qt") && f.EndsWith("core.dll")))
            return UiTechnology.Qt;

        if (files.Contains("flutter_windows.dll"))
            return UiTechnology.Flutter;

        if (files.Contains("unityplayer.dll"))
            return UiTechnology.Unity;

        if (files.Contains("presentationframework.dll") || files.Contains("wpfgfx_cor3.dll"))
            return UiTechnology.Wpf;

        if (files.Contains("system.windows.forms.dll"))
            return UiTechnology.WinForms;

        if (files.Any(f => f.EndsWith(".jar")) || files.Contains("jvm.dll"))
            return UiTechnology.Java;

        // A normal Program Files install with executables/DLLs is most often
        // a native Win32-style app, but readiness stays modest because this
        // is only a heuristic.
        if (!string.IsNullOrWhiteSpace(app.InstallLocation) && files.Count > 0)
            return UiTechnology.Win32;

        return UiTechnology.Unknown;
    }

    private static string Normalize(string? value) =>
        (value ?? string.Empty).Trim().ToLowerInvariant();
}
