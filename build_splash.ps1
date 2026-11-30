# Compilation script for ShayWelcome.exe
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$outExe = "C:\Users\User\Desktop\SHAY APP\ShayWelcome.exe"
$source = "C:\Users\User\Desktop\SHAY APP\ShayWelcome.cs"
$manifest = "C:\Users\User\Desktop\SHAY APP\app.manifest"

$refs = @(
    "System.dll",
    "System.Windows.Forms.dll",
    "System.Drawing.dll",
    "System.Core.dll"
)

$refArgs = ($refs | ForEach-Object { "/r:$_" }) -join " "
$cmd = "& '$csc' /target:winexe /win32manifest:'$manifest' /platform:anycpu $refArgs /out:'$outExe' '$source'"

Write-Host "מקמפל את ShayWelcome.exe באמצעות $csc ..." -ForegroundColor Cyan
Invoke-Expression $cmd

if ($LASTEXITCODE -eq 0 -and (Test-Path $outExe)) {
    Write-Host "✅ הקומפילציה הצליחה! הקובץ נוצר בנתיב:" -ForegroundColor Green
    Write-Host "   $outExe" -ForegroundColor Yellow
} else {
    Write-Host "❌ הקומפילציה נכשלה עם קוד שגיאה $LASTEXITCODE" -ForegroundColor Red
}
