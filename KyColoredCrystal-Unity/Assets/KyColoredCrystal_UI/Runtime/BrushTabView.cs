// BrushTabView.cs - draws the Brush tab of the KY hub: colour wheel (KydlCore UiColorPicker), opacity, reflection.

using System;
using KydlCore.Ui;
using UnityEngine.UIElements;

namespace KyColoredCrystal.Ui;

/// <summary>
///     The Brush tab: the colour the KY Brush paints (the same colour wheel and hex field ChestDecor uses, from
///     KydlCore.Ui), and how solid and how shiny the painted glass is. Page content only: the hub draws the window. No
///     game types here (the Unity preview compiles this file too).
/// </summary>
internal static class BrushTabView
{
    private const string SliderFormat = "0.00";

    internal static VisualElement Build(Func<string, string> text, BrushPage page)
    {
        var c = new VisualElement();
        c.Add(UiControls.Heading(text("kycoloredcrystal_tab_brush_colour")));
        var picker = new UiColorPicker(page.Hex, page.OnHex, true);
        c.Add(picker.Root);
        c.Add(UiControls.Heading(text("kycoloredcrystal_tab_brush_glass")));
        c.Add(UiControls.Row(text("kycoloredcrystal_tab_brush_opacity"),
            UiControls.Slider(0f, 1f, page.Opacity, SliderFormat, page.OnOpacity)));
        c.Add(UiControls.Row(text("kycoloredcrystal_tab_brush_reflection"),
            UiControls.Slider(0f, 1f, page.Reflection, SliderFormat, page.OnReflection)));
        c.Add(UiControls.Note(text("kycoloredcrystal_tab_brush_note")));
        UiLog.Verbose("BrushTabView: built");
        return c;
    }
}
