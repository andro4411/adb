# ADB Browser

ADB Browser is a Windows-first browser project built directly on Chromium, with a custom desktop shell and local, isolated browser profiles.

## Product experience

- English (default) and Russian localization.
- Light and dark appearance themes.
- Geometric ADB identity with restrained cyan, electric-blue, and violet neon accents.
- Local profiles with separate Chromium user-data directories.
- Windows 10/11 x64 first-release target.
- Branded Windows installer planned after the browser build and integration tests.

## Current implementation

- Chromium source pinned to **159.0.8154.112**, tag `refs/tags/159.0.8154.112`, expected commit `320e043c27115e490236803d38a3bac84239eff5`.
- Windows bootstrap and deterministic build scripts are in `scripts/`.
- A manual GitHub Actions workflow targets a dedicated self-hosted Windows build runner.
- A first Windows profile-manager prototype is in `src/manager/`. It creates local profiles and launches the selected Chromium executable with a unique `--user-data-dir`.
- The manager has English/Russian labels and light/dark themes.

**Important:** the Chromium engine has not yet been compiled in this repository's build environment, and the C# manager has not yet been confirmed by a successful Windows CI run. The profile manager is a first implementation step, not the final integrated Chromium shell. Chromium currently supplies the browser tabs and address bar. No release-ready installer exists yet.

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
