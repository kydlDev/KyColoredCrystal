// SupportApplier.cs - makes the crystal walls carry weight like stone walls (R8), or puts the vanilla values back.
// kydl:read-only-observer - it only edits the wall prefabs' own structure settings; no creature is touched.

using System.Collections.Generic;
using KyColoredCrystal.Core;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Pieces.Infrastructure;

/// <summary>
///     The structure settings of a wall prefab are its material type (the game derives how much load it carries and how
///     far support spreads from it) and the supports switch. stone_wall_4x2 is stone with supports on; the vanilla
///     crystal wall is wood without supports. The first values seen are kept so that switching off restores them. A
///     piece already in the world keeps what it had when it woke up; new ones follow the prefab.
/// </summary>
internal static class SupportApplier
{
    private static readonly Dictionary<GameObject, (WearNTear.MaterialType Type, bool Supports, Vector3 Centre)>
        Originals = new();

    /// Expected outcome: how many walls now follow the setting (stone and supports when on, their own values when off).
    internal static int Apply(IEnumerable<GameObject> walls, bool on)
    {
        int changed = 0;
        foreach (GameObject wall in walls)
        {
            WearNTear wear = wall != null ? wall.GetComponent<WearNTear>() : null;
            if (wear == null)
            {
                continue;
            }

            if (!Originals.ContainsKey(wall))
            {
                Originals[wall] = (wear.m_materialType, wear.m_supports, wear.m_comOffset);
            }

            CrystalStrength mark = wall.GetComponent<CrystalStrength>();
            (WearNTear.MaterialType type, bool supports, Vector3 centre) = on && mark != null
                ? (WearNTear.MaterialType.Stone, true, mark.Centre)
                : Originals[wall];
            wear.m_materialType = type;
            wear.m_supports = supports;
            wear.m_comOffset = centre;
            changed++;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SupportApplier.Apply: on={on}, {changed} wall(s) changed, returns {changed}");
        }

        return changed;
    }
}
