// BrushItem.cs - makes the KY Brush item, its recipe settings and its key hints, and hands them to KydlCore.

using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Configuration;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Sets.Infrastructure;
using KydlCore.Common;
using KydlCore.Features.Items.Contracts;
using UnityEngine;

namespace KyColoredCrystal.Features.Brush.Infrastructure;

/// <summary>
///     The item is a copy of a vanilla one-hand item with the mod's own model and icon, made with no crafting station
///     from leather scraps and wood (D-009, D-011).
/// </summary>
internal static class BrushItem
{
    private static bool _registered;

    // Makes the item (once) and hands it to KydlCore, which adds it and its recipe to the game.
    internal static void Register()
    {
        bool done = _registered;
        string note = "already registered";
        if (!done)
        {
            GameObject prefab = KyPrefabs.Clone(BrushRules.ItemPrefab, BrushRules.BaseItem);
            ItemDrop drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
            if (drop != null)
            {
                drop.m_itemData.m_shared.m_name = BrushRules.DisplayName;
                drop.m_itemData.m_shared.m_description = Loc.T("kycoloredcrystal_brush_description");
                BrushLook.Apply(prefab);
                bool ownIcon = BrushLook.SetIcon(drop);
                ModLog.Verbose($"BrushItem.Register: own inventory icon {ownIcon}");
                KyContribution contribution = Contribution(prefab);
                // KydlCore 1.3.0: station, level, amount and ingredients are settings (the brush is a mod item, G27)
                bool recipeBound = KyRecipeConfig.Bind(Plugin.Instance.Config, ModSync.Sync, contribution,
                    BrushRules.RecipeSection);
                KyConfigText.Register(Plugin.Instance.Config); // after a later Bind: the new settings get their texts
                KyResult result = KyItems.Contribute(contribution);
                _registered = result.Accepted;
                note = $"{result.Reason}, recipe is a setting: {recipeBound}, key hints: {AddKeyHints()}";
            }
            else
            {
                note = $"base item '{BrushRules.BaseItem}' not found";
                ModLog.Warn($"BrushItem.Register: {note}");
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushItem.Register: registered={_registered} ({note})");
        }
    }

    /// KydlCore 1.3.0 key hints: while the brush is held the game's hint panel shows its attack row. Expected outcome:
    /// true when the panel is kept.
    private static bool AddKeyHints()
    {
        bool added = KyKeyHints.Add(BrushRules.ItemPrefab,
            new KyKeyHint { Button = "Attack", GamepadButton = "Attack", Hint = Loc.Token(BrushRules.PaintHint) },
            new KyKeyHint
            {
                Button = "SecondaryAttack",
                GamepadButton = "SecondaryAttack",
                Hint = Loc.Token(BrushRules.PieceHint)
            },
            new KyKeyHint
            {
                Shortcut = ModSettings.CopyColorKey.Key,
                PadCombo = ModSettings.CopyColorKey.Pad,
                Hint = Loc.Token(BrushRules.CopyHint)
            },
            new KyKeyHint
            {
                Shortcut = ModSettings.SetModeKey.Key,
                PadCombo = ModSettings.SetModeKey.Pad,
                Hint = Loc.Token(BrushRules.SetHint),
                Visible = () => SetFeature.Active
            });
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushItem.AddKeyHints: returns {added} (line 150)");
        }

        return added;
    }

    private static KyContribution Contribution(GameObject prefab)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushItem.Contribution: {BrushRules.ItemId} from {RuleLog.Shown(prefab)}, recipe " +
                           $"{BrushRules.LeatherScrapsCount} {BrushRules.LeatherScraps} + {BrushRules.WoodCount} " +
                           $"{BrushRules.Wood}, no crafting station");
        }

        var recipe = new KyRecipe
        {
            Amount = 1,
            CraftingStation = "",
            Resources = new[]
            {
                new KyResource(BrushRules.LeatherScraps, BrushRules.LeatherScrapsCount),
                new KyResource(BrushRules.Wood, BrushRules.WoodCount)
            }
        };
        return new KyContribution
        {
            Id = BrushRules.ItemId,
            ModGuid = Plugin.ModGuid,
            Kind = KyKind.Item,
            DisplayName = BrushRules.DisplayName,
            Prefab = prefab,
            Recipe = recipe,
            RegisterInGame = true
        };
    }
}
