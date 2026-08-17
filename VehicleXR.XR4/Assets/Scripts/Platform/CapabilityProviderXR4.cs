using UnityEngine;
using VehicleXR.Shared.Capabilities;

namespace VehicleXR.XR4
{
    public class CapabilityProviderXR4 : ICapabilityProvider
    {
        public string PlatformName => "Varjo XR-4";
        public bool SupportsPassthrough => true;
        public bool IsHDRP => true;
        public AssetQualityTier AssetQualityTier => AssetQualityTier.Desktop;
        public bool PrefersHandTracking => false; // controllers by default; flip per-scene if needed
    }

    /// <summary>
    /// Drop this on an object in your bootstrap/scene-0 for the XR4 project.
    /// Registers the XR4 capability provider before anything else runs.
    /// </summary>
    public class XR4Bootstrap : MonoBehaviour
    {
        private void Awake()
        {
            if (!PlatformManager.IsRegistered)
                PlatformManager.Register(new CapabilityProviderXR4());
        }
    }
}
