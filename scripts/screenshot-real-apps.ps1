# Builds the classic apps turned WinUI (Explorer, Control Panel, Registry,
# Device Manager) and screenshots each real app window on this Windows machine.
$ErrorActionPreference = "Stop"

$apps = @("Explorer", "ControlPanel", "Registry", "Devices")
foreach ($app in $apps) {
    dotnet publish "src/WinUIExpand.$app/WinUIExpand.$app.csproj" -c Release -r win-x64 --self-contained true -p:Platform=x64 -o "artifacts/showcase/$app"
    if ($LASTEXITCODE -ne 0) { throw "Publish failed for $app" }
}

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class Win32Real {
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
}
"@

New-Item -ItemType Directory -Force -Path artifacts/ui-test | Out-Null
$shots = @(
    @{ Exe = "artifacts/showcase/Explorer/WinUIExpand.Explorer.exe"; Name = "09-real-file-explorer"; Title = "File Explorer — WinUI Expand" },
    @{ Exe = "artifacts/showcase/ControlPanel/WinUIExpand.ControlPanel.exe"; Name = "10-real-control-panel"; Title = "Control Panel — WinUI Expand" },
    @{ Exe = "artifacts/showcase/Registry/WinUIExpand.Registry.exe"; Name = "11-real-registry-editor"; Title = "Registry Editor — WinUI Expand" },
    @{ Exe = "artifacts/showcase/Devices/WinUIExpand.Devices.exe"; Name = "12-real-device-manager"; Title = "Device Manager — WinUI Expand" }
)

foreach ($shot in $shots) {
    $exe = Resolve-Path $shot.Exe
    $proc = Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) -PassThru
    $deadline = (Get-Date).AddSeconds(60)
    while ((Get-Date) -lt $deadline) {
        Start-Sleep -Seconds 2
        $proc.Refresh()
        if ($proc.HasExited) { throw "$($shot.Exe) exited early with code $($proc.ExitCode)" }
        if ($proc.MainWindowTitle) { break }
    }
    Write-Host "$($shot.Exe) running, title: '$($proc.MainWindowTitle)'"
    if ($proc.MainWindowTitle -ne $shot.Title) { throw "Expected '$($shot.Title)', got '$($proc.MainWindowTitle)'" }
    [Win32Real]::ShowWindow($proc.MainWindowHandle, 3) | Out-Null
    [Win32Real]::SetForegroundWindow($proc.MainWindowHandle) | Out-Null
    Start-Sleep -Seconds 6
    $bounds = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
    $bitmap = New-Object System.Drawing.Bitmap($bounds.Width, $bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.CopyFromScreen($bounds.Location, [System.Drawing.Point]::Empty, $bounds.Size)
    $path = "artifacts/ui-test/$($shot.Name).png"
    $bitmap.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $colors = @{}
    for ($x = 0; $x -lt $bounds.Width; $x += 32) {
        for ($y = 0; $y -lt $bounds.Height; $y += 32) { $colors[$bitmap.GetPixel($x, $y).ToArgb()] = $true }
    }
    $graphics.Dispose(); $bitmap.Dispose()
    Write-Host "Screenshot $path : $((Get-Item $path).Length) bytes, $($colors.Count) sampled colors"
    if ($colors.Count -lt 8) { throw "Screenshot $($shot.Name) looks blank" }
    $proc.CloseMainWindow() | Out-Null
    if (-not $proc.WaitForExit(10000)) { $proc.Kill() }
    Start-Sleep -Seconds 2
}
