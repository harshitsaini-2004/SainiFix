; Inno Setup script for SainiFix (Windows). NOT TESTED. The installer is NOT code-signed.
; Build:  powershell scripts/publish-windows.ps1   then   iscc installer\SainiFix.iss
; Per-user install: no administrator rights needed.

#define AppName "SainiFix"
#define AppVersion "0.1.0"
#define PublishDir "..\artifacts\win-x64"

[Setup]
AppId={{6B6A3B7E-2D0B-4E3F-9A55-5A1F0C0DFA11}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=SainiFix
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\artifacts\installer
OutputBaseFilename=SainiFix-Setup-{#AppVersion}
SetupIconFile=..\src\SainiFix.App\Assets\sainifix.ico
UninstallDisplayIcon={app}\SainiFix.exe
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
WizardStyle=modern

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; Flags: unchecked

[Files]
Source: "{#PublishDir}\SainiFix.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\SainiFix.exe"
Name: "{userdesktop}\{#AppName}"; Filename: "{app}\SainiFix.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\SainiFix.exe"; Description: "Launch SainiFix"; Flags: nowait postinstall skipifsilent

[Code]
{ On uninstall: always remove the launch-at-login entry. Settings and logs are kept unless the user asks to delete them. }
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  DataDir: String;
begin
  if CurUninstallStep = usUninstall then
  begin
    RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'SainiFix');
  end;

  if CurUninstallStep = usPostUninstall then
  begin
    DataDir := ExpandConstant('{userappdata}\SainiFix');
    if DirExists(DataDir) then
    begin
      if MsgBox('Also delete your SainiFix settings and logs?' + #13#10 + DataDir,
                mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES then
        DelTree(DataDir, True, True, True);
    end;
  end;
end;
