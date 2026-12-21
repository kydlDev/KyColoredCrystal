// BrushTestHooks.cs - the DrakesTestLab hooks of the brush and the saved look of a piece.

using System.Linq;
using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Look.Infrastructure;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Testing.TestHooks;

/// <summary>
///     Hooks that read what the brush and the look storage really hold: the recipe settings KydlCore's KyRecipeConfig
///     made, and the look text in a piece's ZDO. Reads only; the painting itself is done by a real attack key press in
///     the suite. A hook that cannot answer logs why (ModLog.IsDue throttle).
/// </summary>
internal static class BrushTestHooks
{
    /// How many settings the brush recipe page ("Recipe - KY Brush") holds: station, level, amount, resources = 4.
    [TestHook("KyColoredCrystal.brush.recipeSettings")]
    private static int RecipeSettings()
    {
        int count = Plugin.Instance == null
            ? 0
            : Plugin.Instance.Config.Keys.Count(d => d.Section == BrushRules.RecipeSection);
        ModLog.Verbose($"BrushTestHooks.RecipeSettings: {count} setting(s) in [{BrushRules.RecipeSection}]");
        return count;
    }

    /// Does the brush item have its own icon (drawn by KyIcons, named KY_Brush_icon), not the Club's?
    [TestHook("KyColoredCrystal.brush.ownIcon")]
    private static bool OwnIcon()
    {
        GameObject prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(BrushRules.ItemPrefab) : null;
        ItemDrop drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
        Sprite[] icons = drop != null ? drop.m_itemData.m_shared.m_icons : null;
        bool own = icons != null && icons.Length > 0 && icons[0] != null && icons[0].name == "KY_Brush_icon";
        string first = icons != null && icons.Length > 0 && icons[0] != null ? icons[0].name : "<none>";
        ModLog.Verbose($"BrushTestHooks.OwnIcon: returns {own} (first icon {first})");
        return own;
    }

    /// The look text stored in the ZDO of the piece (a tag or prefab of the lab), "" when it was never painted.
    [TestHook("KyColoredCrystal.look.stored")]
    private static string Stored(GameObject piece)
    {
        ZNetView view = piece != null ? piece.GetComponent<ZNetView>() : null;
        string text = view != null && view.IsValid() ? LookStorage.Read(view) : "<no piece>";
        if (ModLog.IsDue("BrushTestHooks.Stored", 1f))
        {
            ModLog.Every("BrushTestHooks.Stored", 1f, $"BrushTestHooks.Stored: '{text}' for {piece}");
        }

        return text;
    }
}
