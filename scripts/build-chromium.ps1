[CmdletBinding()]
param([string]$BuildRoot = "D:\ADB-Browser-Build",[int]$Jobs = 4,[switch]$Sync)
$ErrorActionPreference = "Stop"
$Version = "159.0.8154.112"
$Tag = "refs/tags/$Version"
$Expected = "320e043c27115e490236803d38a3bac84239eff5"
function Stop-Build([string]$Text) { throw $Text }
$depot = Join-Path $BuildRoot "depot_tools"
$src = Join-Path $BuildRoot "chromium\src"
if (-not (Test-Path (Join-Path $depot "gclient.bat"))) { Stop-Build "Run scripts\bootstrap-windows.ps1 first." }
$env:DEPOT_TOOLS_WIN_TOOLCHAIN = "0"; $env:PATH = "$depot;$env:PATH"
if (-not (Test-Path (Join-Path $src ".gclient"))) {
  New-Item -ItemType Directory -Force -Path (Split-Path $src) | Out-Null
  Push-Location (Split-Path $src)
  try { & (Join-Path $depot "fetch.bat") --nohooks chromium; if ($LASTEXITCODE -ne 0) { Stop-Build "Chromium fetch failed." } }
  finally { Pop-Location }
}
Push-Location $src
try {
  git fetch origin "refs/tags/$Version"
  if ($LASTEXITCODE -ne 0) { Stop-Build "Failed to fetch pinned Chromium tag refs/tags/$Version." }
  if ($LASTEXITCODE -ne 0) { Stop-Build "Failed to fetch pinned source tag." }
  git checkout --detach $Tag
  if ($LASTEXITCODE -ne 0) { Stop-Build "Failed to checkout pinned source tag." }
  $actual = (git rev-parse HEAD).Trim()
  if ($actual -ne $Expected) { Stop-Build "Source integrity check failed: expected $Expected, got $actual." }
  $repoRoot = Split-Path -Parent $PSScriptRoot
  if ($Sync -or -not (Test-Path "out\ADB\args.gn")) {
    & (Join-Path $depot "gclient.bat") sync --with_branch_heads --with_tags
    if ($LASTEXITCODE -ne 0) { Stop-Build "gclient sync failed." }
  }
  $brandSource = Join-Path $repoRoot "build\branding\BRANDING"
  if (-not (Test-Path $brandSource)) { Stop-Build "ADB branding file is missing: $brandSource" }
  Copy-Item -Force $brandSource (Join-Path $src "chrome\app\theme\chromium\BRANDING")
  $patches = @(
    @{ File = "0001-adb-browser-desktop-palette.patch"; Marker = "ADB Browser desktop palette"; Verify = "chrome\browser\ui\color\chrome_color_mixer.cc" },
    @{ File = "0002-adb-tabs-toolbar-menu.patch"; Marker = "ADB Browser menu surfaces"; Verify = "chrome\browser\ui\color\chrome_color_mixer.cc" },
    @{ File = "0003-adb-vector-icon-set.patch"; Marker = "kAdbBackIcon"; Verify = "chrome\browser\ui\views\toolbar\back_forward_button.cc" }
  )
  foreach ($entry in $patches) {
    $patchPath = Join-Path $repoRoot ("patches\chromium\" + $entry.File)
    if (-not (Test-Path $patchPath)) { Stop-Build "ADB Chromium UI patch is missing: $patchPath" }
    & git apply --check $patchPath 2>$null
    if ($LASTEXITCODE -eq 0) {
      & git apply $patchPath
      if ($LASTEXITCODE -ne 0) { Stop-Build "Failed to apply ADB Chromium UI patch: $($entry.File)" }
    } else {
      & git apply --reverse --check $patchPath 2>$null
      if ($LASTEXITCODE -ne 0) { Stop-Build "ADB Chromium UI patch does not apply cleanly to the pinned source: $($entry.File)" }
    }
    $patchedSource = Join-Path $src $entry.Verify
    if (-not (Select-String -Path $patchedSource -Pattern $entry.Marker -Quiet)) {
      Stop-Build "ADB Chromium UI patch verification failed: $($entry.File)"
    }
  }
  $iconBase64Path = Join-Path $repoRoot "build\branding\adb.ico.base64"
  $logoSvgPath = Join-Path $repoRoot "build\branding\adb-product-logo.svg"
  if (-not (Test-Path $iconBase64Path) -or -not (Test-Path $logoSvgPath)) {
    Stop-Build "ADB product icon source files are missing."
  }
  $iconBytes = [Convert]::FromBase64String((Get-Content -Raw $iconBase64Path).Trim())
  if ($iconBytes.Length -lt 22) { Stop-Build "ADB ICO header is truncated." }
  $iconDataSize = [BitConverter]::ToUInt32($iconBytes, 14)
  $iconDataOffset = [BitConverter]::ToUInt32($iconBytes, 18)
  $iconEnd = [int64]$iconDataOffset + [int64]$iconDataSize
  if ($iconDataOffset -lt 22 -or $iconEnd -gt $iconBytes.Length) {
    Stop-Build "ADB ICO image payload is invalid."
  }
  if ($iconEnd -lt $iconBytes.Length) {
    $iconBytes = $iconBytes[0..([int]$iconEnd - 1)]
  }
  $themeRoot = Join-Path $src "chrome\app\theme\chromium"
  $windowsIcon = Join-Path $themeRoot "win\chromium.ico"
  [System.IO.File]::WriteAllBytes($windowsIcon, $iconBytes)
  Copy-Item -Force $logoSvgPath (Join-Path $themeRoot "product_logo.svg")
  Add-Type -AssemblyName System.Drawing
  foreach ($size in @(16, 24, 48, 64, 128, 256)) {
    $icon = [System.Drawing.Icon]::new($windowsIcon, $size, $size)
    try {
      $bitmap = $icon.ToBitmap()
      try {
        $bitmap.Save((Join-Path $themeRoot ("product_logo_" + $size + ".png")), [System.Drawing.Imaging.ImageFormat]::Png)
      } finally { $bitmap.Dispose() }
    } finally { $icon.Dispose() }
  }
  if ((Get-Item $windowsIcon).Length -lt 256) { Stop-Build "ADB Windows icon resource is invalid." }

  $tabStyleSource = Join-Path $src "chrome\browser\ui\tabs\tab_style.cc"
  if ((Select-String -Path $tabStyleSource -Pattern "return 12;" -Quiet) -eq $false) {
    Stop-Build "ADB tab geometry patch verification failed."
  }
  $out = Join-Path $src "out\ADB"
  New-Item -ItemType Directory -Force -Path $out | Out-Null
  @('target_os="win"','target_cpu="x64"','is_debug=false','is_component_build=false','symbol_level=1','is_chrome_branded=false','enable_nacl=false') | Set-Content (Join-Path $out "args.gn") -Encoding utf8
  & (Join-Path $depot "gn.bat") gen $out
  if ($LASTEXITCODE -ne 0) { Stop-Build "GN generation failed." }
  & (Join-Path $depot "autoninja.bat") -C $out -j $Jobs chrome
  if ($LASTEXITCODE -ne 0) { Stop-Build "Chromium compilation failed." }
  $exe = Join-Path $out "chrome.exe"
  if (-not (Test-Path $exe)) { Stop-Build "Build finished without chrome.exe." }
  & $exe --version
  if ($LASTEXITCODE -ne 0) { Stop-Build "Built executable failed its version check." }
  Write-Host "BUILD OK: $exe ($Version / $actual)"
} finally { Pop-Location }
