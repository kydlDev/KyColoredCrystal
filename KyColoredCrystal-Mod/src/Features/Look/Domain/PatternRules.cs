// PatternRules.cs - pure rules of the crystal textures: which numbers are valid and which colour a texture gets.

using System;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Look.Domain;

/// <summary>
///     The colour follows the crystal (user 2026-12-22): on dark crystal the texture goes towards white, on bright
///     crystal towards black, so it can always be seen.
/// </summary>
internal static class PatternRules
{
    internal const int Last = (int)CrystalPattern.Honeycomb;

    // how bright the eye sees red, green and blue
    private const float RedShare = 0.299f;
    private const float GreenShare = 0.587f;
    private const float BlueShare = 0.114f;
    private const float Middle = 0.5f;
    private const float Towards = 0.75f;

    /// Expected outcome: the texture of a stored number; None for a number this version does not know.
    internal static CrystalPattern Of(float stored)
    {
        int number = (int)Math.Round(stored);
        CrystalPattern pattern = number > 0 && number <= Last ? (CrystalPattern)number : CrystalPattern.None;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PatternRules.Of({stored}): returns {pattern}");
        }

        return pattern;
    }

    /// Expected outcome: the crystal's colour moved three quarters towards white (dark crystal) or black (bright).
    internal static (float Red, float Green, float Blue) Colour(CrystalLook look)
    {
        float bright = RedShare * look.Red + GreenShare * look.Green + BlueShare * look.Blue;
        float end = bright > Middle ? 0f : 1f;
        (float Red, float Green, float Blue) colour = (look.Red + (end - look.Red) * Towards,
            look.Green + (end - look.Green) * Towards, look.Blue + (end - look.Blue) * Towards);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PatternRules.Colour: crystal brightness {bright}, returns {colour}");
        }

        return colour;
    }
}
