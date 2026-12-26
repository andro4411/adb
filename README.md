# ADB Browser

ADB Browser is a Windows-first browser project built directly on Chromium, with a custom desktop shell and local, isolated browser profiles.

## Product experience

- English (default) and Russian localization.
- Light and dark appearance themes.
- Geometric ADB identity with restrained cyan, electric-blue, and violet neon accents.
- Local profiles with separate Chromium user-data directories.
- Windows 10/11 x64 first-release target.
- Windows installer packaging is defined in `installer/ADB-Browser.iss`; its output filename is `ADB-Setup.exe`.

## Current implementation

- Chromium source pinned to **159.0.8154.112**, tag `refs/tags/159.0.8154.112`, expected commit `320e043c27115e490236803d38a3bac84239eff5`.
- Windows bootstrap and deterministic build scripts are in `scripts/`.
- Chromium build applies the project-owned `build/branding/BRANDING` metadata while keeping Google Chrome branding disabled.
- Ordered pinned-source patches in `patches/chromium/` customize the native frame, address field, tab silhouette/spacing, toolbar states, and app-menu surfaces. ADB vector artwork is wired into the back/forward, reload/stop, tab-close, and app-menu buttons without replacing their native Chromium Views behavior. The build also installs the ADB SVG product mark and Windows ICO at Chromium's existing product-icon resource paths. Custom user themes and Windows high-contrast colors are preserved.
- A manual GitHub Actions workflow targets a dedicated self-hosted Windows build runner.
- A first Windows profile-manager prototype is in `src/manager/`. It creates local profiles and launches the selected Chromium executable with a unique `--user-data-dir`.
- The manager has English/Russian labels and light/dark themes.

**Important:** installer source and packaging workflow are now committed, but `ADB-Setup.exe` has not yet been compiled or tested. The Chromium engine has not yet been built on the dedicated Windows runner; the native UI patches are source-integrated but still require a clean compile. The ADB vector-icon and Windows product-icon changes are source-integrated but still require a clean Chromium compile and visual/runtime verification. The C# manager has passed its Windows CI compile/publish check. The profile manager is an initial component, not the final integrated Chromium shell. Chromium currently supplies the tabs and address bar. Do not treat this as a release-ready browser yet.

## Windows installer

The Inno Setup project is `installer/ADB-Browser.iss`. It creates a per-user installer named `ADB-Setup.exe`, with English and Russian setup languages, Start Menu shortcut, optional desktop shortcut, and standard Windows uninstall registration. It installs the manager and the staged Chromium runtime. Profile data is stored separately in `%LOCALAPPDATA%\\ADB Browser` and is intentionally not removed by uninstall.

Run the manual `Build ADB-Setup.exe` workflow on the dedicated self-hosted runner labelled `windows`, `x64`, `chromium-build`. The workflow builds Chromium, publishes the profile manager, stages runtime files, compiles the installer, and uploads `ADB-Setup.exe` as a workflow artifact. The runner must have the Chromium toolchain and Chocolatey available.

## Build

See [Windows build guide](docs/WINDOWS_BUILD.md). Reserve at least 150 GB free on an NTFS volume and use a suitable Windows C++ build machine. 16 GB RAM is near the low end for a full Chromium build.

## Project documents

- [Architecture](docs/ARCHITECTURE.md)
- [Brand and interface design](docs/BRAND_AND_UI.md)
- [Localization](docs/LOCALIZATION.md)
- [Windows installer specification](docs/WINDOWS_INSTALLER.md)
- [Windows Chromium build](docs/WINDOWS_BUILD.md)

## Scope and privacy

This project focuses on legitimate profile isolation, privacy, testing, and browser customization. It will not implement fingerprint spoofing or automated identity rotation intended to bypass anti-fraud systems, account restrictions, or platform enforcement.

All browser profile data stays on the local machine. There is no cloud profile storage.

## Repository policy

- The only development branch is `main`.
- Do not create feature or release branches.
- Chromium source is fetched separately and is not vendored into this repository.
