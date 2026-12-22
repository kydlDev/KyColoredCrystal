// PaidCost.cs - stores what a crystal piece cost when it was built, and gives exactly that back when it breaks.

using System.Collections.Generic;
using System.Linq;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Features.Pieces.Domain;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Pieces.Infrastructure;

/// <summary>The cost is kept in the piece's own saved data. Only crystal pieces are touched.</summary>
internal static class PaidCost
{
    internal const string Key = "KyColoredCrystal_paid";
    private const int Cheated = 2; // the game's own mark of a piece built with cheats

    /// The piece just got its builder: hammer and set copy both pass here.
    internal static void OnBuilt(Piece piece)
    {
        ZDO data = DataOf(piece);
        if (data != null && data.IsOwner() && !PaidCostRules.IsKnown(data.GetString(Key)))
        {
            Player player = Player.m_localPlayer;
            bool free = (player != null && player.NoCostCheat()) ||
                        ZoneSystem.instance.GetGlobalKey(GlobalKeys.NoBuildCost);
            data.Set(Key, PaidCostRules.Text(free, Price(piece)));
            ModLog.Verbose($"PaidCost.OnBuilt: {piece.name} stores '{data.GetString(Key)}'");
        }
    }

    /// Expected outcome: true when the mod gave the paid cost back (the game must not drop anything then).
    internal static bool GiveBack(Piece piece)
    {
        ZDO data = DataOf(piece);
        string paid = data != null ? data.GetString(Key) : string.Empty;
        bool known = PaidCostRules.IsKnown(paid);
        if (known)
        {
            foreach (KeyValuePair<string, int> item in PaidCostRules.Read(paid))
            {
                Drop(piece, data, item.Key, item.Value);
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PaidCost.GiveBack: '{paid}', returns {known}");
        }

        return known;
    }

    // Item name to amount, as the piece costs right now.
    private static Dictionary<string, int> Price(Piece piece)
    {
        var price = new Dictionary<string, int>();
        foreach (Piece.Requirement need in piece.m_resources.Where(need => need.m_resItem != null))
        {
            price.TryGetValue(need.m_resItem.name, out int sum);
            price[need.m_resItem.name] = sum + need.m_amount;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PaidCost.Price: {piece.name}, returns {price.Count} item(s)");
        }

        return price;
    }

    private static ZDO DataOf(Piece piece)
    {
        bool crystal = PiecesFeature.Active && piece != null && CrystalLookRules.AppliesTo(piece.name);
        ZNetView view = crystal ? piece.GetComponent<ZNetView>() : null;
        ZDO data = view != null && view.IsValid() ? view.GetZDO() : null;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PaidCost.DataOf: crystal={crystal}, data={data != null}");
        }

        return data;
    }

    // The same steps the game takes when a piece drops its materials.
    private static void Drop(Piece piece, ZDO data, string item, int amount)
    {
        GameObject prefab = ObjectDB.instance.GetItemPrefab(item);
        int left = prefab != null ? amount : 0;
        while (left > 0)
        {
            ItemDrop drop = Object.Instantiate(prefab,
                piece.transform.position + Vector3.up * piece.m_returnResourceHeightOffset,
                Quaternion.identity).GetComponent<ItemDrop>();
            drop.SetStack(Mathf.Min(left, drop.m_itemData.m_shared.m_maxStackSize));
            ItemDrop.OnCreateNew(drop);
            drop.m_itemData.m_cheated = data.GetInt(ZDOVars.s_cheated) == Cheated && !PlayerProfile.s_bypassCheatChecks;
            left -= drop.m_itemData.m_stack;
        }

        ModLog.Verbose($"PaidCost.Drop: {amount} {item} (known item {prefab != null})");
    }
}
