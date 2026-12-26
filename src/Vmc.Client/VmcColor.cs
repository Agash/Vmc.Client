using System.Runtime.InteropServices;

namespace Vmc.Client;

/// <summary>A color, each part from 0 to 1.</summary>
/// <param name="Red">The red part.</param>
/// <param name="Green">The green part.</param>
/// <param name="Blue">The blue part.</param>
/// <param name="Alpha">The opacity.</param>
[StructLayout(LayoutKind.Auto)]
public readonly record struct VmcColor(float Red, float Green, float Blue, float Alpha = 1);
