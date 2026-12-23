# Builds the Bloatynosy self-contained launcher (Bloatynosy.exe) using the
# C# compiler that ships inside Windows — no SDK or downloads required.
#
# Usage:  powershell -ExecutionPolicy Bypass -File .\build-launcher.ps1
# Output: Bloatynosy.exe next to this script. Place it in the package root:
#
#   <package>\
#     Bloatynosy.exe        <- the launcher built by this script
#     Dependencies\
#       windowsdesktop-runtime-11.0.1-win-x64.exe   (from Microsoft)
#       DOTNET-LIBRARY-LICENSE.txt                  (its license terms)
#     App\
#       Bloatynosy.exe      <- the real application, unmodified
#       ... (all of the app's files, original names)

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc  = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "csc.exe not found at $csc" }

$outExe = Join-Path $here 'Bloatynosy.exe'
$srcCs  = Join-Path $here 'Launcher.cs'

# Borrow the real app's icon if the App folder is present
$iconArgs = @()
$realExe = Join-Path (Join-Path (Split-Path -Parent $here) 'App') 'Bloatynosy.exe'
if (Test-Path $realExe) {
    Add-Type -AssemblyName System.Drawing
    $icoPath = Join-Path $here 'Bloatynosy.ico'
    $icon = [System.Drawing.Icon]::ExtractAssociatedIcon($realExe)
    $fs = [System.IO.File]::Create($icoPath)
    $icon.Save($fs)
    $fs.Close()
    $iconArgs = @("/win32icon:$icoPath")
    Write-Output 'icon borrowed from the real app'
}

& $csc /nologo /target:winexe $iconArgs "/out:$outExe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll $srcCs
if ($LASTEXITCODE -ne 0) { throw "csc failed with $LASTEXITCODE" }
Write-Output "launcher built: $outExe"
