[CmdletBinding()]
param(
    [switch]$Verify,
    [string]$IntroFrames,
    [ValidatePattern('^(0|[1-9][0-9]{0,4})\.(0|[1-9][0-9]{0,4})\.(0|[1-9][0-9]{0,4})\z')]
    [string]$Version = '1.0.0'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
Push-Location $root
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
    if (!(Test-Path -LiteralPath $compiler)) { throw 'The .NET Framework 4.x C# compiler is missing.' }
    foreach ($part in $Version.Split('.')) {
        if ([int]$part -gt 65534) { throw 'Each Windows version component must be at most 65534.' }
    }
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
    if ($LASTEXITCODE) { throw 'The artwork compiler failed.' }
    if ($IntroFrames) { & $art $icon $IntroFrames } else { & $art $icon }
    if ($LASTEXITCODE) { throw 'Artwork export failed.' }
    $sources = @(Get-ChildItem -LiteralPath src -Filter '*.cs' | ForEach-Object FullName)
    $stamp = Join-Path $intermediate 'VersionInfo.cs'
    @(
        'using System.Reflection;'
        "[assembly: AssemblyVersion(`"$Version.0`")]"
        "[assembly: AssemblyFileVersion(`"$Version.0`")]"
        "[assembly: AssemblyInformationalVersion(`"$Version`")]"
    ) | Set-Content -LiteralPath $stamp -Encoding ASCII
    $sources += $stamp
    $built = Join-Path $intermediate 'PYRAMIDES.exe'
    & $compiler @common /target:winexe "/out:$built" "/win32icon:$icon" @sources
    if ($LASTEXITCODE) { throw 'Windows build failed.' }
    if ([Diagnostics.FileVersionInfo]::GetVersionInfo($built).FileVersion -ne "$Version.0") {
        throw 'The EXE file version does not match the requested version.'
    }
    if ($Verify) {
        $test = Join-Path $intermediate 'Checks.exe'
        & $compiler @common /target:exe /main:Checks "/out:$test" @sources tests\Checks.cs
        if ($LASTEXITCODE) { throw 'Test compilation failed.' }
        & $test
        if ($LASTEXITCODE) { throw 'Regression checks failed.' }
    }
    Copy-Item -LiteralPath $built -Destination (Join-Path $out 'PYRAMIDES.exe') -Force
    Copy-Item -LiteralPath $built -Destination 'site/downloads/PYRAMIDES.exe' -Force
    $hash = (Get-FileHash -LiteralPath $built -Algorithm SHA256).Hash.ToLowerInvariant()
    [IO.File]::WriteAllText((Join-Path $out 'SHA256SUMS.txt'), "$hash  PYRAMIDES.exe`n", [Text.Encoding]::ASCII)
    Write-Output "Built PYRAMIDES $Version in dist and site/downloads."
} finally { Pop-Location }
