// PieceSetCreatorPaidPatch.cs - Harmony patch: a built crystal piece remembers what it cost.

using HarmonyLib;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Pieces.Infrastructure;
using KydlCore.Common;

namespace KyColoredCrystal.Integrations.Harmony;

/// <summary>Runs once per built piece; the rest of the pieces return after a name check.</summary>
[HarmonyPatch(typeof(Piece), "SetCreator")]
internal static class PieceSetCreatorPaidPatch
{
    [HarmonyPostfix]
    private static void Postfix(Piece __instance)
    {
        PaidCost.OnBuilt(__instance);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PieceSetCreatorPaidPatch.Postfix: {RuleLog.Shown(__instance)}");
        }
    }
}
