<#
 Builds the SainiFix installer (SainiFix-Setup-<version>.exe) with Inno Setup 6. Run from the project root on Windows:
   powershell -ExecutionPolicy Bypass -File scripts/build-installer.ps1
 It publishes the exe first when artifacts\win-x64\SainiFix.exe is missing.
 NOT TESTED. The installer is NOT code-signed, so Windows SmartScreen will warn.
#>
$ErrorActionPreference = "Stop"

$candidates = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe",
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
)
$iscc = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) {
    Write-Host "Inno Setup 6 was not found. Install it (https://jrsoftware.org/isdl.php or: winget install JRSoftware.InnoSetup) and run this again." -ForegroundColor Red
    exit 1
}

if (-not (Test-Path "artifacts\win-x64\SainiFix.exe")) {
    & powershell -ExecutionPolicy Bypass -File scripts/publish-windows.ps1
}

& $iscc "installer\SainiFix.iss"
if ($LASTEXITCODE -ne 0) { Write-Host "Installer build FAILED." -ForegroundColor Red; exit $LASTEXITCODE }
Get-ChildItem artifacts\installer\*.exe | ForEach-Object { Write-Host ("Installer: " + $_.FullName + "  (" + [math]::Round($_.Length / 1MB, 1) + " MB)") -ForegroundColor Green }
