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
        { "kycoloredcrystal_tab_brush_tint", "Tint" },
        { "kycoloredcrystal_tab_brush_tint_only", "Only tint: keep the piece's own colour, move it towards this one" },
        { "kycoloredcrystal_tab_brush_tint_strength", "Tint strength" },
        { "kycoloredcrystal_tab_brush_preview", "Preview" },
        { "kycoloredcrystal_tab_brush_save", "Save" },
        { "kycoloredcrystal_brush_saved", "Brush settings saved" },
        { "kycoloredcrystal_piece_wall", "Crystal wall" },
        { "kycoloredcrystal_piece_arch", "Crystal filler for" },
        { "kycoloredcrystal_brush_description", "Paints crystal pieces. Attack paints the piece you look at." },
        { "kycoloredcrystal_brush_nothing_to_preview", "Look at a crystal piece, then press Preview" },
        { "kycoloredcrystal_brush_copied", "Brush colour copied: " },
        { "kycoloredcrystal_brush_locked", "The server lets only admins change the design of built pieces" },
        {
            "kycoloredcrystal_tab_brush_note",
            "Preview shows the section on the crystal piece you look at for a few seconds; Save keeps it for the " +
            "brush. White keeps the vanilla colour."
        }
    };


    /// English text (the Unity preview; the game reads the same table through KydlCore.Common.Loc).
    internal static string English(string key)
    {
        string s;
        return En.TryGetValue(key, out s) ? s : key;
    }
}
