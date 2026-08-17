# XR4 Test Scene — Setup Guide

Unity version: **2022.3 LTS**. Render pipeline: **HDRP**. XR provider: **Varjo
native** (not Unity OpenXR — see note below).

## Why native Varjo, not OpenXR

Varjo's own docs recommend against routing through Unity's OpenXR plugin: you
lose Varjo-specific extensions (quad-view rendering, foveated rendering) and
only get generic OpenXR features. XR Plug-in Management should have **Varjo**
checked, not OpenXR, for this project.

## Setup (do this once)

1. Create a new Unity 2022.3 LTS project, **3D (HDRP)** template, anywhere
   outside the repo.
2. Close Unity. Copy that project's `Assets/`, `Packages/`, `ProjectSettings/`
   into this repo's `VehicleXR.XR4/` folder — this merges alongside the
   `Assets/Scripts/Platform/CapabilityProviderXR4.cs` already in git.
3. Unity Hub → Add project from disk → open `VehicleXR.XR4/`.
4. Package Manager:
   - `+` → Add package from git URL → `https://github.com/varjocom/VarjoUnityXRPlugin.git`
   - Install **XR Interaction Toolkit**, import the **Starter Assets** sample
   - `+` → Add package from disk → `../VehicleXR.Shared/package.json`
5. Project Settings → XR Plug-in Management → check **Varjo**
6. Project Settings → Quality → HDRP Asset → Color Buffer Format → `R16G16B16A16`

## Build the test scene

1. Menu bar → **VehicleXR → Build XR4 Test Scene**
   This creates `Assets/Scenes/XR4_TestScene.unity` with a ground plane,
   directional light, and a `TestVehiclePart_Door` cube already wired up
   with `VehicleInteractable` (grabbable, Inspect mode by default).
2. Add the XR rig manually (varies by XRI sample version, so this stays a
   manual drag-in rather than scripted):
   - From the imported Starter Assets sample, drag the **XR Origin (Action-based)**
     prefab into the scene.
   - On its ray/direct interactor components, point the Input Action
     References at the actions in
     `VehicleXR.Shared/Runtime/Input/VehicleXR.inputactions`
     (`Select`, `Activate`) instead of the sample's default action asset.
3. File → Save (scene is already at `Assets/Scenes/XR4_TestScene.unity`).

## Test on XR-4

1. Make sure **Varjo Base** is running and the headset is connected/tracking.
2. Build Settings → confirm platform is **PC, Mac & Linux Standalone / Windows**.
3. Press Play in the editor (Varjo supports Play Mode testing directly — no
   build required for a first pass) with the headset on.
4. You should see the ground plane and the test cube. Reach out with a
   controller, pull the trigger (`Select` action) near the cube — it should
   grab and follow the controller per `XRGrabInteractable`'s default behavior.

If the headset doesn't pick up tracking in Play Mode, check the Console for
which XR loader actually initialized — if it says OpenXR instead of Varjo,
recheck step 5 above and the plug-in provider order in XR Plug-in Management.

## Next

Once this confirms grab/inspect works, we'll wire in `MeasurePoint` and
`ToggleAnnotationMode` against real interaction feedback, then move to the
HDRP clip-section shader.
