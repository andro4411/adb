# Brand and interface design

## Identity

Product name: **ADB Browser**.

The primary mark is a custom geometric ADB monogram. Its visual language is precise and modern rather than decorative: connected letterforms, clear silhouette at small sizes, and a controlled neon gradient from cyan through electric blue to violet. The glow is an accent, not a permanent blur behind every UI element.

Primary palette:
- Cyan: `#25D9F2`
- Electric blue: `#3478FF`
- Violet: `#8757F5`
- Dark surface: `#111522`
- Light surface: `#F5F7FB`

The editable vector source is `assets/brand/adb-mark.svg`. It is a clean geometric interpretation suitable for application icon adaptation; final Windows ICO/PNG sizes must be exported and checked at 16, 24, 32, 48, 128, and 256 px before release.

## Themes

### Light
- Background: soft cool white, not pure white everywhere.
- Surfaces: white cards with subtle neutral borders.
- Text: deep blue-gray with strong contrast.
- Accent: cyan/blue; violet is reserved for selected or highlighted states.

### Dark
- Background: deep navy charcoal.
- Surfaces: layered dark slate, visually distinct from the background.
- Text: cool white and muted slate.
- Accent: same cyan/blue/violet system, tuned for readable contrast.

Theme switching must apply immediately and persist locally per application installation, with an optional future per-profile override.

## UI principles

- Keep browser chrome compact and familiar: tabs, back/forward, reload, address/search bar, downloads, profile switcher.
- Use consistent spacing, restrained corner radii, and clear focus states.
- Do not use neon glow for body text, form fields, or every border.
- Every icon must have a tooltip or accessible name.
- Support keyboard navigation and visible focus.
- Respect Windows text scaling and high-contrast accessibility settings where possible.

## Logo use

- Use the standalone mark for app icon, taskbar, installer, and compact profile surfaces.
- Use the wordmark “ADB Browser” in the installer header and About screen.
- Do not stretch, rotate, recolor arbitrarily, or put the mark on a low-contrast background.
