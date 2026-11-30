$wc = New-Object Net.WebClient
$wc.Headers.Add("User-Agent", "Mozilla/5.0")

$urls = @{
    "Assistant.ttf" = "https://github.com/google/fonts/raw/main/ofl/assistant/Assistant%5Bwght%5D.ttf"
    "SecularOne.ttf" = "https://github.com/google/fonts/raw/main/ofl/secularone/SecularOne-Regular.ttf"
    "VarelaRound.ttf" = "https://github.com/google/fonts/raw/main/ofl/varelaround/VarelaRound-Regular.ttf"
}

foreach ($f in $urls.Keys) {
    try {
        $dest = "C:\Users\User\Desktop\SHAY APP\$f"
        $wc.DownloadFile($urls[$f], $dest)
        Write-Host "Downloaded $f ($((Get-Item $dest).Length) bytes)"
    } catch {
        Write-Host "Failed $f : $($_.Exception.Message)"
    }
}
