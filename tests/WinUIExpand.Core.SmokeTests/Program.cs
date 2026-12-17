using WinUIExpand.Core;

var failures = 0;
void Check(string name, bool condition)
{
    Console.WriteLine($"{(condition ? "PASS" : "FAIL")}  {name}");
    if (!condition) failures++;
}

Check("Windows 10 1809 is supported", OsSupport.IsSupported(17763));
Check("Older Windows 10 is not supported", !OsSupport.IsSupported(17134));
Check("Build 19045 is Windows 10", OsSupport.FriendlyName(19045) == "Windows 10");
Check("Build 22631 is Windows 11", OsSupport.FriendlyName(22631) == "Windows 11");

var store = AppClassifier.Assess(new InstalledApp("Microsoft Store", "Microsoft Corporation"));
Check("Microsoft Store is already WinUI", store.Technology == UiTechnology.WinUi3 && store.WinUiReadiness == 100);

var media = AppClassifier.Assess(new InstalledApp("Windows Media Player", "Microsoft Corporation"));
Check("Media Player is already WinUI", media.Technology == UiTechnology.WinUi3);

var wpf = AppClassifier.Assess(new InstalledApp("Legacy Suite", "Contoso",
    InstallLocation: @"C:\Program Files\Legacy Suite",
    Files: ["LegacySuite.exe", "PresentationFramework.dll"]));
Check("WPF app gets XAML Islands path", wpf.Technology == UiTechnology.Wpf && wpf.Path == ExpansionPath.XamlIslands);

var electron = AppClassifier.Assess(new InstalledApp("Chat App", "Contoso",
    InstallLocation: @"C:\Program Files\Chat App",
    Files: ["ChatApp.exe", "app.asar"]));
Check("Electron app gets theme-pack path", electron.Technology == UiTechnology.Electron && electron.Path == ExpansionPath.ThemePackFirst);

var qt = AppClassifier.Assess(new InstalledApp("Editor", "Contoso",
    InstallLocation: @"C:\Program Files\Editor",
    Files: ["Editor.exe", "Qt6Core.dll"]));
Check("Qt app is detected", qt.Technology == UiTechnology.Qt);

var report = ReportBuilder.BuildMarkdown([store, wpf, electron], 19045);
Check("Report mentions Windows 10", report.Contains("Windows 10 (build 19045)"));
Check("Report lists apps", report.Contains("Microsoft Store") && report.Contains("Legacy Suite"));

Console.WriteLine(failures == 0 ? "All smoke tests passed." : $"{failures} smoke test(s) failed.");
return failures == 0 ? 0 : 1;
