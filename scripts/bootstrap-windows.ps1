[CmdletBinding()]
param([string]$BuildRoot = "D:\ADB-Browser-Build")
$ErrorActionPreference = "Stop"
function Stop-Build([string]$Text) { throw $Text }
if ($env:OS -ne "Windows_NT") { Stop-Build "Windows only." }
New-Item -ItemType Directory -Force -Path $BuildRoot | Out-Null
$root = (Resolve-Path $BuildRoot).Path
$drive = [System.IO.Path]::GetPathRoot($root).TrimEnd('\')
$disk = Get-CimInstance Win32_LogicalDisk -Filter "DeviceID='$drive'"
$free = [math]::Round($disk.FreeSpace / 1GB, 1)
if ($disk.FileSystem -ne "NTFS") { Stop-Build "The build volume must use NTFS." }
Write-Host "Free space on $drive : $free GB"
if ($free -lt 150) { Stop-Build "Need at least 150 GB free on an NTFS volume before fetching Chromium." }
if (-not (Get-Command git.exe -ErrorAction SilentlyContinue)) { Stop-Build "Install Git for Windows first: https://git-scm.com/download/win" }
$pf86 = [Environment]::GetEnvironmentVariable('ProgramFiles(x86)')
$vswhere = Join-Path $pf86 "Microsoft Visual Studio\Installer\vswhere.exe"
if (-not (Test-Path $vswhere)) { Stop-Build "Install Visual Studio 2026 with Desktop development with C++ and MFC/ATL." }
$vs = & $vswhere -latest -version "[18.0,19.0)" -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if (-not $vs) { Stop-Build "Visual Studio C++ toolchain not found." }
$sdk = (Get-ItemProperty "HKLM:\SOFTWARE\Microsoft\Windows Kits\Installed Roots" -ErrorAction SilentlyContinue).KitsRoot10
if (-not $sdk) { Stop-Build "Windows SDK not found." }
$depot = Join-Path $root "depot_tools"
if (-not (Test-Path (Join-Path $depot ".git"))) {
  if (Test-Path $depot) { Remove-Item $depot -Recurse -Force }
  git clone https://chromium.googlesource.com/chromium/tools/depot_tools.git $depot
  if ($LASTEXITCODE -ne 0) { Stop-Build "depot_tools clone failed." }
}
[Environment]::SetEnvironmentVariable("DEPOT_TOOLS_WIN_TOOLCHAIN","0","User")
$env:DEPOT_TOOLS_WIN_TOOLCHAIN = "0"
$env:PATH = "$depot;$env:PATH"
$cmdline = 'call "' + (Join-Path $depot "gclient.bat") + '"'
& $env:ComSpec /c $cmdline
if ($LASTEXITCODE -ne 0) { Stop-Build "depot_tools first-run initialization failed." }
Write-Host "Build prerequisites detected and depot_tools initialized."
