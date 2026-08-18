# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repo layout

This is **not** a single Unity project — it's two Unity projects plus one shared UPM package, sharing one git repo:

```
VehicleXR.Shared/    # Local UPM package (not a Unity project itself) — platform-agnostic C#
  Runtime/
    Capabilities/    # ICapabilityProvider + PlatformManager
    Interaction/     # VehicleInteractable (XRI-based grab/inspect/measure/annotate)
    Input/           # Shared VehicleXR.inputactions asset
VehicleXR.XR4/        # Unity project — HDRP, Varjo XR-4, Windows (tethered PC)
VehicleXR.Quest2/     # Unity project — URP, Meta Quest 2, Android (standalone)
```

Both Unity projects consume `VehicleXR.Shared` via Package Manager → **Add package
from disk** → `VehicleXR.Shared/package.json` (see `SETUP.md` for full setup steps).
Any script placed in the shared package must compile and run unmodified on both
HDRP/Windows and URP/Android.

**Current state:** `VehicleXR.Quest2` is a fully scaffolded Unity project (URP,
XRI Starter Assets 2.6.3 imported, Quest quality-tier render settings, XR Hands
sample for hand tracking) with an editor-built sample scene, a bootstrap
capability provider, and a wrist-menu controller. `VehicleXR.XR4` so far only
has its bootstrap/capability-provider script
(`Assets/Scripts/Platform/CapabilityProviderXR4.cs`) committed — the actual
Unity project (ProjectSettings, Packages manifest, HDRP setup) has not been
created yet. The current branch (`quest2-urp`) is focused on the Quest 2 side.

- `Assets/Editor/Quest2SampleSceneBuilder.cs` — menu command **VehicleXR →
  Build Quest2 Sample Scene** generates `Assets/Scenes/Quest2_SampleScene.unity`
  from scratch (ground, light, `Quest2Bootstrap`, the XRI Starter Assets rig,
  a few grabbable `VehicleInteractable` test cubes). Re-run it any time the
  scene needs rebuilding rather than hand-editing the `.unity` file.
- `Assets/Scripts/UI/VRMenuController.cs` — backs a wrist/floating menu with
  three actions: reset grabbable parts, toggle continuous-move vs.
  teleportation locomotion, and toggle which interactor set (hands vs.
  controllers) is allowed to select/grab. The toggle exists because both
  interactor sets can be simultaneously present in the rig once hand tracking
  is added, and Horizon OS switching which input is *tracked* doesn't stop
  the inactive interactor set from also trying to process input.
- Two setup guides document one-time, Editor-UI-only steps (project settings
  files are Unity-generated and not meant to be hand-edited):
  `VehicleXR.Quest2/QUEST2_SAMPLESCENE.md` (OpenXR + Android Player Settings
  for the base rig) and `VehicleXR.Quest2/QUEST2_HANDTRACKING.md` (XR Hands
  package, OpenXR Hand Tracking Subsystem feature, manual prefab surgery to
  merge hand interactors into the existing rig). Read these before touching
  XR Plug-in Management settings — they call out non-obvious gotchas, e.g.
  **Play Mode/Quest Link always uses the Desktop tab's XR Plug-in Management
  settings, never the Android tab's**, so OpenXR + an interaction profile
  must be enabled on both tabs independently; and OpenXR features must have
  their own checkbox ticked in the feature list, not just their sub-page
  settings configured.

## Working with this repo

There is no CLI build/lint/test pipeline — this is a Unity Editor project. Common
operations:

- **Open a project:** launch Unity Hub → Open → point at `VehicleXR.Quest2/` (or
  `VehicleXR.XR4/` once it exists). Editor version is pinned in
  `VehicleXR.Quest2/ProjectSettings/ProjectVersion.txt` (currently **2022.3.58f1**);
  use matching Editor version for both projects so the shared package's C# API
  surface stays identical.
- **Compile check without opening the Editor:** the `.csproj`/`.sln` files are
  Unity-generated and gitignored, so they only exist locally after the Editor has
  opened the project once. There is no `dotnet build`/`msbuild` path that doesn't
  depend on Unity's own compilation.
- **Tests:** no Unity Test Framework assembly exists yet in this repo. If adding
  tests, create an Editor/PlayMode test `.asmdef` referencing
  `VehicleXR.Shared.Runtime` and run via Unity's Test Runner window (`Window >
  General > Test Runner`) — there's no headless/CLI test command configured here.
- **Editing shared code:** edit files under `VehicleXR.Shared/Runtime/` directly;
  since both projects reference it as a package-from-disk, changes are picked up
  by both Unity Editors on next domain reload — no publish/copy step.

## Architecture: platform abstraction via ICapabilityProvider

The core design rule for this codebase: **shared/gameplay code never branches on
"is this XR4 or Quest 2."** Instead it asks the currently registered
`ICapabilityProvider` (`VehicleXR.Shared/Runtime/Capabilities/ICapabilityProvider.cs`)
for the trait it actually cares about (`SupportsPassthrough`, `IsHDRP`,
`AssetQualityTier`, `PrefersHandTracking`). On Quest 2, `PrefersHandTracking`
is `true` now that hand tracking is wired up (see `QUEST2_HANDTRACKING.md`).

- `PlatformManager` (`VehicleXR.Shared/Runtime/Capabilities/PlatformManager.cs`) is
  a static singleton holding `PlatformManager.Current`. Each project's bootstrap
  scene must call `PlatformManager.Register(...)` exactly once, before any shared
  interaction/measurement/Addressables code runs.
- Each Unity project supplies its own `ICapabilityProvider` implementation plus a
  bootstrap `MonoBehaviour` that registers it in `Awake()`:
  - Quest 2: `VehicleXR.Quest2/Assets/Scripts/Platform/CapabilityProviderQuest2.cs`
    → `CapabilityProviderQuest2` + `Quest2Bootstrap`
  - XR4: `VehicleXR.XR4/Assets/Scripts/Platform/CapabilityProviderXR4.cs` →
    `CapabilityProviderXR4` + `XR4Bootstrap`
- Drop the corresponding `*Bootstrap` component on an object in each project's
  scene-0 so it runs before anything that reads `PlatformManager.Current`.

When adding new platform-dependent behavior, extend `ICapabilityProvider` with a
new capability flag rather than checking a platform name or `#if` symbol in
shared code.

### Interaction layer

`VehicleInteractable` (`VehicleXR.Shared/Runtime/Interaction/VehicleInteractable.cs`)
subclasses XRI's `XRGrabInteractable` and adds vehicle-inspection-specific modes:
`Inspect` (free rotate/examine), `Measure` (places measurement points via
`OnMeasurePointPlaced`), `Annotate` (stub, not yet wired to UI). Each instance
carries a stable `partId` meant to match part identifiers from CATIA-derived
vehicle data. Platform-specific behavior on top of this (e.g. richer haptics on
desktop-class hardware) should be resolved via `PlatformManager.Current`, mirroring
`ShouldUseHighFidelityHaptics()`.

### Shared input

`VehicleXR.Shared/Runtime/Input/VehicleXR.inputactions` is the single
`InputActionAsset` intended to be used from both projects, with per-controller
binding profiles (Varjo controllers/hand tracking vs. Quest Touch) added as
needed rather than forking the asset per project.

## Dependencies

`VehicleXR.Shared/package.json` pins the shared package's own dependencies:
`com.unity.xr.interaction.toolkit@2.5.0`, `com.unity.inputsystem@1.7.0`, Unity
`2022.3`. Note `VehicleXR.Quest2` currently has XRI `2.6.3` Starter Assets
imported (see `Assets/Samples/`) — keep an eye on drift between the package's
declared XRI version and what's actually installed in each project.
