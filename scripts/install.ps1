<#
.SYNOPSIS
  Downloads the latest WinUI Expand release and starts its installer.
  Works on Windows 10 version 1809+ and Windows 11. No admin rights needed.
#>
$ErrorActionPreference = "Stop"
$build = [Environment]::OSVersion.Version.Build
if ($build -lt 17763) {
    throw "WinUI Expand needs Windows 10 version 1809 (build 17763) or later. This PC is build $build."
}
$arch = if ($env:PROCESSOR_ARCHITECTURE -eq "ARM64") { "win-arm64" } else { "win-x64" }
$url = "https://github.com/chambtai-sys/WinUI-Expand/releases/latest/download/WinUIExpand-$arch.zip"
$temp = Join-Path $env:TEMP ("WinUIExpand-" + [Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $temp | Out-Null
$zip = Join-Path $temp "WinUIExpand.zip"
Write-Host "Downloading $url"
Invoke-WebRequest -Uri $url -OutFile $zip
Expand-Archive -Path $zip -DestinationPath $temp
$installer = Get-ChildItem -Path $temp -Recurse -Filter "WinUIExpand.Installer.exe" |
    Select-Object -First 1
if (-not $installer) { throw "Installer not found in the downloaded package." }
Start-Process -FilePath $installer.FullName
