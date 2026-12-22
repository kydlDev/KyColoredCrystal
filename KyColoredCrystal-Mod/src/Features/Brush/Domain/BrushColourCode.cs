// BrushColourCode.cs - the two ways the config file writes the brush colour: "#RRGGBB" and "red, green, blue".

using System;
using System.Globalization;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;
using KydlCore.Core;

namespace KyColoredCrystal.Features.Brush.Domain;

/// <summary>
///     Pure conversion between the settings "Colour" (#RRGGBB) and "Colour RGB code" (three numbers from 0 to 255).
/// </summary>
internal static class BrushColourCode
{
    internal const string White = "#FFFFFF";
    private const int Channels = 3;
    private const float ChannelMax = 255f;

    /// Expected outcome: "255, 0, 0" for "#FF0000"; an empty text for a colour that is not "#RRGGBB".
    internal static string RgbOf(string hex)
    {
        OperationResponse<CrystalLook> look = BrushRules.LookOf(hex, 1f, 1f);
        string rgb = look.IsSuccess
            ? $"{Number(look.Value.Red)}, {Number(look.Value.Green)}, {Number(look.Value.Blue)}"
            : string.Empty;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushColourCode.RgbOf({RuleLog.Shown(hex)}): returns '{rgb}'");
        }

        return rgb;
    }

    /// Expected outcome: "#FF0000" for "255, 0, 0"; an empty text unless it is three whole numbers from 0 to 255.
    internal static string HexOf(string rgb)
    {
        string[] parts = (rgb ?? string.Empty).Split(',');
        byte[] values = new byte[Channels];
        bool valid = parts.Length == Channels;
        for (int i = 0; valid && i < Channels; i++)
        {
            valid = byte.TryParse(parts[i].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out values[i]);
        }

        string hex = valid ? $"#{values[0]:X2}{values[1]:X2}{values[2]:X2}" : string.Empty;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushColourCode.HexOf({RuleLog.Shown(rgb)}): returns '{hex}'");
        }

        return hex;
    }

    /// Expected outcome: the colour to start with when the file was edited by hand: Colour, but the RGB code when
    /// Colour is still white or not readable.
    internal static string StartHex(string hex, string rgb)
    {
        string fromRgb = HexOf(rgb);
        bool untouched = RgbOf(hex).Length == 0 || string.Equals(hex, White, StringComparison.OrdinalIgnoreCase);
        string start = untouched && fromRgb.Length > 0 ? fromRgb : hex;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushColourCode.StartHex({RuleLog.Shown(hex)}, {RuleLog.Shown(rgb)}): returns {start}");
        }

        return start;
    }

    private static string Number(float channel)
    {
        string text = Math.Round(channel * ChannelMax).ToString(CultureInfo.InvariantCulture);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushColourCode.Number({channel}): returns {text}");
        }

        return text;
    }
}
