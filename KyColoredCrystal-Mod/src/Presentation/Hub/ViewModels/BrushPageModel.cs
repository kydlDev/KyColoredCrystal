// BrushPageModel.cs - what the Brush tab shows: the brush settings as a draft, Preview and Save.

using System;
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
            Reflection = ModSettings.BrushReflection.Value,
            Pattern = ModSettings.BrushTexture.Value,
            Glow = ModSettings.BrushGlow.Value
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
            HasTarget = BrushMenus.Target != null,
            ShowOpacity = ModSettings.EnableOpacity.Value,
            ShowReflection = ModSettings.EnableReflection.Value,
            ShowGlow = ModSettings.EnableGlow.Value,
            Glow = draft.Glow,
            OnGlow = on => draft.Glow = on,
            ShowTexture = ModSettings.EnableTextures.Value,
            Texture = draft.Pattern.ToString(),
            Textures = Enum.GetNames(typeof(CrystalPattern)),
            OnTexture = name => draft.Pattern = (CrystalPattern)Enum.Parse(typeof(CrystalPattern), name),
            OnHex = hex => draft.Hex = hex,
            OnTintOnly = on => draft.TintOnly = on,
            OnTintStrength = v => draft.TintStrength = v,
            OnOpacity = v => draft.Opacity = v,
            OnReflection = v => draft.Reflection = v,
            OnPreview = section => Preview(draft, section),
            OnSave = section =>
            {
                if (section == BrushPage.Piece)
                {
                    SavePiece(draft);
                }
                else
                {
                    Save(draft, section);
                }
            }
        };
    }

    /// Expected outcome: the draft is painted on the one piece of the menu; the brush settings stay as they are.
    private static void SavePiece(Draft draft)
    {
        bool painted = BrushMenus.Target != null && BrushActions.Paint(BrushMenus.Target, draft.Design());
        if (painted)
        {
            BrushActions.Tell(Loc.T("kycoloredcrystal_brush_piece_saved"));
        }

        ModLog.Verbose($"BrushPageModel.SavePiece: painted={painted}");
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
            ModSettings.BrushGlow.Value = draft.Glow;
        }
        else if (section == BrushPage.TextureSection)
        {
            ModSettings.BrushTexture.Value = draft.Pattern;
        }
        else
        {
            // an unknown section keeps the settings
        }

        if (valid)
        {
            BrushMenus.Remember();
            BrushActions.Tell(Loc.T("kycoloredcrystal_brush_saved"));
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
        BrushDesign design = PreviewDesign(draft, section);
        OperationResponse<CrystalLook> brush = BrushRules.LookOf(design.Hex, design.Opacity, design.Reflection);
        bool shown = false;
        if (brush.IsSuccess)
        {
            Piece piece = BrushMenus.Target != null ? BrushMenus.Target : BrushActions.LookedAt();
            CrystalLook own = BrushActions.OwnLook(piece != null ? piece.GetComponent<ZNetView>() : null);
            CrystalLook wanted = brush.Value.With(design.Pattern).WithGlow(design.Glow);
            shown = BrushPreview.Show(piece, BrushRules.Keep(
                BrushRules.Mix(wanted, design.Mode, design.Strength), own, ModSettings.EnableOpacity.Value,
                ModSettings.EnableReflection.Value, ModSettings.EnableTextures.Value,
                ModSettings.EnableGlow.Value));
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

    // The draft of one section over the saved settings; the whole draft in the menu of one piece.
    private static BrushDesign PreviewDesign(Draft draft, string section)
    {
        BrushDesign saved = BrushActions.OwnDesign();
        BrushDesign drafted = draft.Design();
        bool piece = section == BrushPage.Piece;
        bool colour = piece || section == BrushPage.Colour;
        bool tint = piece || section == BrushPage.Tint;
        bool glass = piece || section == BrushPage.Glass;
        ModLog.Verbose($"BrushPageModel.PreviewDesign: colour={colour}, tint={tint}, glass={glass}");
        return new BrushDesign
        {
            Hex = (colour ? drafted : saved).Hex,
            Mode = (tint ? drafted : saved).Mode,
            Strength = (tint ? drafted : saved).Strength,
            Opacity = (glass ? drafted : saved).Opacity,
            Reflection = (glass ? drafted : saved).Reflection,
            Glow = (glass ? drafted : saved).Glow,
            Pattern = (piece || section == BrushPage.TextureSection ? drafted : saved).Pattern
        };
    }

    private sealed class Draft
    {
        internal bool Glow;
        internal string Hex;
        internal float Opacity;
        internal CrystalPattern Pattern;
        internal float Reflection;
        internal bool TintOnly;
        internal float TintStrength;

        internal BrushDesign Design()
        {
            ModLog.Verbose($"BrushPageModel.Draft.Design: {Hex}, tint {TintOnly}");
            return new BrushDesign
            {
                Hex = Hex,
                Opacity = Opacity,
                Reflection = Reflection,
                Mode = TintOnly ? BrushMode.Tint : BrushMode.Replace,
                Strength = TintStrength,
                Pattern = Pattern,
                Glow = Glow
            };
        }
    }
}
