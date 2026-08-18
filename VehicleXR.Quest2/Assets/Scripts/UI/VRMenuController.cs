using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace VehicleXR.Quest2.UI
{
    /// <summary>
    /// Backs the wrist/floating menu's three buttons: reset the grabbable
    /// parts, swap locomotion between continuous-move and teleport, and swap
    /// the active interactor set between controllers and hands. The
    /// hands/controllers toggle exists because both interactor sets can be
    /// present in the rig simultaneously once hand tracking is added — see
    /// QUEST2_HANDTRACKING.md — and something has to gate which one is
    /// allowed to select/grab at a time, since Horizon OS switching which
    /// input is *tracked* doesn't stop the inactive interactor set from
    /// still trying to process input.
    /// </summary>
    public class VRMenuController : MonoBehaviour
    {
        [Header("Reset Scene")]
        [SerializeField] private Transform[] resettableParts;

        [Header("Locomotion")]
        [SerializeField] private LocomotionProvider continuousMoveProvider;
        [SerializeField] private LocomotionProvider teleportationProvider;

        [Header("Hands / Controllers")]
        [SerializeField] private GameObject controllersRoot;
        [SerializeField] private GameObject handsRoot;

        private Vector3[] _initialPositions;
        private Quaternion[] _initialRotations;
        private bool _teleportMode;
        private bool _handsActive;

        private void Awake()
        {
            _initialPositions = new Vector3[resettableParts.Length];
            _initialRotations = new Quaternion[resettableParts.Length];
            for (var i = 0; i < resettableParts.Length; i++)
            {
                _initialPositions[i] = resettableParts[i].position;
                _initialRotations[i] = resettableParts[i].rotation;
            }

            _teleportMode = teleportationProvider != null && teleportationProvider.enabled;
            _handsActive = handsRoot != null && handsRoot.activeSelf;
            ApplyLocomotionMode();
            ApplyInputMode();
        }

        public void ResetScene()
        {
            for (var i = 0; i < resettableParts.Length; i++)
            {
                var part = resettableParts[i];
                part.SetPositionAndRotation(_initialPositions[i], _initialRotations[i]);

                if (part.TryGetComponent<Rigidbody>(out var rb))
                {
                    rb.velocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
            }
        }

        public void ToggleLocomotionMode()
        {
            _teleportMode = !_teleportMode;
            ApplyLocomotionMode();
        }

        public void ToggleHandsControllers()
        {
            _handsActive = !_handsActive;
            ApplyInputMode();
        }

        private void ApplyLocomotionMode()
        {
            if (continuousMoveProvider != null) continuousMoveProvider.enabled = !_teleportMode;
            if (teleportationProvider != null) teleportationProvider.enabled = _teleportMode;
        }

        private void ApplyInputMode()
        {
            if (controllersRoot != null) controllersRoot.SetActive(!_handsActive);
            if (handsRoot != null) handsRoot.SetActive(_handsActive);
        }
    }
}
