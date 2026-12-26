namespace Vmc.Client;

/// <summary>A vendor's own message under <c>/VMC/Thru/</c>. A performer passes it on to its marionette unchanged.</summary>
/// <remarks>Since protocol 2.6, which gives it a text and optionally a number.</remarks>
public sealed record VmcThruMessage : VmcMessage
{
    /// <summary>What the address of every vendor message starts with.</summary>
    public const string Prefix = "/VMC/Thru/";

    /// <summary>Initializes a new instance of the <see cref="VmcThruMessage"/> class.</summary>
    /// <param name="message">The message, at an address that starts with <see cref="Prefix"/>.</param>
    /// <exception cref="ArgumentException">The address starts with something else.</exception>
    public VmcThruMessage(OscMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        Message = IsThru(message)
            ? message
            : throw new ArgumentException(
                $"The address of a vendor message starts with '{Prefix}': '{message.Address}'.",
                nameof(message)
            );
    }

    /// <summary>Gets the message.</summary>
    public OscMessage Message { get; }

    /// <inheritdoc/>
    public override VmcDirection Direction => VmcDirection.Both;

    /// <inheritdoc/>
    public override OscMessage ToOsc() => Message;

    internal static bool IsThru(OscMessage message) =>
        message.Address.StartsWith(Prefix, StringComparison.Ordinal);
}
