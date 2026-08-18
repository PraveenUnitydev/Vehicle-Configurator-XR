# Quest 2 Hand Tracking — Setup Guide

Adds hand tracking alongside the existing controller rig, plus a floating
menu (Reset Scene / Toggle Locomotion / Toggle Hands-Controllers) built by
`Quest2SampleSceneBuilder`. The menu and its backing script
(`Assets/Scripts/UI/VRMenuController.cs`) are already scripted and wired up
automatically. What's left is package/feature setup (Editor UI — same
reasoning as before: this is Editor-managed state I won't hand-edit) and one
piece of manual prefab surgery to bring the hand interactors into the
existing rig, which is too fiddly to script blind without being able to
press Play and check it myself.

## 1. Install packages and import the sample

1. **Window → Package Manager** → Unity Registry → install **XR Hands**
   (`com.unity.xr.hands`).
2. **Package Manager → XR Interaction Toolkit → Samples** → import **Hands
   Interaction Demo** (pulls in Shader Graph automatically if not already
   installed).

This adds `Assets/Samples/XR Interaction Toolkit/2.6.3/Hands Interaction Demo/`
with, among other things, `Prefabs/XR Origin Hands (XR Rig).prefab` — a
complete hands-only rig (hand skeleton visuals + poke/ray interactors, no
locomotion) that we're going to cannibalize rather than use wholesale, since
our existing controller rig already has the locomotion providers we want to
keep.

## 2. Enable the OpenXR Hand Tracking feature

**Project Settings → XR Plug-in Management → OpenXR**, on **both** the
Android tab (for the on-device build) and the Desktop tab (for Link
testing) — remember from last time: tick the feature's own checkbox in the
feature list itself, not just its settings:

- Check **Hand Tracking Subsystem**.

Then run **Project Validation** (same tab) and **Fix All** for anything it
flags.

## 3. Merge the hand interactors into the existing rig

Open `Assets/Scenes/Quest2_SampleScene.unity` (build it first via **VehicleXR
→ Build Quest2 Sample Scene** if you haven't).

1. Drag `Prefabs/XR Origin Hands (XR Rig).prefab` from the Hands Interaction
   Demo sample into the scene as a temporary/scratch object.
2. In the Hierarchy, find your real rig's camera anchor at
   `XR Interaction Setup > XR Origin (XR Rig) > Camera Offset` — this is
   where `Left Controller` and `Right Controller` already live.
3. On the scratch rig, expand down to its `Camera Offset` too. Drag its
   `Hand Visualizer`, `Left Hand`, and `Right Hand` objects (whatever sits
   alongside/under its Camera Offset — the exact names may differ slightly
   from what's below since I'm going off the packaged sample's source
   rather than a live Editor, so just bring over anything that isn't an
   `EventSystem`, `XR Interaction Manager`, or `Input Action Manager` — your
   scene already has one of each from the controller rig and doesn't need
   duplicates) into your real rig's `Camera Offset`, as siblings of `Left
   Controller`/`Right Controller`.
4. Delete the now-empty scratch `XR Origin Hands (XR Rig)` instance.
5. Under `Camera Offset`, create two empty GameObjects to group things for
   the menu toggle:
   - **Controllers** — move `Left Controller` and `Right Controller` under it.
   - **Hands** — move the hand objects you dragged in under it.
6. Select the **VRMenu** object in the Hierarchy. On its `VRMenuController`
   component, drag **Controllers** into the `Controllers Root` field and
   **Hands** into the `Hands Root` field.
7. Save the scene.

## 4. Test

- **Link**: put the headset on, press Play. Put your controllers down —
  Horizon OS should switch to hand tracking and your hands should appear
  where the controller models were; the ray/poke interactors should still
  let you select the grabbable cubes and press the menu buttons.
- **On-device**: Build And Run per `QUEST2_SAMPLESCENE.md`'s on-device
  section, same as before. If you get a repeat of the blank-screen/broker
  error, it's almost certainly the same class of issue as last time — a
  feature enabled in settings but not actually ticked in the feature list —
  paste me the logcat and I'll pull the manifest via adb again to confirm.
- **Toggle Hands / Controllers button**: forces one interactor set on and
  the other off, overriding whichever Horizon OS is currently tracking —
  useful if you want to guarantee only one input source is live (e.g. so
  a stray hand movement doesn't also trigger a grab while you're holding
  controllers).

## Known limitation

The `Toggle Locomotion` button flips between the rig's existing continuous
move and teleportation providers — both are still driven by controller
thumbstick/button input, since hands have no equivalent buttons. With
`Hands Root` active and `Controllers Root` inactive, locomotion input goes
away entirely (expected for a hands-only interaction demo). If you want
hand-tracking-friendly locomotion (e.g. a pinch-to-teleport gesture), that's
a follow-up piece, not covered here.
