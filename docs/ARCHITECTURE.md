# Architecture

## Build model

This is a Chromium source fork. Chromium is checked out into a separate working directory; this repository stores product code, patches, scripts, and build metadata. This avoids committing Chromium's very large source tree.

A release must use an explicit stable Chromium tag or commit. Floating revisions are not acceptable for reproducible release builds.

## Components

### Browser shell

Native desktop customization is implemented as ordered patches against the pinned Chromium source. The patches apply the ADB light/dark frame, toolbar, and location-field palette; refine native tab geometry; and restyle app-menu surfaces. A third patch adds ADB vector artwork for back, forward, reload, stop, tab-close, and app-menu controls, then binds those glyphs to the existing Chromium Views buttons. The button classes, callbacks, command routing, accessibility names, context menus, and touch hit targets remain Chromium-owned.

The Windows branding stage copies the ADB SVG product mark and installs the ADB ICO at Chromium's existing Windows main-frame icon resource path. It also regenerates the product-logo PNG size variants from that ICO for Chromium's theme resources. Custom user themes remain on Chromium's original color path, and the Windows high-contrast override remains later in the color-mixer pipeline. No external Chrome/Edge runtime or embedded WebView is used.

### Profile service

Each profile has a stable generated ID and a dedicated local data directory. Suggested layout:

```text
%LOCALAPPDATA%\\ADB-Browser\\
  profiles.json
  profiles\\
    <profile-id>\\
      User Data\\
  logs\\
```

Metadata stores profile-management information only. Cookies, history, local storage, permissions, and session state remain inside the profile's Chromium data directory. Display names are never used as filesystem paths.

### Profile lifecycle

- Create: allocate an ID and data directory, then register metadata.
- Launch: start Chromium with that profile's dedicated user-data directory.
- Close: let Chromium flush its databases before marking the profile inactive.
- Rename: update metadata only.
- Delete: close first, then remove the directory after explicit confirmation.
- Import/export: validate archive paths to prevent archive traversal.

There is no artificial profile-count cap. Practical limits are disk space, filesystem performance, and simultaneously running Chromium processes.

### Resource management

Profiles launch on demand. Inactive profiles do not keep browser processes alive. The manager exposes running state and safe close controls; it must not terminate a process while profile databases are being written.

## Privacy and security

Priorities:
- separate Chromium data directories per profile;
- per-profile permission management;
- clear controls for site and browsing data;
- secure download and external-protocol prompts;
- transparent WebRTC and network privacy settings;
- no cross-profile cookie or storage sharing.

Out of scope: fingerprint spoofing, fake hardware/device identity, stealth automation, or evasion of third-party anti-fraud and account-enforcement systems.

## Windows support

The first target is Windows 10/11 x64. Build documentation must identify the exact Visual Studio, Windows SDK, depot_tools, and disk-space requirements for the pinned Chromium revision.

A full Chromium Windows build is resource-intensive. CI can validate product scripts and patches separately; a complete browser build requires a suitably provisioned Windows build machine.

## Release gates

A release is complete only after:
- the Chromium revision is pinned;
- a clean build succeeds;
- profile create/launch/close/reopen tests pass;
- two profiles are verified not to share cookies or local storage;
- uninstall is verified not to silently delete user profiles;
- installer and SHA-256 checksum are generated and tested.
