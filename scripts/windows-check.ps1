<#
 One-step Windows check for SainiFix. Run from the project root (the folder with SainiFix.sln):
   powershell -ExecutionPolicy Bypass -File scripts/windows-check.ps1
   powershell -ExecutionPolicy Bypass -File scripts/windows-check.ps1 -Publish     # also builds the single-file exe
   powershell -ExecutionPolicy Bypass -File scripts/windows-check.ps1 -Publish -Run # build, start the exe, guide the manual test, then collect the log
 It writes everything to artifacts\windows-check-report.txt. Send that file back.
 NOT TESTED: written on a Mac.
#>
param([switch]$Publish, [switch]$CleanLogs, [switch]$Run)

$ErrorActionPreference = "Continue"
New-Item -ItemType Directory -Force -Path artifacts | Out-Null
$report = "artifacts\windows-check-report.txt"
Start-Transcript -Path $report -Force | Out-Null

function Step($name, [scriptblock]$action) {
    Write-Host "`n=== $name ==="
    & $action
    if ($LASTEXITCODE -ne 0) { Write-Host "RESULT: $name FAILED (exit code $LASTEXITCODE)" -ForegroundColor Red; return $false }
    Write-Host "RESULT: $name OK" -ForegroundColor Green
    return $true
}

Write-Host "=== Environment ==="
Write-Host ("Windows: " + [System.Environment]::OSVersion.VersionString + "  64-bit: " + [System.Environment]::Is64BitOperatingSystem)
dotnet --list-sdks
$hasSdk10 = (dotnet --list-sdks) -match '^10\.'
if (-not $hasSdk10) {
    Write-Host "RESULT: .NET 10 SDK NOT FOUND. Install it from https://dotnet.microsoft.com/download and run this script again." -ForegroundColor Red
    Stop-Transcript | Out-Null
    exit 1
}

$ok = $true
$ok = (Step "dotnet restore" { dotnet restore SainiFix.sln }) -and $ok
$ok = (Step "dotnet build (Release)" { dotnet build SainiFix.sln -c Release --no-restore }) -and $ok
$ok = (Step "dotnet test (Release)" { dotnet test SainiFix.sln -c Release --no-build }) -and $ok

if ($Publish) {
    $ok = (Step "dotnet publish win-x64" {
        dotnet publish src/SainiFix.App/SainiFix.App.csproj -c Release -r win-x64 --self-contained true `
            -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o artifacts/win-x64
    }) -and $ok
    if (Test-Path "artifacts\win-x64\SainiFix.exe") {
        Write-Host ("Exe size (MB): " + [math]::Round((Get-Item "artifacts\win-x64\SainiFix.exe").Length / 1MB, 1))
    }
}
 
    $exe = "artifacts\win-x64\SainiFix.exe"
    if (-not (Test-Path $exe)) { Write-Host "RESULT: $exe not found. Run this script with -Publish -Run." -ForegroundColor Red }
    else {
        Remove-Item (Join-Path (Join-Path $env:APPDATA "SainiFix") "logs\*.log") -Force -ErrorAction SilentlyContinue
        Write-Host "`n=== MANUAL TEST: SainiFix is starting. Do these, then EXIT SainiFix (X button or tray > Exit) ===" -ForegroundColor Cyan
        Write-Host " 1. Press Alt+X three times (window hides, shows, hides)."
        Write-Host " 2. Press Alt+X again to show it. Click Hide, then tray icon > Show SainiFix. Do that 3 times."
        Write-Host " 3. Tray menu: Settings, About, Hide, Show."
        Write-Host " 4. Settings: Theme Light then Dark, Always on top off/on, Shortcut: change to Ctrl+Alt+K, press it, then Reset to default."
        Write-Host " 5. Start SainiFix.exe a second time (double-click): the first window must come forward."
        Write-Host " 6. Drag by the header, resize from an edge and a corner, then Exit."
        $app = Start-Process -FilePath $exe -PassThru
        $app.WaitForExit()
        Write-Host "SainiFix exited. Collecting the log..."
    }
}

Write-Host "`n=== App data (from earlier runs of SainiFix) ==="
$data = Join-Path $env:APPDATA "SainiFix"
if ($CleanLogs) {
    Remove-Item (Join-Path $data "logs\*.log") -Force -ErrorAction SilentlyContinue
    Write-Host "Old log files deleted (-CleanLogs). Now run the app, test it, close it, then run this script again WITHOUT -CleanLogs."
}
Write-Host "Data folder: $data  exists: $(Test-Path $data)"
Write-Host "Database exists: $(Test-Path (Join-Path $data 'sainifix.db'))"
$log = Get-ChildItem (Join-Path $data "logs") -Filter *.log -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
$logFiles = Get-ChildItem (Join-Path $data "logs") -Filter *.log -ErrorAction SilentlyContinue
Write-Host ("Log files: " + @($logFiles).Count + ", total MB: " + [math]::Round((($logFiles | Measure-Object Length -Sum).Sum) / 1MB, 1))
if ($log) {
    $ageMinutes = [math]::Round(((Get-Date) - $log.LastWriteTime).TotalMinutes, 0)
    if ($ageMinutes -gt 30) {
        Write-Host "NOTE: the newest log was last written $ageMinutes minutes ago. It does not reflect the current build. Run SainiFix first, then run this script again." -ForegroundColor Yellow
    }
    $lines = Get-Content $log.FullName
    Write-Host ("Latest log: $($log.FullName)  lines: " + @($lines).Count + "  warnings: " + @($lines | Where-Object { $_ -match '\[WRN\]' }).Count + "  errors: " + @($lines | Where-Object { $_ -match '\[ERR\]|\[FTL\]' }).Count)
    if ($Run) {
        Write-Host "Full logs of this run (the second launch writes its own file):"
        foreach ($f in ($logFiles | Sort-Object Name)) { Write-Host "--- $($f.Name) ---"; Get-Content $f.FullName }
    } else { Write-Host "Last 25 lines:"; $lines | Select-Object -Last 25 }
} else {
    Write-Host "No log file yet (run the app once: dotnet run --project src/SainiFix.App)"
}

Write-Host "`n=== SUMMARY ==="
if ($ok) { Write-Host "Restore/build/test all OK." -ForegroundColor Green } else { Write-Host "Something failed. See the RESULT lines above." -ForegroundColor Red }
Stop-Transcript | Out-Null
Write-Host "`nReport saved to $report"
