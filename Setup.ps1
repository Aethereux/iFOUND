<#
  One-time setup on a new PC (no admin rights needed):
    1. Installs the Rubik and Nunito Sans fonts for the current Windows user,
       so the Visual Studio designer shows the screens with the right fonts.
    2. Builds iFOUND\LostAndFoundDB.mdf from the .sql scripts (skipped if it already exists).

  Usage (PowerShell, from this folder):
      .\Setup.ps1
      .\Setup.ps1 -RebuildDatabase     # back up the database and build it again from the scripts
  If scripts are blocked: powershell -ExecutionPolicy Bypass -File .\Setup.ps1
  Restart Visual Studio afterwards if it was open.
#>
param(
    [switch]$RebuildDatabase
)

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host 'Installing fonts for this Windows user...'
Add-Type -Namespace Win32 -Name Gdi -MemberDefinition '[DllImport("gdi32.dll", CharSet = CharSet.Unicode)] public static extern int AddFontResource(string file);'
$fontDir = Join-Path $env:LOCALAPPDATA 'Microsoft\Windows\Fonts'
New-Item -ItemType Directory -Force -Path $fontDir | Out-Null
$regPath = 'HKCU:\Software\Microsoft\Windows NT\CurrentVersion\Fonts'
if (-not (Test-Path $regPath)) { New-Item -Path $regPath -Force | Out-Null }

foreach ($file in 'Rubik.ttf', 'NunitoSans-Regular.ttf', 'NunitoSans-SemiBold.ttf', 'NunitoSans-Bold.ttf') {
    $source = Join-Path $here "iFOUND\Fonts\$file"
    $target = Join-Path $fontDir $file
    if (-not (Test-Path $target)) { Copy-Item $source $target }
    Set-ItemProperty -Path $regPath -Name ([IO.Path]::GetFileNameWithoutExtension($file) + ' (TrueType)') -Value $target
    [void][Win32.Gdi]::AddFontResource($target)
    Write-Host "  $file"
}

Write-Host ''
if ($RebuildDatabase) {
    & (Join-Path $here 'Database\Setup-Database.ps1') -Force
} else {
    & (Join-Path $here 'Database\Setup-Database.ps1')
}

Write-Host ''
Write-Host 'Setup finished. Open iFOUND.sln in Visual Studio and press F5.' -ForegroundColor Green
Write-Host 'Every sample account uses the password ChangeMe123 (it asks for a new one on first login).'
