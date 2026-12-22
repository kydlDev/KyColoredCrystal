// CrystalMaterials.cs - the game's two crystal materials: the glass one and the solid one it uses far away.

using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Look.Infrastructure;

/// <summary>Finds both materials once on the vanilla crystal wall. The shared materials are never changed.</summary>
internal static class CrystalMaterials
{
    private static Material _glass;
    private static Material _solid;

    /// Expected outcome: the solid or the glass material, null while the game's prefabs are not loaded.
    internal static Material For(bool solid)
    {
        if (_glass == null || _solid == null)
        {
            Find();
        }

        Material material = solid ? _solid : _glass;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CrystalMaterials.For(solid={solid}): returns {RuleLog.Shown(material)}");
        }

        return material;
    }

    private static void Find()
    {
        GameObject wall = KyPrefabs.Get(CrystalLookRules.VanillaWall);
        if (wall != null)
        {
            foreach (Renderer renderer in wall.GetComponentsInChildren<Renderer>(true))
            {
                Take(renderer.sharedMaterial);
            }
        }

        ModLog.Verbose($"CrystalMaterials.Find: glass {RuleLog.Shown(_glass)}, solid {RuleLog.Shown(_solid)}");
    }

    private static void Take(Material material)
    {
        MaterialRole role = CrystalLookRules.RoleOf(material != null ? material.name : null);
        _glass = role == MaterialRole.Glass ? material : _glass;
        _solid = role == MaterialRole.Far ? material : _solid;
        ModLog.Verbose($"CrystalMaterials.Take: {RuleLog.Shown(material)} is {role}");
    }
}
