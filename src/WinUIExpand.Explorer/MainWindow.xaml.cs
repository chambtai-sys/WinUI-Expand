using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Graphics;

namespace WinUIExpand.Explorer;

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
        Load("documents");
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        var tag = (args.SelectedItem as NavigationViewItem)?.Tag?.ToString() ?? "documents";
        Load(tag);
    }

    private void Add(string name, string details, string extra, string glyph) =>
        _rows.Add(new Row { Name = name, Details = details, Extra = extra, Glyph = glyph });

    private void Load(string tag)
    {
        _rows.Clear();
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var path = tag switch
        {
            "documents" => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "downloads" => Path.Combine(home, "Downloads"),
            "pictures" => Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            "music" => Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
            "videos" => Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
            _ => home
        };
        HeadingText.Text = tag == "home" ? "Home" : char.ToUpper(tag[0]) + tag[1..];
        SubText.Text = path;
        try
        {
            foreach (var dir in Directory.EnumerateDirectories(path).Take(20))
            {
                var info = new DirectoryInfo(dir);
                Add(info.Name, "Folder", info.LastWriteTime.ToString("d MMM yyyy"), "\uE8B7");
            }
            foreach (var file in Directory.EnumerateFiles(path).Take(20))
            {
                var info = new FileInfo(file);
                Add(info.Name, $"{info.Extension.TrimStart('.').ToUpperInvariant()} file",
                    $"{info.Length / 1024.0:0.#} KB", "\uE8A5");
            }
        }
        catch (Exception ex)
        {
            Add("Could not read this folder", ex.Message, "", "\uE783");
        }
        if (_rows.Count == 0)
            Add("This folder is empty", path, "", "\uE8B7");
        StatusBar.Message = $"{_rows.Count} items · real files from this PC";
    }

}
