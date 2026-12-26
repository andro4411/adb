; ADB Browser Windows installer
#define MyAppName "ADB Browser"
#define MyAppVersion "0.1.0"
#define MyAppPublisher "ADB Browser Project"
#define MyManagerExe "ADB-Browser-Manager.exe"

[Setup]
AppId={{9D86F02D-5A1C-4C4C-9B8C-ADB159000001}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\ADB Browser
DefaultGroupName=ADB Browser
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
OutputDir=..\dist
OutputBaseFilename=ADB-Setup
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
SetupLogging=yes
UninstallDisplayIcon={app}\{#MyManagerExe}
UninstallDisplayName=ADB Browser
CloseApplications=yes
RestartApplications=no
VersionInfoVersion=0.1.0.0
VersionInfoProductName=ADB Browser
VersionInfoDescription=ADB Browser for Windows

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\dist\installer\ADB-Browser-Manager.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\installer\Browser\*"; DestDir: "{app}\Browser"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\ADB Browser"; Filename: "{app}\ADB-Browser-Manager.exe"; WorkingDir: "{app}"
Name: "{autodesktop}\ADB Browser"; Filename: "{app}\ADB-Browser-Manager.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\ADB-Browser-Manager.exe"; Description: "{cm:LaunchProgram,ADB Browser}"; Flags: nowait postinstall skipifsilent

[Code]
function InitializeSetup(): Boolean;
begin
  Result := IsWin64;
  if not Result then
    MsgBox('ADB Browser requires 64-bit Windows 10 or later. / Для ADB Browser требуется 64-разрядная Windows 10 или новее.', mbError, MB_OK);
end;
