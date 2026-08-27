$appData = [System.Environment]::GetFolderPath('ApplicationData')
$targetDir = Join-Path $appData "MouseHotkeyManager"
if (!(Test-Path $targetDir)) {
    New-Item -ItemType Directory -Force -Path $targetDir
}
$targetExe = Join-Path $targetDir "MouseHotkeyManager.exe"
Copy-Item "C:\Users\toml1\Desktop\Alex\MouseHotkeyManager.exe" -Destination $targetExe -Force

$regPath = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"
Set-ItemProperty -Path $regPath -Name "MouseHotkeyManager" -Value "`"$targetExe`""

# Clean up old legacy registry key if present
Remove-ItemProperty -Path $regPath -Name "MediaPauseAlt" -ErrorAction SilentlyContinue

Write-Host "Successfully installed to $targetExe and configured Windows Autostart!"
