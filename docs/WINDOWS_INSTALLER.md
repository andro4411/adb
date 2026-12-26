# Windows installer specification

## Goal

Deliver a professional, understandable setup wizard for Windows 10/11 x64. The installer must package a tested browser build; it must never present a documentation-only or placeholder build as a working browser.

## Wizard flow

1. **Welcome** — ADB Browser logo, product name, short description, version, and “Next”.
2. **License** — show the actual applicable license and third-party notices. Do not invent a license.
3. **Destination** — default to the standard per-user application directory; allow changing it.
4. **Shortcuts** — optional Desktop shortcut and enabled Start Menu shortcut.
5. **Install** — clear progress, current operation, and recoverable error messages.
6. **Finish** — launch checkbox, links to release notes and uninstall entry.

Installer language: English by default, Russian selectable on the first page. The selected language is remembered for installer messages. The app itself supports independent language selection.

## Safety and data handling

- Install per-user by default; do not require administrator privileges unless a chosen machine-wide install needs them.
- Never bundle user profile data, cookies, or browsing history.
- Upgrade must preserve existing local profiles and settings.
- Uninstall removes application binaries and shortcuts, but must not silently delete user profiles.
- Provide a separate, clearly worded optional action for deleting user data.
- Verify file signatures where available and publish SHA-256 for every release artifact.
- Use a stable product GUID and consistent publisher/product metadata.
- Handle running browser processes safely; request a clean close before replacing files.
- Roll back or show a clear repair path if installation fails.

## Visual design

- Compact, uncluttered wizard with the ADB neon mark on a dark navy or light neutral header.
- Clear page title, one-sentence explanation, aligned controls, and consistent Back / Next / Cancel actions.
- Progress page shows meaningful stages rather than a fake percentage.
- Use native Windows controls where possible; avoid excessive animation.
- Ensure readable contrast and support 100–200% display scaling.

## Packaging and release gates

The installer technology may be Inno Setup or another maintained Windows packaging tool, selected when the Chromium packaging layout is implemented. The final pipeline must:
- build and stage the browser first;
- package the actual executable and required resources;
- install, launch, upgrade, and uninstall-test on clean Windows 10/11 x64 environments;
- verify profile preservation across upgrade and uninstall;
- generate SHA-256 checksums;
- publish versioned installer artifacts.

**Current limitation:** this repository does not yet contain the browser executable or a completed packaging script. Therefore no genuine `ADB-Browser-Setup.exe` can be produced at this specification stage.
