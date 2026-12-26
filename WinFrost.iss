; WinFrost Inno Setup Installer Script
; Build output: winFrost\bin\x64\Release (populated by the CI build + CEF bundle step)

#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif

[Setup]
AppId={{7A3F1D9E-4B2C-4E8A-9F1D-6C5E2A8B0D34}
AppName=WinFrost
AppVersion={#AppVersion}
AppPublisher=WinFrost
DefaultDirName={autopf}\WinFrost
DefaultGroupName=WinFrost
PrivilegesRequired=admin
LicenseFile=license.txt
SetupIconFile=winFrost\App.ico
UninstallDisplayIcon={app}\winFrost.exe
OutputDir=dist
OutputBaseFilename=WinFrost-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64compatible
ArchitecturesAllowed=x64compatible

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "winFrost\bin\x64\Release\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\WinFrost"; Filename: "{app}\winFrost.exe"
Name: "{autodesktop}\WinFrost"; Filename: "{app}\winFrost.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\winFrost.exe"; Description: "{cm:LaunchProgram,WinFrost}"; Flags: nowait postinstall skipifsilent