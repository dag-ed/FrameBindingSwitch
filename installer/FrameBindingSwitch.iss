[Setup]
AppId=FrameBindingSwitch
AppName=FrameBindingSwitch
AppVersion={#AppVersion}
VersionInfoVersion={#AppVersion}.0
AppPublisher=dag-ed
AppPublisherURL=https://github.com/dag-ed/FrameBindingSwitch
DefaultDirName={localappdata}\Programs\FrameBindingSwitch
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
AppMutex=Local\FrameFingerSwitch438100
CloseApplications=no
UsePreviousTasks=no
WizardStyle=modern
SetupIconFile=..\src\FrameBindingSwitch\Assets\FrameBindingSwitch.ico
UninstallDisplayIcon={app}\FrameBindingSwitch.exe
OutputBaseFilename=FrameBindingSwitch-Setup-win-x64
Compression=lzma2
SolidCompression=yes

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "ja"; MessagesFile: "compiler:Languages\Japanese.isl"

[CustomMessages]
en.Startup=Enable SteamVR startup for this copy (close SteamVR first). Leave unchecked to keep current settings.
ja.Startup=この版を SteamVR と同時に起動する（事前に SteamVR を終了してください）。未選択なら現在の設定を維持します。
en.RegisterFailed=SteamVR startup could not be configured. Start SteamVR and run enable-startup.cmd from the installation folder.
ja.RegisterFailed=SteamVR への登録ができませんでした。SteamVR を起動し、インストール先の enable-startup.cmd を実行してください。
en.RemoveFailed=Could not remove SteamVR registration. Exit SteamVR and retry. Continue uninstalling anyway?
ja.RemoveFailed=自動起動の登録を解除できませんでした。SteamVR を終了して再試行してください。このまま削除しますか？
en.Framework=Install .NET Framework 4.7.1 or later first.
ja.Framework=先に .NET Framework 4.7.1 以降をインストールしてください。
en.PathWarning=SteamVR may fail to launch from a path containing spaces or non-ASCII characters. Test startup after installation.
ja.PathWarning=インストール先に空白または英数字以外の文字が含まれるため、SteamVR の自動起動に失敗する可能性があります。導入後に確認してください。

[Tasks]
Name: "startup"; Description: "{cm:Startup}"; Flags: unchecked

[Files]
Source: "{#Payload}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{userprograms}\FrameBindingSwitch"; Filename: "{app}\FrameBindingSwitch.exe"; WorkingDir: "{app}"

[Code]
function InitializeSetup(): Boolean;
begin
  Result := IsDotNetInstalled(net471, 0);
  if not Result then SuppressibleMsgBox(CustomMessage('Framework'), mbError, MB_OK, IDOK);
end;

function Configure(Arg: String): Boolean;
var
  Code: Integer;
begin
  Result := Exec(ExpandConstant('{app}\FrameBindingSwitch.exe'), Arg,
    ExpandConstant('{app}'), SW_HIDE, ewWaitUntilTerminated, Code) and (Code = 0);
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  Folder: String;
  I: Integer;
begin
  if (CurStep = ssPostInstall) and WizardIsTaskSelected('startup') then begin
    if not Configure('--install-startup') then begin
      Log(CustomMessage('RegisterFailed'));
      SuppressibleMsgBox(CustomMessage('RegisterFailed'), mbError, MB_OK, IDOK);
    end else begin
      Folder := ExpandConstant('{app}');
      for I := 1 to Length(Folder) do
        if (Ord(Folder[I]) <= 32) or (Ord(Folder[I]) > 126) then begin
          SuppressibleMsgBox(CustomMessage('PathWarning'), mbInformation, MB_OK, IDOK);
          Break;
        end;
    end;
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usUninstall then
    if FileExists(ExpandConstant('{app}\FrameBindingSwitch.exe')) then
      if not Configure('--remove-startup') then
        if SuppressibleMsgBox(CustomMessage('RemoveFailed'), mbConfirmation, MB_YESNO or MB_DEFBUTTON2, IDNO) <> IDYES then
          Abort;
end;
