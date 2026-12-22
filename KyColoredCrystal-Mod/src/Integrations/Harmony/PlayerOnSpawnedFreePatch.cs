// PlayerOnSpawnedFreePatch.cs - Harmony patch: the free crafting switch is applied when a world was entered.

using HarmonyLib;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Pieces.Infrastructure;
using KydlCore.Common;

namespace KyColoredCrystal.Integrations.Harmony;

/// <summary>A world start can register the pieces with their cost again, so this runs once per spawn.</summary>
[HarmonyPatch(typeof(Player), "OnSpawned")]
internal static class PlayerOnSpawnedFreePatch
{
    [HarmonyPostfix]
    private static void Postfix(Player __instance)
    {
        int pieces = PiecesFeature.ApplyFreeCrafting();
        ModLog.Verbose($"PlayerOnSpawnedFreePatch.Postfix: {RuleLog.Shown(__instance)}, {pieces} piece(s)");
    }
}
