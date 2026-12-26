namespace Vmc.Client;

/// <summary>Who sends a message, in the protocol's terms.</summary>
public enum VmcDirection
{
    /// <summary>A performer, which makes the motion, sends it to a marionette, which shows it.</summary>
    ToMarionette,

    /// <summary>A marionette or an assistant sends it to a performer.</summary>
    ToPerformer,

    /// <summary>Either side sends it.</summary>
    Both,
}
