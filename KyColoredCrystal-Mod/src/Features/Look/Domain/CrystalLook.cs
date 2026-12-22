// CrystalLook.cs - the per-piece look of a crystal item: colour, glow, opacity and reflection.

using System;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Look.Domain;

/// <summary>
///     What the brush can change on one crystal piece (D-008). Plain numbers only, so the pure rules can decide and the
///     ZDO can store it. Colour channels, opacity and reflection are each in [0, 1], glow in [0,
///     <see cref="CrystalLookRules.MaxGlow" />]; the vanilla crystal wall is <see cref="CrystalLookRules.Vanilla" />.
/// </summary>
internal readonly struct CrystalLook : IEquatable<CrystalLook>
{
    internal CrystalLook(float red, float green, float blue, float glow, float opacity, float reflection,
        CrystalPattern pattern = CrystalPattern.None)
    {
        Red = red;
        Green = green;
        Blue = blue;
        Glow = glow;
        Opacity = opacity;
        Reflection = reflection;
        Pattern = pattern;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLook: made r={Red} g={Green} b={Blue} glow={Glow} opacity={Opacity} " +
                            $"reflection={Reflection}");
        }
    }

    internal float Red { get; }

    internal float Green { get; }

    internal float Blue { get; }

    /// <summary>1 = as in the game (no glow), more = the piece glows.</summary>
    internal float Glow { get; }

    /// <summary>Alpha of the glass, 1 = fully solid.</summary>
    internal float Opacity { get; }

    /// <summary>Smoothness of the surface, 1 = mirror.</summary>
    internal float Reflection { get; }

    /// <summary>The texture drawn over the crystal.</summary>
    internal CrystalPattern Pattern { get; }

    /// <summary>Does the piece glow a little in its own colour?</summary>
    internal bool Glows => Glow > CrystalLookRules.VanillaGlow;

    /// <summary>The same look with the glow switched on or off.</summary>
    internal CrystalLook WithGlow(bool on)
    {
        var look = new CrystalLook(Red, Green, Blue, on ? CrystalLookRules.GlowOn : CrystalLookRules.VanillaGlow,
            Opacity, Reflection, Pattern);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLook.WithGlow({on}): returns {CrystalLookRules.Text(look)}");
        }

        return look;
    }

    /// <summary>The same look with another texture.</summary>
    internal CrystalLook With(CrystalPattern pattern)
    {
        var look = new CrystalLook(Red, Green, Blue, Glow, Opacity, Reflection, pattern);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLook.With({pattern}): returns {CrystalLookRules.Text(look)}");
        }

        return look;
    }

    /// <summary>Two looks are equal when their stored text is the same.</summary>
    public bool Equals(CrystalLook other)
    {
        bool same = CrystalLookRules.Text(this) == CrystalLookRules.Text(other);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLook.Equals: returns {same} (line 1)");
        }

        return same;
    }

    public override bool Equals(object obj)
    {
        bool same = obj is CrystalLook other && Equals(other);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLook.Equals(object): returns {same} (line 2)");
        }

        return same;
    }

    public override int GetHashCode()
    {
        int hash = CrystalLookRules.Text(this).GetHashCode();
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLook.GetHashCode: returns {hash} (line 3)");
        }

        return hash;
    }
}
