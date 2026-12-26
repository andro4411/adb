[CmdletBinding()]
param([string]$BuildRoot = "D:\ADB-Browser-Build",[string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path)
$ErrorActionPreference = "Stop"
function Require-Path([string]$Path,[string]$Message) { if (-not (Test-Path $Path)) { throw $Message } }
$chromiumOut = Join-Path $BuildRoot "chromium\src\out\ADB"
$managerExe = Join-Path $RepositoryRoot "dist\manager\ADB-Browser-Manager.exe"
$stage = Join-Path $RepositoryRoot "dist\installer"
$browser = Join-Path $stage "Browser"
Require-Path (Join-Path $chromiumOut "chrome.exe") "Chromium has not been built. Run build-chromium.ps1 first."
Require-Path $managerExe "Manager has not been published. Run build-manager.ps1 first."
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force -Path $browser | Out-Null
Copy-Item $managerExe $stage
$exclude = @('.pdb','.lib','.exp','.ilk','.obj','.pch','.tlog','.rsp','.stamp','.ninja')
Get-ChildItem $chromiumOut -File | Where-Object {
  $ext = $_.Extension.ToLowerInvariant()
  $_.Name -notin @('args.gn','build.ninja','build.ninja.d') -and $ext -notin $exclude -and $_.Name -notlike '*.ninja_*'
} | Copy-Item -Destination $browser
foreach ($dir in @('locales','resources','swiftshader','MEIPreload')) {
  $source = Join-Path $chromiumOut $dir
  if (Test-Path $source) { Copy-Item $source $browser -Recurse -Force }
}
Require-Path (Join-Path $browser "chrome.exe") "Staging did not contain chrome.exe."
Require-Path (Join-Path $browser "chrome.dll") "Staging did not contain chrome.dll."
Require-Path (Join-Path $browser "resources.pak") "Staging did not contain resources.pak."
Require-Path (Join-Path $browser "locales") "Staging did not contain Chromium locales."
$bytes = (Get-ChildItem $stage -Recurse -File | Measure-Object -Property Length -Sum).Sum
Write-Host ("Installer staging ready: {0:N1} MB" -f ($bytes / 1MB))
