$ErrorActionPreference = 'Stop'

$toolsDir = Split-Path -Parent $MyInvocation.MyCommand.Definition

$packageArgs = @{
  packageName    = $env:ChocolateyPackageName
  unzipLocation  = $toolsDir
  url64bit       = '__ZIP_URL__'
  checksum64     = '__SHA256__'
  checksumType64 = 'sha256'
}

Install-ChocolateyZipPackage @packageArgs

$targetExe = Join-Path $toolsDir 'WinFrost.exe' # Match your exact exe filename
$programsFolder = [Environment]::GetFolderPath('CommonPrograms')
$shortcutPath = Join-Path $programsFolder 'WinFrost.lnk'

Install-ChocolateyShortcut `
  -ShortcutFilePath $shortcutPath `
  -TargetPath $targetExe `
  -WorkingDirectory $toolsDir `
  -IconLocation $targetExe `
  -Description 'WinFrost'