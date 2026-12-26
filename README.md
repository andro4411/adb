# ADB Browser

A Windows-first browser project built on the Chromium source tree, with a custom browser shell and local, isolated user profiles.

## Goals

- Build on Chromium itself, not CEF or the system browser.
- Keep all profile data on the local machine.
- Allow an unbounded number of profile records, limited by storage and OS resources.
- Launch profiles on demand; inactive profiles do not keep browser processes resident.
- Isolate cookies, storage, history, permissions, and sessions by profile.
- Provide a custom tab strip, address bar, navigation controls, and profile manager.

## Scope

This project focuses on legitimate profile isolation, privacy, testing, and browser customization. It will not implement fingerprint spoofing or automated identity rotation intended to bypass anti-fraud systems, account restrictions, or platform enforcement.

## Repository policy

- The only development branch is `main`.
- Do not create feature or release branches.
- Chromium source is fetched separately and is not vendored into this repository.

## Status

The repository began as an empty initial commit. This commit establishes the product specification and architecture baseline. No browser binary or installer is available yet.

## Milestones

1. Pin a supported Chromium stable revision and document the Windows toolchain.
2. Add a reproducible Chromium checkout/build workflow.
3. Implement the product shell and profile manager.
4. Integrate local profile isolation and lifecycle management.
5. Add automated tests and Windows packaging.
6. Produce and verify a release-ready installer.

See [Architecture](docs/ARCHITECTURE.md).
