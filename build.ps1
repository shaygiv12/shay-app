# Build script for SHAY APP
$ErrorActionPreference = "Stop"

$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    $csc = "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
}

if (-not (Test-Path $csc)) {
    Write-Error "קומפיילר csc.exe של .NET Framework לא נמצא."
    exit 1
}

$sourceFile = Join-Path $PSScriptRoot "ShayInstaller.cs"
$manifestFile = Join-Path $PSScriptRoot "app.manifest"
$outputExe = Join-Path $PSScriptRoot "SHAY_APP.exe"
$tempExe = Join-Path $PSScriptRoot "SHAY_APP_TEMP.exe"
$wpfLib = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"
if (-not (Test-Path $wpfLib)) {
    $wpfLib = "C:\Windows\Microsoft.NET\Framework\v4.0.30319\WPF"
}

Write-Host "מקמפל את SHAY APP באמצעות $csc ..." -ForegroundColor Cyan

$arguments = @(
    "/target:winexe",
    "/optimize+",
    "/platform:anycpu",
    "/win32manifest:`"$manifestFile`"",
    "/lib:`"$wpfLib`"",
    "/out:`"$tempExe`"",
    "/reference:System.dll,System.Windows.Forms.dll,System.Drawing.dll,System.Core.dll,UIAutomationClient.dll,UIAutomationTypes.dll,WindowsBase.dll",
    "`"$sourceFile`""
)

$process = Start-Process -FilePath $csc -ArgumentList $arguments -NoNewWindow -Wait -PassThru

if ($process.ExitCode -eq 0 -and (Test-Path $tempExe)) {
    try {
        Move-Item -Force $tempExe $outputExe
        Write-Host "✅ הקומפילציה הצליחה בהצלחה! הקובץ נוצר בנתיב:" -ForegroundColor Green
        Write-Host "   $outputExe" -ForegroundColor Yellow
    } catch {
        Write-Host "⚠️ הקובץ SHAY_APP.exe פתוח כרגע. ברגע שתסגור אותו, הקובץ המעודכן יוחלף אוטומטית." -ForegroundColor Yellow
    }
} else {
    Write-Error "❌ הקומפילציה נכשלה עם קוד שגיאה: $($process.ExitCode)"
    exit 1
}
