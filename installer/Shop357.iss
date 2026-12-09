; =====================================================================
;  Inno Setup script - 357 Motorcycle Parts and Accessories Shop
;  Build with:  build-installer.bat   (or open this file in Inno Setup and press Compile)
;  Result:      installer\output\Shop357_Setup_<version>.exe
; =====================================================================

#ifndef MyAppVersion
  #define MyAppVersion "1.0.0"
#endif
#define MyAppName      "357 Motorcycle Parts Shop"
#define MyAppExeName   "Shop357.exe"
#define MyAppPublisher "357 Motorcycle Parts and Accessories Shop"

[Setup]
; A fixed AppId lets a newer installer upgrade the old install in place. Do not change it.
AppId={{6F1D2B7A-3C4E-4B8A-9D52-357A0C0DE357}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\Shop357
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
; Installs for the current user only - no administrator password needed.
PrivilegesRequired=lowest
OutputDir=output
OutputBaseFilename=Shop357_Setup_{#MyAppVersion}
SetupIconFile=..\Shop357\Assets\app.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
CloseApplications=yes

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Shortcuts:"

[Files]
; Everything produced by "dotnet publish" (the program, the .NET runtime and the SQLite engine).
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Start {#MyAppName} now"; Flags: nowait postinstall skipifsilent

[Code]
// ---- Database setup happens here, automatically, right after the files are copied ----
procedure CurStepChanged(CurStep: TSetupStep);
var
  ResultCode: Integer;
begin
  if CurStep = ssPostInstall then
  begin
    WizardForm.StatusLabel.Caption := 'Creating the database...';
    if not Exec(ExpandConstant('{app}\{#MyAppExeName}'), '--init-db', '', SW_HIDE,
                ewWaitUntilTerminated, ResultCode) or (ResultCode <> 0) then
    begin
      // Not fatal: the program creates the same database by itself the first time it starts.
      Log('Database setup returned code ' + IntToStr(ResultCode));
    end;
  end;
end;

// ---- On uninstall, ask before deleting the shop data ----
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
  begin
    if DirExists(ExpandConstant('{localappdata}\Shop357')) then
      if MsgBox('Do you also want to delete the shop data (products, orders, users)?' + #13#10 +
                'Choose No to keep it for a future install.',
                mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES then
        DelTree(ExpandConstant('{localappdata}\Shop357'), True, True, True);
  end;
end;
