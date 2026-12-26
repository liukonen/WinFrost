; WinFrost Inno Setup Installer Script
; Per-user installer — installs to %LOCALAPPDATA%\Programs\WinFrost
; so NO admin/elevation is required to install or uninstall.
;
; The CI passes the release version via /DAppVersion=<version>.
; If compiled manually without a define, it defaults to 0.0.0.

#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif

[Setup]
AppId={{155cb3bb-600c-4651-8ccb-d578963d66d4}
AppName=WinFrost
AppVersion={#AppVersion}
AppPublisher=WinFrost
; Per-user install directory — writable without elevation
DefaultDirName={localappdata}\Programs\WinFrost
DefaultGroupName=WinFrost
PrivilegesRequired=lowest
; License agreement page — user must accept before continuing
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
; Desktop shortcut (checked by default)
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; Everything from the x64 Release output (app exe, DLLs, CEF runtime, locales, ...)
Source: "winFrost\bin\x64\Release\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
; Start Menu shortcut (user-level, no elevation needed)
Name: "{group}\WinFrost"; Filename: "{app}\winFrost.exe"
; Desktop shortcut (user-level, controlled by the desktopicon task)
Name: "{autodesktop}\WinFrost"; Filename: "{app}\winFrost.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\winFrost.exe"; Description: "{cm:LaunchProgram,WinFrost}"; Flags: nowait postinstall skipifsilent