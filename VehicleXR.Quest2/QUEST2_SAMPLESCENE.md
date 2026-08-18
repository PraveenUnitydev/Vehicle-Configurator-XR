# Quest 2 Sample Scene — Setup Guide

Unity version: **2022.3.58f1**. Render pipeline: **URP**. XR provider: **OpenXR**
(Meta Quest Support feature).

## One-time Project Settings (do this before running the scene)

The project currently has `com.unity.xr.management` installed but **no OpenXR
plugin and no loader enabled yet** (`XRGeneralSettingsPerBuildTarget.asset` has
an empty Android loader list) — this has to be done once through the Editor UI
rather than by hand-editing the settings assets, since Unity generates their
GUIDs/serialized layout itself:

1. **Window → Package Manager** → Unity Registry → install **OpenXR Plugin**.
2. **Edit → Project Settings → XR Plug-in Management** → **Android** tab → check
   **OpenXR**.
3. Still on the Android tab, open the **OpenXR** sub-page:
   - Under **Interaction Profiles**, add **Oculus Touch Controller Profile**.
   - Under **OpenXR Feature Groups**, enable **Meta Quest Support**.
4. **Edit → Project Settings → Player → Android tab**:
   - **Minimum API Level**: 29+ (check current Meta requirement — this
     project's default was still the Unity template value of 22, which is too
     low for Quest 2).
   - **Scripting Backend**: IL2CPP
   - **Target Architectures**: ARM64 only
   - Color Space is already **Linear** (correct, no change needed).

Color Buffer/quality tier settings for Quest 2 are already scaffolded under
`Assets/Settings/` (`URP-Balanced` / `URP-HighFidelity` / `URP-Performant`) —
no change needed there for this sample.

## Build the sample scene

Menu bar → **VehicleXR → Build Quest2 Sample Scene**.

This creates `Assets/Scenes/Quest2_SampleScene.unity` with:

- Ground plane + directional light
- `Quest2Bootstrap` (registers `CapabilityProviderQuest2` with
  `PlatformManager`, per the shared platform-abstraction pattern)
- The XRI Starter Assets **XR Interaction Setup** rig — `EventSystem`, `XR
  Interaction Manager`, `Input Action Manager` (wired to `XRI Default Input
  Actions.inputactions`), and the `XR Origin (XR Rig)` with:
  - **Left thumbstick** — continuous move (walk around)
  - **Right thumbstick** — snap turn
  - **Grip** — grab move (pull yourself through space)
  - **Trigger** — select/grab on either controller
- Three grabbable `VehicleInteractable` test cubes (`TestVehiclePart_Door`,
  `_Mirror`, `_Hood`) at a comfortable reach height, left in `Inspect` mode

## Test it

- **In-headset via Quest Link/Air Link**: connect the headset, press Play in
  the Editor. Note the Editor **always uses the Desktop tab's XR Plug-in
  Management settings for Play Mode, regardless of the Android tab** — so
  OpenXR + an interaction profile must also be enabled under the **Desktop**
  tab (separately from Android, below) for Link testing to work at all.
- **No headset available**: Package Manager → XR Interaction Toolkit →
  Samples → import **XR Device Simulator** to drive the rig with mouse/keyboard
  in Play Mode instead.
- **On-device (standalone APK)**: see below.

## On-device build (standalone APK)

This is what the **Android** tab of XR Plug-in Management and Android Player
Settings actually govern — separate from, and in addition to, the Desktop-tab
setup used for Link testing above.

1. **XR Plug-in Management → Android tab** → check **OpenXR**, then on its
   **OpenXR** sub-page: add **Oculus Touch Controller Profile** under
   Interaction Profiles, and enable **Meta Quest Support** under OpenXR
   Feature Groups.
2. **Project Settings → Player → Android tab → Other Settings**:
   - **Minimum API Level**: raise from the template default of **22** to
     **29+** (check Meta's current minimum before publishing — it moves).
   - **Scripting Backend**: **IL2CPP** (Mono can't target ARM64, which Quest
     requires).
   - **Target Architectures**: **ARM64** only.
   - Graphics APIs and Texture Compression are already set correctly for
     Quest (Vulkan primary, OpenGLES3 fallback) — no change needed there.
   - Optional but recommended before going further: **Identification** →
     Package Name is still the URP template placeholder
     (`com.UnityTechnologies.com.unity.template.urpblank`) and Company Name is
     still `DefaultCompany` — worth setting to something real
     (e.g. `com.artogames.vehiclexr`) before you have multiple builds to tell
     apart on the headset.
3. **File → Build Settings** → switch platform to **Android** if not already
   the active target, add `Quest2_SampleScene` to **Scenes In Build**.
4. On the headset: Settings → System → Developer → enable **Developer Mode**
   (requires a Meta developer account tied to the headset), then connect via
   USB and accept the "Allow USB debugging" prompt when it appears in the
   headset.
5. **Build And Run**. First launch will be from inside the headset's app
   library under "Unknown Sources".

## Next

Once movement/grab is confirmed, swap the placeholder cubes for real vehicle
part meshes and set each `VehicleInteractable`'s `partId` to match the
CATIA-derived part identifiers, per `VehicleInteractable`'s doc comment in
`VehicleXR.Shared/Runtime/Interaction/VehicleInteractable.cs`.
