// CrystalLookRules.cs - pure rules of the crystal look: range check, clamping and the stored text form.

using System;
using System.Globalization;
using KyColoredCrystal.Core;
using KydlCore.Core;

namespace KyColoredCrystal.Features.Look.Domain;

/// <summary>
///     Pure rules of <see cref="CrystalLook" />: facts in, decision out - no Unity / Valheim types (guard test
///     ArchitectureRulesTests), so every branch is unit-tested (tests/Unit/CrystalLookRulesTests.cs).
/// </summary>
internal static class CrystalLookRules
{
    internal const float MaxGlow = 4f;
    internal const float VanillaGlow = 1f;
    internal const float GlowOn = 2f;
    internal const string NotANumber = "not a number", Clamped = "clamped into range", InRange = "in range";
    internal const string BadText = "stored text is not a crystal look", Stored = "stored text read";
    internal const string VanillaBack = "vanilla look put back";

    internal const string VanillaWall = "crystal_wall_1x1";
    internal const string OwnWallPrefix = "KY_crystal_wall"; // the mod's own walls (Pieces feature)
    internal const string OwnArchPrefix = "KY_arch"; // the mod's arch fillers
    internal const string GlassMaterial = "crystal_window", FarMaterial = "crystal_window_lod";

    /// From this opacity on a piece is drawn with the solid crystal material instead of glass.
    private const float SolidFrom = 0.995f;

    private const char Separator = ';';
    private const int FieldCount = 6;
    private const int FieldsWithPattern = 7;

    /// <summary>The vanilla crystal_wall_1x1: white, 38 % opaque, vanilla glow, smooth (rip, game 1.0.30).</summary>
    internal static readonly CrystalLook Vanilla = new(1f, 1f, 1f, 1f, 0.376f, 0.9f);

    /// Expected outcome: Success with every value inside its range (reason says whether one was clamped); Rejected when
    /// any value is NaN or infinite.
    internal static OperationResponse<CrystalLook> Decide(CrystalLook requested)
    {
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.Decide(requested={RuleLog.Shown(Text(requested))})");
        }

        if (!AllNumbers(requested))
        {
            var notANumberResponse = OperationResponse<CrystalLook>.Rejected(NotANumber);
            if (RuleLog.IsOn())
            {
                RuleLog.Verbose($"CrystalLookRules.Decide: returns {RuleLog.Shown(notANumberResponse)} (line 42)");
            }

            return notANumberResponse;
        }

        var limited = new CrystalLook(Limit(requested.Red, 1f), Limit(requested.Green, 1f), Limit(requested.Blue, 1f),
            Limit(requested.Glow, MaxGlow), Limit(requested.Opacity, 1f), Limit(requested.Reflection, 1f),
            requested.Pattern);
        string reason = InRange;
        if (Text(limited) != Text(requested))
        {
            reason = Clamped;
        }

        var decidedResponse = OperationResponse<CrystalLook>.Success(limited, reason);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.Decide: returns {RuleLog.Shown(decidedResponse)} (line 61)");
        }

        return decidedResponse;
    }

    /// Expected outcome: the look as text "r;g;b;glow;opacity;reflection" with invariant culture, the form the piece's
    /// ZDO stores; a texture adds its number at the end. Reading it back with Read gives the same look.
    internal static string Text(CrystalLook look)
    {
        string text = string.Join(Separator.ToString(), Number(look.Red), Number(look.Green), Number(look.Blue),
            Number(look.Glow), Number(look.Opacity), Number(look.Reflection));
        if (look.Pattern != CrystalPattern.None)
        {
            text += Separator + Number((int)look.Pattern);
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.Text: returns {RuleLog.Shown(text)} (line 75)");
        }

        return text;
    }

    /// Expected outcome: Success with the look and every value clamped, or Rejected when the text has not exactly six
    /// numbers (an empty text is how a piece that was never painted looks, the caller then uses Vanilla).
    internal static OperationResponse<CrystalLook> Read(string text)
    {
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.Read(text={RuleLog.Shown(text)})");
        }

        string[] parts = Array.Empty<string>();
        if (!string.IsNullOrEmpty(text))
        {
            parts = text.Split(Separator);
        }

        float[] values = new float[FieldsWithPattern];
        bool valid = parts.Length == FieldCount || parts.Length == FieldsWithPattern;
        for (int i = 0; valid && i < parts.Length; i++)
        {
            valid = float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]);
        }

        if (!valid)
        {
            var badResponse = OperationResponse<CrystalLook>.Rejected(BadText);
            if (RuleLog.IsOn())
            {
                RuleLog.Verbose($"CrystalLookRules.Read: returns {RuleLog.Shown(badResponse)} (line 106)");
            }

            return badResponse;
        }

        OperationResponse<CrystalLook> decided = Decide(new CrystalLook(values[0], values[1], values[2], values[3],
            values[4], values[5], PatternRules.Of(values[6])));
        OperationResponse<CrystalLook> readResponse = decided;
        if (decided.Status == ResponseStatus.Success)
        {
            readResponse = OperationResponse<CrystalLook>.Success(decided.Value, Stored);
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.Read: returns {RuleLog.Shown(readResponse)} (line 124)");
        }

        return readResponse;
    }

    /// Expected outcome: the look a repaint message asks for: an empty text puts the vanilla look back (Success with
    /// reason VanillaBack), any other text is read like a stored one (Success, or Rejected when unreadable).
    internal static OperationResponse<CrystalLook> ForRepaint(string text)
    {
        var response = OperationResponse<CrystalLook>.Success(Vanilla, VanillaBack);
        if (!string.IsNullOrEmpty(text))
        {
            response = Read(text);
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.ForRepaint(text={RuleLog.Shown(text)}): " +
                            $"returns {RuleLog.Shown(response)} (line 137)");
        }

        return response;
    }

    /// Expected outcome: true when the piece (prefab or clone name) is one the brush can paint: the vanilla wall for
    /// now; the mod's own pieces join here when they exist.
    internal static bool AppliesTo(string pieceName)
    {
        bool applies = !string.IsNullOrEmpty(pieceName) &&
                       (pieceName.StartsWith(VanillaWall, StringComparison.Ordinal) ||
                        pieceName.StartsWith(OwnWallPrefix, StringComparison.Ordinal) ||
                        pieceName.StartsWith(OwnArchPrefix, StringComparison.Ordinal));
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.AppliesTo(pieceName={RuleLog.Shown(pieceName)}): " +
                            $"returns {applies} (line 146)");
        }

        return applies;
    }

    /// Expected outcome: true for full opacity. The game's glass is a mirror that stays see-through even at full
    /// opacity; its far-away crystal material is really solid, so such a piece uses that one at every distance.
    internal static bool IsSolid(CrystalLook look)
    {
        bool solid = look.Opacity >= SolidFrom;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.IsSolid(opacity={look.Opacity}): returns {solid}");
        }

        return solid;
    }

    /// Expected outcome: which part of the look a material takes. The near glass is translucent and takes colour,
    /// opacity and reflection; the far (LOD) material is opaque and takes colour only; any other material (snow, fx) is
    /// left alone. A runtime copy of a material has " (Instance)" after its name.
    internal static MaterialRole RoleOf(string materialName)
    {
        MaterialRole role = MaterialRole.None;
        if (!string.IsNullOrEmpty(materialName) && materialName.StartsWith(FarMaterial, StringComparison.Ordinal))
        {
            role = MaterialRole.Far;
        }
        else if (!string.IsNullOrEmpty(materialName) &&
                 materialName.StartsWith(GlassMaterial, StringComparison.Ordinal))
        {
            role = MaterialRole.Glass;
        }
        else
        {
            // not a crystal material: no role
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.RoleOf(materialName={RuleLog.Shown(materialName)}): " +
                            $"returns {role} (line 172)");
        }

        return role;
    }

    private static bool AllNumbers(CrystalLook look)
    {
        bool all = true;
        foreach (float value in new[] { look.Red, look.Green, look.Blue, look.Glow, look.Opacity, look.Reflection })
        {
            all = all && IsNumber(value);
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.AllNumbers: returns {all} (line 1)");
        }

        return all;
    }

    private static bool IsNumber(float value)
    {
        bool number = !float.IsNaN(value) && !float.IsInfinity(value);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.IsNumber(value={value}): returns {number} (line 198)");
        }

        return number;
    }

    private static float Limit(float value, float max)
    {
        float limited = Math.Max(0f, Math.Min(max, value));
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.Limit(value={value}, max={max}): returns {limited} (line 209)");
        }

        return limited;
    }

    private static string Number(float value)
    {
        string text = value.ToString("R", CultureInfo.InvariantCulture);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.Number(value={value}): returns {text} (line 220)");
        }

        return text;
    }
}
