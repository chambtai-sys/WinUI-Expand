using System.Text;

namespace WinUIExpand.Core;

public static class ReportBuilder
{
    public static string BuildMarkdown(IEnumerable<AppAssessment> assessments, int windowsBuild)
    {
        var items = assessments.OrderByDescending(a => a.WinUiReadiness).ThenBy(a => a.App.Name).ToList();
        var sb = new StringBuilder();
        sb.AppendLine("# WinUI Expand report");
        sb.AppendLine();
        sb.AppendLine($"- System: {OsSupport.FriendlyName(windowsBuild)} (build {windowsBuild})");
        sb.AppendLine($"- Apps assessed: {items.Count}");
        sb.AppendLine($"- Already WinUI: {items.Count(a => a.Technology == UiTechnology.WinUi3)}");
        sb.AppendLine($"- Good XAML Islands candidates: {items.Count(a => a.Path == ExpansionPath.XamlIslands)}");
        sb.AppendLine();
        sb.AppendLine("| App | Publisher | Detected UI | WinUI readiness | Recommended path |");
        sb.AppendLine("| --- | --- | --- | ---: | --- |");
        foreach (var item in items)
        {
            sb.AppendLine($"| {Escape(item.App.Name)} | {Escape(item.App.Publisher ?? "-")} | {item.Technology} | {item.WinUiReadiness}% | {Escape(item.Recommendation)} |");
        }
        sb.AppendLine();
        sb.AppendLine("> Classification is heuristic and read-only. WinUI Expand does not modify other apps.");
        return sb.ToString();
    }

    private static string Escape(string value) => value.Replace("|", "\\|").ReplaceLineEndings(" ");
}
