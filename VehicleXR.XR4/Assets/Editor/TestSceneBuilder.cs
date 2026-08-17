using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VehicleXR.Shared.Interaction;

namespace VehicleXR.XR4.EditorTools
{
    /// <summary>
    /// Builds the non-XR-rig parts of the XR4 test scene: ground, lighting,
    /// and a single grabbable "vehicle part" cube wired up with
    /// VehicleInteractable. The XR Origin rig itself is left as a manual
    /// step (Step 5 in XR4_TESTSCENE.md) since it comes from the XR
    /// Interaction Toolkit's Starter Assets sample prefab, which varies by
    /// package version — safer to drag it in by hand than hardcode a path.
    /// </summary>
    public static class TestSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/XR4_TestScene.unity";

        [MenuItem("VehicleXR/Build XR4 Test Scene")]
        public static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Ground plane
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(3f, 1f, 3f);

            // Directional light
            var lightGO = new GameObject("Directional Light");
            var light = lightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // Test vehicle part — a simple cube standing in for a real
            // CATIA-derived mesh, positioned at a comfortable reach height.
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = "TestVehiclePart_Door";
            part.transform.position = new Vector3(0f, 1f, 0.6f);
            part.transform.localScale = Vector3.one * 0.3f;

            var interactable = part.AddComponent<VehicleInteractable>();
            // partId and mode are serialized fields — set via Inspector or
            // SerializedObject if you want to script this further. Left as
            // Inspect mode by default so grab/rotate works immediately.

            Debug.Log("[TestSceneBuilder] Ground, light, and TestVehiclePart_Door created. " +
                      "Next: add an XR Origin (XR Interaction Toolkit Starter Assets prefab), " +
                      "point its Grab Move / Ray interactors at the InputActionAsset " +
                      "at VehicleXR.Shared/Runtime/Input/VehicleXR.inputactions, " +
                      "then File > Save As > " + ScenePath);

            EditorSceneManager.SaveScene(scene, ScenePath);
            Selection.activeGameObject = part;
        }
    }
}
