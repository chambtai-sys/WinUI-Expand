using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.Win32;
using WinUIExpand.Core;
using Windows.Graphics;

namespace WinUIExpand.Settings;

public sealed class AppRow
{
    public required string Name { get; init; }
    public required string Details { get; init; }
    public required string Recommendation { get; init; }
    public required string Readiness { get; init; }
}

public sealed partial class MainWindow : Window
{
    private readonly List<AppAssessment> _assessments = [];
    private readonly ObservableCollection<AppRow> _rows = [];
    private ExpandSettings _settings = new();
    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "WinUIExpand", "settings.json");
    private static int WindowsBuild => Environment.OSVersion.Version.Build;

    public MainWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.Resize(new SizeInt32(1120, 760));
        AppsList.ItemsSource = _rows;
        Nav.SelectedItem = Nav.MenuItems[0];
        LoadSettings();
        ApplySettingsToUi();
        SystemInfoBar.Message = OsSupport.SupportMessage(WindowsBuild) +
            $" Architecture: {RuntimeInformation.OSArchitecture}.";
        if (_settings.ScanOnStartup)
            _ = ScanAsync();
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        var tag = (args.SelectedItem as NavigationViewItem)?.Tag?.ToString() ?? "dashboard";
        DashboardPage.Visibility = tag == "dashboard" ? Visibility.Visible : Visibility.Collapsed;
        AppsPage.Visibility = tag == "apps" ? Visibility.Visible : Visibility.Collapsed;
        ExpandPage.Visibility = tag == "expand" ? Visibility.Visible : Visibility.Collapsed;
        AboutPage.Visibility = tag == "about" ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void Scan_Click(object sender, RoutedEventArgs e) => await ScanAsync();

    private async Task ScanAsync()
    {
        ScanProgress.IsActive = true;
        try
        {
            var found = await Task.Run(ScanInstalledApps);
            _assessments.Clear();
            _assessments.AddRange(found.Select(AppClassifier.Assess)
                .OrderByDescending(a => a.WinUiReadiness).ThenBy(a => a.App.Name));
            RefreshRows();
            TotalAppsText.Text = _assessments.Count.ToString();
            WinUiAppsText.Text = _assessments.Count(a => a.Technology == UiTechnology.WinUi3).ToString();
            IslandAppsText.Text = _assessments.Count(a => a.Path == ExpansionPath.XamlIslands).ToString();
        }
        finally
        {
            ScanProgress.IsActive = false;
        }
    }

    private static List<InstalledApp> ScanInstalledApps()
    {
        var apps = new Dictionary<string, InstalledApp>(StringComparer.OrdinalIgnoreCase);
        (RegistryKey Root, string Path)[] sources =
        [
            (Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"),
            (Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"),
            (Registry.CurrentUser, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall")
        ];

        foreach (var (root, path) in sources)
        {
            using var key = root.OpenSubKey(path);
            if (key is null) continue;
            foreach (var subName in key.GetSubKeyNames())
            {
                using var sub = key.OpenSubKey(subName);
                var name = sub?.GetValue("DisplayName")?.ToString();
                if (string.IsNullOrWhiteSpace(name)) continue;
                if (sub!.GetValue("SystemComponent") is 1) continue;
                var location = sub.GetValue("InstallLocation")?.ToString();
                apps[name] = new InstalledApp(
                    name,
                    sub.GetValue("Publisher")?.ToString(),
                    sub.GetValue("DisplayVersion")?.ToString(),
                    location,
                    ListTopLevelFiles(location));
            }
        }
        return apps.Values.ToList();
    }

    private static string[] ListTopLevelFiles(string? location)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(location) || !Directory.Exists(location)) return [];
            return Directory.EnumerateFiles(location).Select(Path.GetFileName)
                .Where(n => n is not null).Cast<string>().Take(300).ToArray();
        }
        catch { return []; }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => RefreshRows();

    private void RefreshRows()
    {
        var query = SearchBox?.Text?.Trim() ?? string.Empty;
        _rows.Clear();
        foreach (var item in _assessments.Where(a => query.Length == 0 ||
                     a.App.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                     (a.App.Publisher?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                     a.Technology.ToString().Contains(query, StringComparison.OrdinalIgnoreCase)))
        {
            _rows.Add(new AppRow
            {
                Name = item.App.Name,
                Details = $"{item.Technology} · {item.App.Publisher ?? "Unknown publisher"}" +
                          (string.IsNullOrWhiteSpace(item.App.Version) ? "" : $" · {item.App.Version}"),
                Recommendation = _settings.ShowRecommendations ? item.Recommendation : string.Empty,
                Readiness = $"{item.WinUiReadiness}% WinUI-ready"
            });
        }
    }

    private async void Export_Click(object sender, RoutedEventArgs e)
    {
        if (_assessments.Count == 0) await ScanAsync();
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WinUIExpand");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "winui-expand-report.md");
        await File.WriteAllTextAsync(path, ReportBuilder.BuildMarkdown(_assessments, WindowsBuild));
        SystemInfoBar.Severity = InfoBarSeverity.Success;
        SystemInfoBar.Title = "Report exported";
        SystemInfoBar.Message = path;
    }

    private void LoadSettings()
    {
        try
        {
            if (File.Exists(SettingsPath))
                _settings = JsonSerializer.Deserialize<ExpandSettings>(File.ReadAllText(SettingsPath)) ?? new();
        }
        catch { _settings = new(); }
    }

    private void ApplySettingsToUi()
    {
        ThemeBox.SelectedItem = _settings.Theme;
        MaterialBox.SelectedItem = _settings.Material;
        ScanOnStartupToggle.IsOn = _settings.ScanOnStartup;
        RecommendationsToggle.IsOn = _settings.ShowRecommendations;
        IslandsToggle.IsOn = _settings.PreferXamlIslands;
        ThemePacksToggle.IsOn = _settings.IncludeThemePacks;
        UpdatesToggle.IsOn = _settings.CheckForUpdates;
        RootGrid.RequestedTheme = _settings.Theme switch
        {
            "Light" => ElementTheme.Light,
            "Dark" => ElementTheme.Dark,
            _ => ElementTheme.Default
        };
        // Mica is a Windows 11 material; Windows 10 gets Acrylic instead.
        SystemBackdrop = _settings.Material switch
        {
            "Acrylic" => new DesktopAcrylicBackdrop(),
            "Solid" => null,
            "Mica" when WindowsBuild >= OsSupport.Windows11FirstBuild => new MicaBackdrop(),
            _ => WindowsBuild >= OsSupport.Windows11FirstBuild
                ? (SystemBackdrop)new MicaBackdrop()
                : new DesktopAcrylicBackdrop()
        };
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _settings.Theme = ThemeBox.SelectedItem?.ToString() ?? "System";
        _settings.Material = MaterialBox.SelectedItem?.ToString() ?? "Auto";
        _settings.ScanOnStartup = ScanOnStartupToggle.IsOn;
        _settings.ShowRecommendations = RecommendationsToggle.IsOn;
        _settings.PreferXamlIslands = IslandsToggle.IsOn;
        _settings.IncludeThemePacks = ThemePacksToggle.IsOn;
        _settings.CheckForUpdates = UpdatesToggle.IsOn;
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        File.WriteAllText(SettingsPath, JsonSerializer.Serialize(_settings,
            new JsonSerializerOptions { WriteIndented = true }));
        ApplySettingsToUi();
        RefreshRows();
        SaveInfoBar.Message = SettingsPath;
        SaveInfoBar.IsOpen = true;
    }
}
