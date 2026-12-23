# Generates prop sprites (batch 2): crates, overgrowth, puddle, debris, broken drone. Top-down, baked soft drop shadow.
# Re-run:  powershell -ExecutionPolicy Bypass -File Tools\GenEnvProps.ps1   (deterministic)
Add-Type -AssemblyName System.Drawing
$dir = Join-Path (Split-Path $PSScriptRoot -Parent) "Assets\Art\Sprites"
function A([int]$a, [int]$r, [int]$g, [int]$b) { [System.Drawing.Color]::FromArgb($a, $r, $g, $b) }
function Br($c) { New-Object System.Drawing.SolidBrush($c) }
function Pn($c, $w) { New-Object System.Drawing.Pen($c, $w) }
function NewCanvas() {
    $b = New-Object System.Drawing.Bitmap(64, 64, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($b); $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    return @($b, $g)
}
function Done($c, $name) { $c[1].Dispose(); $c[0].Save("$dir\$name.png", [System.Drawing.Imaging.ImageFormat]::Png); $c[0].Dispose() }
function SoftShadow($g, $x, $y, $w, $h) {
    for ($i = 4; $i -ge 0; $i--) { $g.FillEllipse((Br (A (16 + 8 * (4 - $i)) 0 0 6)), $x - $i, $y - $i, $w + 2 * $i, $h + 2 * $i) }
}

# Crates A/B
foreach ($v in @(@("Decor_CrateA", 0), @("Decor_CrateB", 1))) {
    $c = NewCanvas; $g = $c[1]
    SoftShadow $g 14 20 36 36
    $g.FillRectangle((Br (A 255 58 68 82)), 10, 10, 40, 40)
    $g.FillRectangle((Br (A 255 78 90 106)), 13, 13, 34, 34)
    $g.DrawRectangle((Pn (A 255 22 27 36) 2), 10, 10, 40, 40)
    $g.DrawLine((Pn (A 255 40 48 60) 2), 13, 13, 47, 47); $g.DrawLine((Pn (A 255 40 48 60) 2), 47, 13, 13, 47)
    if ($v[1] -eq 0) { for ($i = 0; $i -lt 4; $i++) { $g.FillRectangle((Br (A 255 214 160 40)), (14 + $i * 8), 44, 4, 4) } }
    else { $g.FillRectangle((Br (A 255 214 160 40)), 40, 40, 8, 8); $g.FillRectangle((Br (A 255 30 36 46)), 42, 42, 4, 4) }
    foreach ($p in @(@(12,12),@(46,12),@(12,46),@(46,46))) { $g.FillRectangle((Br (A 255 140 155 175)), $p[0], $p[1], 2, 2) }
    Done $c $v[0]
}

# Overgrowth: radial leaf cluster
$c = NewCanvas; $g = $c[1]; $rng = New-Object System.Random(7)
SoftShadow $g 14 16 38 36
for ($i = 0; $i -lt 14; $i++) {
    $ang = $i * 0.45 + $rng.NextDouble() * 0.3; $len = 12 + $rng.Next(14)
    $st = $g.Save(); $g.TranslateTransform(32, 32); $g.RotateTransform([float]($ang * 57.3))
    $shade = 60 + $rng.Next(70)
    $g.FillEllipse((Br (A 255 (20 + $shade / 6) $shade (40 + $shade / 4))), 2, -4, $len, 8)
    $g.DrawLine((Pn (A 160 10 40 20) 1), 2, 0, $len, 0)
    $g.Restore($st)
}
$g.FillEllipse((Br (A 255 40 30 20)), 28, 28, 8, 8)
foreach ($p in @(@(40,20),@(22,40),@(44,42))) { $g.FillEllipse((Br (A 255 255 120 200)), $p[0], $p[1], 4, 4) }
Done $c "Decor_Plant"

# Puddle
$c = NewCanvas; $g = $c[1]
for ($i = 0; $i -lt 6; $i++) { $g.FillEllipse((Br (A 28 40 120 160)), 10 + $i, 18 + $i, 44 - 2 * $i, 28 - 2 * $i) }
$g.FillEllipse((Br (A 60 120 200 230)), 22, 26, 14, 6)
Done $c "Decor_Puddle"

# Debris pile
$c = NewCanvas; $g = $c[1]; $rng = New-Object System.Random(21)
SoftShadow $g 16 22 34 24
for ($i = 0; $i -lt 9; $i++) {
    $x = 18 + $rng.Next(26); $y = 18 + $rng.Next(26); $s = 5 + $rng.Next(8); $v = 55 + $rng.Next(60)
    $pts = @((New-Object System.Drawing.Point($x, $y)), (New-Object System.Drawing.Point(($x + $s), ($y + $rng.Next(3, 6)))), (New-Object System.Drawing.Point(($x + $rng.Next(2, 6)), ($y + $s))))
    $g.FillPolygon((Br (A 255 $v ($v + 8) ($v + 20))), $pts)
    $g.DrawPolygon((Pn (A 200 15 18 24) 1), $pts)
}
$g.DrawLine((Pn (A 255 80 92 110) 3), 14, 44, 46, 36)
Done $c "Decor_Debris"

# Broken drone
$c = NewCanvas; $g = $c[1]
SoftShadow $g 14 18 36 36
$g.DrawLine((Pn (A 255 50 58 70) 3), 20, 24, 8, 16); $g.DrawLine((Pn (A 255 50 58 70) 3), 44, 40, 56, 50)
$g.FillEllipse((Br (A 255 52 60 74)), 14, 14, 36, 36)
$g.DrawEllipse((Pn (A 255 24 28 36) 2), 14, 14, 36, 36)
$g.FillEllipse((Br (A 255 34 40 50)), 22, 22, 20, 20)
$g.FillEllipse((Br (A 255 120 70 20)), 28, 28, 8, 8)
$g.DrawLine((Pn (A 255 12 14 20) 2), 18, 20, 30, 34); $g.DrawLine((Pn (A 255 12 14 20) 2), 30, 34, 26, 46)
Done $c "Decor_BrokenDrone"
Write-Host "Prop sprites generated in $dir"
