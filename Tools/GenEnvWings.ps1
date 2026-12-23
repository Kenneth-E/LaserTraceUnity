# Generates batch 3 art: per-wing floor pattern overlays (seamless 64x64), void blueprint grid, door frame post + lamp, set-piece props.
# Re-run:  powershell -ExecutionPolicy Bypass -File Tools\GenEnvWings.ps1   (deterministic)
Add-Type -AssemblyName System.Drawing
$dir = Join-Path (Split-Path $PSScriptRoot -Parent) "Assets\Art\Sprites"
function A([int]$a, [int]$r, [int]$g, [int]$b) { [System.Drawing.Color]::FromArgb($a, $r, $g, $b) }
function Br($c) { New-Object System.Drawing.SolidBrush($c) }
function Pn($c, $w) { New-Object System.Drawing.Pen($c, $w) }
function Canvas($w, $h, $aa) {
    $b = New-Object System.Drawing.Bitmap($w, $h, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($b)
    if ($aa) { $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias } else { $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None }
    return @($b, $g)
}
function Done($c, $name) { $c[1].Dispose(); $c[0].Save("$dir\$name.png", [System.Drawing.Imaging.ImageFormat]::Png); $c[0].Dispose() }
# Draw a block 9 times with +-64 offsets so the tile is seamless
function Wrap($g, [scriptblock]$draw) {
    foreach ($dx in @(-64, 0, 64)) { foreach ($dy in @(-64, 0, 64)) { $g.ResetTransform(); $g.TranslateTransform($dx, $dy); & $draw } }
    $g.ResetTransform()
}

# ---- Mirror hall: polished diagonal tiles
$c = Canvas 64 64 $false; $g = $c[1]
Wrap $g {
    $g.DrawLine((Pn (A 34 200 235 255) 1), 0, 0, 64, 64); $g.DrawLine((Pn (A 34 200 235 255) 1), 64, 0, 0, 64)
    $g.DrawLine((Pn (A 16 255 255 255) 1), 0, 32, 32, 0); $g.DrawLine((Pn (A 16 255 255 255) 1), 32, 64, 64, 32)
    $g.FillPolygon((Br (A 14 220 245 255)), @((New-Object System.Drawing.Point(32, 14)), (New-Object System.Drawing.Point(50, 32)), (New-Object System.Drawing.Point(32, 50)), (New-Object System.Drawing.Point(14, 32))))
}
Done $c "Env_FloorPat_Mirror"

# ---- Relay: circuit traces
$c = Canvas 64 64 $false; $g = $c[1]
Wrap $g {
    $p = Pn (A 70 255 100 205) 2
    $g.DrawLines($p, @((New-Object System.Drawing.Point(0, 16)), (New-Object System.Drawing.Point(18, 16)), (New-Object System.Drawing.Point(26, 24)), (New-Object System.Drawing.Point(46, 24)), (New-Object System.Drawing.Point(54, 16)), (New-Object System.Drawing.Point(64, 16))))
    $g.DrawLines($p, @((New-Object System.Drawing.Point(40, 0)), (New-Object System.Drawing.Point(40, 36)), (New-Object System.Drawing.Point(32, 44)), (New-Object System.Drawing.Point(32, 52)), (New-Object System.Drawing.Point(40, 60)), (New-Object System.Drawing.Point(40, 64))))
    $g.FillRectangle((Br (A 120 255 140 220)), 24, 22, 5, 5); $g.FillRectangle((Br (A 120 255 140 220)), 30, 50, 5, 5); $g.FillRectangle((Br (A 90 255 140 220)), 6, 44, 4, 4)
}
Done $c "Env_FloorPat_Relay"

# ---- Clockwork: brass trim + gear
$c = Canvas 64 64 $true; $g = $c[1]
Wrap $g {
    $g.DrawLine((Pn (A 70 235 175 70) 2), 0, 0, 64, 0); $g.DrawLine((Pn (A 70 235 175 70) 2), 0, 0, 0, 64)
    $g.DrawEllipse((Pn (A 46 235 175 70) 2), 20, 20, 24, 24)
    $g.DrawEllipse((Pn (A 40 235 175 70) 1), 28, 28, 8, 8)
    for ($i = 0; $i -lt 8; $i++) { $a = $i * 0.7854; $g.DrawLine((Pn (A 46 235 175 70) 3), [float](32 + [Math]::Cos($a) * 12), [float](32 + [Math]::Sin($a) * 12), [float](32 + [Math]::Cos($a) * 16), [float](32 + [Math]::Sin($a) * 16)) }
}
Done $c "Env_FloorPat_Clockwork"

# ---- Tower: glassy prism facets
$c = Canvas 64 64 $true; $g = $c[1]
Wrap $g {
    $g.FillPolygon((Br (A 16 200 255 245)), @((New-Object System.Drawing.Point(0, 0)), (New-Object System.Drawing.Point(64, 0)), (New-Object System.Drawing.Point(64, 64))))
    $g.DrawLine((Pn (A 40 150 255 240) 1), 0, 0, 64, 64); $g.DrawLine((Pn (A 28 150 255 240) 1), 0, 0, 64, 0); $g.DrawLine((Pn (A 28 150 255 240) 1), 0, 0, 0, 64)
    $g.DrawLine((Pn (A 18 255 255 255) 1), 0, 32, 32, 64); $g.DrawLine((Pn (A 18 255 255 255) 1), 32, 0, 64, 32)
}
Done $c "Env_FloorPat_Tower"

# ---- Vault: dark violet plating
$c = Canvas 64 64 $false; $g = $c[1]
$g.FillRectangle((Br (A 70 55 25 105)), 0, 0, 64, 64)
Wrap $g {
    $g.DrawLine((Pn (A 130 8 4 22) 2), 0, 0, 64, 0); $g.DrawLine((Pn (A 130 8 4 22) 2), 0, 0, 0, 64)
    $g.DrawLine((Pn (A 44 190 140 255) 1), 2, 2, 62, 2); $g.DrawLine((Pn (A 44 190 140 255) 1), 2, 2, 2, 62)
    $g.FillRectangle((Br (A 110 190 150 255)), 5, 5, 2, 2); $g.FillRectangle((Br (A 110 190 150 255)), 57, 57, 2, 2)
}
Done $c "Env_FloorPat_Vault"

# ---- Gallery: warm wood planks with brass seam
$c = Canvas 64 64 $false; $g = $c[1]
$joints = @(20, 52, 36, 4)
for ($r = 0; $r -lt 4; $r++) {
    $g.FillRectangle((Br (A (30 + 12 * ($r % 2)) 170 110 55)), 0, $r * 16, 64, 16)
    $g.DrawLine((Pn (A 90 30 15 5) 1), 0, $r * 16, 64, $r * 16)
    $g.DrawLine((Pn (A 80 30 15 5) 1), $joints[$r], $r * 16, $joints[$r], $r * 16 + 15)
}
$g.DrawLine((Pn (A 90 225 175 75) 1), 0, 32, 64, 32)
Done $c "Env_FloorPat_Gallery"

# ---- Annex: dashed green guide marks
$c = Canvas 64 64 $false; $g = $c[1]
Wrap $g {
    for ($i = 0; $i -lt 64; $i += 16) { $g.DrawLine((Pn (A 46 130 255 150) 1), $i, 0, $i + 7, 0); $g.DrawLine((Pn (A 46 130 255 150) 1), 0, $i, 0, $i + 7) }
    $g.DrawLine((Pn (A 60 130 255 150) 1), 30, 32, 34, 32); $g.DrawLine((Pn (A 60 130 255 150) 1), 32, 30, 32, 34)
}
Done $c "Env_FloorPat_Annex"

# ---- Void blueprint grid 256x256 (tile = 2.56 units)
$c = Canvas 256 256 $false; $g = $c[1]
foreach ($i in @(64, 128, 192)) { $g.DrawLine((Pn (A 30 90 170 210) 1), $i, 0, $i, 255); $g.DrawLine((Pn (A 30 90 170 210) 1), 0, $i, 255, $i) }
$g.DrawLine((Pn (A 60 90 170 210) 1), 0, 0, 255, 0); $g.DrawLine((Pn (A 60 90 170 210) 1), 0, 0, 0, 255)
foreach ($p in @(@(0,0),@(128,128))) { $g.DrawLine((Pn (A 110 120 200 235) 1), $p[0] - 4, $p[1], $p[0] + 4, $p[1]); $g.DrawLine((Pn (A 110 120 200 235) 1), $p[0], $p[1] - 4, $p[0], $p[1] + 4) }
Done $c "Env_VoidGrid"

# ---- Door post 32x32 (steel frame post, no lamp) and lamp glow 16x16
$c = Canvas 32 32 $false; $g = $c[1]
$g.Clear((A 255 36 42 54))
$g.FillRectangle((Br (A 255 96 108 128)), 0, 0, 32, 4); $g.FillRectangle((Br (A 255 20 23 30)), 0, 28, 32, 4)
$g.DrawRectangle((Pn (A 255 14 17 22) 2), 1, 1, 30, 30)
$g.FillRectangle((Br (A 255 214 160 40)), 3, 12, 26, 2); $g.FillRectangle((Br (A 255 214 160 40)), 3, 18, 26, 2)
Done $c "Decor_DoorPost"
$c = Canvas 16 16 $true; $g = $c[1]
for ($i = 7; $i -ge 0; $i--) { $g.FillEllipse((Br (A (30 + (7 - $i) * 28) 255 190 70)), 8 - $i - 0.5, 8 - $i - 0.5, 2 * $i + 1, 2 * $i + 1) }
$g.FillEllipse((Br (A 255 255 245 200)), 6, 6, 4, 4)
Done $c "Decor_DoorLamp"

# ---- Set pieces (64x64): console, cable spool, fallen shelf, broken lamp. "Back" is the top edge.
function Shadow($g, $x, $y, $w, $h) { for ($i = 4; $i -ge 0; $i--) { $g.FillEllipse((Br (A (16 + 8 * (4 - $i)) 0 0 6)), $x - $i, $y - $i, $w + 2 * $i, $h + 2 * $i) } }
$c = Canvas 64 64 $true; $g = $c[1]
Shadow $g 8 12 48 44
$g.FillRectangle((Br (A 255 50 58 72)), 6, 6, 52, 42); $g.DrawRectangle((Pn (A 255 20 24 32) 2), 6, 6, 52, 42)
$g.FillRectangle((Br (A 255 12 16 24)), 12, 10, 40, 18); $g.DrawRectangle((Pn (A 255 60 90 110) 1), 12, 10, 40, 18)
$g.DrawLine((Pn (A 200 40 190 215) 1), 16, 14, 30, 22); $g.DrawLine((Pn (A 200 40 190 215) 1), 30, 22, 28, 26)
$g.FillRectangle((Br (A 255 74 86 104)), 10, 32, 44, 12)
for ($i = 0; $i -lt 6; $i++) { $g.FillRectangle((Br (A 255 30 36 46)), 13 + $i * 7, 35, 5, 3); $g.FillRectangle((Br (A 255 30 36 46)), 13 + $i * 7, 40, 5, 3) }
$g.FillRectangle((Br (A 255 200 70 40)), 48, 12, 3, 3)
Done $c "Decor_Console"

$c = Canvas 64 64 $true; $g = $c[1]
Shadow $g 8 10 48 48
$g.FillEllipse((Br (A 255 110 78 44)), 8, 8, 48, 48); $g.DrawEllipse((Pn (A 255 40 26 14) 2), 8, 8, 48, 48)
for ($r = 22; $r -ge 8; $r -= 3) { $g.DrawEllipse((Pn (A 255 40 52 70) 2), 32 - $r, 32 - $r, 2 * $r, 2 * $r) }
$g.DrawEllipse((Pn (A 255 214 160 40) 1), 32 - 12, 32 - 12, 24, 24)
$g.FillEllipse((Br (A 255 20 20 26)), 28, 28, 8, 8)
$g.DrawBezier((Pn (A 255 40 52 70) 3), 52, 40, 60, 48, 58, 58, 46, 62)
Done $c "Decor_Spool"

$c = Canvas 64 64 $true; $g = $c[1]
Shadow $g 4 14 54 40
$st = $g.Save(); $g.TranslateTransform(32, 32); $g.RotateTransform(-14)
$g.FillRectangle((Br (A 255 82 70 58)), -26, -10, 52, 20); $g.DrawRectangle((Pn (A 255 28 22 16) 2), -26, -10, 52, 20)
for ($i = 0; $i -lt 4; $i++) { $g.DrawLine((Pn (A 255 40 32 24) 2), -26 + $i * 13, -10, -26 + $i * 13, 10) }
$g.DrawLine((Pn (A 255 140 150 165) 2), -26, 0, 26, 0)
$g.Restore($st)
$g.FillRectangle((Br (A 255 60 72 90)), 40, 44, 10, 8); $g.FillRectangle((Br (A 255 214 160 40)), 14, 46, 8, 6); $g.FillRectangle((Br (A 255 74 86 104)), 24, 50, 9, 7)
Done $c "Decor_Shelf"

$c = Canvas 64 64 $true; $g = $c[1]
Shadow $g 14 16 36 34
$g.FillEllipse((Br (A 255 54 62 76)), 20, 22, 24, 24); $g.DrawEllipse((Pn (A 255 22 26 34) 2), 20, 22, 24, 24)
$g.FillEllipse((Br (A 255 34 40 50)), 27, 29, 10, 10)
$g.DrawLine((Pn (A 255 120 130 146) 3), 32, 26, 14, 10)
$g.FillPolygon((Br (A 255 70 78 92)), @((New-Object System.Drawing.Point(8, 4)), (New-Object System.Drawing.Point(22, 6)), (New-Object System.Drawing.Point(16, 16)), (New-Object System.Drawing.Point(6, 12))))
$g.FillPolygon((Br (A 170 255 214 120)), @((New-Object System.Drawing.Point(42, 14)), (New-Object System.Drawing.Point(50, 18)), (New-Object System.Drawing.Point(44, 22))))
$g.FillPolygon((Br (A 150 255 214 120)), @((New-Object System.Drawing.Point(50, 38)), (New-Object System.Drawing.Point(56, 44)), (New-Object System.Drawing.Point(48, 46))))
Done $c "Decor_Lamp"
Write-Host "Wing art generated in $dir"
