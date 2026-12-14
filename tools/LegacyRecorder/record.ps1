# Rebuilds the reference results in tests/ from the original code in legacy/.
# The legacy files are never modified. A temporary copy gets only these substitutions:
#   new Random()         -> new Random(seed), so runs can be repeated
#   Thread.Sleep(2000)   -> Recorder.Snap(met), so each displayed stage is captured
#   (damaged mode only)  -> the commented-out "damage the neurons" loop is switched back on
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot\..\..").Path
$legacy = "$root\legacy\Pattern_Recognition"
$outDir = "$root\tests\PatternRecognition.Tests\Reference"
$csc = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
New-Item -ItemType Directory -Force $outDir | Out-Null

function Edit-Exactly([string]$text, [string]$pattern, [string]$replacement, [int]$expected) {
    $found = [regex]::Matches($text, $pattern).Count
    if ($found -ne $expected) { throw "Expected $expected matches of '$pattern' but found $found." }
    [regex]::Replace($text, $pattern, $replacement)
}

foreach ($mode in 'intact', 'damaged') {
    $work = Join-Path ([IO.Path]::GetTempPath()) "LegacyRecorder-$([guid]::NewGuid())"
    New-Item -ItemType Directory $work | Out-Null
    try {
        $form = Get-Content -Raw "$legacy\Form1.cs"
        $form = Edit-Exactly $form 'new Random\(\)' 'new Random(Recorder.DamageSeed)' 1
        $form = Edit-Exactly $form 'System\.Threading\.Thread\.Sleep\(2000\);' 'Recorder.Snap(met);' 2
        if ($mode -eq 'damaged') {
            $form = Edit-Exactly $form '(?m)^\s*//\s*(for \(int i = 0; i < 9000; i\+\+\))\s*\r?\n\s*//\s*\{\s*\r?\n\s*//\s*(met\.J\[obj\.Next\(0, 100\), obj\.Next\(0, 100\)\] = 0;)\s*\r?\n\s*//\s*\}' '$1 { $2 }' 1
        }
        $metropolis = Edit-Exactly (Get-Content -Raw "$legacy\Metropolis.cs") 'new Random\(\)' 'new Random(Recorder.NoiseSeed)' 1
        $form | Set-Content -Encoding utf8 "$work\Form1.cs"
        $metropolis | Set-Content -Encoding utf8 "$work\Metropolis.cs"
        & $csc /nologo /optimize /target:exe /main:Pattern_Recognition.Recorder "/out:$work\recorder.exe" `
            "$PSScriptRoot\Recorder.cs" "$work\Form1.cs" "$work\Metropolis.cs" "$legacy\Form1.Designer.cs" "$legacy\GraphicalSetup.cs"
        if ($LASTEXITCODE -ne 0) { throw 'Compiling the legacy code failed.' }
        & "$work\recorder.exe" "$outDir\legacy-$mode.json" $mode
        if ($LASTEXITCODE -ne 0) { throw 'Recording failed.' }
        "Recorded $outDir\legacy-$mode.json"
    }
    finally { Remove-Item -Recurse -Force $work }
}