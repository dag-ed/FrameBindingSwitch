# Run only on a disposable GitHub-hosted Windows runner with no SteamVR profile.
$ErrorActionPreference = 'Stop'
if ($env:RUNNER_ENVIRONMENT -ne 'github-hosted' -or $env:RUNNER_OS -ne 'Windows') {
    throw 'A disposable GitHub-hosted Windows runner is required.'
}
$setup = (Resolve-Path "$PSScriptRoot\..\dist\FrameBindingSwitch-Setup-win-x64.exe").Path
$dir = Join-Path $env:LOCALAPPDATA 'Programs\FrameBindingSwitch'
$entry = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\FrameBindingSwitch_is1'
$link = Join-Path ([Environment]::GetFolderPath('Programs')) 'FrameBindingSwitch.lnk'
$openvr = Join-Path $env:LOCALAPPDATA 'openvr'
$prefs = Join-Path $env:LOCALAPPDATA 'FrameFingerSwitch'
foreach ($path in $dir,$entry,$link,$openvr,$prefs) {
    if (Test-Path -LiteralPath $path) { throw 'Expected a clean runner' }
}
$cfg = (New-Item -Type Directory -Path (Join-Path $env:RUNNER_TEMP 'mock-steamvr')).FullName
New-Item -Type Directory -Path $openvr,$prefs | Out-Null
@{config=@($cfg)} | ConvertTo-Json | Set-Content "$openvr\openvrpaths.vrpath"
@{manifest_paths=@('C:\fixture\other.vrmanifest')} | ConvertTo-Json | Set-Content "$cfg\appconfig.json"
$flag = Join-Path $cfg 'vrappconfig\local.frameswitch.vrappconfig'
$manifest = Join-Path $dir 'SteamInput\frameswitch.vrmanifest'
$profile = Join-Path $prefs 'desktop.json'
'{"Language":"ja"}' | Set-Content $profile
function Invoke-SetupTest([string]$File,[string]$Options) {
    $p = Start-Process -FilePath $File -ArgumentList "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP- $Options" -Wait -PassThru -WindowStyle Hidden
    if ($p.ExitCode) { throw "Setup failed with code $($p.ExitCode)" }
}
Invoke-SetupTest $setup '/LANG=en /TASKS=startup'
foreach ($path in $entry,$link,$manifest,$flag) {
    if (!(Test-Path -LiteralPath $path)) { throw "Missing $path" }
}
if (!(Get-Content $flag -Raw | ConvertFrom-Json).autolaunch -or
    (Get-Content "$cfg\appconfig.json" -Raw | ConvertFrom-Json).manifest_paths -notcontains $manifest) { throw 'Registration failed' }
$unpacked = Join-Path $env:RUNNER_TEMP 'portable'
Expand-Archive -LiteralPath "$PSScriptRoot\..\dist\FrameBindingSwitch-win-x64.zip" -DestinationPath $unpacked
foreach ($file in Get-ChildItem $unpacked -File -Recurse) {
    $installed = Join-Path $dir $file.FullName.Substring($unpacked.Length + 1)
    if ((Get-FileHash $installed).Hash -ne (Get-FileHash $file.FullName).Hash) { throw "Payload mismatch $installed" }
}
'{"autolaunch":false}' | Set-Content $flag
Invoke-SetupTest $setup '/LANG=ja /TASKS=""'
if ((Get-Content $flag -Raw | ConvertFrom-Json).autolaunch) { throw 'Upgrade changed startup preference' }
'{"autolaunch":true}' | Set-Content $flag
Invoke-SetupTest "$dir\unins000.exe" ''
foreach ($path in $entry,$link,$manifest,"$dir\FrameBindingSwitch.exe") {
    if (Test-Path -LiteralPath $path) { throw "Uninstall left $path" }
}
if ((Get-Content $flag -Raw | ConvertFrom-Json).autolaunch -or
    ((Get-Content "$cfg\appconfig.json" -Raw | ConvertFrom-Json).manifest_paths -join ',') -ne 'C:\fixture\other.vrmanifest' -or
    (Get-Content $profile) -ne '{"Language":"ja"}') { throw 'Uninstall did not preserve expected state' }
Write-Host 'Setup, payload parity, reinstall and uninstall passed.'
