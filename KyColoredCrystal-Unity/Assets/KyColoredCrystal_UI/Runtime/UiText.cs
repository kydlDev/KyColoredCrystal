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
        { "kycoloredcrystal_tab_settings", "Settings" },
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
        { "kycoloredcrystal_tab_brush_save_paint", "Save and paint this piece" },
        { "kycoloredcrystal_tab_brush_how", "How the brush works" },
        { "kycoloredcrystal_tab_brush_how_choose", "1. Choose the design of your brush here and press Save." },
        {
            "kycoloredcrystal_tab_brush_how_paint",
            "2. Close this menu and left-click crystal pieces: each one you click gets this design."
        },
        {
            "kycoloredcrystal_tab_brush_how_copy",
            "3. For another design, open this tab again (F6), or copy the design of a piece with the copy colour key."
        },
        { "kycoloredcrystal_brush_saved", "Brush settings saved" },
        { "kycoloredcrystal_piece_wall", "Crystal wall" },
        { "kycoloredcrystal_piece_arch", "Crystal filler for" },
        {
            "kycoloredcrystal_brush_description", "Paints crystal pieces. Choose the design in the F6 menu, then " +
                                                  "left-click every piece that should get it."
        },
        { "kycoloredcrystal_brush_nothing_to_preview", "Look at a crystal piece, then press Preview" },
        { "kycoloredcrystal_brush_copied", "Brush colour copied: " },
        { "kycoloredcrystal_set_on", "Set copy on" },
        { "kycoloredcrystal_set_off", "Painting again" },
        { "kycoloredcrystal_set_selected", "Pieces selected: " },
        { "kycoloredcrystal_set_empty", "Select crystal pieces first" },
        { "kycoloredcrystal_set_placed", "Pieces built: " },
        { "kycoloredcrystal_set_missing", "Not enough " },
        { "kycoloredcrystal_set_warded", "A ward protects this place" },
        { "kycoloredcrystal_set_nobuild", "Nothing can be built here" },
        { "kycoloredcrystal_set_station", "Needs a crafting station nearby: " },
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
