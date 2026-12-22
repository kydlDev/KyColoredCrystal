// BrushDesign.cs - everything one stroke puts on a piece: colour, opacity, reflection, mode and tint strength.

using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;

namespace KyColoredCrystal.Features.Brush.Domain;

/// <summary>The design of the brush (from the settings) or of one piece (from the Mouse-3 menu).</summary>
internal sealed class BrushDesign
{
    internal string Hex { get; set; }
    internal float Opacity { get; set; }
    internal float Reflection { get; set; }
    internal BrushMode Mode { get; set; }
    internal float Strength { get; set; }
    internal CrystalPattern Pattern { get; set; }
    internal bool Glow { get; set; }

    /// Expected outcome: the look one stroke of this design wants, from the checked colour and glass values.
    internal CrystalLook Stroke(CrystalLook checkedLook)
    {
        CrystalLook wanted = BrushRules.Mix(checkedLook.With(Pattern).WithGlow(Glow), Mode, Strength);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"BrushDesign.Stroke({Mode}, {Strength}): returns {CrystalLookRules.Text(wanted)}");
        }

        return wanted;
    }
}
