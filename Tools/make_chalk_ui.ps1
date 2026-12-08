# Dessine les sprites "craie" (apprentissage sur le tapis) et les éléments d'interface (carte tapis, queue, bille, touche).
# Lancer : powershell -ExecutionPolicy Bypass -File Tools/make_chalk_ui.ps1
$root = Split-Path $PSScriptRoot -Parent
$craie = Join-Path $root 'Assets\Image\Craie'
$ui = Join-Path $root 'Assets\Image\UI'
New-Item -ItemType Directory -Force $craie, $ui | Out-Null

Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

public static class Chalk
{
    static Random rnd = new Random(7);

    public static Bitmap Make(int w, int h) { return new Bitmap(w, h, PixelFormat.Format32bppArgb); }

    public static Graphics G(Bitmap b)
    {
        Graphics g = Graphics.FromImage(b);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);
        return g;
    }

    // Trait de craie : plusieurs passages légèrement décalés.
    public static void Stroke(Graphics g, PointF[] pts, float width, bool curve, float[] dash)
    {
        for (int i = 0; i < 3; i++)
        {
            using (Pen p = new Pen(Color.FromArgb(150, 255, 255, 255), width * (1f - i * 0.18f)))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                if (dash != null) { p.DashPattern = dash; p.DashCap = DashCap.Round; }
                PointF[] j = new PointF[pts.Length];
                for (int k = 0; k < pts.Length; k++) j[k] = new PointF(pts[k].X + (float)(rnd.NextDouble() - 0.5) * width * 0.25f, pts[k].Y + (float)(rnd.NextDouble() - 0.5) * width * 0.25f);
                if (curve) g.DrawCurve(p, j, 0.5f); else g.DrawLines(p, j);
            }
        }
    }

    // Grain de craie : trous aléatoires et stries dans l'alpha.
    public static void Grain(Bitmap b, float strength)
    {
        Rectangle r = new Rectangle(0, 0, b.Width, b.Height);
        BitmapData d = b.LockBits(r, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        int n = d.Stride * b.Height;
        byte[] px = new byte[n];
        System.Runtime.InteropServices.Marshal.Copy(d.Scan0, px, 0, n);
        for (int y = 0; y < b.Height; y++)
            for (int x = 0; x < b.Width; x++)
            {
                int i = y * d.Stride + x * 4;
                if (px[i + 3] == 0) continue;
                double streak = 0.5 + 0.5 * Math.Sin(x * 0.9 + y * 0.35 + Math.Sin(y * 0.07) * 3);
                double noise = rnd.NextDouble();
                double k = 1 - strength * (0.55 * noise + 0.45 * streak * noise);
                if (noise < 0.08 * strength) k = 0;
                px[i + 3] = (byte)Math.Max(0, Math.Min(255, px[i + 3] * k * 1.25));
            }
        System.Runtime.InteropServices.Marshal.Copy(px, 0, d.Scan0, n);
        b.UnlockBits(d);
    }

    public static GraphicsPath Rounded(RectangleF r, float rad)
    {
        GraphicsPath p = new GraphicsPath();
        p.AddArc(r.X, r.Y, rad * 2, rad * 2, 180, 90);
        p.AddArc(r.Right - rad * 2, r.Y, rad * 2, rad * 2, 270, 90);
        p.AddArc(r.Right - rad * 2, r.Bottom - rad * 2, rad * 2, rad * 2, 0, 90);
        p.AddArc(r.X, r.Bottom - rad * 2, rad * 2, rad * 2, 90, 90);
        p.CloseFigure();
        return p;
    }
}
'@ -ErrorAction Stop

function P($x, $y) { New-Object Drawing.PointF $x, $y }
function Save-Png($bmp, $path) { $bmp.Save($path, [Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose() }

# Flèche vers la droite.
$b = [Chalk]::Make(512, 256); $g = [Chalk]::G($b)
[Chalk]::Stroke($g, @((P 40 128), (P 300 122), (P 450 128)), 34, $true, $null)
[Chalk]::Stroke($g, @((P 340 40), (P 455 128), (P 340 216)), 34, $false, $null)
[Chalk]::Grain($b, 0.55); Save-Png $b "$craie\fleche.png"

# Cercle tracé à la main (les bouts se chevauchent).
$b = [Chalk]::Make(512, 512); $g = [Chalk]::G($b)
$pts = for ($a = -0.3; $a -le 6.65; $a += 0.35) { $r = 215 + 10 * [math]::Sin($a * 2); P (256 + $r * [math]::Cos($a)) (256 + $r * 0.97 * [math]::Sin($a)) }
[Chalk]::Stroke($g, $pts, 26, $true, $null)
[Chalk]::Grain($b, 0.55); Save-Png $b "$craie\cercle.png"

# Croix.
$b = [Chalk]::Make(512, 512); $g = [Chalk]::G($b)
[Chalk]::Stroke($g, @((P 80 90), (P 260 250), (P 430 420)), 34, $true, $null)
[Chalk]::Stroke($g, @((P 430 85), (P 250 260), (P 85 425)), 34, $true, $null)
[Chalk]::Grain($b, 0.55); Save-Png $b "$craie\croix.png"

# Touche de clavier (cadre, découpé en 9 dans Unity).
$b = [Chalk]::Make(256, 256); $g = [Chalk]::G($b)
$pen = New-Object Drawing.Pen ([Drawing.Color]::FromArgb(235, 255, 255, 255)), 14
$g.DrawPath($pen, [Chalk]::Rounded((New-Object Drawing.RectangleF 14, 14, 228, 228), 52))
[Chalk]::Grain($b, 0.35); Save-Png $b "$craie\touche.png"

# Chemin en pointillés du départ : 14 px par mètre, x de -6 à 6 m, z de 0 à 140 m (haut de l'image = loin).
$ppm = 14
$b = [Chalk]::Make(12 * $ppm, 140 * $ppm); $g = [Chalk]::G($b)
$path = @(@(0, 8), @(2.5, 30), @(4.6, 48), @(5, 68), @(1, 86), @(-4.6, 100), @(-5, 116), @(-1, 132), @(0, 139)) | % { P (($_[0] + 6) * $ppm) ((140 - $_[1]) * $ppm) }
[Chalk]::Stroke($g, $path, 7, $true, [single[]](2.2, 1.6))
[Chalk]::Grain($b, 0.4); Save-Png $b "$craie\chemin.png"

# Carte "tapis" avec bord en bois (découpée en 9 dans Unity, bord de 64 px).
$b = [Chalk]::Make(512, 512); $g = [Chalk]::G($b)
$outer = [Chalk]::Rounded((New-Object Drawing.RectangleF 4, 4, 504, 504), 60)
$g.FillPath((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 0x8A, 0x4B, 0x2A))), $outer)
$g.DrawPath((New-Object Drawing.Pen ([Drawing.Color]::FromArgb(255, 0x5A, 0x2E, 0x18)), 6), $outer)
$inner = [Chalk]::Rounded((New-Object Drawing.RectangleF 34, 34, 444, 444), 34)
$g.FillPath((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 0x0F, 0x5A, 0x3A))), $inner)
$g.DrawPath((New-Object Drawing.Pen ([Drawing.Color]::FromArgb(255, 0x0A, 0x3F, 0x29)), 5), $inner)
foreach ($d in @(@(19, 19), @(493, 19), @(19, 493), @(493, 493))) { $g.FillEllipse((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 0xF3, 0xEA, 0xD3))), $d[0] - 6, $d[1] - 6, 12, 12) }
$b.Save("$ui\carte.png", [Drawing.Imaging.ImageFormat]::Png); $b.Dispose()

# Queue de billard verticale (fond bois) et sa version pleine (craie bleue) pour la jauge de boost.
function Cue($fill, $tip, $file) {
    $b = [Chalk]::Make(128, 640); $g = [Chalk]::G($b)
    $shape = New-Object Drawing.Drawing2D.GraphicsPath
    $shape.AddPolygon(@((P 44 40), (P 84 40), (P 106 620), (P 22 620)))
    $g.FillPath((New-Object Drawing.SolidBrush $fill), $shape)
    $g.FillRectangle((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 0xF3, 0xEA, 0xD3))), 44, 40, 40, 34)
    $g.FillEllipse((New-Object Drawing.SolidBrush $tip), 44, 18, 40, 34)
    $g.DrawPath((New-Object Drawing.Pen ([Drawing.Color]::FromArgb(255, 0x2A, 0x16, 0x0C)), 4), $shape)
    $b.Save("$ui\$file", [Drawing.Imaging.ImageFormat]::Png); $b.Dispose()
}
Cue ([Drawing.Color]::FromArgb(255, 0x5A, 0x2E, 0x18)) ([Drawing.Color]::FromArgb(255, 0x3A, 0x55, 0x66)) 'queue_vide.png'
Cue ([Drawing.Color]::FromArgb(255, 0x8F, 0xD8, 0xFF)) ([Drawing.Color]::FromArgb(255, 0x2F, 0x8F, 0xD0)) 'queue_pleine.png'

# Boule blanche (icône des sauts).
$b = [Chalk]::Make(128, 128); $g = [Chalk]::G($b)
$g.FillEllipse((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 0xF3, 0xEA, 0xD3))), 8, 8, 112, 112)
$g.FillEllipse((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 0xFF, 0xFF, 0xFF))), 30, 24, 34, 26)
$g.DrawEllipse((New-Object Drawing.Pen ([Drawing.Color]::FromArgb(255, 0x2A, 0x16, 0x0C)), 6), 8, 8, 112, 112)
$b.Save("$ui\bille.png", [Drawing.Imaging.ImageFormat]::Png); $b.Dispose()
'CHALK_DONE'
