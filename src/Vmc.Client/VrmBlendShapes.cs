using System.Collections.Frozen;
using System.Collections.Immutable;

namespace Vmc.Client;

/// <summary>
/// The preset blend shapes of VRM 0, whose names the protocol sends, and the VRM 1 names for the same faces. An avatar's
/// own clips go by their own names.
/// </summary>
public static class VrmBlendShapes
{
    /// <summary>The preset for the resting face.</summary>
    public const string Neutral = "Neutral";

    /// <summary>The preset for joy.</summary>
    public const string Joy = "Joy";

    /// <summary>The preset for anger.</summary>
    public const string Angry = "Angry";

    /// <summary>The preset for sorrow.</summary>
    public const string Sorrow = "Sorrow";

    /// <summary>The preset for fun.</summary>
    public const string Fun = "Fun";

    /// <summary>The preset for the mouth saying "a".</summary>
    public const string A = "A";

    /// <summary>The preset for the mouth saying "i".</summary>
    public const string I = "I";

    /// <summary>The preset for the mouth saying "u".</summary>
    public const string U = "U";

    /// <summary>The preset for the mouth saying "e".</summary>
    public const string E = "E";

    /// <summary>The preset for the mouth saying "o".</summary>
    public const string O = "O";

    /// <summary>The preset for both eyes closed.</summary>
    public const string Blink = "Blink";

    /// <summary>The preset for the left eye closed.</summary>
    public const string BlinkLeft = "Blink_L";

    /// <summary>The preset for the right eye closed.</summary>
    public const string BlinkRight = "Blink_R";

    /// <summary>The preset for the eyes looking up.</summary>
    public const string LookUp = "LookUp";

    /// <summary>The preset for the eyes looking down.</summary>
    public const string LookDown = "LookDown";

    /// <summary>The preset for the eyes looking left.</summary>
    public const string LookLeft = "LookLeft";

    /// <summary>The preset for the eyes looking right.</summary>
    public const string LookRight = "LookRight";

    private static readonly FrozenDictionary<string, string> _toVrm1 = new Dictionary<
        string,
        string
    >(StringComparer.Ordinal)
    {
        [Neutral] = "neutral",
        [Joy] = "happy",
        [Angry] = "angry",
        [Sorrow] = "sad",
        [Fun] = "relaxed",
        [A] = "aa",
        [I] = "ih",
        [U] = "ou",
        [E] = "ee",
        [O] = "oh",
        [Blink] = "blink",
        [BlinkLeft] = "blinkLeft",
        [BlinkRight] = "blinkRight",
        [LookUp] = "lookUp",
        [LookDown] = "lookDown",
        [LookLeft] = "lookLeft",
        [LookRight] = "lookRight",
    }.ToFrozenDictionary(StringComparer.Ordinal);

    private static readonly FrozenDictionary<string, string> _toVrm0 = _toVrm1.ToFrozenDictionary(
        static pair => pair.Value,
        static pair => pair.Key,
        StringComparer.Ordinal
    );

    /// <summary>Gets every preset, as the protocol names them.</summary>
    public static ImmutableArray<string> Presets { get; } =
    [
        Neutral,
        Joy,
        Angry,
        Sorrow,
        Fun,
        A,
        I,
        U,
        E,
        O,
        Blink,
        BlinkLeft,
        BlinkRight,
        LookUp,
        LookDown,
        LookLeft,
        LookRight,
    ];

    /// <summary>Gives the VRM 1 name of a blend shape.</summary>
    /// <param name="vrm0Name">The VRM 0 name.</param>
    /// <returns>The VRM 1 name of a preset, and any other name as it is.</returns>
    public static string ToVrm1(string vrm0Name) => _toVrm1.GetValueOrDefault(vrm0Name, vrm0Name);

    /// <summary>Gives the VRM 0 name of a blend shape, which is the one to send.</summary>
    /// <param name="vrm1Name">The VRM 1 name.</param>
    /// <returns>The VRM 0 name of a preset, and any other name as it is.</returns>
    public static string ToVrm0(string vrm1Name) => _toVrm0.GetValueOrDefault(vrm1Name, vrm1Name);
}
