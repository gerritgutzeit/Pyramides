$ErrorActionPreference = 'Stop'
$assets = Join-Path (Split-Path $PSScriptRoot -Parent) 'site/assets'
[xml]$mark = [IO.File]::ReadAllText((Join-Path $assets 'mark.svg'))
[xml]$word = [IO.File]::ReadAllText((Join-Path $assets 'wordmark.svg'))
$sign = $mark.DocumentElement.GetElementsByTagName('g')[0].OuterXml
$type = $word.DocumentElement.GetElementsByTagName('g')[0].OuterXml
$tile = '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 128 128" role="img"><title>PYRAMIDES</title><rect width="128" height="128" rx="14" fill="#D1F553"/><g transform="translate(11 20)">' + $sign + '</g></svg>'
$lockup = '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 637 88" role="img"><title>PYRAMIDES</title>' + $sign + '<g transform="translate(134 11)">' + $type + '</g></svg>'
[IO.File]::WriteAllText((Join-Path $assets 'icon.svg'),$tile)
[IO.File]::WriteAllText((Join-Path $assets 'pyramides.svg'),$lockup)
