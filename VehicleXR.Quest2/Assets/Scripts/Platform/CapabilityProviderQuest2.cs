using UnityEngine;
using VehicleXR.Shared.Capabilities;

namespace VehicleXR.Quest2
{
    public class CapabilityProviderQuest2 : ICapabilityProvider
    {
        public string PlatformName => "Meta Quest 2";
        public bool SupportsPassthrough => false; // no app-usable color passthrough API on Quest 2
        public bool IsHDRP => false;
        public AssetQualityTier AssetQualityTier => AssetQualityTier.Mobile;
        public bool PrefersHandTracking => true; // hand tracking added alongside controllers; see QUEST2_HANDTRACKING.md
    }

    /// <summary>
    /// Drop this on an object in your bootstrap/scene-0 for the Quest2 project.
    /// Registers the Quest2 capability provider before anything else runs.
    /// </summary>
    public class Quest2Bootstrap : MonoBehaviour
    {
        private void Awake()
        {
            if (!PlatformManager.IsRegistered)
                PlatformManager.Register(new CapabilityProviderQuest2());
        }
    }
}
