[**English**](README.md) | [简体中文](README.zh-CN.md)

<div align="center">

# Alchemy Stars · 炼金之星

**A Windows workbench for first-person CAST animation and models**

[![Stable](https://img.shields.io/github/v/release/ez4cywa/Alchemy-Stars?label=stable)](https://github.com/ez4cywa/Alchemy-Stars/releases/tag/v1.4.0)
[![Windows x64](https://img.shields.io/badge/Windows-x64-0078D4)](https://github.com/ez4cywa/Alchemy-Stars/releases/download/v1.4.0/AlchemyStars-1.4.0-win-x64-shadcn.zip)
[![GPL-3.0](https://img.shields.io/badge/license-GPL--3.0-blue)](fork/AlchemyStars/LICENSE)

[**Download 1.4.0 for Windows**](https://github.com/ez4cywa/Alchemy-Stars/releases/download/v1.4.0/AlchemyStars-1.4.0-win-x64-shadcn.zip) · [Quick start](#quick-start) · [User guide](https://github.com/ez4cywa/Alchemy-Stars/blob/codex/avalonia-aot/docs/avalonia-aot-user-guide.md) · [Report an issue](https://github.com/ez4cywa/Alchemy-Stars/issues)

</div>

Blend animation layers, assemble CAST model parts, pair left and right animations, and export to Maya, Blender or other tools. Alchemy Stars 1.4.0 uses the Avalonia desktop workbench and the .NET 11 SDK. The Windows x64 Native AOT package runs without a separate .NET or Rust installation.

![Alchemy Stars shadcn workbench with the Kilo5 dual-wield project](docs/images/shadcn-workbench-light.en-US.png)

*The Windows application showing Kilo5 dual-wield in the default shadcn theme. [Chinese screenshot](docs/images/shadcn-workbench-light.zh-CN.png).*

## Downloads

| Build | Download | Run after extracting |
| --- | --- | --- |
| **1.4.0 · shadcn workbench** | [Windows x64 ZIP](https://github.com/ez4cywa/Alchemy-Stars/releases/download/v1.4.0/AlchemyStars-1.4.0-win-x64-shadcn.zip) · [SHA-256](https://github.com/ez4cywa/Alchemy-Stars/releases/download/v1.4.0/AlchemyStars-1.4.0-win-x64-shadcn.zip.sha256) | `AlchemyStars.Avalonia.exe` |
| 1.4.0 · original build | [Release assets](https://github.com/ez4cywa/Alchemy-Stars/releases/tag/v1.4.0) | `AlchemyStars.Avalonia.exe` |
| 1.1.9 · legacy WPF | [Release assets](https://github.com/ez4cywa/Alchemy-Stars/releases/tag/v1.1.9) | `Alchemy Stars.exe` |

The shadcn build retains version **1.4.0**. Download it directly if you already run 1.4.0. Extract the full archive to keep its native DLLs and `Converters` folder together. FBX conversion uses a local Maya or Blender installation. Find the corresponding [Avalonia source](https://github.com/ez4cywa/Alchemy-Stars/tree/codex/avalonia-aot) and [release notes](https://github.com/ez4cywa/Alchemy-Stars/releases/tag/v1.4.0).

## Quick start

1. Open **Model parts** and import your hands, weapon and attachments.
2. Add an animation and optional layers in **Animation blend**. For MW4 Kilo5, add both reload clips and choose **Dual merge → Pair source tasks**.
3. Build the preview, choose an output folder and export. Projects retain asset paths. Reselect the assets when moving a project to another machine.

| Workspace | Use it to |
| --- | --- |
| Animation blend | Layer animations, configure hand poses and IK, and export CAST, FBX, SMD or SEAnim |
| Model parts | Classify and assemble hands, weapons and attachments with their skeleton and skinning |
| Dual merge | Pair left/right Kilo5 clips, inspect orbit or camera views and export companion weapon models |
| Model merger | Merge CAST groups, inspect independent previews and fill ammunition slots with the ModelMergerGUI 2.5.0 core |
| COD weapon DB | Search weapon codenames and blueprints offline, with optional database and icon downloads |

The main interface supports English and Simplified Chinese. Settings offers light, dark and system appearance. The native package processes assets locally. Unity workflows use exported formats such as FBX.

[Dual-wield guide](https://github.com/ez4cywa/Alchemy-Stars/blob/codex/avalonia-aot/docs/dual-wield.zh-CN.md) · [Model merger guide](https://github.com/ez4cywa/Alchemy-Stars/blob/codex/avalonia-aot/docs/model-merger.zh-CN.md) · [Build and validation](https://github.com/ez4cywa/Alchemy-Stars/blob/codex/avalonia-aot/docs/engineering-workflow.zh-CN.md)

## Contributors & acknowledgements

### Project maintainer

[**@ez4cywa**](https://github.com/ez4cywa) maintains Alchemy Stars and the integrated [ModelMergerGUI](https://github.com/ez4cywa/ModelMergerGUI) project, guiding the workflows, integration and releases.

### Upstream authors and projects

| Author / project | Contribution used by Alchemy Stars |
| --- | --- |
| [Scobalula](https://github.com/Scobalula) · [Alchemist](https://github.com/Scobalula/Alchemist) | Original application, batch composition workflow and foundation of this fork |
| [Scobalula](https://github.com/Scobalula) · [RedFox](https://github.com/Scobalula/RedFox) | Animation processing and conversion pipeline, including the project's CAST integration |
| [dtzxporter](https://github.com/dtzxporter) · [CAST](https://github.com/dtzxporter/cast) | CAST format library and Maya / Blender import components |
| [ez4cywa](https://github.com/ez4cywa) · [ModelMergerGUI](https://github.com/ez4cywa/ModelMergerGUI) | CAST merging, ammunition filling and preview analysis core integrated in preview.31 |

Upstream attribution is separate from direct contributions to this repository. Original copyright notices and license texts remain with the vendored sources; see the third-party notices above.

### Contribute

Code fixes, reproducible bug reports, documentation, translations and asset-compatibility checks are welcome. Submit an [Issue](https://github.com/ez4cywa/Alchemy-Stars/issues) or [Pull Request](https://github.com/ez4cywa/Alchemy-Stars/pulls) with the target source branch and verification steps. Contributors with merged commits are recorded in [GitHub's contribution history](https://github.com/ez4cywa/Alchemy-Stars/graphs/contributors).

GitHub generates the sidebar Contributors list from commit attribution. This acknowledgement section does not add upstream authors to that list or assign repository commits to them.

## Legacy WPF 1.1.9 guide

<details>
<summary>Expand WPF usage, upstream improvements, Maya 2025 validation and build instructions</summary>

The sections below describe the WPF 1.1.9 workflow. See the Avalonia guide above for 1.4.0.

Alchemy Stars (炼金之星) is a production-focused improvement of [Scobalula/Alchemist](https://github.com/Scobalula/Alchemist) for Windows, first-person CAST weapon assets, and Autodesk Maya 2025. It retains Alchemist's WPF batch interface and RedFox animation pipeline while completing a reliable model-and-animation export workflow.

The maintained source lives in `fork/AlchemyStars` and pins the matching RedFox revision to keep builds reproducible. The earlier standalone rewrite remains preserved on the `independent-rewrite-v1` branch and is no longer the active implementation.

## Improvements over upstream Alchemist

| Area | Upstream Alchemist | Alchemy Stars 1.1.9 |
| --- | --- | --- |
| Maya model and animation | Import behavior can leave duplicate skeletons or lose weapon motion | Uses hierarchy-aware bone identities, remaps skin weights, and emits one baked animation per file |
| Output formats | Primarily CAST / SEAnim | Adds real FBX and native SMD while retaining CAST / SEAnim |
| FBX workflow | Not provided | Detects the local Maya installation and uses the official `fbxmaya` plug-in without bundling a large conversion runtime |
| Asset import | Primarily the original UI controls | System file dialogs, editable/pasteable path fields, targeted path drops, blank-area context menus, and `Shift+F10`; drops over animation layers are routed there first |
| Localization | Original UI capability | Follows the system language by default, can be pinned to Simplified Chinese or English, and refreshes open About content |
| Continuity | Project files retain absolute paths | Also remembers recent animation, layer, model, project, and output folders by category |
| UI and distribution | Original settings layout and icons | Purpose-specific icons, unclipped tabbed settings, protected language/About controls, and a compact framework-dependent package |
| Regression validation | Upstream examples | Preserves the original MP5 examples byte-for-byte and validates CAST, FBX, SMD, IK, skinning, and weapon motion with real Hawk, 1911 and P27 assets |

Alchemy Stars keeps the upstream animation-layer concepts intact. Attribution and licenses for Alchemist, RedFox, and the CAST components are included in every release package.

## Highlights

- Preserves distinct same-name bones: the wrist helper remains `j_gun`, while the weapon root becomes `j_gun__weapon` under `tag_weapon`. Model, skin and animation exports share one mapping.
- Normalizes model order as ViewHands → Weapon → Attachment and physically combines all parts before export.
- Keeps every mesh, material, and remapped skin weight in each CAST while including exactly one selected baked animation.
- Preserves Normal, Additive, Gesture, GesturePose, positive offsets, and negative offsets through the RedFox sampling pipeline.
- Rejects cyclic IK targets and fixes two-bone IK and animation-clone state loss.
- Restores layer and part ownership after project loading so reorder, remove, and drag operations remain usable.
- Supports `.cast`, `.fbx`, `.smd`, and `.seanim`; SMD contains the full skeleton and per-frame local transforms, while FBX preserves models, skinning, and animation through Maya.
- Optionally writes a true animation-only CAST with no model, mesh, material, or skin data; full-scene CAST remains the default.
- Optionally bakes only bones referenced by the base animation, poses, layers, or IK, while automatically retaining any indirectly changed bone and falling back to all bones for unknown solvers.
- Uses system file dialogs for animation, pose-layer, model, project, and output paths; each path box also accepts typed, pasted, or directly dropped paths and remembers the most recent folder for its category.
- Leaves the output folder blank for every newly imported animation. Export therefore requires an explicit destination and cannot silently replace a same-named source CAST; existing projects retain their saved destinations.
- Offers Follow System, Simplified Chinese, and English interface modes.
- Keeps all completion, warning, and error dialogs centered over the application; long diagnostics are scrollable and copyable.
- Uses a redesigned alchemy-flask-and-star application icon and function-specific toolbar icons.

## Download and use

Download the app ZIP from the [stable 1.1.9 release](https://github.com/ez4cywa/Alchemy-Stars/releases/tag/v1.1.9), extract it, and run:

`Alchemy Stars.exe`

The app starts with an empty batch. Use the toolbar buttons, the folder buttons beside path fields, or the context menus to select assets with the system file browser. Existing path boxes remain editable: type or paste a path, or drop a CAST file directly on its intended field. Dropping a file on an output-folder field uses that file's containing directory.

For safety, a newly imported animation has no default output folder. Choose, paste, type, or drop an output destination before exporting. This prevents a same-named `.cast` output from overwriting the input animation. Replacing the input animation does not repopulate the destination, while an output folder explicitly stored in an existing `.aprj` remains unchanged.

Open **Settings → Output** to choose `.cast`, `.fbx`, `.smd`, or `.seanim` as the default output format. For `.cast`, **Animation-only CAST** omits the complete model scene. **Bake relevant bones only** reduces baked curves to source-animation, pose, layer, IK, and indirectly changed bones. Both options apply immediately, are remembered globally, and are stored in project files.

Relevant-bone baking is off by default for maximum compatibility. It is safe for a full-scene export when the retained curves pass validation. When importing an animation-only CAST onto an existing rig, use the exact matching skeleton in a clean bind pose; otherwise leave this option off. SMD must still write a complete pose on every frame. FBX requires a locally installed Maya, with Maya 2025 preferred.

On the Animation page, right-click anywhere in the main list—including blank space—and choose **Import animations…**. The animation-layer area has its own **Import animation layers…** menu. When an external file is dropped over an animation-layer area, that hovered animation takes priority over the outer selection. The Model Parts list offers the same blank-area right-click workflow. All lists also support `Shift+F10`.

Each batch entry produces a separate file containing one baked animation. Project files store absolute paths; after moving to another computer, reselect the assets and output directory, then use **Save Project As**.

## Standard examples

The release directory and ZIP include the complete `Example` folder. `MP5Base.aprj` and `MP5Grip.aprj` are migrated directly from upstream Alchemist and remain byte-identical. `manifest.json` records the required files, structure, and checksums. Improved Hawk sprint, idle, and batch projects live under `Example/Hawk`.

After extracting a release, open `Example/README.en-US.md`; the Chinese guide is `Example/README.zh-CN.md`. Online copies are available in the [English example guide](https://github.com/ez4cywa/Alchemy-Stars/blob/main/fork/AlchemyStars/Example/README.en-US.md) and [Chinese example guide](https://github.com/ez4cywa/Alchemy-Stars/blob/main/fork/AlchemyStars/Example/README.zh-CN.md).

Examples are not loaded automatically. Open or drop an `.aprj` file, or pass it as a command-line argument. Future Hawk sprint checks use `Example/Hawk/HawkSprint.aprj` as the single source of truth: idle base animation, two ordered additive layers, IK, model parts, format, and output naming all come from that project.

## Maya 2025

The release `MayaPlugin` directory contains the CAST importer. Copy `cast.py` and `castplugin.py` into a Maya script or plug-in path, load `castplugin.py` in Plug-in Manager, and import the generated CAST through **File → Import**.

For FBX, Alchemy Stars locates the local Maya installation and invokes `fbxmaya`. Set `ALCHEMY_STARS_MAYAPY` to select a particular `mayapy.exe`. Conversion is isolated in an ASCII-only temporary workspace, so Chinese Windows user names, output folders, and output file names remain supported despite the Maya 2025 FBX plug-in's path limitation. Enable **Fill Timeline** when manually importing FBX into Maya.

The Hawk sprint release artifact has been tested headlessly in Maya 2025 with:

- 215 joints, one skeleton root, and separate wrist-helper and weapon-root joints;
- 21 imported and visible skinned meshes;
- 1,290 translation/rotation curves with every transform channel keyed on every frame;
- 30 FPS and a 0–66 playback range;
- left-hand IK validated against the physically reachable target;
- preserved right-hand and weapon motion, with the weapon root following `tag_weapon`.

The relevant-bone Hawk variant retains 121 of 215 bones. Every retained transform curve is compared with the full bake, every omitted target is confirmed to remain at bind pose, and the reduced full-scene CAST is imported separately in Maya 2025.

The 1.1.8 weapon regression also covers the original 1911 project and P27 ADS. It compares every joint at every frame across full, selective and animation-only CAST, independently assembled source rigs, FBX, and SMD. Source-animation references normalize quantized quaternions and sample short additive layers across the full range before Maya import; this preserves the represented rotations and the original project's persistent-offset semantics. Results are recorded in `fork/AlchemyStars/output/weapon-regression/weapon-regression.maya2025.json`.

For weapon parts with an empty parent, a unique `tag_weapon` is resolved during export; otherwise export asks for a parent. Existing explicit parents are honored. Set older Hawk projects that used `j_gun` to `tag_weapon` and re-export into a new destination. Animation-only files must be used with the matching 1.1.8 skeleton; old merged scenes need to be regenerated.

The generated report is `fork/AlchemyStars/output/sat_vm_ar_hawk_sprint_alchemy_stars.maya2025.json`.

## Build and validation

Development requires the .NET 9 SDK. The compact Windows x64 release is framework-dependent and requires the [.NET 9 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/9.0); it does not bundle .NET or Maya.

```powershell
.\scripts\run-tests.ps1
.\scripts\build-release.ps1
```

`run-tests.ps1` builds the improved upstream project, verifies that the standard MP5 examples were not modified, generates actual Hawk CAST/SMD/FBX outputs, and reimports full and relevant-bone CAST plus FBX into Maya 2025 when available. It checks the skeleton, meshes, skinning, frame range, IK, weapon animation, animation-only CAST contents, retained-curve equivalence, weapon-first model ordering, and Chinese TEMP/output paths and names. The UI smoke suite checks centered dialogs, the protected language/About layout, settings clipping, four format choices, output-option accessibility, three language modes, toolbar controls, and context imports.

Every functional release change increments at least the patch version; this version is `1.1.9`.

The 1.1.9 UI audit fixes the clipped About icon, toolbar overflow, cramped layer paths, and low-contrast controls. See the [UI audit and validation notes](design-system/alchemy-stars/pages/ui-audit-1.1.9.md) for coverage and limitations.

## Source and licenses

- Improved Alchemist source: `fork/AlchemyStars`, GPL-3.0; see `fork/AlchemyStars/LICENSE`.
- Pinned RedFox revision: `fork/RedFox` Git submodule.
- Maya CAST plug-in: `third_party/cast`, MIT; see `THIRD_PARTY_NOTICES.md`.

Upstream baseline: Alchemist `d86da66536ed3bf304a5cb7142d360fb934f73fb`; RedFox `7031da79614d1d979b1f17cae9d4bda2c699fd53`.

</details>
