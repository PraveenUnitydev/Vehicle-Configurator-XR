# Vehicle Inspection XR — Setup Guide

## Repo layout

```
VehicleXR-Setup/
├── VehicleXR.Shared/          # Local UPM package — platform-agnostic C#
│   └── Runtime/
│       └── Capabilities/      # ICapabilityProvider + platform implementations
├── VehicleXR.XR4/              # Unity project — HDRP, Varjo, Windows
└── VehicleXR.Quest2/           # Unity project — URP, Meta OpenXR, Android
```

`VehicleXR.Shared` is not a Unity project — it's a UPM package folder. You add it to
each project via Package Manager → **Add package from disk** → point at
`VehicleXR.Shared/package.json`. Any script placed in the shared package is now
usable, unmodified, from both projects.

## Step 1 — Create the two Unity projects

- `VehicleXR.XR4`: New project → **3D (HDRP)** template. Unity 2022 LTS or newer
  (check current Varjo compatibility page for the exact supported version — it
  changes with each Varjo SDK release).
- `VehicleXR.Quest2`: New project → **3D (URP)** template. Same Unity version if
  possible, to keep the shared package's C# API surface identical.

## Step 2 — XR Plugin Management, per project

**XR4 project:**
1. Package Manager → Add package from git URL → `https://github.com/varjocom/VarjoUnityXRPlugin.git`
2. Project Settings → XR Plug-in Management → enable **Varjo**
3. HDRP asset → Quality tab → Color Buffer Format = `R16G16B16A16` (required later for passthrough alpha)

**Quest2 project:**
1. Package Manager → install **OpenXR Plugin** + **Meta XR Feature Group** (or Meta's Unity SDK, if you prefer their higher-level toolkit)
2. Project Settings → XR Plug-in Management → Android tab → enable **OpenXR** → enable Meta Quest feature group
3. Player Settings → Android → Minimum API Level per current Quest requirements, Scripting Backend = IL2CPP, Target Architecture = ARM64

## Step 3 — Install XR Interaction Toolkit in both projects

Package Manager → **XR Interaction Toolkit** (com.unity.xr.interaction.toolkit) →
import the **Starter Assets** sample in both projects. This gives you the base
`XR Origin` rig, default `InputActionAsset`, and interactor/interactable
components we'll build the grab/inspect/measure logic on top of.

## Step 4 — Add the shared package

In both projects: Package Manager → `+` → **Add package from disk** →
select `VehicleXR.Shared/package.json`.

## What's in the shared package so far

`Capabilities/ICapabilityProvider.cs` — a small interface both platform
implementations satisfy (`SupportsPassthrough`, `IsHDRP`, `AssetQualityTier`).
Nothing in the shared logic ever branches on "is this XR4 or Quest" directly —
it asks the active `ICapabilityProvider` instead. That's what lets the same
interaction/measurement/annotation code run unmodified on both headsets, and
what the MR passthrough toggle checks before it lets you enter that mode.

## Next steps (not yet built)

1. `PlatformManager` singleton + a `CapabilityProviderXR4` / `CapabilityProviderQuest2`
   dropped into each project's bootstrap scene
2. Shared `InputActionAsset` with per-controller binding profiles (Varjo controllers/hand tracking vs Quest Touch)
3. `VehicleInteractable` — grab/inspect/measure base class on top of XRI
4. HDRP clip-section shader graph, mirroring your existing URP `ClipSection_URP` global properties
5. Addressables groups split by quality tier, keyed off `AssetQualityTier`
6. XR4 passthrough toggle (camera background + HDRP alpha buffer, per Varjo's MR docs)

Tell me which of these to build next — I'd suggest #1+#2 (platform bootstrap +
input) since everything else depends on having a working rig in both projects
first.
