using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using VehicleXR.Shared.Capabilities;

namespace VehicleXR.Shared.Interaction
{
    /// <summary>
    /// Base interactable for vehicle parts. Sits on top of XRI's
    /// XRGrabInteractable so grab physics/attach behavior comes for free;
    /// this layer adds the vehicle-inspection-specific modes (inspect,
    /// measure-point placement, annotation) that are identical whether
    /// the input came from a Varjo controller, Varjo hand tracking, or
    /// a Quest Touch controller — XRI + the shared InputActionAsset
    /// already normalized that by the time events reach here.
    ///
    /// Platform-specific behavior (e.g. skip fine haptic detail on Quest 2,
    /// or gate a feature behind SupportsPassthrough) should be resolved via
    /// PlatformManager.Current, never via a direct platform check.
    /// </summary>
    [DisallowMultipleComponent]
    public class VehicleInteractable : XRGrabInteractable
    {
        public enum InteractionMode
        {
            Inspect,    // free rotate/examine, no grab-follow
            Measure,    // placing measurement points on this part
            Annotate    // attaching a note/marker to this part
        }

        [Header("Vehicle Part")]
        [Tooltip("Stable identifier matching the part in your CATIA-derived vehicle data (e.g. VehicleRecord part IDs).")]
        [SerializeField] private string partId;

        [Header("Mode")]
        [SerializeField] private InteractionMode currentMode = InteractionMode.Inspect;

        [Header("Events")]
        public UnityEvent<string> OnPartSelected;          // partId
        public UnityEvent<string, Vector3> OnMeasurePointPlaced; // partId, world point
        public UnityEvent<string, InteractionMode> OnModeChanged;

        public string PartId => partId;
        public InteractionMode CurrentMode => currentMode;

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            OnPartSelected?.Invoke(partId);

            switch (currentMode)
            {
                case InteractionMode.Measure:
                    PlaceMeasurePoint(args.interactorObject.transform.position);
                    break;
                case InteractionMode.Annotate:
                    // Annotation UI hookup goes here once the annotation
                    // system is built — kept as a stub so this compiles
                    // and is wired into both projects identically.
                    break;
                case InteractionMode.Inspect:
                default:
                    // Default XRGrabInteractable follow behavior handles this.
                    break;
            }
        }

        public void SetMode(InteractionMode mode)
        {
            if (currentMode == mode) return;
            currentMode = mode;
            OnModeChanged?.Invoke(partId, currentMode);
        }

        private void PlaceMeasurePoint(Vector3 worldPoint)
        {
            OnMeasurePointPlaced?.Invoke(partId, worldPoint);
        }

        /// <summary>
        /// Example of the pattern for anything that needs to branch on
        /// platform capability rather than "is this XR4 or Quest" —
        /// e.g. richer haptics on desktop-class hardware.
        /// </summary>
        protected bool ShouldUseHighFidelityHaptics()
        {
            return PlatformManager.IsRegistered &&
                   PlatformManager.Current.AssetQualityTier == AssetQualityTier.Desktop;
        }
    }
}
