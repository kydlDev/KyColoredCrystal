// CrystalLook.cs - the per-piece look of a crystal item: colour, glow, opacity and reflection.

using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Look.Domain;

/// <summary>
///     What the brush can change on one crystal piece (D-008). Plain numbers only, so the pure rules can decide and the
///     ZDO can store it. Colour channels, opacity and reflection are each in [0, 1], glow in [0,
///     <see cref="CrystalLookRules.MaxGlow" />]; the vanilla crystal wall is <see cref="CrystalLookRules.Vanilla" />.
/// </summary>
internal readonly struct CrystalLook
{
    internal CrystalLook(float red, float green, float blue, float glow, float opacity, float reflection)
    {
        Red = red;
        Green = green;
        Blue = blue;
        Glow = glow;
        Opacity = opacity;
        Reflection = reflection;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLook: made r={Red} g={Green} b={Blue} glow={Glow} opacity={Opacity} " +
                            $"reflection={Reflection}");
        }
    }

    internal float Red { get; }

    internal float Green { get; }

    internal float Blue { get; }

    /// <summary>Strength of the emission, 1 = the vanilla glow.</summary>
    internal float Glow { get; }

    /// <summary>Alpha of the glass, 1 = fully solid.</summary>
    internal float Opacity { get; }

    /// <summary>Smoothness of the surface, 1 = mirror.</summary>
    internal float Reflection { get; }
}
