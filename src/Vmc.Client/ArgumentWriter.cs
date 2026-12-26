using System.Collections.Immutable;
using System.Numerics;

namespace Vmc.Client;

/// <summary>Writes the types the messages have as OSC arguments, of the types the protocol gives them.</summary>
internal readonly ref struct ArgumentWriter()
{
    private readonly ImmutableArray<OscArgument>.Builder _arguments =
        ImmutableArray.CreateBuilder<OscArgument>();

    public ImmutableArray<OscArgument> ToImmutable() => _arguments.DrainToImmutable();

    public void Add(string value) => _arguments.Add(value);

    public void Add(int value) => _arguments.Add(value);

    public void Add(float value) => _arguments.Add(value);

    // The protocol sends flags as the integers 0 and 1, so OSC's own booleans would not be read.
    public void Add(bool value) => _arguments.Add(value ? 1 : 0);

    public void Add(Vector3 value) =>
        _arguments.AddRange((ReadOnlySpan<OscArgument>)[value.X, value.Y, value.Z]);

    public void Add(Quaternion value) =>
        _arguments.AddRange((ReadOnlySpan<OscArgument>)[value.X, value.Y, value.Z, value.W]);

    public void Add(VmcColor value) =>
        _arguments.AddRange(
            (ReadOnlySpan<OscArgument>)[value.Red, value.Green, value.Blue, value.Alpha]
        );

    public void Add(HumanBone value) => _arguments.Add(HumanBoneNames.NameOf(value));

    public void Add(CalibrationState value) => _arguments.Add((int)value);

    public void Add(CalibrationMode value) => _arguments.Add((int)value);

    public void Add(ControllerInputKind value) => _arguments.Add((int)value);
}
