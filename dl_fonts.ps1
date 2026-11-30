$wc = New-Object Net.WebClient
$wc.Headers.Add("User-Agent", "Mozilla/5.0")

$heeboUrl = "https://github.com/google/fonts/raw/main/ofl/heebo/Heebo%5Bwght%5D.ttf"
$heeboDest = "C:\Users\User\Desktop\SHAY APP\Heebo.ttf"
$wc.DownloadFile($heeboUrl, $heeboDest)
Write-Host "Heebo downloaded: $((Get-Item $heeboDest).Length) bytes"

$rubikUrl = "https://github.com/google/fonts/raw/main/ofl/rubik/Rubik%5Bwght%5D.ttf"
$rubikDest = "C:\Users\User\Desktop\SHAY APP\Rubik.ttf"
$wc.DownloadFile($rubikUrl, $rubikDest)
Write-Host "Rubik downloaded: $((Get-Item $rubikDest).Length) bytes"
