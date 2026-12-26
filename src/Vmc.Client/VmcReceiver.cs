using System.Net;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

namespace Vmc.Client;

/// <summary>Receives the VMC messages that arrive on a port, from the moment it is created.</summary>
/// <param name="port">The port: <see cref="VmcPorts.Marionette"/> or <see cref="VmcPorts.Performer"/> by custom, or 0 for a free one.</param>
/// <param name="bind">The local address; loopback when left out, so nothing arrives from other machines.</param>
/// <param name="loggerFactory">Makes the logger for problems while receiving.</param>
public sealed class VmcReceiver(
    int port,
    IPAddress? bind = null,
    ILoggerFactory? loggerFactory = null
) : IDisposable
{
    private readonly OscUdpReceiver _udp = new(
        port,
        bind,
        loggerFactory?.CreateLogger<OscUdpReceiver>()
    );

    /// <summary>Gets the port it listens on.</summary>
    public int Port => _udp.Port;

    /// <summary>Reads the messages in the order they arrive. What is not VMC is left out.</summary>
    /// <param name="ct">Ends the reading.</param>
    /// <returns>The messages, until the reading is canceled or the receiver disposed.</returns>
    public async IAsyncEnumerable<VmcMessage> ReadAllAsync(
        [EnumeratorCancellation] CancellationToken ct = default
    )
    {
        await foreach (OscReceived received in _udp.ReadAllAsync(ct).ConfigureAwait(false))
        {
            foreach (OscMessage message in received.Packet.Flatten())
            {
                if (VmcMessage.Read(message) is { } vmc)
                {
                    yield return vmc;
                }
            }
        }
    }

    /// <inheritdoc/>
    public void Dispose() => _udp.Dispose();
}
