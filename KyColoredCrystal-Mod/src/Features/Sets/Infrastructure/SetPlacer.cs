// SetPlacer.cs - builds the carried set into the world, after the game's own rules for building were asked.

using System.Collections.Generic;
using HarmonyLib;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Infrastructure;
using KyColoredCrystal.Features.Look.Infrastructure;
using KyColoredCrystal.Features.Sets.Domain;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Sets.Infrastructure;

/// <summary>
///     Places every part of the ghost as a real piece. All or nothing: wards, no-build areas, the needed station and
///     the materials of every piece are checked before the first one is built. The player pays the normal build cost.
/// </summary>
internal static class SetPlacer
{
    /// Expected outcome: true when the whole set was built.
    internal static bool Place(Player player, SetGhost ghost)
    {
        var parts = new List<(SetEntry Entry, Transform Part)>(ghost.Parts());
        var needs = new List<KeyValuePair<string, int>>();
        bool free = player.NoCostCheat() || ZoneSystem.instance.GetGlobalKey(GlobalKeys.NoBuildCost);
        string refused = "";
        foreach ((SetEntry entry, Transform part) in parts)
        {
            Piece piece = ZNetScene.instance.GetPrefab(entry.Prefab).GetComponent<Piece>();
            refused = refused.Length == 0 ? Refusal(piece, part.position, free) : refused;
            AddNeeds(piece, needs);
        }

        Inventory inventory = player.GetInventory();
        Dictionary<string, int> cost = SetRules.Cost(needs, 1);
        string missing = free ? "" : SetRules.Missing(cost, name => inventory.CountItems(name));
        if (refused.Length == 0 && missing.Length > 0)
        {
            refused = Loc.T("kycoloredcrystal_set_missing") + Localization.instance.Localize(missing);
        }

        bool placed = refused.Length == 0 && parts.Count > 0;
        if (placed)
        {
            foreach ((SetEntry entry, Transform part) in parts)
            {
                Build(player, entry, part.position, part.rotation);
            }

            if (!free)
            {
                foreach (KeyValuePair<string, int> need in cost)
                {
                    inventory.RemoveItem(need.Key, need.Value);
                }
            }
        }

        BrushActions.Tell(placed ? Loc.T("kycoloredcrystal_set_placed") + parts.Count : refused);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"SetPlacer.Place: returns {placed}, {parts.Count} part(s), free {free}, materials {cost.Count}, " +
                $"refused '{refused}'");
        }

        return placed;
    }

    private static string Refusal(Piece piece, Vector3 position, bool free)
    {
        string refused = "";
        if (!PrivateArea.CheckAccess(position, 0f, false))
        {
            refused = Loc.T("kycoloredcrystal_set_warded");
        }
        else if (Location.IsInsideNoBuildLocation(position))
        {
            refused = Loc.T("kycoloredcrystal_set_nobuild");
        }
        else if (!free && piece.m_craftingStation != null &&
                 !CraftingStation.HaveBuildStationInRange(piece.m_craftingStation.m_name, position))
        {
            refused = Loc.T("kycoloredcrystal_set_station") +
                      Localization.instance.Localize(piece.m_craftingStation.m_name);
        }
        else
        {
            // nothing forbids this part
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetPlacer.Refusal: {piece.name} at {position}, returns '{refused}'");
        }

        return refused;
    }

    private static void AddNeeds(Piece piece, List<KeyValuePair<string, int>> needs)
    {
        foreach (Piece.Requirement requirement in piece.m_resources)
        {
            if (requirement.m_resItem != null && requirement.m_amount > 0)
            {
                needs.Add(new KeyValuePair<string, int>(requirement.m_resItem.m_itemData.m_shared.m_name,
                    requirement.m_amount));
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetPlacer.AddNeeds: {piece.name}, {needs.Count} need(s) so far");
        }
    }

    // Piece.SetCreator takes the platform's user id, a type of a game assembly the mod does not reference.
    private static void Creator(Piece piece, Player player)
    {
        object platform = AccessTools.Property(AccessTools.TypeByName("Splatform.PlatformManager"),
            "DistributionPlatform").GetValue(null);
        object user = AccessTools.Property(platform.GetType(), "LocalUser").GetValue(platform);
        object userId = AccessTools.Property(user.GetType(), "PlatformUserID").GetValue(user);
        AccessTools.Method(typeof(Piece), "SetCreator").Invoke(piece, new[] { player.GetPlayerID(), userId });
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetPlacer.Creator: {piece.name} made by {player.GetPlayerID()}");
        }
    }

    // The same steps the game takes when a piece is built with the hammer.
    private static void Build(Player player, SetEntry entry, Vector3 position, Quaternion rotation)
    {
        GameObject built = Object.Instantiate(ZNetScene.instance.GetPrefab(entry.Prefab), position, rotation);
        Piece piece = built.GetComponent<Piece>();
        Creator(piece, player);
        WearNTear wear = built.GetComponent<WearNTear>();
        if (wear != null)
        {
            wear.OnPlaced();
        }

        piece.m_placeEffect.Create(position, rotation, built.transform);
        bool painted = entry.Look.Length > 0 && LookStorage.Write(built.GetComponent<ZNetView>(), entry.Look);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetPlacer.Build: {entry.Prefab} at {position}, look written {painted}");
        }
    }
}
