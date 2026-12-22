// HumanoidStartAttackBrushPatch.cs - Harmony patch: with the KY Brush in hand the attack paints instead of swinging.
// kydl:read-only-observer - it asks the brush feature and only cancels the local player's swing; no creature is driven.

using HarmonyLib;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Infrastructure;
using KydlCore.Common;

namespace KyColoredCrystal.Integrations.Harmony;

/// <summary>
///     Humanoid.StartAttack runs for every attack of every creature, so the prefix asks the brush feature, which
///     returns at once unless it runs and the humanoid is the local player holding the brush (rule 38).
/// </summary>
[HarmonyPatch(typeof(Humanoid), "StartAttack")]
internal static class HumanoidStartAttackBrushPatch
{
    [HarmonyPrefix]
    private static bool Prefix(Humanoid __instance, bool secondaryAttack)
    {
        bool allow = BrushFeature.AllowAttack(__instance, secondaryAttack);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"HumanoidStartAttackBrushPatch.Prefix: returns {allow} (line 21)");
        }

        return allow;
    }
}
