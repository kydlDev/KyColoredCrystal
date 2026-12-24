// PlayerUpdateBrushPatch.cs - Harmony patch: the brush's copy key is read once per frame of the local player.

using HarmonyLib;
using KyColoredCrystal.Features.Brush.Infrastructure;
using KydlCore.Common;

namespace KyColoredCrystal.Integrations.Harmony;

/// <summary>
///     Player.Update runs every frame for every player, so the postfix hands over at once and the brush feature returns
///     unless it runs, the player is the local one and the key went down (rule 38).
/// </summary>
[HarmonyPatch(typeof(Player), "Update")]
internal static class PlayerUpdateBrushPatch
{
    [HarmonyPostfix]
    private static void Postfix(Player __instance)
    {
        BrushFeature.OnPlayerUpdate(__instance);
        if (RuleLog.IsOn())
        {
            ModLog.Every("PlayerUpdateBrushPatch.Postfix", RuleLog.StatusSeconds,
                $"PlayerUpdateBrushPatch.Postfix: {RuleLog.Shown(__instance)} handed to the brush feature");
        }
    }
}
