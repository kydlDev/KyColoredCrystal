// BrushRules.cs - pure rules of the KY Brush: its names, its recipe, and the look a player's brush settings make.

using System;
using System.Globalization;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;
using KydlCore.Core;

namespace KyColoredCrystal.Features.Brush.Domain;

/// <summary>
///     Pure rules of the brush (no Unity / Valheim types, guard test ArchitectureRulesTests): the item's names, what it
///     costs (D-009: 2 leather scraps + 2 wood, no crafting station - D-011), and the conversion between the player's
///     settings (a hex colour, opacity, reflection) and a <see cref="CrystalLook" />. Glow is not painted yet (D-012).
/// </summary>
internal static class BrushRules
{
    internal const string ItemPrefab = "KY_Brush";
    internal const string ItemId = "kycoloredcrystal:brush";
    internal const string DisplayName = "KY Brush";
    internal const string BaseItem = "Club";
    internal const string LeatherScraps = "LeatherScraps";
    internal const string Wood = "Wood";
    internal const int LeatherScrapsCount = 2;
    internal const int WoodCount = 2;
    internal const string RecipeSection = "Recipe - KY Brush";
    internal const string PaintHint = "Paint the piece you look at";
    internal const string CopyHint = "Copy the colour of the piece you look at";
    internal const string BadHex = "colour is not #RRGGBB";
    internal const string Made = "look made from the brush settings";

    private const int HexLength = 7;
    private const int ChannelDigits = 2;
    private const float ChannelMax = 255f;

    /// Expected outcome: true when the item name is the brush's prefab (the clone keeps the name; "(Clone)" allowed).
    internal static bool IsBrush(string itemName)
    {
        bool brush = !string.IsNullOrEmpty(itemName) && itemName.StartsWith(ItemPrefab, StringComparison.Ordinal);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.IsBrush(itemName={RuleLog.Shown(itemName)}): returns {brush} (line 41)");
        }

        return brush;
    }

    /// Expected outcome: the look of the settings (Success), or Rejected(BadHex) for a colour that is not "#RRGGBB".
    /// Opacity and reflection are clamped by <see cref="CrystalLookRules.Decide" />
    /// ; glow stays vanilla.
    internal static OperationResponse<CrystalLook> LookOf(string hex, float opacity, float reflection)
    {
        var response = OperationResponse<CrystalLook>.Rejected(BadHex);
        if (TryParseHex(hex, out float red, out float green, out float blue))
        {
            OperationResponse<CrystalLook> decided =
                CrystalLookRules.Decide(new CrystalLook(red, green, blue, 1f, opacity, reflection));
            response = decided.IsSuccess ? OperationResponse<CrystalLook>.Success(decided.Value, Made) : decided;
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.LookOf(hex={RuleLog.Shown(hex)}, opacity={opacity}, " +
                            $"reflection={reflection}): returns {RuleLog.Shown(response)} (line 60)");
        }

        return response;
    }

    /// Expected outcome: "#RRGGBB" (upper case) of the look's colour, channels clamped to 0..1 first.
    internal static string HexOf(CrystalLook look)
    {
        string hex = "#" + Channel(look.Red) + Channel(look.Green) + Channel(look.Blue);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.HexOf(look={CrystalLookRules.Text(look)}): returns {hex} (line 72)");
        }

        return hex;
    }

    private static string Channel(float value)
    {
        float clamped = Math.Max(0f, Math.Min(1f, value));
        string text = ((int)Math.Round(clamped * ChannelMax)).ToString("X2", CultureInfo.InvariantCulture);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.Channel(value={value}): returns {text} (line 82)");
        }

        return text;
    }

    private static bool TryParseHex(string hex, out float red, out float green, out float blue)
    {
        string text = hex == null ? "" : hex.Trim();
        int r = 0;
        int g = 0;
        int b = 0;
        bool ok = text.Length == HexLength && text[0] == '#' && Digits(text, 1, out r) &&
                  Digits(text, 1 + ChannelDigits, out g) && Digits(text, 1 + 2 * ChannelDigits, out b);
        red = ok ? r / ChannelMax : 0f;
        green = ok ? g / ChannelMax : 0f;
        blue = ok ? b / ChannelMax : 0f;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.TryParseHex(hex={RuleLog.Shown(hex)}): returns {ok} (line 104)");
        }

        return ok;
    }

    private static bool Digits(string text, int start, out int value)
    {
        bool ok = int.TryParse(text.Substring(start, ChannelDigits), NumberStyles.AllowHexSpecifier,
            CultureInfo.InvariantCulture, out value);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.Digits(start={start}): returns {ok} (line 115)");
        }

        return ok;
    }
}
