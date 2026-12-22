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
        { "kycoloredcrystal_tab_brush_glow", "Glow a little in its own colour" },
        { "kycoloredcrystal_tab_brush_texture", "Texture" },
        {
            "kycoloredcrystal_tab_brush_texture_note",
            "Light on dark crystal, dark on bright crystal. Bubbles and Stars move."
        },
        { "kycoloredcrystal_texture_none", "None" },
        { "kycoloredcrystal_texture_bubbles", "Bubbles" },
        { "kycoloredcrystal_texture_frosted", "Frosted" },
        { "kycoloredcrystal_texture_cracked", "Cracked" },
        { "kycoloredcrystal_texture_faceted", "Faceted" },
        { "kycoloredcrystal_texture_stars", "Stars" },
        { "kycoloredcrystal_texture_stainedcrystal", "Stained crystal" },
        { "kycoloredcrystal_texture_chipped", "Chipped" },
        { "kycoloredcrystal_texture_honeycomb", "Honeycomb" },
        { "kycoloredcrystal_tab_brush_reflection", "Reflection" },
        { "kycoloredcrystal_tab_brush_tint", "Tint" },
        { "kycoloredcrystal_tab_brush_tint_only", "Tint: colour the original glass, as strong as set below" },
        { "kycoloredcrystal_tab_brush_tint_strength", "Tint strength" },
        { "kycoloredcrystal_tab_brush_preview", "Preview" },
        { "kycoloredcrystal_tab_brush_save", "Save" },
        { "kycoloredcrystal_tab_brush_save_paint", "Save on this piece" },
        { "kycoloredcrystal_tab_brush_how", "How the brush works" },
        { "kycoloredcrystal_tab_brush_how_choose", "1. Choose the design of your brush here and press Save." },
        {
            "kycoloredcrystal_tab_brush_how_paint",
            "2. Close this menu. Left click (Mouse-1) then paints every crystal piece you click with this design."
        },
        {
            "kycoloredcrystal_tab_brush_how_piece",
            "Middle click (Mouse-3) on a crystal piece: a menu to design only that piece."
        },
        {
            "kycoloredcrystal_tab_brush_how_again",
            "Opening F6 with the brush in hand forgets the last colour: save a new one before you paint."
        },
        { "kycoloredcrystal_tab_brush_piece", "Only this piece" },
        {
            "kycoloredcrystal_tab_brush_piece_what",
            "You are designing only the crystal piece you clicked with Mouse-3. Save paints it."
        },
        {
            "kycoloredcrystal_tab_brush_piece_forget",
            "Closing this menu forgets these values. The colour of your brush (F6) stays as it is."
        },
        { "kycoloredcrystal_brush_piece_saved", "Piece painted" },
        { "kycoloredcrystal_brush_choose_first", "Choose a colour first: press F6, Brush tab, Save" },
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
