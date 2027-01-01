#ifndef MyAppVersion
  #define MyAppVersion "1.0.0"
#endif

[Setup]
AppId={{B4E7C190-5D2A-4F8B-9E31-8C4A6E2D1F73}
AppName=Risk Challenge
AppVersion={#MyAppVersion}
AppPublisher=Risk Challenge Team
AppPublisherURL=https://github.com/Dalgg/Risk-Game
DefaultDirName={autopf}\Risk Challenge
DefaultGroupName=Risk Challenge
AllowNoIcons=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
CloseApplications=yes
RestartApplications=yes
OutputDir=..\..\dist-installers
OutputBaseFilename=RiskChallenge-Setup-windows-x64
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Dirs]
Name: "{localappdata}\RiskGame"

[Files]
Source: "..\..\pkg\RiskChallenge-windows-x64\*"; DestDir: "{app}"; Excludes: "appsettings.local.json"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\..\pkg\RiskChallenge-windows-x64\appsettings.local.json"; DestDir: "{app}"; Flags: onlyifdoesntexist

[Icons]
Name: "{group}\Risk Challenge"; Filename: "{app}\RiskGame.Client.exe"; WorkingDir: "{localappdata}\RiskGame"
Name: "{group}\{cm:UninstallProgram,Risk Challenge}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Risk Challenge"; Filename: "{app}\RiskGame.Client.exe"; WorkingDir: "{localappdata}\RiskGame"; Tasks: desktopicon

[Run]
Filename: "{app}\RiskGame.Client.exe"; WorkingDir: "{localappdata}\RiskGame"; Description: "{cm:LaunchProgram,Risk Challenge}"; Flags: nowait postinstall skipifsilent
