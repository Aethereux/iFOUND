<#
  Rebuilds LostAndFoundDB.mdf / LostAndFoundDB_log.ldf from the .sql scripts
  using SQL Server LocalDB. Use this on a new device, or when the .mdf will
  not open (e.g. it was created by a newer LocalDB version).

  Usage (PowerShell, from this folder):
      .\Setup-Database.ps1            # creates the files if they do not exist
      .\Setup-Database.ps1 -Force     # backs up existing files, then rebuilds

  Close Visual Studio (or Server Explorer connections) first.
  If scripts are blocked: powershell -ExecutionPolicy Bypass -File .\Setup-Database.ps1
#>
param(
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data

$scriptDir  = Split-Path -Parent $MyInvocation.MyCommand.Path
$targetDir  = Join-Path (Split-Path -Parent $scriptDir) 'iFOUND'
$mdfPath    = Join-Path $targetDir 'LostAndFoundDB.mdf'
$ldfPath    = Join-Path $targetDir 'LostAndFoundDB_log.ldf'
$dbName     = 'LostAndFoundDB_Setup'
$sqlFiles   = @('01_Schema.sql', '02_SeedData.sql', '03_Views_Procedures_Triggers.sql')
$masterConn = 'Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True'

if (Test-Path $mdfPath) {
    if (-not $Force) {
        Write-Host "Database already exists: $mdfPath" -ForegroundColor Yellow
        Write-Host 'Run with -Force to back it up and rebuild it.'
        exit 0
    }
    $stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
    $backupDir = Join-Path $scriptDir "Backup_$stamp"
    New-Item -ItemType Directory -Path $backupDir | Out-Null
    Move-Item $mdfPath $backupDir
    if (Test-Path $ldfPath) { Move-Item $ldfPath $backupDir }
    Write-Host "Old files moved to $backupDir"
}

Write-Host 'Starting LocalDB (MSSQLLocalDB)...'
& sqllocaldb start MSSQLLocalDB | Out-Null

function Invoke-Sql([string]$connString, [string]$sql) {
    $conn = New-Object System.Data.SqlClient.SqlConnection $connString
    try {
        $conn.Open()
        $cmd = $conn.CreateCommand()
        $cmd.CommandTimeout = 120
        $cmd.CommandText = $sql
        [void]$cmd.ExecuteNonQuery()
    }
    finally {
        $conn.Close()
    }
}

# Drop a leftover setup database (from a failed earlier run)
Invoke-Sql $masterConn "IF DB_ID('$dbName') IS NOT NULL BEGIN ALTER DATABASE [$dbName] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$dbName]; END"

Write-Host "Creating $mdfPath"
Invoke-Sql $masterConn ("CREATE DATABASE [$dbName] ON (NAME = LostAndFoundDB, FILENAME = '$mdfPath') " +
                        "LOG ON (NAME = LostAndFoundDB_log, FILENAME = '$ldfPath');")

$dbConn = "Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=$dbName;Integrated Security=True"
try {
    foreach ($file in $sqlFiles) {
        Write-Host "Running $file"
        $text = [System.IO.File]::ReadAllText((Join-Path $scriptDir $file))
        $batches = [regex]::Split($text, '(?im)^\s*GO\s*$')
        foreach ($batch in $batches) {
            if ($batch.Trim().Length -gt 0) { Invoke-Sql $dbConn $batch }
        }
    }
}
finally {
    # Detach so the .mdf can be attached by the app via AttachDbFilename
    [System.Data.SqlClient.SqlConnection]::ClearAllPools()
    Invoke-Sql $masterConn "ALTER DATABASE [$dbName] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; EXEC sp_detach_db '$dbName';"
}

Write-Host 'Done. Database files:' -ForegroundColor Green
Get-Item $mdfPath, $ldfPath | Select-Object Name, Length | Format-Table -AutoSize
