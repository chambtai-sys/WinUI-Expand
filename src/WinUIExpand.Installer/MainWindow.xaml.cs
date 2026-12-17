using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using WinUIExpand.Core;
using Windows.Graphics;

namespace WinUIExpand.Installer;

public sealed partial class MainWindow : Window
{
    private const string Version = "0.1.0";
    private static int WindowsBuild => Environment.OSVersion.Version.Build;

    public MainWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.Resize(new SizeInt32(820, 680));
        SystemBackdrop = WindowsBuild >= OsSupport.Windows11FirstBuild
            ? new MicaBackdrop()
            : new DesktopAcrylicBackdrop();
        InstallPathBox.Text = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Programs", "WinUIExpand");
        var supported = OsSupport.IsSupported(WindowsBuild);
        SystemInfoBar.Severity = supported ? InfoBarSeverity.Success : InfoBarSeverity.Error;
        SystemInfoBar.Message = OsSupport.SupportMessage(WindowsBuild) +
            $" Architecture: {RuntimeInformation.OSArchitecture}.";
        InstallButton.IsEnabled = supported;
    }

    private async void Install_Click(object sender, RoutedEventArgs e)
    {
        InstallButton.IsEnabled = false;
        BusyRing.IsActive = true;
        ResultInfoBar.IsOpen = false;
        try
        {
            var installRoot = InstallPathBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(installRoot))
                throw new InvalidOperationException("Choose an install folder.");

            SetStatus("Looking for a local payload…", 10);
            var payload = FindLocalPayload();
            string? tempDir = null;
            if (payload is null)
            {
                SetStatus("No local payload found. Downloading the latest release…", 20);
                (payload, tempDir) = await DownloadPayloadAsync();
            }

            try
            {
                SetStatus("Installing WinUI Expand Settings…", 55);
                var settingsDest = Path.Combine(installRoot, "Settings");
                await Task.Run(() => CopyDirectory(payload.Value.SettingsDir, settingsDest));

                if (payload.Value.InstallerDir is not null)
                {
                    SetStatus("Installing the installer for repairs and updates…", 70);
                    var installerDest = Path.Combine(installRoot, "Installer");
                    await Task.Run(() => CopyDirectory(payload.Value.InstallerDir, installerDest));
                }

                Directory.CreateDirectory(installRoot);
                await File.WriteAllTextAsync(Path.Combine(installRoot, "version.txt"), Version);
                WriteDefaultSettingsIfMissing();

                var settingsExe = Path.Combine(settingsDest, "WinUIExpand.Settings.exe");
                if (DesktopShortcutBox.IsChecked == true)
                {
                    SetStatus("Creating Desktop shortcut…", 82);
                    CreateShortcut(Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                        "WinUI Expand Settings.lnk"), settingsExe);
                }
                if (StartMenuShortcutBox.IsChecked == true)
                {
                    SetStatus("Creating Start Menu shortcut…", 90);
                    var programs = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        "Microsoft", "Windows", "Start Menu", "Programs");
                    Directory.CreateDirectory(programs);
                    CreateShortcut(Path.Combine(programs, "WinUI Expand Settings.lnk"), settingsExe);
                }

                SetStatus("Installation complete.", 100);
                ResultInfoBar.Severity = InfoBarSeverity.Success;
                ResultInfoBar.Title = "WinUI Expand is installed";
                ResultInfoBar.Message = installRoot;
                ResultInfoBar.IsOpen = true;

                if (LaunchBox.IsChecked == true && File.Exists(settingsExe))
                    Process.Start(new ProcessStartInfo(settingsExe) { UseShellExecute = true });
            }
            finally
            {
                if (tempDir is not null)
                {
                    try { Directory.Delete(tempDir, recursive: true); } catch { /* best effort */ }
                }
            }
        }
        catch (Exception ex)
        {
            SetStatus("Installation failed.", 0);
            ResultInfoBar.Severity = InfoBarSeverity.Error;
            ResultInfoBar.Title = "Installation failed";
            ResultInfoBar.Message = ex.Message;
            ResultInfoBar.IsOpen = true;
        }
        finally
        {
            BusyRing.IsActive = false;
            InstallButton.IsEnabled = OsSupport.IsSupported(WindowsBuild);
        }
    }

    private void SetStatus(string text, double progress)
    {
        StatusText.Text = text;
        InstallProgress.Value = progress;
    }

    private readonly record struct Payload(string SettingsDir, string? InstallerDir);

    private static Payload? FindLocalPayload()
    {
        var baseDir = AppContext.BaseDirectory;
        string[] settingsCandidates =
        [
            Path.Combine(baseDir, "payload", "WinUIExpand.Settings"),
            Path.Combine(baseDir, "payload", "Settings"),
            Path.Combine(baseDir, "..", "WinUIExpand.Settings"),
            Path.Combine(baseDir, "..", "Settings"),
            baseDir
        ];
        foreach (var candidate in settingsCandidates)
        {
            var full = Path.GetFullPath(candidate);
            if (!File.Exists(Path.Combine(full, "WinUIExpand.Settings.exe"))) continue;
            string[] installerCandidates =
            [
                Path.Combine(baseDir, "payload", "WinUIExpand.Installer"),
                Path.Combine(full, "..", "WinUIExpand.Installer"),
                baseDir
            ];
            var installer = installerCandidates
                .Select(Path.GetFullPath)
                .FirstOrDefault(d => File.Exists(Path.Combine(d, "WinUIExpand.Installer.exe")));
            return new Payload(full, installer);
        }
        return null;
    }

    private static async Task<(Payload Payload, string TempDir)> DownloadPayloadAsync()
    {
        var asset = RuntimeInformation.OSArchitecture == Architecture.Arm64
            ? "WinUIExpand-win-arm64.zip"
            : "WinUIExpand-win-x64.zip";
        var url = $"https://github.com/chambtai-sys/WinUI-Expand/releases/latest/download/{asset}";
        var tempDir = Path.Combine(Path.GetTempPath(), "WinUIExpand-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var zipPath = Path.Combine(tempDir, asset);
        using var http = new HttpClient();
        http.DefaultRequestHeaders.UserAgent.ParseAdd("WinUIExpand-Installer/0.1.0");
        using (var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead))
        {
            response.EnsureSuccessStatusCode();
            await using var file = File.Create(zipPath);
            await response.Content.CopyToAsync(file);
        }
        var extractDir = Path.Combine(tempDir, "extracted");
        ZipFile.ExtractToDirectory(zipPath, extractDir);
        var settingsExe = Directory.EnumerateFiles(extractDir, "WinUIExpand.Settings.exe",
            SearchOption.AllDirectories).FirstOrDefault()
            ?? throw new InvalidOperationException("The downloaded package did not contain WinUI Expand Settings.");
        var settingsDir = Path.GetDirectoryName(settingsExe)!;
        var installerExe = Directory.EnumerateFiles(extractDir, "WinUIExpand.Installer.exe",
            SearchOption.AllDirectories).FirstOrDefault();
        var installerDir = installerExe is null ? null : Path.GetDirectoryName(installerExe);
        return (new Payload(settingsDir, installerDir), tempDir);
    }

    private static void CopyDirectory(string source, string destination)
    {
        source = Path.GetFullPath(source);
        destination = Path.GetFullPath(destination);
        if (string.Equals(source, destination, StringComparison.OrdinalIgnoreCase)) return;
        Directory.CreateDirectory(destination);
        foreach (var dir in Directory.EnumerateDirectories(source, "*", SearchOption.AllDirectories))
            Directory.CreateDirectory(Path.Combine(destination, Path.GetRelativePath(source, dir)));
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(destination, Path.GetRelativePath(source, file));
            try { File.Copy(file, target, overwrite: true); }
            catch (IOException) when (File.Exists(target))
            {
                // A running executable cannot always be overwritten during a
                // repair install; keep the existing copy instead of failing.
            }
        }
    }

    private static void WriteDefaultSettingsIfMissing()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WinUIExpand");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, "settings.json");
        if (!File.Exists(path))
        {
            File.WriteAllText(path, JsonSerializer.Serialize(new ExpandSettings(),
                new JsonSerializerOptions { WriteIndented = true }));
        }
    }

    private static void CreateShortcut(string shortcutPath, string targetExe)
    {
        static string Q(string value) => "'" + value.Replace("'", "''") + "'";
        var script =
            "$s = (New-Object -ComObject WScript.Shell).CreateShortcut(" + Q(shortcutPath) + "); " +
            "$s.TargetPath = " + Q(targetExe) + "; " +
            "$s.WorkingDirectory = " + Q(Path.GetDirectoryName(targetExe) ?? "") + "; " +
            "$s.Description = 'WinUI Expand Settings'; $s.Save()";
        var psi = new ProcessStartInfo("powershell.exe",
            "-NoProfile -ExecutionPolicy Bypass -Command \"" + script.Replace("\"", "\\\"") + "\"")
        {
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Could not start PowerShell to create a shortcut.");
        process.WaitForExit();
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"Shortcut creation failed (exit code {process.ExitCode}).");
    }
}
