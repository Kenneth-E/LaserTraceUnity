# Generates facility decor sprites (batch 1): floor cracks/stains/grates/scuffs, wall shadow gradient, wall corner cap.
# Re-run:  powershell -ExecutionPolicy Bypass -File Tools\GenEnvDecor.ps1   (deterministic, fixed seeds)
Add-Type -AssemblyName System.Drawing
$dir = Join-Path (Split-Path $PSScriptRoot -Parent) "Assets\Art\Sprites"

function NewBmp($w, $h) { $b = New-Object System.Drawing.Bitmap($w, $h, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb); $b }
function Save($b, $name) { $b.Save("$dir\$name.png", [System.Drawing.Imaging.ImageFormat]::Png); $b.Dispose() }
function A([int]$a, [int]$r, [int]$g, [int]$bl) { [System.Drawing.Color]::FromArgb([Math]::Max(0, [Math]::Min(255, $a)), $r, $g, $bl) }

# ---- Env_ShadeEdge: 64x8, dark at x=0 fading to transparent at x=63 (used as soft inner shadow beside walls)
$b = NewBmp 64 8
for ($x = 0; $x -lt 64; $x++) {
    $t = 1.0 - ($x / 63.0)
    $a = [int](150 * $t * $t)
    for ($y = 0; $y -lt 8; $y++) { $b.SetPixel($x, $y, (A $a 4 6 12)) }
}
Save $b "Env_ShadeEdge"

# ---- Decor_WallCap: 32x32 steel post covering wall joints
$b = NewBmp 32 32
$g = [System.Drawing.Graphics]::FromImage($b)
$g.Clear((A 255 30 35 45))
$g.FillRectangle((New-Object System.Drawing.SolidBrush((A 255 90 102 122))), 0, 0, 32, 5)
$g.FillRectangle((New-Object System.Drawing.SolidBrush((A 255 20 23 30))), 0, 27, 32, 5)
$g.DrawRectangle((New-Object System.Drawing.Pen((A 255 14 17 22), 2)), 1, 1, 30, 30)
$g.FillRectangle((New-Object System.Drawing.SolidBrush((A 255 0 160 190))), 12, 12, 8, 8)
$g.FillRectangle((New-Object System.Drawing.SolidBrush((A 255 150 245 255))), 14, 14, 4, 4)
foreach ($p in @(@(4,8),@(26,8),@(4,22),@(26,22))) { $g.FillRectangle((New-Object System.Drawing.SolidBrush((A 255 130 145 165))), $p[0], $p[1], 2, 2) }
$g.Dispose()
Save $b "Decor_WallCap"

# ---- Cracks (two variants): dark jagged line with a faint light edge
function Crack($name, $seed) {
    $rng = New-Object System.Random($seed)
    $b = NewBmp 64 64
    $g = [System.Drawing.Graphics]::FromImage($b)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $dark = New-Object System.Drawing.Pen((A 190 8 10 16), 1.6)
    $lite = New-Object System.Drawing.Pen((A 70 150 170 195), 1)
    for ($branch = 0; $branch -lt 3; $branch++) {
        $x = if ($branch -eq 0) { 6 + $rng.Next(8) } else { 20 + $rng.Next(24) }
        $y = if ($branch -eq 0) { 6 + $rng.Next(8) } else { 20 + $rng.Next(24) }
        $ang = 0.6 + $rng.NextDouble() * 0.9; if ($branch -gt 0) { $ang += ($branch * 1.3) }
        $len = if ($branch -eq 0) { 9 } else { 4 }
        for ($i = 0; $i -lt $len; $i++) {
            $ang += ($rng.NextDouble() - 0.5) * 1.1
            $nx = $x + [Math]::Cos($ang) * (4 + $rng.Next(4)); $ny = $y + [Math]::Sin($ang) * (4 + $rng.Next(4))
            $g.DrawLine($lite, [float]($x + 1), [float]($y + 1), [float]($nx + 1), [float]($ny + 1))
            $g.DrawLine($dark, [float]$x, [float]$y, [float]$nx, [float]$ny)
            $x = $nx; $y = $ny
        }
    }
    $g.Dispose(); Save $b $name
}
Crack "Decor_FloorCrack_A" 11
Crack "Decor_FloorCrack_B" 29

# ---- Stains (two variants): soft noisy blotches (oil / damp)
function Stain($name, $seed, $r, $gg, $bb) {
    $rng = New-Object System.Random($seed)
    $b = NewBmp 64 64
    $blobs = @(); for ($i = 0; $i -lt 4; $i++) { $blobs += ,@((22 + $rng.Next(20)), (22 + $rng.Next(20)), (8 + $rng.Next(10))) }
    for ($x = 0; $x -lt 64; $x++) { for ($y = 0; $y -lt 64; $y++) {
        $v = 0.0
        foreach ($bl in $blobs) { $d = [Math]::Sqrt(($x - $bl[0]) * ($x - $bl[0]) + ($y - $bl[1]) * ($y - $bl[1])) / $bl[2]; if ($d -lt 1) { $v = [Math]::Max($v, 1 - $d) } }
        $v = [Math]::Min(1, $v * 1.6) * (0.75 + 0.25 * $rng.NextDouble())
        $b.SetPixel($x, $y, (A ([int](95 * $v)) $r $gg $bb))
    } }
    Save $b $name
}
Stain "Decor_FloorStain_A" 5 6 8 14
Stain "Decor_FloorStain_B" 17 18 40 30

# ---- Grate: 64x64 drain / floor grille
$b = NewBmp 64 64
$g = [System.Drawing.Graphics]::FromImage($b)
$g.FillRectangle((New-Object System.Drawing.SolidBrush((A 255 22 26 34))), 12, 12, 40, 40)
$g.DrawRectangle((New-Object System.Drawing.Pen((A 255 96 108 128), 2)), 12, 12, 40, 40)
for ($i = 0; $i -lt 6; $i++) { $g.FillRectangle((New-Object System.Drawing.SolidBrush((A 255 70 80 98))), 16, 16 + $i * 6, 32 + 0, 3) }
for ($i = 0; $i -lt 6; $i++) { $g.FillRectangle((New-Object System.Drawing.SolidBrush((A 255 6 8 12))), 16, 19 + $i * 6, 32, 3) }
$g.Dispose(); Save $b "Decor_FloorGrate"

# ---- Scuff: light worn patch
$rng = New-Object System.Random(41)
$b = NewBmp 64 64
for ($x = 0; $x -lt 64; $x++) { for ($y = 0; $y -lt 64; $y++) {
    $d = [Math]::Sqrt(($x - 32) * ($x - 32) / 1.0 + ($y - 32) * ($y - 32) * 2.2) / 26
    if ($d -lt 1) { $v = (1 - $d) * (0.4 + 0.6 * $rng.NextDouble()); $b.SetPixel($x, $y, (A ([int](34 * $v)) 190 205 225)) }
} }
Save $b "Decor_FloorScuff"
Write-Host "Env decor sprites generated in $dir"
