using System.Text;

namespace WinUIExpand.Core;

/// <summary>What an Expand click actually produced for one app.</summary>
public sealed record ExpansionResult(
    string AppName,
    UiTechnology Technology,
    ExpansionPath Path,
    string OutputFolder,
    IReadOnlyList<string> FilesWritten,
    string Summary,
    IReadOnlyList<string> NextSteps);

/// <summary>
/// The real Expand action. For the app's route it writes an expansion kit
/// (plan + ready-to-use scaffold/theme files) into a per-app folder.
/// It never patches, injects into, or modifies the target app's binaries:
/// closed apps cannot be force-converted, so each route produces the
/// supported artifact a developer/user applies next.
/// </summary>
public static class ExpansionEngine
{
    /// <summary>Apps that still have somewhere to expand to.</summary>
    public static bool IsEligible(AppAssessment assessment) =>
        assessment.Path != ExpansionPath.AlreadyWinUi;

    public static string Slugify(string name)
    {
        var sb = new StringBuilder();
        foreach (var c in name.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(c)) sb.Append(c);
            else if (sb.Length > 0 && sb[^1] != '-') sb.Append('-');
        }
        var slug = sb.ToString().Trim('-');
        return slug.Length == 0 ? "app" : slug;
    }

    /// <summary>Expand one app into <paramref name="outputRoot"/>/&lt;slug&gt;/.</summary>
    public static ExpansionResult Expand(AppAssessment assessment, string outputRoot)
    {
        ArgumentNullException.ThrowIfNull(assessment);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputRoot);

        var folder = Path.Combine(outputRoot, Slugify(assessment.App.Name));
        Directory.CreateDirectory(folder);
        var files = new List<string>();

        void Write(string relative, string content)
        {
            var path = Path.Combine(folder, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, content);
            files.Add(relative.Replace('\\', '/'));
        }

        var (summary, nextSteps) = assessment.Path switch
        {
            ExpansionPath.AlreadyWinUi => ExpandAlreadyWinUi(assessment, Write),
            ExpansionPath.XamlIslands => ExpandIslands(assessment, Write),
            ExpansionPath.ThemePackFirst => ExpandThemePack(assessment, Write),
            ExpansionPath.GradualRewrite or ExpansionPath.FullRewrite => ExpandRewrite(assessment, Write),
            _ => ExpandCompanion(assessment, Write),
        };

        Write("expansion-plan.md", BuildPlan(assessment, summary, nextSteps, files));
        return new ExpansionResult(
            assessment.App.Name, assessment.Technology, assessment.Path,
            folder, files, summary, nextSteps);
    }

    /// <summary>Expand every eligible app; returns one result per app.</summary>
    public static IReadOnlyList<ExpansionResult> ExpandAll(
        IEnumerable<AppAssessment> assessments, string outputRoot) =>
        assessments.Where(IsEligible).Select(a => Expand(a, outputRoot)).ToList();

    private delegate void Writer(string relative, string content);

    private static (string, string[]) ExpandAlreadyWinUi(AppAssessment a, Writer write)
    {
        write("status.md",
            $"# {a.App.Name} is already WinUI\n\nNothing to expand. Keep it updated with the Windows App SDK.\n");
        return ($"{a.App.Name} already uses WinUI — no expansion needed.",
            ["Keep the app updated with the latest Windows App SDK."]);
    }

    private static (string, string[]) ExpandIslands(AppAssessment a, Writer write)
    {
        write("islands/HostSnippet.cs", $$"""
            // XAML Islands host for {{a.App.Name}} ({{a.Technology}}).
            // Add Microsoft.WindowsAppSDK + WinUIExpand.Islands, then host a
            // WinUI surface inside the existing window — no rewrite needed.
            using Microsoft.UI.Xaml.Hosting;
            using WinUIExpand.Islands;

            public static class ExpandHost
            {
                public static DesktopWindowXamlSource Attach(IntPtr hwnd)
                {
                    var source = new DesktopWindowXamlSource();
                    source.Initialize(Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd));
                    source.Content = new ExpandShell
                    {
                        Title = "{{a.App.Name}}",
                        Subtitle = "Now with WinUI inside."
                    };
                    return source; // keep alive for the window's lifetime
                }
            }
            """);
        write("islands/package-references.xml", """
            <!-- Add to the app project, then rebuild with source access. -->
            <ItemGroup>
              <PackageReference Include="Microsoft.WindowsAppSDK" Version="1.6.*" />
              <ProjectReference Include="WinUIExpand.Islands.csproj" />
            </ItemGroup>
            """);
        write("islands/README.md", $$"""
            # Expand {{a.App.Name}} with XAML Islands

            1. Open the {{a.App.Name}} source project (source access required —
               closed binaries cannot be patched, by design).
            2. Merge `package-references.xml` into the project file.
            3. Call `ExpandHost.Attach(hwnd)` for the window that gets the
               first WinUI surface; keep the returned source alive.
            4. Replace screens gradually; flip the shell to WinUI 3 last.
            """);
        return ($"Generated a XAML Islands expansion kit for {a.App.Name}: host snippet, package references and steps.",
            ["Open the app source project and merge islands/package-references.xml.",
             "Call ExpandHost.Attach(hwnd) from islands/HostSnippet.cs.",
             "Replace screens gradually, then flip the shell to WinUI 3."]);
    }

    private static (string, string[]) ExpandThemePack(AppAssessment a, Writer write)
    {
        write("theme/winui-expand.css", """
            /* WinUI Expand Fluent tokens — apply to web/Electron surfaces. */
            :root {
              --winui-accent: #0078d4;
              --winui-bg: #f3f3f3; --winui-card: #ffffff;
              --winui-text: #1b1b1b; --winui-radius: 8px;
              font-family: "Segoe UI Variable", "Segoe UI", sans-serif;
            }
            @media (prefers-color-scheme: dark) {
              :root { --winui-bg: #202020; --winui-card: #2c2c2c; --winui-text: #ffffff; }
            }
            .winui-card { background: var(--winui-card); color: var(--winui-text);
              border-radius: var(--winui-radius); padding: 16px; }
            .winui-accent { background: var(--winui-accent); color: #fff; }
            """);
        write("theme/fluent-tokens.json", """
            {
              "accent": "#0078D4", "cornerRadius": 8,
              "fontFamily": "Segoe UI Variable",
              "light": { "background": "#F3F3F3", "card": "#FFFFFF", "text": "#1B1B1B" },
              "dark":  { "background": "#202020", "card": "#2C2C2C", "text": "#FFFFFF" }
            }
            """);
        write("theme/README.md", $$"""
            # Fluent theme pack for {{a.App.Name}} ({{a.Technology}})

            Apply `winui-expand.css` to web/Electron surfaces, or map
            `fluent-tokens.json` into the app's theme system (Qt/Flutter).
            This makes the app look like WinUI today; native WinUI windows
            (settings, dialogs) come next via a companion app.
            """);
        return ($"Generated a Fluent theme pack for {a.App.Name}: CSS + design tokens ready to apply.",
            ["Apply theme/winui-expand.css (web/Electron) or map theme/fluent-tokens.json into the theme system.",
             "Plan a WinUI companion for native windows like settings and dialogs."]);
    }

    private static (string, string[]) ExpandRewrite(AppAssessment a, Writer write)
    {
        WriteCompanionScaffold(a, write, "rewrite");
        return ($"Generated a WinUI 3 migration scaffold for {a.App.Name}: app shell, main window and project file.",
            ["Open rewrite/ in Visual Studio and migrate page by page.",
             "Keep the old app shipping until the WinUI shell reaches parity."]);
    }

    private static (string, string[]) ExpandCompanion(AppAssessment a, Writer write)
    {
        WriteCompanionScaffold(a, write, "companion");
        return ($"Generated a WinUI companion-app scaffold for {a.App.Name} — the core UI needs source access to move, so WinUI arrives beside it first.",
            ["Build the companion/ WinUI app as launcher/settings/overlay.",
             "With source access, migrate the core UI using the expansion plan."]);
    }

    private static void WriteCompanionScaffold(AppAssessment a, Writer write, string dir)
    {
        var ns = string.Concat(a.App.Name.Where(char.IsLetterOrDigit));
        if (ns.Length == 0) ns = "ExpandedApp";
        write($"{dir}/{ns}.WinUI.csproj", $$"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>WinExe</OutputType>
                <TargetFramework>net8.0-windows10.0.17763.0</TargetFramework>
                <UseWinUI>true</UseWinUI>
                <WindowsPackageType>None</WindowsPackageType>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="Microsoft.WindowsAppSDK" Version="1.6.*" />
              </ItemGroup>
            </Project>
            """);
        write($"{dir}/App.xaml", $$"""
            <Application x:Class="{{ns}}.WinUI.App"
                xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
                <Application.Resources><XamlControlsResources /></Application.Resources>
            </Application>
            """);
        write($"{dir}/MainWindow.xaml", $$"""
            <Window x:Class="{{ns}}.WinUI.MainWindow"
                xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                Title="{{a.App.Name}} — WinUI">
                <StackPanel Padding="28" Spacing="12">
                    <TextBlock Text="{{a.App.Name}}" Style="{StaticResource TitleTextBlockStyle}" />
                    <TextBlock Text="Expanded with WinUI Expand." Opacity="0.75" />
                </StackPanel>
            </Window>
            """);
        write($"{dir}/README.md", $$"""
            # {{a.App.Name}} — WinUI scaffold

            Starter WinUI 3 shell generated by WinUI Expand (route: {{a.Path}}).
            Build with Visual Studio / Windows App SDK on Windows 10 1809+.
            """);
    }

    private static string BuildPlan(AppAssessment a, string summary,
        IReadOnlyList<string> nextSteps, IReadOnlyList<string> files)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"# Expansion plan — {a.App.Name}");
        sb.AppendLine();
        sb.AppendLine($"- Detected UI: {a.Technology}");
        sb.AppendLine($"- Route: {a.Path}");
        sb.AppendLine($"- WinUI readiness: {a.WinUiReadiness}%");
        sb.AppendLine($"- Recommendation: {a.Recommendation}");
        sb.AppendLine();
        sb.AppendLine("## What Expand did");
        sb.AppendLine(summary);
        sb.AppendLine();
        sb.AppendLine("## Files generated");
        foreach (var f in files) sb.AppendLine($"- `{f}`");
        sb.AppendLine("- `expansion-plan.md` (this file)");
        sb.AppendLine();
        sb.AppendLine("## Next steps");
        for (var i = 0; i < nextSteps.Count; i++)
            sb.AppendLine($"{i + 1}. {nextSteps[i]}");
        sb.AppendLine();
        sb.AppendLine("> Honest limit: WinUI Expand never patches or injects into other");
        sb.AppendLine("> people's binaries. This kit is the supported route for this app.");
        return sb.ToString();
    }
}
