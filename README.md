# ADB Browser

ADB Browser is a Windows-first browser project built directly on Chromium, with a custom desktop shell and local, isolated browser profiles.

## Product experience

- **Languages:** English (default) and Russian, switchable in Settings.
- **Appearance:** Light and Dark themes, switchable at runtime.
- **Brand:** geometric ADB monogram with a restrained cyan → electric blue → violet neon accent.
- **Profiles:** locally stored, isolated profile data; no cloud profile storage.
- **Platform:** Windows 10/11 x64 for the first release.
- **Installer:** a clear, branded Windows setup wizard with install location, shortcuts, progress, and a clean finish screen.

## Core goals

- Build on Chromium itself, not CEF or the system browser.
- Keep profile data on the local machine.
- Allow an unbounded number of profile records, limited by storage and OS resources.
- Launch profiles on demand; inactive profiles do not keep browser processes resident.
- Isolate cookies, storage, history, permissions, and sessions by profile.
- Provide a custom tab strip, address bar, navigation controls, and profile manager.

## Privacy and scope

This project focuses on legitimate profile isolation, privacy, testing, and browser customization. It will not implement fingerprint spoofing or automated identity rotation intended to bypass anti-fraud systems, account restrictions, or platform enforcement.

## Repository policy

- The only development branch is `main`.
- Do not create feature or release branches.
- Chromium source is fetched separately and is not vendored into this repository.

## Current status

The repository currently contains the product specification, architecture baseline, branding assets, localization requirements, and Windows installer UX specification. **A working browser binary and installable setup package have not been built yet.** The next engineering milestone is to pin a Chromium stable revision and add a reproducible Windows build pipeline.

## Project documents

- [Architecture](docs/ARCHITECTURE.md)
- [Brand and interface design](docs/BRAND_AND_UI.md)
- [Localization](docs/LOCALIZATION.md)
- [Windows installer specification](docs/WINDOWS_INSTALLER.md)
