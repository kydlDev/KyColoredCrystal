// FreeCrafting.cs - the admin's switch: the mod's own pieces cost nothing for everybody.

using System.Collections.Generic;
using System.Linq;
using KyColoredCrystal.Core;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Pieces.Infrastructure;

/// <summary>
///     Sets the needed amounts on the piece prefabs to zero and puts them back. The game, its build menu and the set
///     copy read the amounts there, so nothing else has to know. The crafting station is still needed.
/// </summary>
internal static class FreeCrafting
{
    private static readonly Dictionary<string, int[]> Costs = new();

    /// Expected outcome: how many pieces follow the switch.
    internal static int Apply(IEnumerable<GameObject> pieces, bool free)
    {
        int changed = pieces.Count(prefab => Set(prefab, free));
        ModLog.Verbose($"FreeCrafting.Apply: free={free}, returns {changed}");
        return changed;
    }

    private static bool Set(GameObject prefab, bool free)
    {
        Piece piece = prefab != null ? prefab.GetComponent<Piece>() : null;
        Piece.Requirement[] needs = piece != null ? piece.m_resources : new Piece.Requirement[0];
        if (needs.Any(need => need.m_amount > 0))
        {
            Costs[prefab.name] = needs.Select(need => need.m_amount).ToArray(); // the real cost, seen while it is set
        }

        bool known = needs.Length > 0 && Costs.TryGetValue(prefab.name, out int[] cost) && cost.Length == needs.Length;
        for (int i = 0; known && i < needs.Length; i++)
        {
            needs[i].m_amount = free ? 0 : Costs[prefab.name][i];
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"FreeCrafting.Set: {RuleLog.Shown(prefab)}, free={free}, returns {known}");
        }

        return known;
    }
}
