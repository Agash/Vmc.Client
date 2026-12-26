namespace Vmc.Client;

/// <summary>How a performer calibrates.</summary>
public enum CalibrationMode
{
    /// <summary>For virtual reality.</summary>
    Normal = 0,

    /// <summary>For mixed reality.</summary>
    MixedReality = 1,

    /// <summary>For mixed reality, with the floor corrected.</summary>
    MixedRealityFloorFix = 2,
}
