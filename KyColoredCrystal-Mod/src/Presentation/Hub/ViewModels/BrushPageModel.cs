// BrushPageModel.cs - what the Brush tab shows: the brush settings as a draft, Preview and Save.

using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Brush.Infrastructure;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Ui;
using KydlCore.Common;
using KydlCore.Core;

namespace KyColoredCrystal.Presentation.Hub.ViewModels;

/// <summary>
///     WHAT the Brush tab shows, built each time the tab opens. The colour wheel, sliders and switches change a DRAFT
///     (the settings stay as they are), Preview shows one section of the draft on the piece in view (local only), Save
///     writes one section into the [Brush] settings (the same ones the copy key and the paint action use). The colour
///     is checked by <see cref="BrushRules.LookOf" /> before it is stored.
/// </summary>
internal static class BrushPageModel
{
    internal static BrushPage Build()
    {
        var draft = new Draft
        {
            Hex = ModSettings.BrushColor.Value,
            TintOnly = ModSettings.BrushPaintMode.Value == BrushMode.Tint,
            TintStrength = ModSettings.BrushTint.Value,
            Opacity = ModSettings.BrushOpacity.Value,
            Reflection = ModSettings.BrushReflection.Value
        };
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPageModel.Build: colour {draft.Hex}, tint only {draft.TintOnly}, strength " +
                           $"{draft.TintStrength}, opacity {draft.Opacity}, reflection {draft.Reflection}");
        }

        return new BrushPage
        {
            Hex = draft.Hex,
            TintOnly = draft.TintOnly,
            TintStrength = draft.TintStrength,
            Opacity = draft.Opacity,
            Reflection = draft.Reflection,
            HasTarget = BrushPicker.Target != null,
            ShowOpacity = ModSettings.EnableOpacity.Value,
            ShowReflection = ModSettings.EnableReflection.Value,
            OnHex = hex => draft.Hex = hex,
            OnTintOnly = on => draft.TintOnly = on,
            OnTintStrength = v => draft.TintStrength = v,
            OnOpacity = v => draft.Opacity = v,
            OnReflection = v => draft.Reflection = v,
            OnPreview = section => Preview(draft, section),
            OnSave = section => Save(draft, section)
        };
    }

    /// Expected outcome: the section's draft values are written into the settings (the other sections stay).
    private static void Save(Draft draft, string section)
    {
        bool valid = BrushRules.LookOf(draft.Hex, draft.Opacity, draft.Reflection).IsSuccess;
        if (section == BrushPage.Colour && valid)
        {
            ModSettings.BrushColor.Value = draft.Hex.ToUpperInvariant();
        }
        else if (section == BrushPage.Tint)
        {
            ModSettings.BrushPaintMode.Value = draft.TintOnly ? BrushMode.Tint : BrushMode.Replace;
            ModSettings.BrushTint.Value = draft.TintStrength;
        }
        else if (section == BrushPage.Glass)
        {
            ModSettings.BrushOpacity.Value = draft.Opacity;
            ModSettings.BrushReflection.Value = draft.Reflection;
        }
        else
        {
            // an unknown section keeps the settings
        }

        if (valid)
        {
            BrushActions.Tell(Loc.T("kycoloredcrystal_brush_saved"));
            if (BrushPicker.Target != null)
            {
                BrushActions.Paint(BrushPicker.Target);
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPageModel.Save: section {section} valid={valid}, returns (line 70)");
        }
    }

    /// Expected outcome: the piece in view shows what a stroke with this section's draft (the rest as saved) would
    /// leave, for a few seconds; a message when nothing can be shown.
    private static void Preview(Draft draft, string section)
    {
        bool colour = section == BrushPage.Colour;
        bool tint = section == BrushPage.Tint;
        bool glass = section == BrushPage.Glass;
        OperationResponse<CrystalLook> brush = BrushRules.LookOf(colour ? draft.Hex : ModSettings.BrushColor.Value,
            glass ? draft.Opacity : ModSettings.BrushOpacity.Value,
            glass ? draft.Reflection : ModSettings.BrushReflection.Value);
        bool shown = false;
        if (brush.IsSuccess)
        {
            Piece piece = BrushPicker.Target != null ? BrushPicker.Target : BrushActions.LookedAt();
            CrystalLook own = BrushActions.OwnLook(piece != null ? piece.GetComponent<ZNetView>() : null);
            BrushMode mode = ModSettings.BrushPaintMode.Value;
            float strength = ModSettings.BrushTint.Value;
            if (tint)
            {
                mode = draft.TintOnly ? BrushMode.Tint : BrushMode.Replace;
                strength = draft.TintStrength;
            }

            shown = BrushPreview.Show(piece, BrushRules.Keep(BrushRules.Mix(own, brush.Value, mode, strength), own,
                ModSettings.EnableOpacity.Value, ModSettings.EnableReflection.Value));
        }

        if (!shown)
        {
            BrushActions.Tell(Loc.T("kycoloredcrystal_brush_nothing_to_preview"));
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPageModel.Preview: section {section} brush ok={brush.IsSuccess}, returns {shown} " +
                           "(line 103)");
        }
    }

    private sealed class Draft
    {
        internal string Hex;
        internal float Opacity;
        internal float Reflection;
        internal bool TintOnly;
        internal float TintStrength;
    }
}
