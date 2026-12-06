[CmdletBinding()]
param([switch]$Verify, [string]$IntroFrames)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
Push-Location $root
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
    if (!(Test-Path -LiteralPath $compiler)) { throw 'Der C#-Compiler von .NET Framework 4.x fehlt.' }
    $out = Join-Path $root 'dist'
    $intermediate = Join-Path $root 'obj'
    New-Item -ItemType Directory -Force -Path $out,$intermediate,'site/downloads' | Out-Null
    $common = @('/nologo','/optimize+','/unsafe','/codepage:65001','/warnaserror',
        '/reference:System.Drawing.dll','/reference:System.Windows.Forms.dll','/reference:System.Xml.dll',
        '/resource:site\assets\mark.svg,PYRAMIDES.mark','/resource:site\assets\wordmark.svg,PYRAMIDES.wordmark',
        '/resource:site\assets\prisma.jpg,PYRAMIDES.prisma')
    $art = Join-Path $intermediate 'Artwork.exe'
    $icon = Join-Path $intermediate 'PYRAMIDES.ico'
    & $compiler @common /target:exe "/out:$art" src\Identity.cs src\Intro.cs scripts\Artwork.cs
    if ($LASTEXITCODE) { throw 'Artwork konnte nicht kompiliert werden.' }
    if ($IntroFrames) { & $art $icon $IntroFrames } else { & $art $icon }
    if ($LASTEXITCODE) { throw 'Export der Bildressourcen fehlgeschlagen.' }
    $sources = @(Get-ChildItem -LiteralPath src -Filter '*.cs' | ForEach-Object FullName)
    $built = Join-Path $intermediate 'PYRAMIDES.exe'
    & $compiler @common /target:winexe "/out:$built" "/win32icon:$icon" @sources
    if ($LASTEXITCODE) { throw 'Build fehlgeschlagen.' }
    if ($Verify) {
        $test = Join-Path $intermediate 'Checks.exe'
        & $compiler @common /target:exe /main:Checks "/out:$test" @sources tests\Checks.cs
        if ($LASTEXITCODE) { throw 'Tests konnten nicht kompiliert werden.' }
        & $test
        if ($LASTEXITCODE) { throw 'Prüfung fehlgeschlagen.' }
    }
    Copy-Item -LiteralPath $built -Destination (Join-Path $out 'PYRAMIDES.exe') -Force
    Copy-Item -LiteralPath $built -Destination 'site/downloads/PYRAMIDES.exe' -Force
    Write-Output 'Fertig: dist/PYRAMIDES.exe und site/downloads/PYRAMIDES.exe'
} finally { Pop-Location }
