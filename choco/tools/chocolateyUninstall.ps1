$ErrorActionPreference = 'Stop'

$shortcutPath = Join-Path ([Environment]::GetFolderPath('CommonPrograms')) 'WinFrost.lnk'
if (Test-Path $shortcutPath) {
  Remove-Item -Path $shortcutPath -Force
}