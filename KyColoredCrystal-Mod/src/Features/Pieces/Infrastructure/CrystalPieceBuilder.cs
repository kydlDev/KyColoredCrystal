// CrystalPieceBuilder.cs - makes one own crystal wall from the vanilla crystal_wall_1x1 prefab.
// kydl:read-only-observer - it only edits the clone it just made; no creature or vanilla prefab is touched.

using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Pieces.Domain;
using KydlCore.Common;
using KydlCore.Features.Items.Contracts;
using UnityEngine;

namespace KyColoredCrystal.Features.Pieces.Infrastructure;

/// <summary>
///     A scaled copy of the vanilla wall. The wall is a flat box (1 x 1 x 0.3 m): its parts sit directly under the
///     root, so moving every part and scaling its width, height and depth makes the new size and thickness; the snap
///     points move with the size, so the walls still meet on the normal snap points (R4). The LOD group is told the new
///     size.
/// </summary>
internal static class CrystalPieceBuilder
{
    /// Expected outcome: the prefab of the variant, or null when the vanilla wall is not available.
    internal static GameObject Build(PieceVariant variant)
    {
        string name = CrystalPieceRules.PrefabName(variant.Size, variant.Thickness);
        GameObject prefab = KyPrefabs.Clone(name, CrystalPieceRules.VanillaName);
        if (prefab != null)
        {
            Refit(prefab, variant);
            Rename(prefab, variant);
            Cost(prefab, variant);
            Icon(prefab, variant);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CrystalPieceBuilder.Build: {name} returns {(prefab != null ? "a prefab" : "null")} " +
                           "(line 33)");
        }

        return prefab;
    }

    /// Expected outcome: the contribution that adds the wall to the hammer's KY-Items tab with its recipe.
    internal static KyContribution Contribution(GameObject prefab, PieceVariant variant)
    {
        var recipe = new KyRecipe
        {
            Amount = 1,
            CraftingStation = CrystalPieceRules.Station,
            Resources = new[]
            {
                new KyResource(CrystalPieceRules.Crystal, CrystalPieceRules.Amount(variant.Size, variant.Thickness))
            }
        };
        var contribution = new KyContribution
        {
            Id = CrystalPieceRules.ItemId(variant.Size, variant.Thickness),
            ModGuid = Plugin.ModGuid,
            Kind = KyKind.Piece,
            Prefab = prefab,
            Recipe = recipe,
            RegisterInGame = true
        };
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CrystalPieceBuilder.Contribution: {contribution.Id} returns a piece contribution " +
                           "(line 61)");
        }

        return contribution;
    }

    // Moves and scales every part under the root (not deeper: a part carries its own children along).
    private static void Refit(GameObject prefab, PieceVariant variant)
    {
        Transform root = prefab.transform;
        int parts = 0;
        foreach (Transform part in root)
        {
            (float px, float py, float pz) = CrystalPieceRules.Fit(part.localPosition.x, part.localPosition.y,
                part.localPosition.z, variant.Size, variant.Thickness);
            part.localPosition = new Vector3(px, py, pz);
            (float sx, float sy, float sz) = CrystalPieceRules.Fit(part.localScale.x, part.localScale.y,
                part.localScale.z, variant.Size, variant.Thickness);
            part.localScale = new Vector3(sx, sy, sz);
            parts++;
        }

        foreach (LODGroup group in prefab.GetComponentsInChildren<LODGroup>(true))
        {
            group.size *= variant.Size;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CrystalPieceBuilder.Refit: {prefab.name} {parts} part(s) moved and scaled, returns " +
                           "(line 85)");
        }
    }

    // "Crystal wall 2x2 50%" in the build menu.
    private static void Rename(GameObject prefab, PieceVariant variant)
    {
        Piece piece = prefab.GetComponent<Piece>();
        string shown = $"{Loc.T(CrystalPieceRules.NameKey)} {CrystalPieceRules.Label(variant.Size, variant.Thickness)}";
        if (piece != null)
        {
            piece.m_name = shown;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CrystalPieceBuilder.Rename: {prefab.name} is shown as {shown}, piece {piece != null}");
        }
    }

    // The icon of the build menu and of the F6 lists: drawn in Unity, in the mod's bundle under the lower-case name.
    private static void Icon(GameObject prefab, PieceVariant variant)
    {
        Piece piece = prefab.GetComponent<Piece>();
        string name = CrystalPieceRules.PrefabName(variant.Size, variant.Thickness).ToLowerInvariant();
        AssetBundle bundle = Plugin.Bundle;
        Sprite icon = bundle != null ? bundle.LoadAsset<Sprite>(name) : null;
        if (piece != null && icon != null)
        {
            piece.m_icon = icon;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CrystalPieceBuilder.Icon: {name} bundle {bundle != null}, sprite {icon != null}, " +
                           $"piece {piece != null}, returns (line 135)");
        }
    }

    // The clone starts with the vanilla requirement (crystal at the workbench); the contribution's recipe replaces it
    // when KydlCore adds the piece, this keeps a consistent value meanwhile.
    private static void Cost(GameObject prefab, PieceVariant variant)
    {
        Piece piece = prefab.GetComponent<Piece>();
        int amount = CrystalPieceRules.Amount(variant.Size, variant.Thickness);
        if (piece != null && piece.m_resources != null && piece.m_resources.Length > 0)
        {
            piece.m_resources[0].m_amount = amount;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CrystalPieceBuilder.Cost: {prefab.name} needs {amount}, returns (line 120)");
        }
    }
}
