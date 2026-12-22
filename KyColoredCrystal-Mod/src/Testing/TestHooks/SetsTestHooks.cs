// SetsTestHooks.cs - the DrakesTestLab hooks of the set copy: the mode's state and the walls around the player.

using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using KyColoredCrystal.Features.Look.Infrastructure;
using KyColoredCrystal.Features.Sets.Infrastructure;
using KydlCore.Common;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KyColoredCrystal.Testing.TestHooks;

/// <summary>Reads only: what the set copy holds and which crystal pieces stand around the player.</summary>
internal static class SetsTestHooks
{
    private const float Radius = 30f;

    private const int HoeReach = 8;
    private const int HoeStep = 2;
    private static bool _costWasOff;

    /// "on True, selected N, carrying False": the state of the set copy mode.
    [TestHook("KyColoredCrystal.sets.state")]
    private static string State()
    {
        string answer = $"on {SetMode.On}, selected {SetMode.Selected}, carrying {SetMode.Carrying}";
        ModLog.Verbose($"SetsTestHooks.State: {answer}");
        return answer;
    }

    /// "turn 22.5, copies 2, up True" of the carried preview, or "none".
    [TestHook("KyColoredCrystal.sets.preview")]
    private static string Preview()
    {
        string answer = SetMode.Preview;
        ModLog.Verbose($"SetsTestHooks.Preview: {answer}");
        return answer;
    }

    /// "free True/False": the lab builds for free; "pay" makes building cost materials, "restore" undoes that.
    [TestHook("KyColoredCrystal.sets.cost")]
    private static string Cost(string mode)
    {
        Player player = Player.m_localPlayer;
        FieldInfo field = AccessTools.Field(typeof(Player), "m_noPlacementCost");
        if (mode == "pay")
        {
            _costWasOff = (bool)field.GetValue(player);
            field.SetValue(player, false);
        }
        else if (mode == "restore")
        {
            field.SetValue(player, _costWasOff);
        }
        else
        {
            // any other word only reads the state
        }

        string answer = $"free {player.NoCostCheat() || ZoneSystem.instance.GetGlobalKey(GlobalKeys.NoBuildCost)}";
        ModLog.Verbose($"SetsTestHooks.Cost({mode}): {answer}");
        return answer;
    }

    /// Levels the ground in front of the player the way the hoe does (its own terrain operation): flat and no grass, so
    /// test pictures show the pieces. "levelled N spots".
    [TestHook("KyColoredCrystal.sets.hoe")]
    private static string Hoe()
    {
        PieceTable hoe = ObjectDB.instance.GetItemPrefab("Hoe").GetComponent<ItemDrop>().m_itemData.m_shared
            .m_buildPieces;
        GameObject level = hoe.m_pieces.Find(piece => piece.name.StartsWith("mud_road"));
        ModLog.Verbose($"SetsTestHooks.Hoe: pieces {string.Join(", ", hoe.m_pieces.ConvertAll(piece => piece.name))}");
        Transform player = Player.m_localPlayer.transform;
        int spots = 0;
        for (int side = -HoeReach; level != null && side <= HoeReach; side += HoeStep)
        {
            for (int ahead = -HoeStep; ahead <= HoeReach; ahead += HoeStep)
            {
                Vector3 spot = player.position + player.right * side + player.forward * ahead;
                Object.Instantiate(level, spot, Quaternion.identity);
                spots++;
            }
        }

        string answer = $"levelled {spots} spots";
        ModLog.Verbose($"SetsTestHooks.Hoe: {answer}");
        return answer;
    }

    /// "walls N, red R": the placed crystal pieces near the player and how many of them are painted pure red.
    [TestHook("KyColoredCrystal.sets.walls")]
    private static string Walls()
    {
        Player player = Player.m_localPlayer;
        List<Piece> near = player != null ? SetPieces.Near(player.transform.position, Radius) : new List<Piece>();
        int red = 0;
        foreach (Piece piece in near)
        {
            string look = LookStorage.Read(piece.GetComponent<ZNetView>());
            red += look.StartsWith("1;0;0;") ? 1 : 0;
        }

        string answer = $"walls {near.Count}, red {red}";
        ModLog.Verbose($"SetsTestHooks.Walls: {answer}");
        return answer;
    }
}
