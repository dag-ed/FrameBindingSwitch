# Check relative links against the repository or an extracted ZIP.
param([string]$Root = (Join-Path $PSScriptRoot '..'))
$ErrorActionPreference = 'Stop'
$base = (Resolve-Path -LiteralPath $Root).Path
$files = @(Get-Item -LiteralPath (Join-Path $base 'README.md'))
foreach ($name in 'docs', 'THIRD_PARTY_NOTICES.md', '.github', 'AGENTS.md') {
    $path = Join-Path $base $name
    if (Test-Path -LiteralPath $path) {
        $files += Get-ChildItem -LiteralPath $path -Filter '*.md' -File -Recurse -Force
    }
}
$docs = Join-Path $base 'docs'
foreach ($page in Get-ChildItem -LiteralPath $docs -Filter '*.md' -File -Recurse) {
    $relative = $page.FullName.Substring($docs.Length + 1)
    $other = if ($relative -match '^en[\\/]') { $relative.Substring(3) } else { "en/$relative" }
    if (!(Test-Path -LiteralPath (Join-Path $docs $other) -PathType Leaf)) { throw "Missing translation: $other" }
}
$count = 0
foreach ($file in $files) {
    $body = Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8
    foreach ($link in [regex]::Matches($body, '\]\(([^)]+)\)')) {
        $target = $link.Groups[1].Value.Split('#')[0]
        if (!$target -or $target -match '^https?://') { continue }
        $path = Join-Path $file.DirectoryName $target
        if (!(Test-Path -LiteralPath $path)) { throw "Broken link in $($file.Name): $target" }
        $count++
    }
}
Write-Host "Checked $count local links in $($files.Count) Markdown files."
