#define AppName      "Go2HDR"
#ifndef AppVersion
  #define AppVersion "2.1.2"
#endif
#define AppPublisher "Go2HDR"
#define AppExeName   "Go2HDR.exe"
#define AgentExeName "Go2HDRAgent.exe"
#ifndef SourceDir
  #define SourceDir "..\bin\Publish"
#endif

[Setup]
AppId={{B3C7A1F2-94DE-4E58-A021-6D3F80C5E49A}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
AppVerName={#AppName} {#AppVersion}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
OutputDir=Output
OutputBaseFilename=Go2HDR-Setup-{#AppVersion}
SetupIconFile=..\Assets\Go2HDR.ico
WizardSmallImageFile=..\Go2HDR.png
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#AppExeName}
MinVersion=10.0.26100
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked

[Files]
Source: "{#SourceDir}\*";           DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}";           Filename: "{app}\{#AppExeName}"
Name: "{group}\Uninstall {#AppName}"; Filename: "{uninstallexe}"
Name: "{commondesktop}\{#AppName}";   Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
; The agent always starts (also on a silent update): it does the work, and it moves an autostart task of an earlier
; version from the window to itself.
Filename: "{app}\{#AgentExeName}"; Flags: nowait runasoriginaluser
Filename: "{app}\{#AppExeName}"; Description: "Open {#AppName}"; \
  Flags: nowait postinstall skipifsilent runasoriginaluser

[UninstallRun]
; Removes the tray icon cleanly before the files go.
Filename: "{app}\{#AgentExeName}"; Parameters: "--exit"; Flags: runhidden skipifdoesntexist; RunOnceId: "CloseAgent"

[Code]

// WinAPI — detect a running agent or window (or a version before the split) via their named mutexes.
function OpenMutex(dwDesiredAccess: DWORD; bInheritHandle: BOOL;
  lpName: String): THandle;
  external 'OpenMutexW@kernel32.dll stdcall';
function CloseHandle(hObject: THandle): BOOL;
  external 'CloseHandle@kernel32.dll stdcall';

function IsAppRunning(): Boolean;
var
  Handle: THandle;
begin
  // SYNCHRONIZE = $00100000; just checks existence, does not wait.
  Handle := OpenMutex($00100000, False, 'Local\Go2HDR.Agent');
  if Handle = 0 then Handle := OpenMutex($00100000, False, 'Local\Go2HDR.Window');
  if Handle = 0 then Handle := OpenMutex($00100000, False, 'Go2HDR_SingleInstance');
  Result := Handle <> 0;
  if Result then CloseHandle(Handle);
end;

// Called before the uninstall wizard starts.
// Warns the user if Go2HDR is running and offers to close it automatically.
function InitializeUninstall(): Boolean;
var
  ResultCode: Integer;
begin
  Result := True;
  if not IsAppRunning() then Exit;

  case MsgBox(
    'Go2HDR is currently running.' + #13#10#13#10 +
    'Click Yes to close it automatically and continue uninstalling.' + #13#10 +
    'Click No to abort — you can close Go2HDR manually first.',
    mbConfirmation, MB_YESNO) of
    IDYES:
      begin
        Exec(ExpandConstant('{sys}\taskkill.exe'), '/F /IM {#AppExeName} /IM {#AgentExeName}', '',
             SW_HIDE, ewWaitUntilTerminated, ResultCode);
        Sleep(1000);
      end;
    IDNO:
      Result := False;
  end;
end;

// After uninstall: remove autostart and the toast AUMID key that versions up to 2.1.2 registered.
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  ResultCode: Integer;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    Exec(ExpandConstant('{sys}\schtasks.exe'),
      '/Delete /TN "Go2HDR" /F', '', SW_HIDE,
      ewWaitUntilTerminated, ResultCode);
    RegDeleteValue(HKEY_CURRENT_USER,
      'SOFTWARE\Microsoft\Windows\CurrentVersion\Run', 'Go2HDR');
    RegDeleteKeyIncludingSubkeys(HKEY_CURRENT_USER,
      'SOFTWARE\Classes\AppUserModelId\Go2HDR.App');
  end;
end;
