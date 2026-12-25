[CmdletBinding()]
param(
    [switch]$Lab,
    [ValidateSet('Debug','Release')][string]$Configuration = 'Release',
    [switch]$NoDeploy
)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $msbuild = (Get-Command MSBuild.exe -ErrorAction SilentlyContinue).Source
    $finder = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (!$msbuild -and (Test-Path -LiteralPath $finder)) {
        $msbuild = & $finder -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
    }
    if (!$msbuild) { $msbuild = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" }
    $options = @('/nologo','/nr:false','/v:minimal',"/p:Configuration=$Configuration",'/p:Platform=x64','/p:UseSharedCompilation=false')
    $projects = @('src\FrameBindingSwitch\FrameBindingSwitch.csproj','tests\FrameBindingSwitch.Tests\FrameBindingSwitch.Tests.csproj')
    if ($Lab) { $projects += 'tests\FrameBindingSwitch.VirtualHmd\FrameBindingSwitch.VirtualHmd.csproj' }
    foreach ($project in $projects) {
        & $msbuild $project @options
        if ($LASTEXITCODE) { throw "Build failed: $project" }
    }

    $output = "bin\x64\$Configuration"
    $runner = "tests\FrameBindingSwitch.Tests\$output"
    foreach ($file in 'synthetic-with-pose.json','synthetic-buttons.json') {
        & ".\$runner\TestRunner.exe" --test "$runner\Fixtures\$file"
        if ($LASTEXITCODE) { throw "Test failed: $file" }
    }
    & ".\$runner\TestRunner.exe" --preview
    if ($LASTEXITCODE) { throw 'Preview failed' }

    # Keep the existing SteamVR manifest and launcher paths stable.
    if (!$NoDeploy) {
        Copy-Item -LiteralPath "src\FrameBindingSwitch\$output\FrameBindingSwitch.exe" -Destination . -Force
        Copy-Item -LiteralPath "$runner\TestRunner.exe" -Destination . -Force
    }
} finally { Pop-Location }
