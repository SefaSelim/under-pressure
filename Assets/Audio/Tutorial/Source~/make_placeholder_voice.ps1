# Makes placeholder tutorial voice lines with the Windows Turkish voice (Microsoft Tolga, OneCore) from
# ../Voice/TUTORIAL_LINES.md: one WAV per row (TUT_xx.wav). Replace them with real recordings of the same names.
# Run (Windows PowerShell 5.1): powershell -ExecutionPolicy Bypass -File make_placeholder_voice.ps1
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$voiceDir = Join-Path (Split-Path -Parent $here) 'Voice'
$md = Get-Content -Raw -Encoding UTF8 (Join-Path $voiceDir 'TUTORIAL_LINES.md')

Add-Type -AssemblyName System.Runtime.WindowsRuntime
$null = [Windows.Media.SpeechSynthesis.SpeechSynthesizer, Windows.Media.SpeechSynthesis, ContentType = WindowsRuntime]
$null = [Windows.Storage.Streams.DataReader, Windows.Storage.Streams, ContentType = WindowsRuntime]
$asTask = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
    $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' })[0]
function Await($op, [Type]$t) {
    $task = $asTask.MakeGenericMethod($t).Invoke($null, @($op))
    $task.Wait() | Out-Null
    $task.Result
}

$synth = New-Object Windows.Media.SpeechSynthesis.SpeechSynthesizer
$voice = [Windows.Media.SpeechSynthesis.SpeechSynthesizer]::AllVoices | Where-Object { $_.Language -eq 'tr-TR' } | Select-Object -First 1
if ($voice -eq $null) { throw 'No Turkish voice installed.' }
$synth.Voice = $voice
$synth.Options.SpeakingRate = 1.05

$rows = [regex]::Matches($md, '(?m)^\| (TUT_\w+) \| [^|]* \| (.+?) \|\s*$')
foreach ($m in $rows) {
    $id = $m.Groups[1].Value
    $text = $m.Groups[2].Value.Trim()
    $stream = Await ($synth.SynthesizeTextToStreamAsync($text)) ([Windows.Media.SpeechSynthesis.SpeechSynthesisStream])
    $size = [uint32]$stream.Size
    $reader = New-Object Windows.Storage.Streams.DataReader($stream.GetInputStreamAt(0))
    $null = Await ($reader.LoadAsync($size)) ([uint32])
    $bytes = New-Object byte[] $size
    $reader.ReadBytes($bytes)
    [System.IO.File]::WriteAllBytes((Join-Path $voiceDir "$id.wav"), $bytes)
    Write-Output "$id  $size bytes"
}
