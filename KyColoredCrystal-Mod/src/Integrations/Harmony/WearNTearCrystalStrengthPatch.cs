// WearNTearCrystalStrengthPatch.cs - Harmony patch: crystal pieces lose support so that 16 metres can be stacked.

using HarmonyLib;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Pieces.Infrastructure;
using KydlCore.Common;

namespace KyColoredCrystal.Integrations.Harmony;

/// <summary>Runs for every structure's support check: all but supporting stone returns after two field reads.</summary>
[HarmonyPatch(typeof(WearNTear), "GetMaterialProperties")]
internal static class WearNTearCrystalStrengthPatch
{
    [HarmonyPostfix]
    private static void Postfix(WearNTear __instance, ref float verticalLoss)
    {
        verticalLoss = CrystalStrength.LossOf(__instance, verticalLoss);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"WearNTearCrystalStrengthPatch.Postfix: vertical loss {verticalLoss}");
        }
    }
}
