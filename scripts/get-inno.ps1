# Build tool only. Keep it local to the checkout.
$ErrorActionPreference = 'Stop'
$tools = New-Item -ItemType Directory -Force -Path (Join-Path $PSScriptRoot '../.build-check/tools')
$setup = Join-Path $tools.FullName 'innosetup-6.7.4.exe'
$dest = Join-Path $tools.FullName 'inno-6.7.4'
$expected = 'a549929319f9120716677c685535ca4671e4b937b5fdc87e2585f32d8eb30e8c'
Invoke-WebRequest -UseBasicParsing -Uri 'https://github.com/jrsoftware/issrc/releases/download/is-6_7_4/innosetup-6.7.4.exe' -OutFile $setup
if ((Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash -ne $expected) { throw 'Inno Setup checksum mismatch' }
$p = Start-Process -FilePath $setup -Wait -PassThru -WindowStyle Hidden -ArgumentList @(
    '/portable=1','/currentuser','/verysilent','/suppressmsgboxes','/norestart','/noicons','/sp-',('/dir="' + $dest + '"')
)
if ($p.ExitCode -or !(Test-Path -LiteralPath (Join-Path $dest 'ISCC.exe'))) { throw "Inno Setup extraction failed: $($p.ExitCode)" }
