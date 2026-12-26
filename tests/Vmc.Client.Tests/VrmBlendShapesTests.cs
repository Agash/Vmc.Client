namespace Vmc.Client.Tests;

[TestClass]
public sealed class VrmBlendShapesTests
{
    [TestMethod]
    [DataRow("Joy", "happy")]
    [DataRow("Blink", "blink")]
    [DataRow("Blink_L", "blinkLeft")]
    [DataRow("LookUp", "lookUp")]
    [DataRow("Custom", "Custom")]
    public void ToVrm1AndBack_GivesBothNames(string vrm0, string vrm1)
    {
        Assert.AreEqual(vrm1, VrmBlendShapes.ToVrm1(vrm0));
        Assert.AreEqual(vrm0, VrmBlendShapes.ToVrm0(vrm1));
    }

    [TestMethod]
    public void Presets_AllHaveAVrm1Name() =>
        Assert.AreSequenceEqual(
            VrmBlendShapes.Presets,
            VrmBlendShapes.Presets.Select(static name =>
                VrmBlendShapes.ToVrm0(VrmBlendShapes.ToVrm1(name))
            )
        );
}
