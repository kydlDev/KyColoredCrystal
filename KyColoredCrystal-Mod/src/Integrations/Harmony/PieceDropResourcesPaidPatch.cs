// PieceDropResourcesPaidPatch.cs - Harmony patch: a broken crystal piece returns what was paid for it.

using HarmonyLib;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Pieces.Infrastructure;
using KydlCore.Common;

namespace KyColoredCrystal.Integrations.Harmony;

/// <summary>Runs when a piece breaks; pieces without a stored cost are left to the game.</summary>
[HarmonyPatch(typeof(Piece), "DropResources")]
internal static class PieceDropResourcesPaidPatch
{
    [HarmonyPrefix]
    private static bool Prefix(Piece __instance)
    {
        bool gameDrops = !PaidCost.GiveBack(__instance);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PieceDropResourcesPaidPatch.Prefix: returns {gameDrops}");
        }

        return gameDrops;
    }
}
