// BrushPageModel.cs - what the Brush tab shows: the brush settings as a draft, Preview and Save.

using System;
using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Brush.Infrastructure;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Presentation.Hub.Registration;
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
    private static string Slug => KyConfigTextRules.Slug(Plugin.Instance.Info.Metadata.Name);

    internal static BrushPage Build()
    {
        var draft = new Draft
        {
            Hex = ModSettings.BrushColor.Value,
            Mode = ModSettings.BrushPaintMode.Value,
            TintStrength = ModSettings.BrushTint.Value,
            Opacity = ModSettings.BrushOpacity.Value,
            Reflection = ModSettings.BrushReflection.Value,
            Pattern = ModSettings.BrushTexture.Value,
            Glow = ModSettings.BrushGlow.Value
        };
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPageModel.Build: colour {draft.Hex}, {draft.Mode}, strength " +
                           $"{draft.TintStrength}, opacity {draft.Opacity}, reflection {draft.Reflection}");
        }

        return new BrushPage
        {
            Hex = draft.Hex,
            Name = setting => Loc.T(KyConfigTextRules.NameKey(Slug, HubTabs.BrushGroup, setting)),
            Description = setting => Loc.T(KyConfigTextRules.DescriptionKey(Slug, HubTabs.BrushGroup, setting)),
            ValueName = (setting, value) =>
                Loc.T(KyConfigTextRules.ValueKey(Slug, HubTabs.BrushGroup, setting, value)),
            PaintMode = draft.Mode.ToString(),
            PaintModes = Enum.GetNames(typeof(BrushMode)),
            TintStrength = draft.TintStrength,
            Opacity = draft.Opacity,
            Reflection = draft.Reflection,
            HasTarget = BrushMenus.Target != null,
            OpacityOn = ModSettings.EnableOpacity.Value,
            ReflectionOn = ModSettings.EnableReflection.Value,
            GlowOn = ModSettings.EnableGlow.Value,
            Glow = draft.Glow,
            OnGlow = on => draft.Glow = on,
            TextureOn = ModSettings.EnableTextures.Value,
            Texture = draft.Pattern.ToString(),
            Textures = Enum.GetNames(typeof(CrystalPattern)),
            OnTexture = name => draft.Pattern = (CrystalPattern)Enum.Parse(typeof(CrystalPattern), name),
            OnHex = hex => draft.Hex = hex,
            OnPaintMode = name => draft.Mode = (BrushMode)Enum.Parse(typeof(BrushMode), name),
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
            ModSettings.BrushPaintMode.Value = draft.Mode;
            ModSettings.BrushTint.Value = draft.TintStrength;
        }
        else if (section == BrushPage.Glass)
        {
            ModSettings.BrushOpacity.Value = draft.Opacity;
            ModSettings.BrushReflection.Value = draft.Reflection;
        }
        else if (section == BrushPage.TextureSection)
        {
            ModSettings.BrushTexture.Value = draft.Pattern;
            ModSettings.BrushGlow.Value = draft.Glow;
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
            shown = BrushPreview.Show(piece, BrushRules.Keep(design.Stroke(brush.Value), own,
                ModSettings.EnableOpacity.Value, ModSettings.EnableReflection.Value, ModSettings.EnableTextures.Value,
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
        BrushDesign colour = Shows(section, BrushPage.Colour) ? drafted : saved;
        BrushDesign tint = Shows(section, BrushPage.Tint) ? drafted : saved;
        BrushDesign glass = Shows(section, BrushPage.Glass) ? drafted : saved;
        BrushDesign texture = Shows(section, BrushPage.TextureSection) ? drafted : saved;
        ModLog.Verbose($"BrushPageModel.PreviewDesign: section {section}, colour {colour.Hex}");
        return new BrushDesign
        {
            Hex = colour.Hex,
            Mode = tint.Mode,
            Strength = tint.Strength,
            Opacity = glass.Opacity,
            Reflection = glass.Reflection,
            Glow = texture.Glow,
            Pattern = texture.Pattern
        };
    }

    private static bool Shows(string section, string part)
    {
        bool shows = section == BrushPage.Piece || section == part;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPageModel.Shows({section}, {part}): returns {shows}");
        }

        return shows;
    }

    private sealed class Draft
    {
        internal bool Glow;
        internal string Hex;
        internal BrushMode Mode;
        internal float Opacity;
        internal CrystalPattern Pattern;
        internal float Reflection;
        internal float TintStrength;

        internal BrushDesign Design()
        {
            ModLog.Verbose($"BrushPageModel.Draft.Design: {Hex}, {Mode}");
            return new BrushDesign
            {
                Hex = Hex,
                Opacity = Opacity,
                Reflection = Reflection,
                Mode = Mode,
                Strength = TintStrength,
                Pattern = Pattern,
                Glow = Glow
            };
        }
    }
}
