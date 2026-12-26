namespace Vmc.Client;

/// <summary>What happened on a VR controller.</summary>
public enum ControllerInputKind
{
    /// <summary>A button went up.</summary>
    Released = 0,

    /// <summary>A button went down.</summary>
    Pressed = 1,

    /// <summary>A stick or trackpad moved.</summary>
    AxisChanged = 2,
}
