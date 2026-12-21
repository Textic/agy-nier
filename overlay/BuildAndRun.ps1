param(
    [switch]$Restart,
    [switch]$StopOnly
)
$ErrorActionPreference = 'Stop'

$overlayDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$csPath     = Join-Path $overlayDir 'UnitA2Overlay.cs'
$sprites    = Join-Path $overlayDir 'sprites_pack.json'
$binDir     = Join-Path $env:LOCALAPPDATA 'agy-nier'
$exePath    = Join-Path $binDir 'UnitA2Overlay.exe'

if ($StopOnly) {
    Get-Process -Name 'UnitA2Overlay' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    exit 0
}

if (-not (Test-Path $binDir)) { New-Item -ItemType Directory -Path $binDir -Force | Out-Null }

# Recompile only if exe is missing or source was updated
$needsBuild = -not (Test-Path $exePath)
if (-not $needsBuild) {
    if ((Get-Item $csPath).LastWriteTimeUtc -gt (Get-Item $exePath).LastWriteTimeUtc) {
        $needsBuild = $true
    }
}

if ($needsBuild) {
    Get-Process -Name 'UnitA2Overlay' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    Start-Sleep -Milliseconds 150
    $csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (-not (Test-Path $csc)) { $csc = 'C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe' }
    if (-not (Test-Path $csc)) { throw '.NET Framework C# compiler (csc.exe) not found.' }

    $out = & $csc /nologo /target:winexe /optimize+ /platform:x64 `
        /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll `
        "/out:$exePath" $csPath 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to compile UnitA2Overlay.exe:`n$($out -join "`n")"
    }
}

$argList = @('--sprites', $sprites)
if ($Restart) { $argList += '--restart' }

Start-Process -FilePath $exePath -ArgumentList $argList -WorkingDirectory $overlayDir
