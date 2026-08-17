using UnityEngine;

namespace VehicleXR.Shared.Capabilities
{
    /// <summary>
    /// Central access point for the active platform's capabilities.
    /// Each project's bootstrap scene must call Register() once, before any
    /// shared interaction/measurement/Addressables code runs — typically
    /// from a scene-0 bootstrap MonoBehaviour's Awake().
    ///
    /// Nothing downstream should ever check "is this XR4" — always ask
    /// PlatformManager.Current for the relevant capability instead. That's
    /// what keeps interaction/measurement/annotation code identical across
    /// both projects.
    /// </summary>
    public static class PlatformManager
    {
        public static ICapabilityProvider Current { get; private set; }

        public static void Register(ICapabilityProvider provider)
        {
            if (Current != null)
            {
                Debug.LogWarning(
                    $"[PlatformManager] Capability provider already registered as " +
                    $"'{Current.PlatformName}'. Overwriting with '{provider.PlatformName}'.");
            }

            Current = provider;
            Debug.Log($"[PlatformManager] Registered platform: {provider.PlatformName} " +
                      $"(HDRP={provider.IsHDRP}, Passthrough={provider.SupportsPassthrough}, " +
                      $"Tier={provider.AssetQualityTier})");
        }

        public static bool IsRegistered => Current != null;
    }
}
