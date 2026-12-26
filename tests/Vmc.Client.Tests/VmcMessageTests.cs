using System.Collections.Immutable;
using System.Numerics;
using OpenSoundControl.Core;

namespace Vmc.Client.Tests;

[TestClass]
public sealed class VmcMessageTests
{
    // One message for every type an argument has.
    public static IEnumerable<VmcMessage> Samples =>
        [
            new Available(
                IsLoaded: true,
                CalibrationState.Calibrated,
                CalibrationMode.MixedReality,
                IsTracking: false
            ),
            new RootTransform(
                "root",
                new Vector3(1, 2, 3),
                new Quaternion(0.1f, 0.2f, 0.3f, 0.4f),
                Vector3.One,
                Vector3.Zero
            ),
            new BoneTransform(HumanBone.UpperChest, Vector3.UnitY, Quaternion.Identity),
            new BlendShapeValue(VrmBlendShapes.Joy, 0.75f),
            new BlendShapeApply(),
            new ControllerInput(
                ControllerInputKind.AxisChanged,
                "Stick",
                IsLeft: true,
                IsTouch: false,
                IsAxis: true,
                Vector3.UnitX
            ),
            new DirectionalLight(
                "Light",
                Vector3.Zero,
                Quaternion.Identity,
                new VmcColor(1, 0.5f, 0.25f)
            ),
            new ReceiveSetting(IsEnabled: true, 39540, "192.168.1.2"),
            new VmcThruMessage(new OscMessage("/VMC/Thru/Vendor/Hello", "hi", 2f)),
        ];

    public static IEnumerable<OscMessage> Ignored =>
        [
            new("/avatar/parameters/Smile", 1f),
            new(BlendShapeValue.Address, "Joy"),
            new(BlendShapeValue.Address, "Joy", "much"),
            new(BoneTransform.Address, "Tail", 0f, 0f, 0f, 0f, 0f, 0f, 1f),
            new(Available.Address, 1, "calibrated"),
            new(RootTransform.Address, "root", 0f, 0f, 0f, 0f, 0f, 0f, 1f, 1f),
        ];

    [TestMethod]
    [DynamicData(nameof(Samples))]
    public void Read_WhatWasWritten_IsTheSame(VmcMessage sent)
    {
        ArgumentNullException.ThrowIfNull(sent);

        Assert.IsTrue(OscCodec.TryDecode(OscCodec.Encode(sent.ToOsc()), out OscPacket? packet));
        Assert.AreEqual(sent, VmcMessage.Read(packet.Flatten().Single()));
    }

    // Every type and order as the protocol's page gives them.
    [TestMethod]
    public void ToOsc_FollowsTheProtocolsArguments()
    {
        OscMessage light = new DirectionalLight(
            "Sun",
            new Vector3(1, 2, 3),
            new Quaternion(4, 5, 6, 7),
            new VmcColor(8, 9, 10, 11)
        ).ToOsc();
        OscMessage key = new KeyInput(IsPressed: true, "A", 65).ToOsc();

        Assert.AreEqual(
            new OscMessage("/VMC/Ext/Light", "Sun", 1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f, 10f, 11f),
            light
        );
        Assert.AreEqual(new OscMessage("/VMC/Ext/Key", 1, "A", 65), key);
    }

    [TestMethod]
    public void Read_FromAnOlderSender_LeavesOutWhatCameLater()
    {
        OscMessage sent = new(Available.Address, 1);

        Assert.AreEqual(new Available(IsLoaded: true), VmcMessage.Read(sent));
        Assert.AreEqual(sent, new Available(IsLoaded: true).ToOsc());
    }

    [TestMethod]
    [DynamicData(nameof(Ignored))]
    public void Read_UnknownAddressOrWrongArguments_IsNull(OscMessage message) =>
        Assert.IsNull(VmcMessage.Read(message));

    [TestMethod]
    public void Read_MoreArgumentsThanDefined_IgnoresThem() =>
        Assert.AreEqual(
            new BlendShapeValue("Joy", 1),
            VmcMessage.Read(new OscMessage(BlendShapeValue.Address, "Joy", 1f, "more"))
        );

    [TestMethod]
    public void HumanBone_EveryName_IsReadBack()
    {
        ImmutableArray<HumanBone> bones = [.. Enum.GetValues<HumanBone>()];

        Assert.HasCount(55, bones);
        Assert.AreSequenceEqual(
            bones,
            bones.Select(static bone =>
                BoneTransform.TryRead(
                    new BoneTransform(bone, default, default).ToOsc(),
                    out BoneTransform? read
                )
                    ? read.Bone
                    : (HumanBone)(-1)
            )
        );
    }

    [TestMethod]
    public void VmcThruMessage_AnotherAddress_IsRefused() =>
        Assert.ThrowsExactly<ArgumentException>(static () =>
            new VmcThruMessage(new OscMessage("/VMC/Ext/OK", 1))
        );

    [TestMethod]
    public void Router_TypedMessage_ReachesItsHandler()
    {
        OscRouter router = new();
        BlendShapeValue? seen = null;
        using IDisposable route = router.On<BlendShapeValue>(value => seen = value);

        Assert.AreEqual(1, router.Dispatch(new BlendShapeValue("Joy", 0.5f).ToOsc()));
        Assert.AreEqual(new BlendShapeValue("Joy", 0.5f), seen);
    }
}
