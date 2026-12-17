namespace WinUIExpand.Core;

public enum UiTechnology
{
    Unknown,
    WinUi3,
    UwpOrPackaged,
    Wpf,
    WinForms,
    Win32,
    Electron,
    Qt,
    Flutter,
    Unity,
    Java
}

public enum ExpansionPath
{
    AlreadyWinUi,
    XamlIslands,
    GradualRewrite,
    ThemePackFirst,
    FullRewrite,
    NeedsSourceAccess
}

public sealed record InstalledApp(
    string Name,
    string? Publisher = null,
    string? Version = null,
    string? InstallLocation = null,
    IReadOnlyCollection<string>? Files = null);

public sealed record AppAssessment(
    InstalledApp App,
    UiTechnology Technology,
    ExpansionPath Path,
    string Recommendation,
    int WinUiReadiness);
