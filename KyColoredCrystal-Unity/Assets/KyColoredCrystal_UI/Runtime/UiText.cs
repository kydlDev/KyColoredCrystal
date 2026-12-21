// UiText.cs - the mod's player-facing English texts, shared by the game and the Unity preview.

using System.Collections.Generic;

namespace KyColoredCrystal.Ui;

/// <summary>
///     Player-facing text of the mod, English only (user rule: no other languages). Shared by the game (registered in
///     Plugin.Awake through KydlCore.Common.Loc) and the Unity preview (English). Every key starts with
///     "kycoloredcrystal_" so it never clashes with another mod.
/// </summary>
internal static class UiText
{
    internal static readonly Dictionary<string, string> En = new()
    {
        { "kycoloredcrystal_menu_title", "KyColoredCrystal" },
        { "kycoloredcrystal_menu_footer", "Esc to close" },
        { "kycoloredcrystal_tab_example", "Example" },
        { "kycoloredcrystal_tab_settings", "Settings" },
        { "kycoloredcrystal_tab_example_section", "Example" },
        {
            "kycoloredcrystal_tab_example_note",
            "This is the starting tab of the mod in the KY hub (F6). Replace its " +
            "content in ExampleTabView."
        },
        { "kycoloredcrystal_tab_example_slider", "Example value" },
        { "kycoloredcrystal_tab_brush", "Brush" },
        { "kycoloredcrystal_tab_brush_colour", "Colour" },
        { "kycoloredcrystal_tab_brush_glass", "Glass" },
        { "kycoloredcrystal_tab_brush_opacity", "Opacity" },
        { "kycoloredcrystal_tab_brush_reflection", "Reflection" },
        {
            "kycoloredcrystal_tab_brush_note",
            "The KY Brush paints the crystal piece you look at with this colour. White keeps the vanilla colour."
        }
    };


    /// English text (the Unity preview; the game reads the same table through KydlCore.Common.Loc).
    internal static string English(string key)
    {
        string s;
        return En.TryGetValue(key, out s) ? s : key;
    }
}
