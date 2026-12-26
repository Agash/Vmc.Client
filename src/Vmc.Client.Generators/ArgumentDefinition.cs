namespace Vmc.Client.Generators;

/// <summary>An argument of a message; one with a version is missing from older senders.</summary>
internal sealed record ArgumentDefinition(string Name, string Type, string? Since, string Summary);
