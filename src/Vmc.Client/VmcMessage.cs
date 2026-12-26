namespace Vmc.Client;

/// <summary>
/// A message of the VMC protocol. Each one the protocol defines is a record of its own, and a vendor's message is a
/// <see cref="VmcThruMessage"/>; there are no others.
/// </summary>
public closed partial record VmcMessage
{
    /// <summary>Gets who sends it.</summary>
    public abstract VmcDirection Direction { get; }

    /// <summary>Reads an OSC message.</summary>
    /// <param name="message">The OSC message.</param>
    /// <returns>
    /// The message, or null when the protocol does not define its address, or when an argument is missing or of the wrong
    /// type. The protocol asks receivers to ignore those, and arguments beyond the ones it defines.
    /// </returns>
    public static VmcMessage? Read(OscMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return VmcThruMessage.IsThru(message) ? new VmcThruMessage(message) : ReadDefined(message);
    }

    /// <summary>Writes the message as OSC.</summary>
    /// <returns>The OSC message.</returns>
    public abstract OscMessage ToOsc();
}
