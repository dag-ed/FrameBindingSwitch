# Build and test before packaging. Include only the listed runtime files.
param([switch]$PortableOnly, [string]$Compiler = "$PSScriptRoot\.build-check\tools\inno-6.7.4\ISCC.exe")
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    & .\build.ps1 -Lab -NoDeploy
    $files = @(
        'FrameBindingSwitch.exe', 'Start-FrameBindingSwitch.cmd', 'Setup-FrameBindingSwitch.cmd',
        'enable-startup.cmd', 'disable-startup.cmd', 'README.md', 'LICENSE', 'THIRD_PARTY_NOTICES.md',
        'licenses/OpenVR-LICENSE.txt', 'docs/en/usage.md', 'docs/en/troubleshooting.md',
        'SteamInput/actions.json', 'SteamInput/frame.json', 'SteamInput/index.json', 'SteamInput/frameswitch.vrmanifest',
        'docs/usage.md', 'docs/troubleshooting.md',
        'docs/images/controller.png', 'docs/images/en-controller.png',
        'docs/images/en-home.png', 'docs/images/en-editor.png', 'docs/images/en-input.png', 'docs/images/en-settings.png',
        'docs/images/home.png', 'docs/images/editor.png', 'docs/images/input.png', 'docs/images/settings.png'
    )
    $sources = @{
        'FrameBindingSwitch.exe' = 'src/FrameBindingSwitch/bin/x64/Release/FrameBindingSwitch.exe'
        'licenses/OpenVR-LICENSE.txt' = 'tests/FrameBindingSwitch.VirtualHmd/OpenVR-LICENSE.txt'
    }
    $info = (Get-Item -LiteralPath $sources['FrameBindingSwitch.exe']).VersionInfo
    $version = $info.ProductVersion
    if ($version -cnotmatch '^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$' -or $info.FileVersion -ne "$version.0") {
        throw "Invalid product or file version: $version / $($info.FileVersion)"
    }
    if ($env:GITHUB_REF_TYPE -eq 'tag' -and $env:GITHUB_REF_NAME -cne "v$version") {
        throw "Tag $env:GITHUB_REF_NAME does not match v$version"
    }
    Write-Host "Packaging FrameBindingSwitch v$version"
    foreach ($name in $files) {
        if (!$sources.ContainsKey($name)) { $sources[$name] = $name }
        if (!(Test-Path -LiteralPath $sources[$name] -PathType Leaf)) { throw "Missing file: $name" }
        if ($name -match '\.(json|vrmanifest)$') {
            $null = Get-Content -Raw -Encoding UTF8 -LiteralPath $sources[$name] | ConvertFrom-Json
        }
    }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $dir = New-Item -ItemType Directory -Force -Path dist
    $target = Join-Path $dir.FullName 'FrameBindingSwitch-win-x64.zip'
    $temp = Join-Path $dir.FullName ([guid]::NewGuid().ToString() + '.zip')
    $zip = [IO.Compression.ZipFile]::Open($temp, 'Create')
    try {
        foreach ($name in $files) {
            $source = (Resolve-Path -LiteralPath $sources[$name]).Path
            $null = [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $source, $name)
        }
    } finally { $zip.Dispose() }
    $zip = [IO.Compression.ZipFile]::OpenRead($temp)
    try {
        if ($zip.Entries.Count -ne $files.Count) { throw 'Unexpected package contents' }
        foreach ($name in $files) {
            $entry = $zip.GetEntry($name)
            if (!$entry -or !$entry.Length) { throw "Missing or empty entry: $name" }
            $stream = $entry.Open()
            try { $actual = (Get-FileHash -InputStream $stream -Algorithm SHA256).Hash }
            finally { $stream.Dispose() }
            if ($actual -ne (Get-FileHash -LiteralPath $sources[$name] -Algorithm SHA256).Hash) {
                throw "Package verification failed: $name"
            }
        }
    } finally { $zip.Dispose() }
    $check = Join-Path $PSScriptRoot ('.build-check\package-' + [guid]::NewGuid().ToString('N'))
    [IO.Compression.ZipFile]::ExtractToDirectory($temp, $check)
    & .\scripts\check-docs.ps1 -Root $check
    $inputDir = Join-Path $check 'SteamInput'
    $manifest = Get-Content -LiteralPath (Join-Path $inputDir 'frameswitch.vrmanifest') -Raw -Encoding UTF8 | ConvertFrom-Json
    $app = $manifest.applications[0]
    if ($app.app_key -cne 'local.frameswitch' -or $app.binary_path_windows -cne '../FrameBindingSwitch.exe') {
        throw 'Unexpected SteamVR app key or executable path'
    }
    $actions = Get-Content -LiteralPath (Join-Path $inputDir $app.action_manifest_path) -Raw -Encoding UTF8 | ConvertFrom-Json
    if (!$actions.default_bindings) { throw 'Missing default controller bindings' }
    foreach ($binding in $actions.default_bindings) {
        $config = Get-Content -LiteralPath (Join-Path $inputDir $binding.binding_url) -Raw -Encoding UTF8 | ConvertFrom-Json
        if ($config.app_key -cne $app.app_key -or $config.controller_type -cne $binding.controller_type) {
            throw "Wrong default binding: $($binding.binding_url)"
        }
    }
    Move-Item -LiteralPath $temp -Destination $target -Force
    Get-FileHash -LiteralPath $target -Algorithm SHA256
    if (!$PortableOnly) {
        if (!(Test-Path -LiteralPath $Compiler)) { throw 'Run .\scripts\get-inno.ps1 first or specify -Compiler or -PortableOnly.' }
        $output = Join-Path $dir.FullName 'FrameBindingSwitch-Setup-win-x64.exe'
        & $Compiler /Qp "/DAppVersion=$version" "/DPayload=$check" "/O$($dir.FullName)" .\installer\FrameBindingSwitch.iss
        if ($LASTEXITCODE) { throw "Installer compilation failed: $LASTEXITCODE" }
        if ((Get-Item -LiteralPath $output).VersionInfo.FileVersion.Trim() -ne "$version.0") { throw 'Wrong installer version' }
        Get-FileHash -LiteralPath $output -Algorithm SHA256
    }
} finally { Pop-Location }
