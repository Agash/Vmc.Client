namespace Vmc.Client.Generators;

/// <summary>A message of the protocol.</summary>
internal sealed record MessageDefinition(
    string Name,
    string Address,
    string Direction,
    string Since,
    string Summary,
    List<ArgumentDefinition> Arguments
);
