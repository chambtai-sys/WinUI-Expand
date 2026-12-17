namespace WinUIExpand.Core;

public sealed class ExpandSettings
{
    public string Theme { get; set; } = "System";          // System | Light | Dark
    public string Material { get; set; } = "Auto";         // Auto | Mica | Acrylic | Solid
    public string Accent { get; set; } = "System";         // System | Blue | Purple | Teal | Orange
    public bool ScanOnStartup { get; set; } = true;
    public bool ShowRecommendations { get; set; } = true;
    public bool PreferXamlIslands { get; set; } = true;
    public bool IncludeThemePacks { get; set; } = true;
    public bool CheckForUpdates { get; set; } = true;
}
