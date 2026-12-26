using System.Collections.Frozen;
using System.Collections.Immutable;

namespace Vmc.Client;

/// <summary>The names under which the protocol sends bones.</summary>
internal static class HumanBoneNames
{
    private static readonly ImmutableArray<string> _names = [.. Enum.GetNames<HumanBone>()];

    private static readonly FrozenDictionary<string, HumanBone> _bones = Enum.GetValues<HumanBone>()
        .ToFrozenDictionary(NameOf, StringComparer.Ordinal);

    public static string NameOf(HumanBone bone) =>
        (int)bone >= 0 && (int)bone < _names.Length
            ? _names[(int)bone]
            : throw new ArgumentOutOfRangeException(nameof(bone), bone, message: null);

    public static bool TryParse(string name, out HumanBone bone) =>
        _bones.TryGetValue(name, out bone);
}
