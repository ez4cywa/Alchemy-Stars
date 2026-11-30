# Changelog

## 1.4.0 — 2026-11-30

- Promoted the preview.36 Avalonia workbench to stable using .NET SDK 11.0.100.
- Added an IK option per dual-wield task. Auto-paired `_akimbo_l_` and `_akimbo_r_` clips keep authored hand motion by default.
- Verified the MW4 Kilo5 reload pair, independent weapon tracks, matching bound CAST model and SMD export.

## 1.3.0-preview.36 — 2026-10-15 (Linear workbench and storage protection)

- Adapt the original appearance to the user-selected Linear workbench reference: neutral light/dark surfaces, compact typography, restrained selection states and tintable line icons. Preserve the existing theme selector, custom theme JSON and saved `apple` / `modern-desktop` / `neumorphic` compatibility.
- Apply imported Button radii to navigation, icon, toolbar and panel-command controls, and derive the custom icon capacity from the supported glyph list.
- Reject null entries in project collections before replacing the active workspace; retain the current selection and save path on a failed load, while preserving legacy null-container normalization.
- Recover preferences after a transient initial read failure without replacing unrelated persisted fields; retain edits made while the file is locked and keep writes best-effort.
- Fix narrow COD detail headers with accessible 44-DIP icon commands and verify localized layout boundaries.
- Extend appearance coverage to the COD database and Model merger pages and add storage failure regressions. Managed build, Native AOT, both full appearance matrices, accessibility and real CAST preview checks passed. See the [development notes (Chinese)](docs/releases/1.3.0-preview.36.zh-CN.md).

## 1.3.0-preview.35 — 2026-10-13 (engineering and export protection)

- Share build, runtime and packaging versions through `BuildVersion.props`; preserve the public engine version constant via generated code.
- Resolve versioned publish directories centrally, restore before publishing, use the pinned SDK from the repository root, and restore caller environment/location on every verification exit.
- Protect all workspace inputs when selected-animation exports infer their output directory.
- Commit bound-model FBX output only after successful conversion; preserve existing results on converter failure.
- Add reproducible build-contract and export-failure regressions. See the [development notes (Chinese)](docs/releases/1.3.0-preview.35.zh-CN.md).

## 1.3.0-preview.34 — 2026-09-26 (collapsible sidebar groups, integrated app menu, minimal-window fixes)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.34.zh-CN.md). Based on preview.33; RF experimental work remains separate.

- Regroup the left sidebar into two collapsible sections: Common (animation blend, model parts, model merger) and Other (dual-wield, COD weapon database). Collapse state persists in the application settings; compact icon-only mode keeps the chevron toggles.
- Move Settings, About and the language switch out of the sidebar into one smaller integrated app-menu button placed left of the window minimize control. The language option now lives at the top of the Settings page, and the naming card becomes "Naming rules".
- Fix minimal-window (900×600) clipping: the window-control column now fits all four buttons so the close button is fully visible, and the COD weapon-database page uses proportional columns with minimums so its right panel wraps text inside the visible area instead of running past the window edge.
- Adapt the test contracts to the new shell: the desktop smoke counts four window controls and clicks the reordered sidebar, and the UI Automation script verifies the About page (actions, keyboard focus, external-link routing) in a dedicated `--page about` instance.

## 1.3.0-preview.33 — 2026-09-25 (ModelMerger 2.5.0 engine, arm assembly, conflict-safe naming)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.33.zh-CN.md). Based on preview.32; RF experimental work remains separate.

- Upgrade the vendored Model merger engine from ModelMergerGUI 2.2.2 to 2.5.0 (pinned commit `7cc474e`): materials with the same name but different textures stay separate when merging, and the preview data model carries upstream material information (the depth-tested software preview keeps neutral-gray shading).
- Add the opt-in arm + weapon assembly tool (off by default; enable with the workspace toolbar checkbox): each group gains an assembly button, the weapon root bone splices onto the arms' `tag_weapon` as a zero-offset child (auto-detected, overridable per file), weapon hierarchy and skin weights are preserved with `_wpn` collision suffixes and absolute texture paths, and the new CAST is verified by readback before an atomic publish.
- Derive output names from the weapon code like upstream 2.5.0: merges default to `<code>.cast`, magazine fills to `<code>_filled.cast`, arm assembly to `<code>_viewhands.cast`, falling back to the full file stem and always editable.
- Resolve naming conflicts automatically (this fork's improvement over upstream): when the derived name already exists in the output folder, the segments that differ across the input part names become a prefix (`rec_mag_eagle.cast`), then a numeric ladder (`rec_mag_eagle_2.cast`) guarantees a free name. Automatic names never overwrite; explicitly typed names keep the existing confirmation dialog.
- Extend the native JSONL protocol with `inspect_arms` and `assemble` commands (target-bone override, engine error codes) and cover them with real-process protocol tests plus C# naming and workflow smokes.

## 1.3.0-preview.32 — 2026-09-20 (Animation blending and hand IK)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.32.zh-CN.md). Based on preview.31.

- Normalize rotation keys before resampling and sampled bone rotations before IK; preserve local bone translations while applying normalized world-space rotations and retain small-angle corrections to address idle hand drift.
- Blend hand IK targets using animated `tag_ik_target_left_mover` / `tag_ik_target_right_mover` tracks and matching hand mover notetracks during reloads. Bake supported mover markers into the resulting motion; retain the existing path when the required data is absent.
- Auto-fill poses from the selected base animation before falling back to the imported animation. Prefer exact weapon families, then the base family for `drum` / `xmag` variants; leave ambiguous matches unresolved.
- Make release packaging's `-SkipVerification` also skip the appearance sample runtime smoke check.
- Validation scope: Native AOT compilation and archive inspection only; no functional, animation-export or UI tests were run for this release.

## 1.3.0-preview.31 — 2026-09-19 (ModelMerger workspace)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.31.zh-CN.md). Based on preview.30; RF experimental work remains separate.

- Add Model merger to the left sidebar (Ctrl+7), using the pinned ModelMergerGUI 2.2.2 Rust codec/engine instead of reimplementing its attachment and bone logic.
- Support multiple 2–15-part groups, automatic/manual root selection, output naming, two concurrent jobs, queued/running cancellation, resolved output claims, progress, logs and confirmation before overwriting.
- Add magazine ammunition inspection/filling, opt-in extra slots and spare magazine replication, skipping occupied slots and requiring a new output path.
- Add independent read-only previews with u32 indices, a 250,000-triangle display cap, per-pixel software depth testing, orbit/zoom/grid/reset controls, five languages and saved window placement. Sampling never changes output geometry.
- Preserve the host's themes, update channel and existing animation/FBX export workflow. Bundle the native companion and MIT license; no Rust or additional .NET installation is required to run the package.
- Make the asset-pair regression duration-aware when a 60 FPS source is resampled to the default 30 FPS; this corrects a test assumption without changing animation processing.

## 1.3.0-preview.30 — 2026-09-15 (COD weapon database online update)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.30.zh-CN.md). Includes the preview.29 changes below.

- Add an online database update to the COD weapon database page. Check for updates reads only the upstream `main` revision; Update database pins that commit, downloads its codeload archive, re-parses the README game catalog and every `Games/*.md` two-column table, and rebuilds the dataset. Both the data card and the panel header link to it.
- Follow CODWeaponDB's `github-only` rules exactly (same game identifiers, class-prefix table, source URLs and ordering) so a refresh stays interchangeable with the upstream application. The pinned commit, timestamp and repository are written to `refresh-manifest.json` under `%LOCALAPPDATA%\Alchemy Stars\CodWeaponDb\`.
- Publish through a staging directory plus an atomic swap: any failed stage keeps the previous dataset and reports why, and a success reports record, game and added/removed/renamed counts against the data it replaced.
- Carry the current `blueprints.json` into the refreshed dataset because blueprints have no upstream table to align with, keeping the `game:weapon` join intact; weapon icons are still fetched from the COD Wiki on demand.
- Fix actions bound before the lazy catalog load finishing never re-enabling: readiness changes now notify the update and icon commands, so the buttons are actionable once the dataset is loaded.

## 1.3.0-preview.29 — 2026-09-14 (COD weapon database and wiki reference icons)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.29.zh-CN.md). Includes the preview.28 changes below.

- Add a left-sidebar COD weapon database page (Ctrl+6) that searches the bundled CODWeaponDB v0.12.0 snapshot offline: relevance-ranked codename lookup, codename-prefix/game/class filters, blueprint entries and per-record source links.
- Add Import data folder to replace the bundled snapshot with any CODWeaponDB `dist` folder, remembered across restarts, and Restore bundled snapshot. Folders without `weapons.jsonl` and malformed records fail loudly instead of silently dropping data.
- Add on-demand Call of Duty Wiki icons: the article lead image first, then a search fallback, then the alternate name; blueprint images resolve through their `File:` page. Downloads are cached per user and reused offline, and saving follows the real container because the CDN negotiates WebP behind `.png` URLs.
- Add an always-on-top comparison window with 0.4-3x zoom that follows the selected weapon, so the reference icon can sit beside the CAST preview.
- Add the `cod-weapon-database` glyph to all four built-in icon families and both sample icon packs (34 to 35 icons), with the Ubuntu/Yaru and Appearance packs regenerated.
- Add `--asset-pair-smoke <hands.cast> <weapon.cast> <animation.cast> <out>` to check any arms + weapon pair against both the animation-blend and the attached dual-wield pipelines without committing private assets as fixtures. Verified with a 122-bone rex viewmodel arms asset and a 112-bone M4A1 weapon asset: the blend merge keeps 171,931 vertices and 234 bones in 79 frames and mounts `j_gun__weapon` under `tag_weapon`; attached dual keeps 258,178 vertices and 346 bones in the companion bound model and mounts `j_gun__left`/`j_gun__right` under `tag_weapon_left`/`tag_weapon_right`, with the 79-frame animated CAST carrying no mesh.
- Fix the desktop smoke resolving one theme's checkbox part names, which reported false failures under Windows 2000, Windows XP and Classic Apple. Fix the COD filter pickers losing their selection when a language switch rebuilt the option lists.

## 1.3.0-preview.28 — 2026-09-13 (animation workflow, preview controls and bound-model export)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.28.zh-CN.md).

- Auto-fill the per-animation left-hand IK target with the exact `tag_ik_loc_le_foregrip` bone when it exists in a model part classified as Weapon. Keep the field empty when absent so the workspace default remains effective.
- Replace the fixed 30 FPS display with an editable per-animation output frame rate that defaults to 30 FPS. Preserve clip duration and poses by resampling the base animation, hand poses and layers to the selected rate.
- Refresh timeline durations when the target frame rate changes, validate positive finite rates at export, restore invalid persisted values to 30 FPS, and cover 30/60 FPS output behavior in the Native AOT self-test.
- Keep the product title centered against the visible workspace at the 900 × 600 minimum size and make Native AOT UI Automation tolerate cold-start attachment and unavailable external timeline fixtures.
- Make the default Keep scene axis mode preserve raw model and animation coordinates even when third-party CAST metadata disagrees. Explicit Y/Z selections still convert from each file's declared axis. Fit the complete scene in the 90-degree first-person preview.
- Make composition previews use the base animation's declared axis when Keep scene axis preserves raw coordinates, so incorrect arms metadata cannot turn the camera into a top view. Add a Blender-style XYZ camera gizmo with orbit dragging, clickable positive/negative axis endpoints and keyboard axis views.
- Separate animation deliverables from preview/model scenes: CAST animation export now always writes animation-only data without a settings switch, while preview builds a private full-scene CAST so hands and weapon meshes remain visible.
- Add Export bound model to Model Parts. It uses the production skeleton/skin merge, names output `<weapon>_model`, and follows the selected format as CAST, FBX, SMD or SEModel for SEAnim workflows. Blender FBX conversion now accepts model-only CAST packages.
- Validate the supplied Hawk and Mike2011 assets: the foregrip wrist target stays within 0.01 units across the sampled jog, and both dual weapon roots stay exactly on their left/right mounts through idle, fire and reload.

## 1.3.0-preview.27 — 2026-09-12 (optional scene output-axis conversion)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.27.zh-CN.md). Includes the internal preview.26 changes below.

- Add Keep scene axis as the unspecified/default output choice. Resolve the scene basis from the primary model (arms first), keep existing explicit Y/Z choices, and persist the option in projects/defaults.
- Keep original scene coordinates without an additional output-axis rotation; align mixed inputs to the primary scene basis. Apply consistently to selected/full exports, dual animations, companion models and previews.
- Preserve X-up scenes in CAST and Blender FBX, and clarify Maya's Y/Z output limitation. Add unchanged-coordinate, mixed-order, dual, persistence and bilingual control regressions.

## 1.3.0-preview.26 — Internal revision included in preview.27 (selectable output up axis)

- Accept mixed X/Y/Z model inputs and normalize their bind transforms, mesh positions/directions and animation tracks in memory. Missing/unknown input metadata uses Y-up; inputs are never modified.
- Add project/default-persisted Z-up (default) or Y-up output selection for normal/selected exports, previews, dual animations and companion models. Write the axis into animation-only CAST too.
- Adapt preview cameras to file axes and cover both output choices, mixed models, quaternions, geometry, dual world motion, serialization and settings bindings.

## 1.3.0-preview.25 — 2026-09-11 (selected animation export and keyboard accessibility)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.25.zh-CN.md).

- Add Export selected (Ctrl+Shift+E) alongside Export all. Preserve the selected animation's layers, IK, format, naming and unified output folder without validating unrelated jobs; still protect all workspace source files from overwrite.
- Isolate dialog/busy keyboard focus from the workspace, cycle Tab inside messages, restore the previous control on close, and support keyboard scrolling with a visible focus indicator for long messages.
- Expose dialog text/help and preview keyboard instructions to assistive technology; expose Show bones as a real toggle with synchronized keyboard/UI Automation state.
- Add single-job engine/UI regression coverage, modal focus/navigation checks and Windows UI Automation validation.

## 1.3.0-preview.24 — 2026-09-11 (FBX coordinate-system preservation)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.24.zh-CN.md).

- Preserve the model CAST up axis in merged/model packages and temporary FBX input; use Y-up for missing metadata and reject unsupported or mixed model axes before merging.
- Convert the entire Blender scene into its native basis, then explicitly export the source up axis. Match Maya's centimetre convention to avoid a 100x scale change. Explicitly set Maya's scene and FBX export axes.
- Add Maya round-trip regression checks for Y-up, Z-up and missing metadata through both backends, comparing FBX axis metadata, animated joint world matrices and skinned vertices. Add managed/AOT package-metadata regression coverage.

## 1.3.0-preview.23 — 2026-09-10 (CAST timing, export safety and resource workflow)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.23.zh-CN.md).

- Normalize CAST animation, pose and layer sampling to the fixed 30 FPS export timeline. Source frame rates are read from the CAST animation node, output duration uses ceiling-based frame conversion, and translation, rotation, scale and action tracks are resampled rather than merely relabelled. This keeps a 60 FPS source at the correct duration and preserves intermediate poses.
- Reject invalid or non-finite CAST frame rates before export. Timeline metadata now reports output-frame units, so the editor bars, playback and exported output agree on duration.
- Enforce CAST-only animation imports for base animations, layers, hand poses, drag-and-drop paths, file-picker selections, clipboard payloads and dual-wield sources. SEAnim remains an output format, but cannot silently enter an input slot.
- Prevent an export from overwriting any model, animation, pose or layer input in the whole export batch. Duplicate output paths are rejected before writing, including cross-task collisions.
- Improve blend-template analysis: batch scans reuse model and directory metadata, match poses and offsets within the same animation family, support action variants, avoid ambiguous ties and restrict automatic defaults to the intended idle/pose/offset naming patterns.
- Preserve manual hand-pose and IK edits while applying automatic defaults. Default hand fields are ordered before IK inference, refresh after source changes, and are cleared safely when resources are removed.
- Fix animation-resource deletion when the list selection changes during collection removal. Dual-wield references, automatic-default subscriptions and stale selection state are cleaned before choosing the next item; deleting the final animation now leaves a valid empty selection.
- Keep the effective unified output directory visible in the inspector, harden paste/drop race handling, and retain editable path fields and trailing filename visibility.
- Add regression coverage for 60-to-30 FPS duration and midpoint sampling, output collisions and source immutability, CAST-only rejection, resource deletion, variant matching, clipboard/picker races, UI synchronization and AOT startup.

## 1.3.0-preview.22 — 2026-09-09 (Ubuntu GTK/Yaru control templates)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.22.zh-CN.md).

- Add independent Avalonia GTK/Yaru-inspired control templates via the `ubuntu-yaru` custom theme base.
- Add 13 Gtk material tokens and bundle light/dark Ubuntu theme data with 34 original PNG icons.
- Verify imported theme reload, button/checkbox/switch states, four pages and isolation from built-in skins.
- Preserve existing theme format compatibility, attachment fixes and animation/IK behavior.

## 1.3.0-preview.21 — 2026-09-09 (attachment mount frames)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.21.zh-CN.md).

- Fix automatic attachment parenting: reuse an equivalent bind frame, otherwise attach below the matching weapon mount.
- Preserve explicit parent selection, existing bone reuse and missing/ambiguous mount validation.
- Add regression coverage for transform differences, equivalent quaternions and exported attachment geometry.

## 1.3.0-preview.20 — 2026-09-09 (classic desktop theme and shared-base batches)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.20.zh-CN.md).

- Fix caption buttons overflowing into the command toolbar without reducing their hit targets.
- Add a Windows 2000 classic desktop theme with 34 pixel-grid icons, beveled controls and light/dark support.
- Create independent overlay tasks sharing one base animation, preserving settings and avoiding duplicate output names.
- Retain the sprint batch action in the new batch menu.

## 1.3.0-preview.19 — 2026-09-09 (inspector visibility and UI details)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.19.zh-CN.md).

- Merge the latest preview.18 updates, retaining shortcuts, updater, output defaults and stable inspector selections.
- Expand and reveal selected layer properties after the inspector has been scrolled.
- Preserve filename suffixes with middle ellipsis in asset lists.
- Keep default output names synchronized with the first animation layer across renaming, replacement, reordering and project reloads, preserving custom names.
- Bind the About badge to the current version and give inspector headers localized accessible names.

## 1.3.0-preview.18 — 2026-09-08 (inspector and selection stability)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.18.zh-CN.md).

- Fixed clipped field borders in the inspector scroll area.
- Preserve layer, model, dual-mode and weapon-follow selections during language/theme refresh.
- Weapon follow remains off by default; withdrawn grip-IK inference and limb-stretch changes are not included.

## 1.3.0-preview.17 — 2026-09-08 (shortcuts and output defaults)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.17.zh-CN.md).

- Added project, import, preview, page navigation and focused-list keyboard commands, with an F1 reference and text-field/dialog guards; reordering keeps the selected item.
- Default output names now use the first imported animation layer's filename stem, preserving custom names and later imports.
- Added a persistent unified output folder for animation and dual-wield exports, without modifying project paths or preview caches.
- Localized native Cut/Copy/Paste menus, including output paths, with live language switching in all three built-in themes.
- Centered the localized product name at the top of the window with a separate command row.

## 1.3.0-preview.16 — 2026-09-08 (utilities and updates)

Chinese release notes: [更新日志](docs/releases/1.3.0-preview.16.zh-CN.md). Built on the latest merged GitHub changes, including desktop-shell consolidation at `90f5e08`.

- Remember the first imported arms model by default and reuse its path at startup and in new projects, with disable, manual selection and forget controls; existing projects are unchanged.
- Added opt-in GitHub update checks and verified downloads, restricted to the installed stable or preview channel. Installation requires saving the current project and confirming restart; users can decline an update.
- Moved appearance settings below Utilities.
- Older builds do not contain the updater: users must install preview.16 manually once before receiving future in-app updates.

## 1.3.0-preview.15 — 2026-09-08 (custom appearance)

Chinese release notes, compared with published preview.13 (`b76e996`): [更新日志](docs/releases/1.3.0-preview.15.zh-CN.md). The local historical preview.14 notes below are retained unchanged.

- Added an independent Windows XP theme with 34 matching vector icons and themed controls, preserving all existing themes.
- Completely redrew Classic Apple controls and all 34 functional icons in a dedicated platinum-light/graphite-dark skin.
- Added a one-click light/dark appearance switch with saved preferences.
- Added custom JSON theme and PNG icon ZIP imports from Settings, with restoration of the built-in appearance and bundled editable templates.
- Fixed playback slider thumb clipping at the start, middle and end of the track.

## 1.3.0-preview.13 — 2026-09-08 (ez4cywa AOT integration)

Simple Chinese update log, compared with target branch commit `c817e47`: [更新日志](docs/releases/1.3.0-preview.13.zh-CN.md).

- Added dual-wield composition, attached and combined-weapon model modes, optional companion model export, and hand-follow with preserved grip offset.
- Added clearer timing errors, Apple/neumorphic themes, consistent controls and icons, and resizable dual-wield panes.
- Added an independent graphite/platinum Classic Apple theme with 34 monoline vector icons, safe icon margins and centered single-line control text; retained both existing themes and preferences.
- Hardened both About links with browser-launch fallback and a copyable URL on failure.
- Added Blender FBX conversion while retaining Maya support and the target repository's About-page link.
- Integrated the final local UI branch and unified the application, engine and build scripts at preview.13. Earlier entries below retain the local development numbering as historical records.

## Earlier local development history

## 1.3.0-preview.14 — 2026-09-07

Consolidated Chinese release notes covering preview.12–preview.14: [release notes](docs/releases/1.3.0-preview.14.zh-CN.md). The requested download archive is named `AlchemyStars-1.3.0-preview.11-win-x64.zip`; its actual application version is preview.14.

- Added draggable splitters on both sides of the dual-wield preview, matching the animation and model-parts editors, including arrow-key resizing and hover/focus feedback.
- Included dual-wield panes in window-width clamping and Restore layout so widening a list cannot leave the preview inaccessible after shrinking the window.

## 1.3.0-preview.13 — 2026-09-07

- Added a per-dual-task “Export weapon models” switch, enabled by default and saved with the project. It writes a separate `_model.cast` containing hands, both complete weapon instances, skin weights and one skeleton without animation, independently of animation format and animation-only CAST settings.
- Included companion paths in export results, source-overwrite protection and batch collision detection. Preview never writes companion files.
- Added checks for both weapon mesh sets, switch persistence, enabled/disabled export, animation-only CAST, SMD/SEAnim companions and Blender model-then-animation import.

## 1.3.0-preview.12 — 2026-09-07

- Added a Dual wield sidebar page with source-task pairing, editable mount names, composition preview, selected/batch export and persistent project references.
- Added native attached-mode composition from one hands model and one weapon model. Both source tasks run the existing pose/layer/IK pipeline before per-frame mount solving; two weapon instances share one output skeleton and one baked animation.
- Added explicit validation for source references, matching timing, scale curves, output collisions and missing inputs; report unmapped source targets.
- Added Blender background FBX conversion, preferring installed Blender 4.3, while retaining the Maya backend and explicit backend selection.
- Bundled a pinned MIT Blender CAST importer with a complete-scene animation-binding fix. Added Scarab engine and Blender pose verification; see `docs/dual-wield.zh-CN.md` for workflow and limits.

## 1.3.0-preview.11 — 2026-09-06

- Added structural CAST model-part detection for view hands, weapons and attachments. Complete bilateral arm chains take precedence over helper `j_gun` and weapon tags, while weapon/attachment roots and mechanism topology drive the remaining recommendations.
- Applied detection consistently to file-picker imports, model-list drops, path-field drops, and typed/pasted paths when the field loses focus; parsing runs off the UI thread for interactive paths.
- Added localized confidence and evidence feedback in the model inspector. Suggested types and `tag_weapon` parenting remain editable, and manual overrides are visibly preserved.
- Kept detection metadata transient so existing `.aprj` files are neither reclassified on load nor changed on disk.
- Added self-contained topology fixtures and real Hawk checks for hands/weapon classification before the Native AOT export regression.

## 1.3.0-preview.10 — 2026-09-06

- Replaced flat face shading in CAST preview with skinned vertex normals, dual-light clay shading, controlled highlights and a subtle rim light. Legacy meshes without normals receive deterministic area-weighted smooth normals.
- Moved interactive CAST rasterization to an Avalonia/Skia custom draw operation so the desktop backend submits shaded triangle vertices to the GPU. The deterministic CPU renderer remains available for headless regression and software fallback verification.
- Added 2-sample multisample anti-aliasing to the deterministic CPU fallback and Skia anti-aliasing to the interactive preview.
- Rebuilt playback as a compact Premiere-inspired two-tier control: an adaptive frame ruler sits above centered previous/play/next controls, with the current/total frame readout anchored at the right.
- Fixed first-person previews whose weapon crossed the Maya-origin camera and was cut by the viewport. A preview-only whole-scene fit keeps the subject visible without changing CAST transforms or exports.
- Reduced preview command chrome to 40 DIPs and 17-DIP glyphs, tightened status/badge spacing, and unified workspace, menu and tooltip typography across English and Chinese.
- Added a new optimistic Alchemy Stars icon with a strong small-size silhouette: a sunrise-gold star emerges from a sky-blue alchemy flask while a single orbit represents animation composition. Avalonia uses dedicated transparent PNG and multi-resolution ICO assets; the stable WPF icon remains unchanged.

## 1.3.0-preview.9 — 2026-09-06

- Added a fixed first-person CAST preview camera matching Maya transform `T(0,0,0)`, `R(90°,0°,-90°)`, with a 90° horizontal FOV and 0.1 near clip. The camera toolbar toggle, `1` shortcut, localized state badge and accessibility name keep orbit and first-person modes explicit.
- Made animation-track bars read each source CAST asynchronously and scale to its true frame count. The shared frame range also reflects positive and negative layer offsets; frame-count labels, localized tooltips and UI Automation names supplement the visual length encoding.
- Set merged skinned CAST meshes to Dual Quaternion (`quaternion`) skinning. The bundled Maya importer now defaults older meshes without an explicit skinning method to DQS while continuing to honor explicit methods.
- Added pure layout, canonical Hawk metadata, Native AOT UI Automation geometry and merged-output DQS regressions. The standard Hawk project visibly resolves to 1-frame idle, 67-frame sprint-loop and 1-frame additive-offset tracks.

## 1.3.0-preview.8 — 2026-09-06

- Localized every workspace context-menu command through the active UI language. Animation, animation-layer, model-part and CAST framing menus now show Chinese or English exclusively and update with the global language switch.
- Added localization contract checks so bilingual hard-coded menu labels cannot silently return.

## 1.3.0-preview.7 — 2026-09-06

- Rebuilt the supplied reference's panel geometry: a 48 DIP activity rail, resizable library/viewport/inspector, a full-width lower layer area, and flat collapsible properties.
- Replaced project-toolbar glyphs with distinct, padded 24 DIP vectors while retaining 44 DIP hit targets and localized accessibility names; render smoke checks include stroke-bound clipping assertions.
- Added a real read-only merged CAST preview, backed by the existing exporter and sampler: clay-shaded meshes, skinned animation, playback/frame scrubbing, orbit/zoom, subject/all-geometry framing and skeleton overlay. Curve-only CAST can use the matching current-project skeleton, with an explicit bind-pose compatibility notice.
- Build-preview caches are uniquely scoped and cleaned after loading; successful CAST exports load the selected output automatically. Preview work runs off the UI thread and does not modify source assets, output settings or the conversion algorithm.
- The interrupted frame-ruler experiment was withdrawn. Layer bars describe composition order, while the preview's frame slider reads the loaded CAST's actual animation.
- Kept this work on the Avalonia Native AOT test branch; no stable release or GitHub publication is included.

## 1.3.0-preview.6 — 2026-09-05

- Rebuilt the Avalonia workspace from the supplied Beutl editor reference: project breadcrumbs, a compact activity rail, asset library, central composition canvas, animation-layer tracks and a dedicated property inspector.
- Adapted the reference to real Alchemy Stars workflows instead of adding placeholder playback or 3D controls; animation-layer drop priority, right-click import, editable paths and all export settings remain functional.
- Applied the same library/canvas/inspector grammar to model assembly and retained 44 DIP command targets, keyboard focus, screen-reader names and owner-centered dialogs.

## 1.3.0-preview.5 — 2026-09-05

- Reworked the Avalonia shell into a Beutl-inspired creative workbench: compact activity rail, flat dock-like asset and property panels, low-noise dividers, active-tab accent lines and a full-width status strip.
- Kept AtomBox-informed 20/14 DIP form spacing, compact lists and restrained control surfaces while avoiding new AtomUI, Beutl or Dock.Avalonia dependencies in the Native AOT package.
- Raised essential input/control boundaries to 3:1 non-text contrast, retained 44 DIP command targets, localized UI Automation names, visible keyboard focus and centered window-owned dialogs.

## 1.3.0-preview.4 — 2026-09-05

- Introduced a resource-list/inspector workspace and consolidated shared visual tokens while evaluating the Lunacy and AtomBox references.
- Added page-level project context, compact command actions and scroll-safe settings/About layouts without changing the export workflow.

## 1.3.0-preview.3 — 2026-09-05

- Replaced ambiguous filled toolbar glyphs with a consistent 20 DIP, 1.8 DIP rounded-stroke icon family for New, Open, Save, Save As, Export and primary navigation.
- Preserved 44 × 44 DIP command targets, visible tooltips and localized UI Automation names so the icon-only commands remain keyboard- and screen-reader-accessible.
- Added an external Windows UI Automation smoke test that verifies required button names, keyboard focus, centered-dialog focus and minimum key-target bounds against the published Native AOT executable.

## 1.3.0-preview.2 — 2026-09-05

- Completed the Avalonia vertical workflow: legacy-compatible project open/save, model parts, base animations, poses, ordered layers, IK, output settings, remembered directories and batch export.
- Added source-generated AOT-safe JSON metadata for existing `.aprj` files, including old `$id` / `$values` reference-preserved projects.
- Added system file dialogs, editable and pasteable path fields, direct file drops, blank-area right-click imports and a dedicated animation-layer drop target that takes priority over its parent page.
- Kept new output folders blank and added a final engine guard that rejects any output path matching a model, animation, layer or pose input.
- Added full-scene and animation-only CAST, FBX, SMD and SEAnim controls, selective-bone baking, system/Chinese/English language modes, centered in-window progress/result dialogs and an unclipped About page.
- Extended acceptance coverage to 32 checks and added an actual Native AOT export from the standard Hawk project. The managed and AOT CAST files remain byte-identical.

## 1.3.0-preview.1 — 2026-09-05

- Added a test-only Avalonia 12.1.2 desktop shell that publishes as a 38 MB-class self-contained Native AOT package on .NET 11 Preview 7, including Skia, HarfBuzz and ANGLE rendering libraries.
- Introduced the WPF-free `IAnimationExportEngine` seam, immutable export requests, capability discovery, and structured validation errors.
- Reused the single proven conversion implementation across the WPF and AOT adapters, retaining CAST, FBX, SMD, SEAnim, IK, animation layers, selective baking, and animation-only CAST.
- Added a Native AOT contract self-test, deterministic real-window startup regression, off-screen UI rendering, and direct AOT Hawk export verification.
- Verified the new engine against the standard Hawk idle-plus-two-additive-layers recipe; Native AOT and managed CAST outputs are byte-identical.
- Kept the existing WPF application and production release line unchanged. This preview is a migration milestone, not a stable release.

## 1.2.0-preview.1 — 2026-09-05

- Created an isolated .NET 11 Preview test line; the production `main` branch and v1.1.9 release remain on .NET 9.
- Retargeted Alchemy Stars and its acceptance tests to `net11.0`; the pinned upstream RedFox submodule remains untouched and runs as a compatible .NET 9 library on the .NET 11 runtime.
- Pinned .NET SDK `11.0.100-preview.7.26381.103` with preview opt-in for reproducible testing.
- Display the full informational version so test builds are visibly identified as `1.2.0-preview.1`.
- Keep the preview package framework-dependent after .NET 11 disallowed compressed framework-dependent single-file bundles; ZIP distribution remains compressed and no runtime is bundled.
- Create validated archive subdirectories on first use so preview packages can remain separated from stable release assets.
- This branch is not a production release. It will move to .NET 11 GA only after Microsoft publishes the final SDK and the full Maya 2025 regression suite passes.

## 1.1.9 — 2026-09-05

- Fixed the partially clipped About icon with explicit icon sizing and padding. The toolbar now overflows before reaching the protected language/About controls.
- Improved dark-theme icon and format-selection contrast, restored themed text inputs, and added accessible names to inline icon buttons.
- Reflowed animation layers into separate path and operation rows. Animation and model columns adapt to window width; narrow windows scroll instead of crushing controls.
- Arranged output formats in a readable two-column grid and kept settings, About, and message dialogs within their owner window, with scrollable content and fixed actions.
- Added bilingual empty-list import hints, full-path tooltips, and a text-editing shortcut guard. Corrected the export tooltip to describe the existing whole-project export behavior.
- Added real-WPF layout regression checks and renders for Chinese/English at 900, 1100, 1366, and 1920 DIPs, including icon bounds, dialog content, dropdowns, and keyboard-editing isolation.

## 1.1.8 — 2026-09-05

- Fixed weapon offsets caused by collapsing a weapon-root `j_gun` into the view-hands wrist helper. Bone reuse now requires a matching parent and bind transform; distinct bones receive stable unique names.
- Sampling, CAST bones, mesh weights and hash references now use one merge plan. The weapon root `j_gun__weapon` follows `tag_weapon` while hand animation still targets the wrist helper `j_gun`.
- Empty weapon parents resolve to a unique `tag_weapon`; missing or ambiguous parents/animation targets produce actionable errors. Explicit parents remain honored.
- Corrected the Hawk examples to use `tag_weapon`. Re-export old merged scenes; animation-only files require the matching new skeleton.
- Corrected rigid mesh alignment for rotated, non-zero source roots and improved SMD Euler conversion precision near 90-degree pitch.
- Added 1911/P27/Hawk regression checks for weapon ancestry, skin weights and world-space playback, including separate-source Maya comparisons and full/selective/animation-only CAST, FBX and SMD.
- Updated English/Chinese guides and About content. The original MP5 example files remain unchanged.

## 1.1.7 — 2026-09-05

- Left the output folder blank for every newly imported animation, requiring an explicit destination before export so a same-named CAST cannot silently overwrite its source.
- Kept explicitly selected output folders stable when replacing an animation source and preserved saved destinations when loading existing projects.
- Added focused acceptance coverage for new imports, source replacement, and project round trips.

## 1.1.6 — 2026-09-05

- Added direct Explorer file drops to every editable source-path field; all file drops targeted at a field—including rejected types—stop there instead of bubbling into the surrounding animation, layer, or model import list.
- Output-folder fields accept either a folder or a file (using its containing folder), and successful field drops update the corresponding remembered directory.
- Added acceptance coverage for CAST filtering, folder resolution, and quoted clipboard paths.

## 1.1.5 — 2026-09-04

- Restored direct editing and clipboard paste support for animation, pose, animation-layer, model-part, and output-folder paths while retaining every file-browser button.
- Trimmed surrounding whitespace and matching quotes on focus loss, so paths copied with Windows **Copy as path** are accepted without manual cleanup.
- Added UI automation coverage for editable, keyboard-focusable, screen-reader-named path fields and quoted-path normalization.

## 1.1.4 — 2026-09-04

- Replaced the narrow output-format drop-down with four direct, keyboard-focusable radio options so the popup can no longer detach, shrink, or cover help text.
- Reflowed output settings into a responsive two-column card layout and increased the adaptive dialog height; scrolling now appears only when the window or localized content genuinely needs it.
- Extended UI automation to verify all four format choices, focusability, minimum target height, dialog containment, and the non-overlapping IK fields.

## 1.1.3 — 2026-09-04

- Redesigned the Output and IK settings dialog with grouped cards, explicit field labels, consistent spacing, and scroll-safe layout.
- Removed overlapping floating IK labels and added unique accessibility names plus predictable keyboard order for all eight IK fields.
- Expanded UI smoke coverage for label/input separation, minimum input height, bilingual content, and output-option toggles.

## 1.1.2 — 2026-09-04

- Added an optional relevant-bones-only bake for CAST, FBX, and SEAnim pipelines.
- Retains all base-animation, pose, layer, IK-chain, and indirectly changed bones; unknown solvers safely fall back to a full bake.
- Keeps compatibility mode as the default and documents the matching-bind-pose requirement for animation-only imports.
- Added full-versus-selective curve comparison and separate Maya 2025 validation; Hawk sprint retains 121 of 214 bones.
- Added global and project-level persistence plus bilingual, accessible settings UI.

## 1.1.1 — 2026-09-04

- Added optional animation-only CAST output containing one merged, baked animation without model geometry, materials, or skinning.
- Preserved full-scene CAST as the default and stored the option globally and in `.aprj` projects.
- Added animation-only CAST structure and weapon-curve acceptance coverage.

## 1.1.0 — 2026-09-04

Compared with upstream Alchemist, this release keeps its animation-layer and RedFox pipeline while adding a verified single-skeleton Maya package, direct SMD, Maya-backed FBX, safer import UX, persistent folders, and a complete bilingual release workflow.

- Added real FBX export through the locally installed Autodesk Maya FBX plug-in.
- Added native SMD animation export with complete skeleton hierarchy and per-frame transforms.
- Added `.cast`, `.fbx`, `.smd`, and `.seanim` default-format selection.
- Added automatic system-language detection plus Follow System, Simplified Chinese, and English choices.
- Added persistent recent folders for animations, layers, models, projects, and output.
- Redesigned the settings dialog to prevent clipping and protected the language/About controls from toolbar overlap.
- Updated About content and Hawk validation for CAST, FBX, SMD, skinning, and weapon motion.
- Kept the Windows x64 package framework-dependent; no .NET or Maya runtime is bundled.

## 1.0.3

- Redesigned toolbar icons to match their actions.
- Prioritized external file drops over the hovered animation-layer region.

## 1.0.2

- Fixed merged Maya animation output, including weapon animation and single-skeleton import.

## 1.0.0

- Initial Alchemy Stars release based on Scobalula/Alchemist.
