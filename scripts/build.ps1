<#
.SYNOPSIS
  Builds WinUI Expand and publishes Settings + Installer.
.EXAMPLE
  .\scripts\build.ps1 -Runtime win-x64
#>
param(
    [string]$Configuration = "Release",
    [ValidateSet("win-x64", "win-arm64")]
    [string]$Runtime = "win-x64"
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$platform = if ($Runtime -eq "win-arm64") { "ARM64" } else { "x64" }

dotnet run --project "$root/tests/WinUIExpand.Core.SmokeTests" -c $Configuration
if ($LASTEXITCODE -ne 0) { throw "Smoke tests failed." }

foreach ($app in "WinUIExpand.Settings", "WinUIExpand.Installer") {
    dotnet publish "$root/src/$app/$app.csproj" -c $Configuration -r $Runtime `
        --self-contained true -p:Platform=$platform `
        -o "$root/artifacts/publish/$app"
    if ($LASTEXITCODE -ne 0) { throw "Publish failed for $app." }
}

$zip = "$root/artifacts/WinUIExpand-$Runtime.zip"
if (Test-Path $zip) { Remove-Item $zip }
Compress-Archive -Path "$root/artifacts/publish/*" -DestinationPath $zip
Write-Host "Built $zip"
