using OpenSoundControl.Core;

namespace Vmc.Client.Tests;

[TestClass]
public sealed class VmcReceiverTests(TestContext testContext)
{
    [TestMethod]
    [Timeout(10_000, CooperativeCancellation = true)]
    public async Task ReadAllAsync_FrameAmongOtherOsc_GivesItsMessagesInOrderAsync()
    {
        CancellationToken ct = testContext.CancellationToken;
        using VmcReceiver receiver = new(port: 0);
        using VmcSender sender = new("127.0.0.1", receiver.Port);
        using var other = OscUdpSender.Create("127.0.0.1", receiver.Port);
        VmcMessage[] frame = [new BlendShapeValue("A", 0.5f), new BlendShapeApply()];

        await other.SendAsync(new OscMessage("/avatar/parameters/Smile", 1f), ct);
        await sender.SendFrameAsync(frame, ct);
        await sender.SendAsync(new RelativeTime(1), ct);

        Assert.AreSequenceEqual(
            [.. frame, new RelativeTime(1)],
            await receiver.ReadAllAsync(ct).Take(3).ToListAsync(ct)
        );
    }
}
