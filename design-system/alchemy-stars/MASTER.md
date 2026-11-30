# Alchemy Stars design contract

Updated 2026-11-30. See [source and provenance](../../DESIGN.md). The default native Avalonia theme uses shadcn/ui control patterns and a zinc palette.

## Product and layout

Alchemy Stars is a CAST animation and model workbench. The asset library, viewport, timeline and inspector use framed panels with a one-DIP border. Keep navigation and the status line adjacent to the work area.

- Normal window: 1460 × 900 DIP. Supported minimum: 900 × 600 DIP.
- Sidebar: 172 DIP, compact mode: 56 DIP. Preserve collapsible groups and remembered state.
- Keep primary controls at least 44 DIP high. Density comes from hierarchy and spacing, not smaller hit targets.
- One primary export action, quieter supporting commands, visible selection and keyboard focus.
- Do not copy marketing heroes, pricing cards, promotional copy or website motion into this application.

## Semantic color tokens

Use the existing `Alchemy…Brush` resources, owned by `ModernDesktopAppearance`, rather than page-specific literals.

| Role | Light | Dark |
| --- | --- | --- |
| Canvas | #f4f4f5 | #121214 |
| Sidebar | #fafafa | #141416 |
| Surface | #ffffff | #18181b |
| Raised surface | #fafafa | #222225 |
| Primary text | #18181b | #fafafa |
| Secondary text | #6b6b74 | #a1a1aa |
| Decorative divider | #e4e4e7 | #303036 |
| Interactive boundary | #85858f | #73737d |
| Primary action | #18181b | #e4e4e7 |
| Primary action text | #ffffff | #18181b |
| Focus | #52525b | #a1a1aa |
| Primary hover | #303036 | #fafafa |
| Neutral selection | #efeff1 | #303036 |
| Error | #b3263b | #ff8d9b |
| Success | #237542 | #67ce8d |

Use high-contrast zinc for the primary action. Keep selection visually distinct from primary buttons. Use the stronger boundary for inputs and a distinct focus outline. Aim for at least 4.5:1 normal-text contrast and 3:1 meaningful non-text contrast.

## Typography, spacing and shape

- Font stack is Inter, Segoe UI, Microsoft YaHei UI and sans-serif.
- Body and controls: 13 DIP; secondary labels: 12; section titles: 15; page titles: 18.
- Normal letter spacing, including headings. Keep technical identifiers readable and selectable where appropriate.
- Spacing scale: 4, 8, 12, 16, 24 DIP.
- Use a 6-DIP radius for controls and 8 DIP for dialogs and workspace panels.
- No decorative shadows, gradients, ambient glows, spring motion or press scaling.
- Preserve imported theme radius overrides for both controls and their template presenters.

## Components and states

- Use the existing consistent vector icon family, with user-imported icon packs taking precedence. No emoji substitutions.
- Navigation: neutral hover and selection, readable label and icon; expose the current page without relying on color alone.
- Forms: aligned labels, complete text, visible input boundaries, stable 44-DIP controls.
- Settings: flat sections and dividers; do not nest framed cards just to group related fields.
- Dialogs: one quiet raised surface; preserve modal focus containment, error/success semantics and return focus.
- Explicit enabled, disabled, hovered, pressed, selected and keyboard-focus states. Do not animate layout geometry.
- Keep localized tooltips, automation names and existing shortcuts.

## Compatibility and ownership

The default style is displayed as **shadcn · Workbench / shadcn · 工作台**. Its persistent identifier is `apple`. The `modern-desktop` and `neumorphic` aliases continue to resolve to it.

Classic Apple, Windows XP, Windows 2000 and imported themes remain independent. Apply base tokens first, then custom overrides. Remove the previous control skin before adding the next so style frames cannot leak between themes. Appearance preferences remain separate from animation data.

## Finish gate

- Render and inspect all seven pages, a real CAST preview and centered dialogs.
- Verify light, dark and system modes; Chinese and English; 900 × 600 and normal desktop sizes.
- Switch themes in the running application; confirm the workspace is unchanged and no stale skin remains.
- Import, reject, reload and reset custom themes/icons; verify custom radii reach real template presenters.
- Exercise keyboard navigation, modal focus, toolbar clipping and export workflows.
- Run managed self-tests and the Native AOT verification suite. State skipped asset-dependent checks explicitly.
