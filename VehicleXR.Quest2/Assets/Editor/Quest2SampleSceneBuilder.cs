using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using VehicleXR.Quest2.UI;
using VehicleXR.Shared.Interaction;

namespace VehicleXR.Quest2.EditorTools
{
    /// <summary>
    /// Builds a Quest 2 sample scene: ground, lighting, the XRI Starter
    /// Assets "XR Interaction Setup" rig (continuous move on the left
    /// thumbstick, snap turn on the right, direct+ray interactors wired to
    /// the trigger for select/grab), and a few grabbable VehicleInteractable
    /// test objects. See QUEST2_SAMPLESCENE.md for the one-time manual
    /// Project Settings steps (OpenXR, Android Player Settings) this scene
    /// depends on to actually run on device.
    /// </summary>
    public static class Quest2SampleSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Quest2_SampleScene.unity";
        private const string RigPrefabPath =
            "Assets/Samples/XR Interaction Toolkit/2.6.3/Starter Assets/Prefabs/XR Interaction Setup.prefab";

        [MenuItem("VehicleXR/Build Quest2 Sample Scene")]
        public static void BuildScene()
        {
            var rigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RigPrefabPath);
            if (rigPrefab == null)
            {
                Debug.LogError($"[Quest2SampleSceneBuilder] Could not find rig prefab at '{RigPrefabPath}'. " +
                                "Make sure the XR Interaction Toolkit 'Starter Assets' sample is imported " +
                                "(Package Manager > XR Interaction Toolkit > Samples).");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Ground plane, sized for walking-around room-scale testing.
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(5f, 1f, 5f);

            var lightGO = new GameObject("Directional Light");
            var light = lightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // Registers CapabilityProviderQuest2 with PlatformManager before
            // any shared interaction code runs, per the project's platform
            // abstraction convention.
            var bootstrapGO = new GameObject("Quest2Bootstrap");
            bootstrapGO.AddComponent<Quest2Bootstrap>();

            // XR Interaction Setup already contains EventSystem, XR
            // Interaction Manager, Input Action Manager (wired to XRI
            // Default Input Actions), and the XR Origin rig with
            // continuous move + snap turn locomotion and direct/ray
            // interactors for select/grab.
            var rigInstance = (GameObject)PrefabUtility.InstantiatePrefab(rigPrefab, scene);
            rigInstance.transform.position = Vector3.zero;

            var parts = new[]
            {
                CreateGrabbableCube("TestVehiclePart_Door", new Vector3(-0.4f, 1f, 0.6f)),
                CreateGrabbableCube("TestVehiclePart_Mirror", new Vector3(0f, 1f, 0.6f)),
                CreateGrabbableCube("TestVehiclePart_Hood", new Vector3(0.4f, 1f, 0.6f)),
            };

            CreateMenu(rigInstance, parts);

            Debug.Log("[Quest2SampleSceneBuilder] Scene built: ground, light, Quest2Bootstrap, " +
                      "XR Interaction Setup rig, 3 grabbable test parts, and a floating menu " +
                      "(Reset Scene / Toggle Locomotion / Toggle Hands-Controllers). " +
                      "Left thumbstick moves, right thumbstick snap-turns, trigger selects/grabs. " +
                      "See QUEST2_SAMPLESCENE.md for the base setup and QUEST2_HANDTRACKING.md " +
                      "for wiring hand tracking into the menu's hands/controllers toggle. Saving to " +
                      ScenePath);

            EditorSceneManager.SaveScene(scene, ScenePath);
            Selection.activeGameObject = rigInstance;
        }

        /// <summary>
        /// Builds a floating uGUI menu (world-space Canvas, 3 buttons wired
        /// to VRMenuController via persistent listeners) and locates the
        /// rig's locomotion providers so the "Toggle Locomotion" button has
        /// something to flip. The hands/controllers root fields are left
        /// unassigned here — there's no hands interactor hierarchy in the
        /// scene until you follow QUEST2_HANDTRACKING.md and wire those two
        /// references by hand in the Inspector.
        /// </summary>
        private static VRMenuController CreateMenu(GameObject rigInstance, Transform[] parts)
        {
            var menuGO = new GameObject("VRMenu");
            var controller = menuGO.AddComponent<VRMenuController>();

            var so = new SerializedObject(controller);
            var partsProp = so.FindProperty("resettableParts");
            partsProp.arraySize = parts.Length;
            for (var i = 0; i < parts.Length; i++)
                partsProp.GetArrayElementAtIndex(i).objectReferenceValue = parts[i];

            so.FindProperty("continuousMoveProvider").objectReferenceValue =
                rigInstance.GetComponentInChildren<ActionBasedContinuousMoveProvider>(true);
            so.FindProperty("teleportationProvider").objectReferenceValue =
                rigInstance.GetComponentInChildren<TeleportationProvider>(true);
            so.ApplyModifiedPropertiesWithoutUndo();

            var canvasGO = new GameObject("VRMenu Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvasGO.transform.SetParent(menuGO.transform, false);
            canvasGO.transform.position = new Vector3(-0.4f, 1.3f, 0.5f);
            canvasGO.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            canvasGO.transform.localScale = Vector3.one * 0.001f;
            var canvasRect = canvasGO.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(320f, 420f);

            var background = new GameObject("Background", typeof(Image));
            background.transform.SetParent(canvasGO.transform, false);
            background.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
            background.GetComponent<RectTransform>().sizeDelta = canvasRect.sizeDelta;

            CreateMenuButton(canvasGO.transform, "Reset Scene", new Vector2(0f, 130f), controller.ResetScene);
            CreateMenuButton(canvasGO.transform, "Toggle Locomotion", new Vector2(0f, 0f), controller.ToggleLocomotionMode);
            CreateMenuButton(canvasGO.transform, "Toggle Hands / Controllers", new Vector2(0f, -130f), controller.ToggleHandsControllers);

            return controller;
        }

        private static void CreateMenuButton(Transform parent, string label, Vector2 anchoredPosition, UnityAction onClick)
        {
            var buttonGO = new GameObject(label, typeof(Image), typeof(Button));
            buttonGO.transform.SetParent(parent, false);
            var rect = buttonGO.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(280f, 90f);
            rect.anchoredPosition = anchoredPosition;
            buttonGO.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f, 1f);

            var textGO = new GameObject("Text", typeof(Text));
            textGO.transform.SetParent(buttonGO.transform, false);
            var text = textGO.GetComponent<Text>();
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            var textRect = textGO.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var button = buttonGO.GetComponent<Button>();
            // Persistent listener (not button.onClick.AddListener) so the
            // wiring survives into the saved scene/Play Mode, same as if
            // you'd dragged it in through the Inspector.
            UnityEventTools.AddPersistentListener(button.onClick, onClick);
        }

        private static Transform CreateGrabbableCube(string objectName, Vector3 position)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = objectName;
            part.transform.position = position;
            part.transform.localScale = Vector3.one * 0.3f;
            part.AddComponent<VehicleInteractable>();
            // partId and mode are serialized fields on VehicleInteractable —
            // left at their defaults (empty partId, Inspect mode) so grab
            // works immediately; set via Inspector for real parts.
            return part.transform;
        }
    }
}
