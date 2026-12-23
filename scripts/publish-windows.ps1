<#
 Publishes SainiFix for Windows (self-contained, single file). Run on Windows from the repository root:
   powershell -ExecutionPolicy Bypass -File scripts/publish-windows.ps1 [-Runtime win-x64]
 Output: artifacts/<runtime>/SainiFix.exe
 NOT TESTED: this script was written on a Mac. No installer is produced and the exe is NOT code-signed.
#>
param([string]$Runtime = "win-x64")

$ErrorActionPreference = "Stop"
$out = Join-Path "artifacts" $Runtime
dotnet restore SainiFix.sln
dotnet test SainiFix.sln -c Release
dotnet publish src/SainiFix.App/SainiFix.App.csproj -c Release -r $Runtime --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o $out
Write-Host "Published to $out"
