// BrushMode.cs - how the KY Brush applies its colour to a piece.

namespace KyColoredCrystal.Features.Brush.Domain;

/// <summary>
///     Replace puts the brush look on the piece; Tint only moves the piece's own look towards the brush look.
/// </summary>
internal enum BrushMode
{
    Replace,
    Tint
}
