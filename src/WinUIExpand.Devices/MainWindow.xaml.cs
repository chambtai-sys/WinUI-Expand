using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Graphics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using Win32Registry = Microsoft.Win32.Registry;

namespace WinUIExpand.Devices;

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
        Load("all");
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        var tag = (args.SelectedItem as NavigationViewItem)?.Tag?.ToString() ?? "all";
        Load(tag);
    }

    private void Add(string name, string details, string extra, string glyph) =>
        _rows.Add(new Row { Name = name, Details = details, Extra = extra, Glyph = glyph });

    private void Load(string tag)
    {
        _rows.Clear();
        HeadingText.Text = "Device Manager";
        SubText.Text = $"{Environment.MachineName} · {Environment.ProcessorCount} logical processors · {RuntimeInformation.OSArchitecture}";
        try
        {
            using var cpu = Win32Registry.LocalMachine.OpenSubKey(
                @"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            Add(cpu?.GetValue("ProcessorNameString")?.ToString()?.Trim() ?? "Processor",
                "Processors · Working properly", "OK", "\uE950");
        }
        catch { Add("Processor", "Processors", "OK", "\uE950"); }
        try
        {
            using var display = Win32Registry.LocalMachine.OpenSubKey(
                @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
            if (display is not null)
            {
                foreach (var subName in display.GetSubKeyNames().Take(4))
                {
                    using var sub = display.OpenSubKey(subName);
                    var desc = sub?.GetValue("DriverDesc")?.ToString();
                    if (!string.IsNullOrWhiteSpace(desc))
                        Add(desc, "Display adapters · Working properly",
                            sub?.GetValue("DriverVersion")?.ToString() ?? "OK", "\uE7F4");
                }
            }
        }
        catch { /* display class is best-effort */ }
        foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady))
        {
            Add($"Local Disk ({drive.Name.TrimEnd('\\')})",
                $"Disk drives · {drive.TotalSize / 1073741824.0:0} GB · {drive.DriveFormat}",
                "OK", "\uEDA2");
        }
        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces()
                     .Where(n => n.OperationalStatus == OperationalStatus.Up).Take(6))
        {
            Add(nic.Name, $"Network adapters · {nic.NetworkInterfaceType}",
                $"{nic.Speed / 1000000} Mbps", "\uE774");
        }
        Add("Operating system", Environment.OSVersion.VersionString,
            Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit", "\uE782");
        StatusBar.Message = $"{_rows.Count} devices · real hardware from this PC";
    }

}
