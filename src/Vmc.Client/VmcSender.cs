using System.Net;

namespace Vmc.Client;

/// <summary>Sends VMC messages to an application.</summary>
/// <param name="host">The application's host name or address.</param>
/// <param name="port">Its port: <see cref="VmcPorts.Performer"/> or <see cref="VmcPorts.Marionette"/> unless it is set to another.</param>
public sealed class VmcSender(string host, int port) : IDisposable
{
    private readonly OscUdpSender _udp = OscUdpSender.Create(host, port);

    /// <summary>Gets where the messages go.</summary>
    public EndPoint Target => _udp.Target;

    /// <summary>Sends a message.</summary>
    /// <param name="message">The message.</param>
    /// <param name="ct">Cancels the sending.</param>
    /// <returns>A task that ends when it is sent.</returns>
    public ValueTask SendAsync(VmcMessage message, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        return _udp.SendAsync(message.ToOsc(), ct);
    }

    /// <summary>Sends messages that belong together, such as a pose, in as few datagrams as they fit.</summary>
    /// <param name="messages">The messages.</param>
    /// <param name="ct">Cancels the sending.</param>
    /// <returns>A task that ends when they are sent.</returns>
    public ValueTask SendFrameAsync(
        IEnumerable<VmcMessage> messages,
        CancellationToken ct = default
    )
    {
        ArgumentNullException.ThrowIfNull(messages);
        return _udp.SendBundleAsync(messages.Select(static message => message.ToOsc()), ct: ct);
    }

    /// <inheritdoc/>
    public void Dispose() => _udp.Dispose();
}
