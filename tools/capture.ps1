# Drives the built game through its scripted scenes, off screen, and saves labeled PNGs.
#   pwsh tools/capture.ps1 <output folder>
param([Parameter(Mandatory)][string]$OutDir)

$exe = Join-Path $PSScriptRoot '../SlimeChristmas/bin/Debug/net10.0/SlimeChristmas.exe' | Resolve-Path
New-Item -ItemType Directory -Force $OutDir | Out-Null
$OutDir = (Resolve-Path $OutDir).Path

$commands = [Collections.Generic.List[object]]::new()
function Step($count) { $commands.Add(@{ cmd = 'step'; count = $count }) }
function Set-Scene($number) { $commands.Add(@{ cmd = 'set'; entity = 'Scene'; prop = 'Number'; value = $number }) }
function Move-Pointer($x, $y, $down = $false) { $commands.Add(@{ cmd = 'input'; type = 'cursor'; x = $x; y = $y; primary = $down }) }
function Invoke-Throw($x, $y) { Move-Pointer $x $y $true; Step 1; Move-Pointer $x $y $false; Step 1 }
function Save-Shot($name) {
    $commands.Add(@{ cmd = 'record_next_screenshot'; path = (Join-Path $OutDir "$name.png") })
    Step 1
    $commands.Add(@{ cmd = 'query'; target = 'game' })
}

Move-Pointer 200 600; Step 60; Save-Shot '0-start-screen'
Move-Pointer 640 360; Step 2; Move-Pointer 640 360 $true; Step 2; Move-Pointer 640 360 $false; Step 3
Move-Pointer 640 330; Step 2
Set-Scene 1; Step 10; Save-Shot '1-start'

Set-Scene 2; Move-Pointer 820 300; Step 48; Save-Shot '2-depths-and-reticles'

Set-Scene 3; Move-Pointer 640 285; Step 2; Invoke-Throw 640 301; Step 12; Save-Shot '3-snowball-in-flight'

Set-Scene 4; Invoke-Throw 640 443; Step 26; Invoke-Throw 640 428; Move-Pointer 900 300; Step 24; Save-Shot '4-hit-slime'

Set-Scene 5; Move-Pointer 700 420; Step 150; Save-Shot '5-chewing'
Set-Scene 10; Invoke-Throw 476 480; Move-Pointer 700 420; Step 28; Save-Shot '5b-let-go'

# Straight ahead from the center, where the two halves of the arc overlap the most.
Set-Scene 7; Move-Pointer 640 515; Step 2; Save-Shot '7-ahead-near'
Set-Scene 8; Move-Pointer 640 370; Step 2; Save-Shot '8-ahead-middle'
Set-Scene 9; Move-Pointer 640 215; Step 2; Save-Shot '9-ahead-far'

# To the sides: the rings should keep leaning outward past the pointer.
Set-Scene 11; Move-Pointer 390 210; Step 2; Save-Shot '11-side-left'
Set-Scene 11; Move-Pointer 1000 300; Step 2; Save-Shot '12-side-right'

# The same slime, with a throw that lands in front of it, on it, and behind it.
Set-Scene 12; Move-Pointer 811 421; Step 2; Save-Shot '13-short'
Set-Scene 13; Move-Pointer 806 368; Step 2; Save-Shot '14-on-target'
Set-Scene 14; Move-Pointer 801 307; Step 2; Save-Shot '15-overshoot'

Set-Scene 6; Step 330; Save-Shot '6-game-over'
$commands.Add(@{ cmd = 'quit' })

$script = Join-Path ([IO.Path]::GetTempPath()) "slime-capture-$PID.jsonl"
$commands | ForEach-Object { $_ | ConvertTo-Json -Compress } | Set-Content $script
$process = Start-Process $exe -ArgumentList '--frb-auto', '--frb-auto-hide', '--frb-auto-out', "`"$OutDir\replies.jsonl`"" `
    -RedirectStandardInput $script -WorkingDirectory (Split-Path $exe) -PassThru
$process.PriorityClass = 'BelowNormal'
if (-not $process.WaitForExit(90000)) { $process.Kill(); throw 'The game did not finish in 90 seconds.' }
Remove-Item $script
Get-ChildItem $OutDir -Filter *.png | Select-Object Name, Length
