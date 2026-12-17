namespace WinUIExpand.Core;

public static class OsSupport
{
    /// <summary>Windows 10 version 1809, the Windows App SDK / WinUI 3 floor.</summary>
    public const int MinimumBuild = 17763;

    /// <summary>First Windows 11 release build.</summary>
    public const int Windows11FirstBuild = 22000;

    public static bool IsSupported(int build) => build >= MinimumBuild;

    public static string FriendlyName(int build) => build switch
    {
        >= Windows11FirstBuild => "Windows 11",
        >= MinimumBuild => "Windows 10",
        _ => "Unsupported Windows version"
    };

    public static string SupportMessage(int build) => IsSupported(build)
        ? $"{FriendlyName(build)} (build {build}) is supported by WinUI Expand."
        : $"Build {build} is too old. WinUI Expand needs Windows 10 version 1809 (build {MinimumBuild}) or later.";
}
