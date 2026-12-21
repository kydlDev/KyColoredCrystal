// BrushPage.cs - the data contract of the Brush tab: what BrushTabView draws.

using System;

namespace KyColoredCrystal.Ui;

/// <summary>
///     The data contract of the Brush tab (colour wheel, opacity, reflection). Filled by the mod's
///     src/Presentation/Hub/ViewModels/BrushPageModel (game) or by MenuPreview (Unity). Plain data + callbacks, no game
///     types.
/// </summary>
internal sealed class BrushPage
{
    internal BrushPage(string hex, float opacity, float reflection, Action<string> onHex, Action<float> onOpacity,
        Action<float> onReflection)
    {
        Hex = hex;
        Opacity = opacity;
        Reflection = reflection;
        OnHex = onHex ?? (_ => { });
        OnOpacity = onOpacity ?? (_ => { });
        OnReflection = onReflection ?? (_ => { });
    }

    internal string Hex { get; }
    internal float Opacity { get; }
    internal float Reflection { get; }
    internal Action<string> OnHex { get; }
    internal Action<float> OnOpacity { get; }
    internal Action<float> OnReflection { get; }
}
