using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace Vmc.Client;

/// <summary>Reads a message's arguments one after the other, as the types the messages have.</summary>
internal ref struct ArgumentReader(ImmutableArray<OscArgument> arguments)
{
    private int _next;

    public readonly bool HasMore => _next < arguments.Length;

    public bool TryRead([NotNullWhen(true)] out string? value)
    {
        value = null;
        return HasMore && arguments[_next++].TryGetString(out value);
    }

    public bool TryRead(out int value)
    {
        value = 0;
        return HasMore && arguments[_next++].TryGetInt32(out value);
    }

    public bool TryRead(out float value)
    {
        value = 0;
        return HasMore && arguments[_next++].TryGetSingle(out value);
    }

    public bool TryRead(out bool value)
    {
        value = false;
        return HasMore && arguments[_next++].TryGetBoolean(out value);
    }

    public bool TryRead(out Vector3 value)
    {
        value = default;
        return TryRead(out value.X) && TryRead(out value.Y) && TryRead(out value.Z);
    }

    public bool TryRead(out Quaternion value)
    {
        value = default;
        return TryRead(out value.X)
            && TryRead(out value.Y)
            && TryRead(out value.Z)
            && TryRead(out value.W);
    }

    public bool TryRead(out VmcColor value)
    {
        bool isRead = TryRead(out Quaternion parts);
        value = new(parts.X, parts.Y, parts.Z, parts.W);
        return isRead;
    }

    public bool TryRead(out HumanBone value)
    {
        value = default;
        return TryRead(out string? name) && HumanBoneNames.TryParse(name, out value);
    }

    public bool TryRead(out CalibrationState value)
    {
        bool isRead = TryRead(out int number);
        value = (CalibrationState)number;
        return isRead;
    }

    public bool TryRead(out CalibrationMode value)
    {
        bool isRead = TryRead(out int number);
        value = (CalibrationMode)number;
        return isRead;
    }

    public bool TryRead(out ControllerInputKind value)
    {
        bool isRead = TryRead(out int number);
        value = (ControllerInputKind)number;
        return isRead;
    }
}
