// PieceAwakeLookPatch.cs - Harmony patch: a crystal piece that wakes up shows its saved look.

using HarmonyLib;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Infrastructure;
using KydlCore.Common;

namespace KyColoredCrystal.Integrations.Harmony;

/// <summary>
///     Piece.Awake runs for every placed or loaded piece of the world, so the postfix returns at once unless the look
///     feature runs and the piece is a crystal one (rule 38). The decision is LookFeature's, not the patch's.
/// </summary>
[HarmonyPatch(typeof(Piece), "Awake")]
internal static class PieceAwakeLookPatch
{
    [HarmonyPostfix]
    private static void Postfix(Piece __instance)
    {
        LookFeature.OnPieceAwake(__instance);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PieceAwakeLookPatch.Postfix: {RuleLog.Shown(__instance)} handed to the look feature");
        }
    }
}
