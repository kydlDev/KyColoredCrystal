// BrushRules.cs - pure rules of the KY Brush: its names, its recipe, and the look a player's brush settings make.

using System;
using System.Globalization;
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
    internal const float SameClickSeconds = 0.1f;
    internal const string ItemPrefab = "KY_Brush";
    internal const string ItemId = "kycoloredcrystal:brush";
    internal const string White = "#FFFFFF";
    internal const string DisplayName = "KY Brush";
    internal const string BaseItem = "Club";
    internal const string LeatherScraps = "LeatherScraps";
    internal const string Wood = "Wood";
    internal const int LeatherScrapsCount = 2;
    internal const int WoodCount = 2;
    internal const string RecipeSection = "Admin - KY Brush recipe";
    internal const string PaintHint = "kycoloredcrystal_hint_paint";
    internal const string PieceHint = "kycoloredcrystal_hint_piece";
    internal const string CopyHint = "kycoloredcrystal_hint_copy";
    internal const string SetHint = "kycoloredcrystal_hint_set";
    internal const string LockedText = "kycoloredcrystal_brush_locked";
    internal const string BadHex = "colour is not #RRGGBB";
    internal const string Made = "look made from the brush settings";

    private const float ShortestReach = 8f;
    private const float ReachPastPlayer = 4f;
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
    /// Opacity and reflection are clamped by CrystalLookRules.Decide; glow stays vanilla.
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

    /// Expected outcome: the look the brush leaves on a piece. Replace gives the brush look. Tint colours the original
    /// glass by the given share (0..1), never what was painted before, so painting again changes nothing. Opacity and
    /// reflection are the brush's in both modes.
    internal static CrystalLook Mix(CrystalLook brush, BrushMode mode, float strength)
    {
        float t = mode == BrushMode.Tint ? Math.Max(0f, Math.Min(1f, strength)) : 1f;
        CrystalLook glass = CrystalLookRules.Vanilla;
        var mixed = new CrystalLook(Lerp(glass.Red, brush.Red, t), Lerp(glass.Green, brush.Green, t),
            Lerp(glass.Blue, brush.Blue, t), brush.Glow, brush.Opacity, brush.Reflection,
            brush.Pattern);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.Mix(mode={mode}, strength={strength}): returns " +
                            $"{CrystalLookRules.Text(mixed)} (line 118)");
        }

        return mixed;
    }

    /// Expected outcome: the stroke result, but the piece keeps its own value of everything that is switched off.
    internal static CrystalLook Keep(CrystalLook result, CrystalLook own, bool opacity, bool reflection,
        bool texture = true, bool glow = true)
    {
        var kept = new CrystalLook(result.Red, result.Green, result.Blue, glow ? result.Glow : own.Glow,
            opacity ? result.Opacity : own.Opacity, reflection ? result.Reflection : own.Reflection,
            texture ? result.Pattern : own.Pattern);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.Keep(opacity={opacity}, reflection={reflection}): returns " +
                            $"{CrystalLookRules.Text(kept)}");
        }

        return kept;
    }

    /// Expected outcome: true when this player may paint: the server allows players to, or the player is an admin.
    internal static bool MayPaint(bool playersAllowed, bool isAdmin)
    {
        bool may = playersAllowed || isAdmin;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.MayPaint(playersAllowed={playersAllowed}, isAdmin={isAdmin}): returns {may} " +
                            $"(line 131)");
        }

        return may;
    }

    /// Expected outcome: how far to look from the camera: 8 m, and more when it is zoomed out, so 4 m past the player
    /// stay in reach at every zoom.
    internal static float ReachFrom(float cameraDistance)
    {
        float reach = Math.Max(ShortestReach, cameraDistance + ReachPastPlayer);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.ReachFrom(cameraDistance={cameraDistance}): returns {reach}");
        }

        return reach;
    }

    /// Expected outcome: true when the button press is a click of its own. A press seen right after a stroke is the
    /// click that already painted: counted again it would paint the next piece in view 0.4 s later.
    internal static bool IsNewPress(float now, float lastStroke)
    {
        bool isNew = now - lastStroke > SameClickSeconds;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.IsNewPress(now={now}, last={lastStroke}): returns {isNew}");
        }

        return isNew;
    }

    /// Expected outcome: true when enough time has passed since the last stroke for the next one. The game asks for an
    /// attack every frame while the button is down; without this a tint stroke would repeat at once and one click would
    /// paint fully.
    internal static bool StrokeDue(float now, float lastStroke, float interval)
    {
        bool due = now - lastStroke >= interval;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.StrokeDue(now={now}, last={lastStroke}, interval={interval}): returns {due} " +
                            $"(line 140)");
        }

        return due;
    }

    /// Expected outcome: the colour of the brush handle for a grain value (0 dark streak .. 1 light streak): dark brown
    /// to mid brown, never light (the first handle was too pale in game).
    internal static (float Red, float Green, float Blue) WoodColour(float grain)
    {
        float g = Math.Max(0f, Math.Min(1f, grain));
        (float Red, float Green, float Blue) colour = (Lerp(0.17f, 0.42f, g), Lerp(0.09f, 0.26f, g),
            Lerp(0.04f, 0.13f, g));
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.WoodColour(grain={grain}): returns {colour} (line 146)");
        }

        return colour;
    }

    private static float Lerp(float from, float to, float t)
    {
        float value = t >= 1f ? to : from + (to - from) * t; // t = 1 is exactly the brush value (no rounding drift)
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushRules.Lerp(from={from}, to={to}, t={t}): returns {value} (line 157)");
        }

        return value;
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
        bool ok = text.Length == HexLength && text[0] == '#';
        ok = ok && Digits(text, 1, out r);
        ok = ok && Digits(text, 1 + ChannelDigits, out g);
        ok = ok && Digits(text, 1 + ChannelDigits + ChannelDigits, out b);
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
