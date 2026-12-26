namespace Vmc.Client;

/// <summary>The ports applications listen on unless told otherwise.</summary>
public static class VmcPorts
{
    /// <summary>The port of a marionette, which shows the avatar.</summary>
    public const int Marionette = 39539;

    /// <summary>The port of a performer, on which it takes what assistants send.</summary>
    public const int Performer = 39540;
}
