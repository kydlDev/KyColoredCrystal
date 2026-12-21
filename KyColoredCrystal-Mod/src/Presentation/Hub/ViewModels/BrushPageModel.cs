// BrushPageModel.cs - what the Brush tab shows: the brush settings, and where a change goes.

using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Ui;
using KydlCore.Common;

namespace KyColoredCrystal.Presentation.Hub.ViewModels;

/// <summary>
///     WHAT the Brush tab shows, built each time the tab opens. The colour wheel, the hex field and the sliders write
///     into the [Brush] settings (the same ones the config page and the copy key use), so every way to change the brush
///     stays in step. The colour is checked by <see cref="BrushRules.LookOf" /> before it is stored.
/// </summary>
internal static class BrushPageModel
{
    internal static BrushPage Build()
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPageModel.Build: colour {ModSettings.BrushColor.Value}, opacity " +
                           $"{ModSettings.BrushOpacity.Value}, reflection {ModSettings.BrushReflection.Value}");
        }

        return new BrushPage(ModSettings.BrushColor.Value, ModSettings.BrushOpacity.Value,
            ModSettings.BrushReflection.Value, SetColour, v => ModSettings.BrushOpacity.Value = v,
            v => ModSettings.BrushReflection.Value = v);
    }

    /// Expected outcome: the colour is stored when it is a valid #RRGGBB, left alone otherwise.
    private static void SetColour(string hex)
    {
        bool valid = BrushRules.LookOf(hex, ModSettings.BrushOpacity.Value, ModSettings.BrushReflection.Value)
            .IsSuccess;
        if (valid)
        {
            ModSettings.BrushColor.Value = hex.ToUpperInvariant();
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPageModel.SetColour: {RuleLog.Shown(hex)} valid={valid}, returns (line 40)");
        }
    }
}
