[CmdletBinding()]
param([Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9.-]+/[A-Za-z0-9_.-]+$')][string]$Repository)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$site = Join-Path $root 'site'
$stage = Join-Path $root 'obj/pages'
New-Item -ItemType Directory -Force -Path $stage | Out-Null
Copy-Item -LiteralPath (Join-Path $site 'assets') -Destination $stage -Recurse -Force
Copy-Item -LiteralPath (Join-Path $site 'marke.html') -Destination $stage -Force
$html = [IO.File]::ReadAllText((Join-Path $site 'index.html'))
$local = 'href="downloads/PYRAMIDES.exe" download>Download for Windows'
if (!$html.Contains($local)) { throw 'Local download link missing from the landing page.' }
$public = 'href="https://github.com/' + $Repository + '/releases">Windows releases'
[IO.File]::WriteAllText((Join-Path $stage 'index.html'), $html.Replace($local,$public))
Write-Output "Staged the Pages site with the release link for $Repository."
