$appData = [System.Environment]::GetFolderPath('ApplicationData')
$targetDir = Join-Path $appData "MediaPauseAlt"
if (!(Test-Path $targetDir)) {
    New-Item -ItemType Directory -Force -Path $targetDir
}
$targetExe = Join-Path $targetDir "MediaPauseAlt.exe"
Copy-Item "C:\Users\toml1\Desktop\Alex\MediaPauseAlt.exe" -Destination $targetExe -Force

$regPath = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"
Set-ItemProperty -Path $regPath -Name "MediaPauseAlt" -Value "`"$targetExe`""

Write-Host "Erfolgreich installiert nach $targetExe und Autostart eingerichtet!"
