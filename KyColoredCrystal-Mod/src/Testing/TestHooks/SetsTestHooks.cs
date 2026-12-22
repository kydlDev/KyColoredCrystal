// SetsTestHooks.cs - the DrakesTestLab hooks of the set copy: the mode's state and the walls around the player.

using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using KyColoredCrystal.Features.Look.Infrastructure;
using KyColoredCrystal.Features.Sets.Infrastructure;
using KydlCore.Common;

namespace KyColoredCrystal.Testing.TestHooks;

/// <summary>Reads only: what the set copy holds and which crystal pieces stand around the player.</summary>
internal static class SetsTestHooks
{
    private const float Radius = 30f;

    private static bool _costWasOff;

    /// "on True, selected N, carrying False": the state of the set copy mode.
    [TestHook("KyColoredCrystal.sets.state")]
    private static string State()
    {
        string answer = $"on {SetMode.On}, selected {SetMode.Selected}, carrying {SetMode.Carrying}";
        ModLog.Verbose($"SetsTestHooks.State: {answer}");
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

        string answer = $"free {player.NoCostCheat() || ZoneSystem.instance.GetGlobalKey(GlobalKeys.NoBuildCost)}";
        ModLog.Verbose($"SetsTestHooks.Cost({mode}): {answer}");
        return answer;
    }

    /// Hides ("off") or shows ("on") the grass so test pictures show the pieces.
    [TestHook("KyColoredCrystal.sets.grass")]
    private static string Grass(string mode)
    {
        ClutterSystem.instance.enabled = mode == "on";
        ClutterSystem.instance.ClearAll();
        string answer = $"grass {mode}";
        ModLog.Verbose($"SetsTestHooks.Grass: {answer}");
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
