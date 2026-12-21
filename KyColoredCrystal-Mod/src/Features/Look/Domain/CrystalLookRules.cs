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
    internal const string NotANumber = "not a number", Clamped = "clamped into range", InRange = "in range";
    internal const string BadText = "stored text is not a crystal look", Stored = "stored text read";

    private const char Separator = ';';
    private const int FieldCount = 6;

    /// <summary>The vanilla crystal_wall_1x1: white, 38 % opaque, vanilla glow, smooth (rip, game 1.0.30).</summary>
    internal static readonly CrystalLook Vanilla = new(1f, 1f, 1f, 1f, 0.376f, 0.9f);

    /// Expected outcome: Success with every value inside its range (reason says whether one was clamped); Rejected
    /// when any value is NaN or infinite.
    internal static OperationResponse<CrystalLook> Decide(CrystalLook requested)
    {
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalLookRules.Decide(requested={RuleLog.Shown(Text(requested))})");
        }

        if (!IsNumber(requested.Red) || !IsNumber(requested.Green) || !IsNumber(requested.Blue) ||
            !IsNumber(requested.Glow) || !IsNumber(requested.Opacity) || !IsNumber(requested.Reflection))
        {
            var notANumberResponse = OperationResponse<CrystalLook>.Rejected(NotANumber);
            if (RuleLog.IsOn())
            {
                RuleLog.Verbose($"CrystalLookRules.Decide: returns {RuleLog.Shown(notANumberResponse)} (line 42)");
            }

            return notANumberResponse;
        }

        var limited = new CrystalLook(Limit(requested.Red, 1f), Limit(requested.Green, 1f), Limit(requested.Blue, 1f),
            Limit(requested.Glow, MaxGlow), Limit(requested.Opacity, 1f), Limit(requested.Reflection, 1f));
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
    /// ZDO stores. Reading it back with <see cref="Read" /> gives the same look.
    internal static string Text(CrystalLook look)
    {
        string text = string.Join(Separator.ToString(), Number(look.Red), Number(look.Green), Number(look.Blue),
            Number(look.Glow), Number(look.Opacity), Number(look.Reflection));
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

        var values = new float[FieldCount];
        bool valid = parts.Length == FieldCount;
        for (int i = 0; valid && i < FieldCount; i++)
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
            values[4], values[5]));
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

    private static bool IsNumber(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

    private static float Limit(float value, float max) => Math.Max(0f, Math.Min(max, value));

    private static string Number(float value) => value.ToString("R", CultureInfo.InvariantCulture);
}
