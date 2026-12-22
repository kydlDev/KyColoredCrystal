// BrushTabView.cs - draws the Brush tab of the KY hub: every setting of the [Brush] category, with a colour wheel.

using System;
using KydlCore.Ui;
using UnityEngine.UIElements;

namespace KyColoredCrystal.Ui;

/// <summary>
///     The one Brush tab: the colour the KY Brush paints (KydlCore.Ui's colour editor plus a round colour wheel that
///     moves with its sliders) and every other setting of the [Brush] category, named as in the config file. Each
///     section has a Preview and a Save button; the tab edits a draft. Page content only: the hub draws the window. No
///     game types here (the Unity preview compiles this file too).
/// </summary>
internal static class BrushTabView
{
    private const string SliderFormat = "0.00";
    private const float ButtonGap = 6f;

    internal static VisualElement Build(Func<string, string> text, BrushPage page)
    {
        var c = new VisualElement();
        AddIntro(c, text, page);
        c.Add(UiControls.Heading(page.Name(BrushPage.ColourSetting)));
        ColourWheel wheel = null;
        UiColorPicker picker = null;
        picker = new UiColorPicker(page.Hex, hex =>
        {
            wheel?.SetColor(picker.Color);
            page.OnHex(hex);
        }, true);
        wheel = new ColourWheel(color =>
        {
            picker.Set(color);
            page.OnHex(picker.Hex);
        });
        wheel.SetColor(picker.Color);
        c.Add(picker.Root);
        var wheelRow = new VisualElement(); // centred in the tab
        wheelRow.style.alignItems = Align.Center;
        wheelRow.Add(wheel.Root);
        c.Add(wheelRow);
        AddButtons(c, text, page, BrushPage.Colour);

        AddGlass(c, text, page);
        AddTint(c, text, page);
        AddTexture(c, text, page);
        if (page.HasTarget)
        {
            c.Add(Buttons(text, page, BrushPage.Piece));
        }

        c.Add(UiControls.Note(text("kycoloredcrystal_tab_brush_note")));
        UiLog.Verbose("BrushTabView: built");
        return c;
    }

    // What this page is for: the brush (F6) or only the clicked piece (middle click).
    private static void AddIntro(VisualElement c, Func<string, string> text, BrushPage page)
    {
        string[] notes = page.HasTarget
            ? new[] { "piece_what", "piece_forget" }
            : new[] { "how_choose", "how_paint", "how_piece", "how_again" };
        c.Add(UiControls.Heading(text("kycoloredcrystal_tab_brush_" + (page.HasTarget ? "piece" : "how"))));
        foreach (string note in notes)
        {
            c.Add(UiControls.Note(text("kycoloredcrystal_tab_brush_" + note)));
        }

        UiLog.Verbose($"BrushTabView.AddIntro: {notes.Length} line(s), one piece {page.HasTarget}");
    }

    // The brush page saves per section, the page of one piece once at the end.
    private static void AddButtons(VisualElement c, Func<string, string> text, BrushPage page, string section)
    {
        if (!page.HasTarget)
        {
            c.Add(Buttons(text, page, section));
        }

        UiLog.Verbose($"BrushTabView.AddButtons: {section}, shown {!page.HasTarget}");
    }

    private static void AddGlass(VisualElement c, Func<string, string> text, BrushPage page)
    {
        c.Add(UiControls.Heading(text("kycoloredcrystal_tab_brush_glass")));
        AddSetting(c, page.OpacityOn, UiControls.Row(page.Name(BrushPage.OpacitySetting),
            UiControls.Slider(0f, 1f, page.Opacity, SliderFormat, page.OnOpacity)));
        AddSetting(c, page.ReflectionOn, UiControls.Row(page.Name(BrushPage.ReflectionSetting),
            UiControls.Slider(0f, 1f, page.Reflection, SliderFormat, page.OnReflection)));
        AddButtons(c, text, page, BrushPage.Glass);
        UiLog.Verbose($"BrushTabView.AddGlass: opacity {page.Opacity}, reflection {page.Reflection}");
    }

    private static void AddTint(VisualElement c, Func<string, string> text, BrushPage page)
    {
        c.Add(UiControls.Heading(text("kycoloredcrystal_tab_brush_tint")));
        AddSetting(c, true, UiControls.Row(page.Name(BrushPage.PaintModeSetting),
            UiControls.Dropdown(page.PaintModes, page.PaintMode,
                mode => page.ValueName(BrushPage.PaintModeSetting, mode), page.OnPaintMode)));
        c.Add(UiControls.Note(page.Description(BrushPage.PaintModeSetting)));
        AddSetting(c, true, UiControls.Row(page.Name(BrushPage.TintStrengthSetting),
            UiControls.Slider(0f, 1f, page.TintStrength, SliderFormat, page.OnTintStrength)));
        AddButtons(c, text, page, BrushPage.Tint);
        UiLog.Verbose($"BrushTabView.AddTint: {page.PaintMode}, strength {page.TintStrength}");
    }

    private static void AddTexture(VisualElement c, Func<string, string> text, BrushPage page)
    {
        c.Add(UiControls.Heading(text("kycoloredcrystal_tab_brush_surface")));
        AddSetting(c, page.TextureOn, UiControls.Row(page.Name(BrushPage.TextureSetting),
            UiControls.Dropdown(page.Textures, page.Texture,
                name => text("kycoloredcrystal_texture_" + name.ToLowerInvariant()), page.OnTexture)));
        c.Add(UiControls.Note(text("kycoloredcrystal_tab_brush_texture_note")));
        AddSetting(c, page.GlowOn, UiControls.Toggle(page.Name(BrushPage.GlowSetting), page.Glow, page.OnGlow));
        c.Add(UiControls.Note(page.Description(BrushPage.GlowSetting)));
        AddButtons(c, text, page, BrushPage.TextureSection);
        UiLog.Verbose($"BrushTabView.AddTexture: {page.Texture} of {page.Textures.Length}, glow {page.Glow}");
    }

    // A setting that is switched off in [General] stays visible, greyed out.
    private static void AddSetting(VisualElement c, bool on, VisualElement control)
    {
        control.SetEnabled(on);
        c.Add(control);
        UiLog.Verbose($"BrushTabView.AddSetting: on={on}");
    }

    private static VisualElement Buttons(Func<string, string> text, BrushPage page, string section)
    {
        string save = page.HasTarget
            ? "kycoloredcrystal_tab_brush_save_paint"
            : "kycoloredcrystal_tab_brush_save";
        VisualElement line = UiControls.Line(
            UiControls.Button(text("kycoloredcrystal_tab_brush_preview"), () => page.OnPreview(section)),
            UiControls.Button(text(save), () => page.OnSave(section), true));
        line.style.marginTop = ButtonGap;
        line.style.marginBottom = ButtonGap;
        return line;
    }
}
