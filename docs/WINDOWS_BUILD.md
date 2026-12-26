# Reproducible Windows Chromium build

Pinned source: Chromium 159.0.8154.112, tag `refs/tags/159.0.8154.112`, expected commit `320e043c27115e490236803d38a3bac84239eff5`. Target Windows x64 Release. The build script verifies the exact commit and fails if it differs.

Follow the [official Windows build instructions](https://chromium.googlesource.com/chromium/src/+/refs/tags/159.0.8154.112/docs/windows_build_instructions.md). Provision Git for Windows, depot_tools, supported Visual Studio C++ tools, and the Windows SDK specified by that pinned revision. Reserve at least 150 GB free on NTFS; more than 16 GB RAM is strongly recommended. Use a short local path such as `D:\ADB-Browser-Build`.

Run in PowerShell:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\scripts\bootstrap-windows.ps1 -BuildRoot D:\ADB-Browser-Build
.\scripts\build-chromium.ps1 -BuildRoot D:\ADB-Browser-Build -Jobs 4
```

The manual GitHub Actions workflow targets a dedicated self-hosted Windows runner labelled `windows`, `x64`, `chromium-build`; register and provision it before dispatch. Standard hosted runners are not assumed to have the required free space or runtime.

Output: `D:\ADB-Browser-Build\chromium\src\out\ADB\chrome.exe`. The first engine build is unbranded Chromium. ADB UI integration and installer packaging remain later milestones. On a 16 GB machine, use low parallelism and expect a long build.