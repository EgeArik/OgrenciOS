# Uygulama ikonlarini uretir (bir kere calistirmak yeterli)
# Yuvarlak koseli renkli kare + ortada Windows'un "Segoe Fluent Icons" yazi tipinden beyaz bir sembol
Add-Type -AssemblyName System.Drawing

$klasor = Join-Path $PSScriptRoot "..\OgrenciOS\Resources"
New-Item -ItemType Directory -Force $klasor | Out-Null

# ad, renk, sembol (Segoe Fluent Icons kod noktasi)
$ikonlar = @(
    @("ikon_odevler",      "#E8590C", 0xE8A5),
    @("ikon_karne",        "#1C7ED6", 0xE8EF),
    @("ikon_dersprogrami", "#0CA678", 0xE787),
    @("ikon_pomodoro",     "#E03131", 0xE916),
    @("ikon_notdefteri",   "#F59F00", 0xE70B),
    @("ikon_oyunlar",      "#7048E8", 0xE7FC),
    @("ikon_ayarlar",      "#495057", 0xE713),
    @("ikon_supheli",      "#212529", 0xE7BA),
    @("ikon_cop",          "#868E96", 0xE74D),
    @("ikon_cop_dolu",     "#5C636A", 0xE74D),
    @("ikon_ogrencios",    "#1E2A44", 0xE7BE),
    @("ikon_baslat",       "#C2410C", 0xE7BE)
)

function Yuvarlak-Kare($x, $y, $boy, $yaricap) {
    $yol = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = $yaricap * 2
    $yol.AddArc($x, $y, $d, $d, 180, 90)
    $yol.AddArc($x + $boy - $d, $y, $d, $d, 270, 90)
    $yol.AddArc($x + $boy - $d, $y + $boy - $d, $d, $d, 0, 90)
    $yol.AddArc($x, $y + $boy - $d, $d, $d, 90, 90)
    $yol.CloseFigure()
    return $yol
}

foreach ($i in $ikonlar) {
    $resim = New-Object System.Drawing.Bitmap 64, 64
    $g = [System.Drawing.Graphics]::FromImage($resim)
    $g.SmoothingMode = "AntiAlias"
    $g.TextRenderingHint = "AntiAliasGridFit"

    $renk = [System.Drawing.ColorTranslator]::FromHtml($i[1])
    $firca = New-Object System.Drawing.SolidBrush $renk
    $g.FillPath($firca, (Yuvarlak-Kare 2 2 60 14))

    $font = New-Object System.Drawing.Font "Segoe Fluent Icons", 26
    $bicim = New-Object System.Drawing.StringFormat
    $bicim.Alignment = "Center"
    $bicim.LineAlignment = "Center"
    $sembol = [string][char]$i[2]
    $g.DrawString($sembol, $font, [System.Drawing.Brushes]::White, (New-Object System.Drawing.RectangleF 0, 2, 64, 64), $bicim)

    # dolu cop kutusunda kirmizi nokta
    if ($i[0] -eq "ikon_cop_dolu") {
        $g.FillEllipse([System.Drawing.Brushes]::OrangeRed, 44, 4, 16, 16)
    }

    $dosya = Join-Path $klasor ($i[0] + ".png")
    $resim.Save($dosya, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose()
    $resim.Dispose()
    Write-Host "olusturuldu: $dosya"
}
