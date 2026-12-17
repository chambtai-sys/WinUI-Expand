using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Graphics;
using System.Runtime.InteropServices;

namespace WinUIExpand.ControlPanel;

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
        Nav.SelectedItem = Nav.MenuItems[0];
        Load("home");
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        var tag = (args.SelectedItem as NavigationViewItem)?.Tag?.ToString() ?? "home";
        Load(tag);
    }

    private void Add(string name, string details, string extra, string glyph) =>
        _rows.Add(new Row { Name = name, Details = details, Extra = extra, Glyph = glyph });

    private void Load(string tag)
    {
        _rows.Clear();
        HeadingText.Text = tag == "home" ? "Control Panel" : "Control Panel";
        SubText.Text = $"{Environment.MachineName} · {Environment.OSVersion.VersionString} · {RuntimeInformation.OSArchitecture}";
        Add("Windows Defender Firewall", "Help keep your PC and network secure", "On", "\uEA18");
        Add("Power Options", "Choose a power plan and manage sleep", "Balanced", "\uE945");
        Add("Devices and Printers", "View and manage connected hardware", "", "\uE749");
        Add("Programs and Features", "Uninstall or change a program", "Installed apps", "\uE71D");
        Add("User Accounts", "Change account type and settings", Environment.UserName, "\uE77B");
        Add("Date and Time", "Set time, date and time zone", DateTime.Now.ToString("f"), "\uE823");
        Add("Sound", "Adjust volume and audio devices", "", "\uE767");
        Add("Display", "Brightness, resolution and scaling", "", "\uE7F4");
        foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady))
        {
            Add($"Local Disk ({drive.Name.TrimEnd('\\')})",
                $"{drive.AvailableFreeSpace / 1073741824.0:0} GB free of {drive.TotalSize / 1073741824.0:0} GB",
                drive.DriveFormat, "\uEDA2");
        }
        StatusBar.Message = "Classic Control Panel categories, real system info, WinUI 3 shell";
    }

}
