$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path -LiteralPath $compiler)) {
    throw 'The Windows .NET Framework C# compiler is unavailable.'
}
$outputPath = Join-Path $PSScriptRoot 'VectorRange.exe'
$sourcePath = Join-Path $PSScriptRoot 'Launcher.cs'
$arenaPath = Join-Path $PSScriptRoot 'index.html'
& $compiler /nologo /target:winexe /platform:anycpu /optimize+ "/out:$outputPath" /reference:System.Windows.Forms.dll "/resource:$arenaPath,VectorRange.index.html" $sourcePath
if ($LASTEXITCODE -ne 0) { throw 'VectorRange.exe build failed.' }
Write-Output "Built $outputPath"
