$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$site = Join-Path $root 'site'
foreach ($page in Get-ChildItem -LiteralPath $site -Filter '*.html') {
    $html = [IO.File]::ReadAllText($page.FullName)
    foreach ($match in [regex]::Matches($html, '(?:href|src|poster)="([^"]+)"')) {
        $parts = $match.Groups[1].Value.Split('#',2)
        $file = if ($parts[0]) { Join-Path $site $parts[0] } else { $page.FullName }
        if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Fehlende Datei in $($page.Name): $file" }
        if ($parts.Length -eq 2 -and $parts[1] -and ![IO.File]::ReadAllText($file).Contains('id="' + $parts[1] + '"')) {
            throw "Sprungziel fehlt: $($match.Value)"
        }
    }
}
$download = Get-FileHash -LiteralPath (Join-Path $site 'downloads/PYRAMIDES.exe')
$build = Get-FileHash -LiteralPath (Join-Path $root 'dist/PYRAMIDES.exe')
if ($download.Hash -ne $build.Hash) { throw 'Download und geprüfter Windows-Build unterscheiden sich.' }
Write-Output "Website und Download geprüft. SHA-256 $($build.Hash)"
