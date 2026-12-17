using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Graphics;
using Microsoft.Win32;

namespace WinUIExpand.Registry;

public sealed class Row
{
    public required string Name { get; init; }
    public required string Details { get; init; }
    public required string Extra { get; init; }
    public required string Glyph { get; init; }
}

public sealed partial class MainWindow : Window
{
    private readonly ObservableCollection<Row> _rows = [];

    public MainWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.Resize(new SizeInt32(1120, 760));
        SystemBackdrop = Environment.OSVersion.Version.Build >= 22000
            ? new MicaBackdrop()
            : new DesktopAcrylicBackdrop();
        ItemsList.ItemsSource = _rows;
        Nav.SelectedItem = Nav.MenuItems[1];
        Load("hkcu");
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        var tag = (args.SelectedItem as NavigationViewItem)?.Tag?.ToString() ?? "hkcu";
        Load(tag);
    }

    private void Add(string name, string details, string extra, string glyph) =>
        _rows.Add(new Row { Name = name, Details = details, Extra = extra, Glyph = glyph });

    private void Load(string tag)
    {
        _rows.Clear();
        var (root, label) = tag switch
        {
            "hkcr" => (Registry.ClassesRoot, "HKEY_CLASSES_ROOT"),
            "hklm" => (Registry.LocalMachine, "HKEY_LOCAL_MACHINE"),
            "hku" => (Registry.Users, "HKEY_USERS"),
            "hkcc" => (Registry.CurrentConfig, "HKEY_CURRENT_CONFIG"),
            _ => (Registry.CurrentUser, "HKEY_CURRENT_USER")
        };
        HeadingText.Text = label;
        var subPath = tag == "hkcu" ? @"Software\Microsoft\Windows" : "";
        SubText.Text = subPath.Length == 0 ? $@"Computer\{label}" : $@"Computer\{label}\{subPath}";
        try
        {
            using var key = subPath.Length == 0 ? root : root.OpenSubKey(subPath);
            if (key is not null)
            {
                foreach (var name in key.GetValueNames().Take(25))
                {
                    var value = key.GetValue(name)?.ToString() ?? "";
                    if (value.Length > 90) value = value[..90] + "…";
                    Add(name.Length == 0 ? "(Default)" : name, key.GetValueKind(name).ToString(), value, "\uE8D7");
                }
                foreach (var sub in key.GetSubKeyNames().Take(25))
                    Add(sub, "Key", "", "\uE8B7");
            }
        }
        catch (Exception ex)
        {
            Add("Could not read this hive", ex.Message, "", "\uE783");
        }
        if (_rows.Count == 0)
            Add("(no values)", "This key has no values to show", "", "\uE8D7");
        StatusBar.Message = $"{_rows.Count} entries · real registry data from this PC";
    }

}
