// CrystalPattern.cs - the textures the brush can put on crystal.

namespace KyColoredCrystal.Features.Look.Domain;

/// <summary>
///     Saved as a number in every painted piece and as a name in the settings: never change the order or the names.
///     Bubbles and Stars move. The shader (KCC_Pattern) counts from Bubbles = 0.
/// </summary>
public enum CrystalPattern
{
    /// <summary>The plain crystal.</summary>
    None,
    Bubbles,
    Frosted,
    Cracked,
    Faceted,
    Stars,
    StainedCrystal,
    Chipped,
    Honeycomb
}
