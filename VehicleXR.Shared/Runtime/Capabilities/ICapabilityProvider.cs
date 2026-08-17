namespace VehicleXR.Shared.Capabilities
{
    /// <summary>
    /// Relative asset quality tier. Drives which Addressables group variant
    /// gets loaded for a given headset (mesh LOD, texture resolution, etc).
    /// </summary>
    public enum AssetQualityTier
    {
        Mobile,   // Quest 2 — aggressive LOD, compressed textures
        Desktop   // XR-4 — tethered PC, full fidelity
    }

    /// <summary>
    /// Everything shared code needs to know about the current platform,
    /// without ever asking "is this XR4 or Quest 2" directly. Each project
    /// provides its own implementation and registers it with PlatformManager
    /// at startup (see bootstrap scene in each project).
    /// </summary>
    public interface ICapabilityProvider
    {
        /// <summary>Human-readable platform name, for logging/debug UI only.</summary>
        string PlatformName { get; }

        /// <summary>True on XR-4 (color passthrough available). Always false on Quest 2.</summary>
        bool SupportsPassthrough { get; }

        /// <summary>True if this project is running HDRP (XR-4), false if URP (Quest 2).</summary>
        bool IsHDRP { get; }

        /// <summary>Which Addressables/quality tier this platform should load.</summary>
        AssetQualityTier AssetQualityTier { get; }

        /// <summary>True if hand tracking should be preferred over controllers when available.</summary>
        bool PrefersHandTracking { get; }
    }
}
