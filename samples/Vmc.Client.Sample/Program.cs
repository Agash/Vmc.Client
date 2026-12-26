using System.Globalization;
using Vmc.Client;

// Vmc.Client.Sample listen [port]          prints what a performer sends to a marionette
// Vmc.Client.Sample blink [host] [port]    makes the avatar of a performer blink
using CancellationTokenSource stop = new();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    stop.Cancel();
};

try
{
    await (
        args is ["blink", .. string[] target]
            ? BlinkAsync(target.ElementAtOrDefault(0), PortOf(target.ElementAtOrDefault(1)))
            : ListenAsync(PortOf(args.ElementAtOrDefault(1)))
    );
}
catch (OperationCanceledException)
{
    // Ctrl+C ends the sample.
}

async Task BlinkAsync(string? host, int? port)
{
    using VmcSender performer = new(host ?? "127.0.0.1", port ?? VmcPorts.Performer);
    foreach (float value in (float[])[1, 0])
    {
        await performer.SendFrameAsync(
            [new BlendShapeValue(VrmBlendShapes.Blink, value), new BlendShapeApply()],
            stop.Token
        );
        await Task.Delay(TimeSpan.FromMilliseconds(150), TimeProvider.System, stop.Token);
    }
}

async Task ListenAsync(int? port)
{
    using VmcReceiver marionette = new(port ?? VmcPorts.Marionette);
    Console.WriteLine(
        string.Create(
            CultureInfo.InvariantCulture,
            $"Listening on {marionette.Port}. Ctrl+C stops."
        )
    );
    await foreach (VmcMessage message in marionette.ReadAllAsync(stop.Token))
    {
        Console.WriteLine(message);
    }
}

static int? PortOf(string? text) =>
    int.TryParse(text, CultureInfo.InvariantCulture, out int port) ? port : null;
