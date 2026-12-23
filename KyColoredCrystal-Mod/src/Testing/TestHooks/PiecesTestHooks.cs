// PiecesTestHooks.cs - the DrakesTestLab hooks of the own crystal walls: are they in the game, how big are they, do
// the walls carry weight.

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Features.Pieces.Domain;
using KyColoredCrystal.Features.Pieces.Infrastructure;
using KydlCore.Common;
using KydlCore.Features.Items.Contracts;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KyColoredCrystal.Testing.TestHooks;

/// <summary>
///     Hooks that read the game's own state for the pieces: the prefabs in the ZNetScene, the hammer's table and the
///     structure settings. Reads only; a hook that cannot answer says why in its text.
/// </summary>
internal static class PiecesTestHooks
{
    private const float StackAhead = 6f;
    private const float StackSink = 0.1f;

    private const int BoxCorners = 8;

    /// "walls N of M, in hammer H": how many own walls the game knows, and how many the hammer lists.
    [TestHook("KyColoredCrystal.pieces.count")]
    private static string Count()
    {
        int known = 0;
        int inHammer = 0;
        IReadOnlyList<PieceVariant> all = CrystalPieceRules.All();
        PieceTable table = Hammer();
        foreach (PieceVariant variant in all)
        {
            string name = CrystalPieceRules.PrefabName(variant.Size, variant.Thickness);
            GameObject prefab = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(name) : null;
            known += prefab != null ? 1 : 0;
            inHammer += table != null && prefab != null && table.m_pieces.Contains(prefab) ? 1 : 0;
        }

        string answer = $"walls {known} of {all.Count}, in hammer {inHammer}";
        ModLog.Verbose($"PiecesTestHooks.Count: {answer}, returns (line 30)");
        return answer;
    }

    /// "category N of M, registry R": own walls whose piece is in the KY-Items build category, and entries in
    /// KydlCore's registry (the list behind the hub's KY-Items tab).
    [TestHook("KyColoredCrystal.pieces.registry")]
    private static string Registry()
    {
        int inCategory = 0;
        int inRegistry = 0;
        IReadOnlyList<PieceVariant> all = CrystalPieceRules.All();
        foreach (PieceVariant variant in all)
        {
            string name = CrystalPieceRules.PrefabName(variant.Size, variant.Thickness);
            GameObject prefab = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(name) : null;
            Piece piece = prefab != null ? prefab.GetComponent<Piece>() : null;
            inCategory += piece != null && KyItems.Category.HasValue && piece.m_category == KyItems.Category.Value
                ? 1
                : 0;
            inRegistry += KyItems.Find(name) != null ? 1 : 0;
        }

        string answer = $"category {inCategory} of {all.Count}, registry {inRegistry}";
        ModLog.Verbose($"PiecesTestHooks.Registry: {answer}, returns (line 40)");
        return answer;
    }

    /// "icons N of M": own walls whose build-menu icon is the sprite drawn in Unity (named like the prefab).
    [TestHook("KyColoredCrystal.pieces.icons")]
    private static string Icons()
    {
        int own = 0;
        IReadOnlyList<PieceVariant> all = CrystalPieceRules.All();
        foreach (PieceVariant variant in all)
        {
            string name = CrystalPieceRules.PrefabName(variant.Size, variant.Thickness);
            GameObject prefab = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(name) : null;
            Piece piece = prefab != null ? prefab.GetComponent<Piece>() : null;
            own += piece != null && piece.m_icon != null && piece.m_icon.name == name.ToLowerInvariant() ? 1 : 0;
        }

        string answer = $"icons {own} of {all.Count}";
        ModLog.Verbose($"PiecesTestHooks.Icons: {answer}, returns (line 60)");
        return answer;
    }

    /// Builds a piece in front of the player like the hammer does, breaks it and counts what falls out: "stored
    /// Crystal:8, dropped 8". paid = building costs materials, freeLater = free building is on when it breaks.
    [TestHook("KyColoredCrystal.pieces.refund")]
    private static string Refund(string prefab, bool paid, bool freeLater)
    {
        Player player = Player.m_localPlayer;
        FieldInfo noCost = AccessTools.Field(typeof(Player), "m_noPlacementCost");
        bool before = player.NoCostCheat();
        Vector3 spot = player.transform.position + player.transform.forward * StackAhead + Vector3.up;
        noCost.SetValue(player, !paid);
        player.PlacePiece(Prefab(prefab).GetComponent<Piece>(), spot, Quaternion.identity, false);
        Piece built = Object.FindObjectsByType<Piece>(FindObjectsSortMode.None).First(piece =>
            piece.name.StartsWith(prefab) && Vector3.Distance(piece.transform.position, spot) < 0.1f);
        string stored = built.GetComponent<ZNetView>().GetZDO().GetString(PaidCost.Key);
        noCost.SetValue(player, freeLater);
        SetFreeKey(freeLater);
        built.DropResources();
        SetFreeKey(false);
        noCost.SetValue(player, before);
        var fallen = Object.FindObjectsByType<ItemDrop>(FindObjectsSortMode.None)
            .Where(item => Vector3.Distance(item.transform.position, spot) < StackAhead / 2f).ToList();
        int dropped = fallen.Sum(item => item.m_itemData.m_stack);
        fallen.ForEach(item => ZNetScene.instance.Destroy(item.gameObject));
        ZNetScene.instance.Destroy(built.gameObject);
        string answer = $"stored {stored}, dropped {dropped}";
        ModLog.Verbose($"PiecesTestHooks.Refund({prefab}, paid={paid}, freeLater={freeLater}): {answer}");
        return answer;
    }

    private static void SetFreeKey(bool on)
    {
        if (on)
        {
            ZoneSystem.instance.SetGlobalKey(GlobalKeys.NoBuildCost);
        }
        else
        {
            ZoneSystem.instance.RemoveGlobalKey(GlobalKeys.NoBuildCost);
        }

        ModLog.Verbose($"PiecesTestHooks.SetFreeKey: {on}");
    }

    /// Builds a tower of count copies on the ground, side metres to the right; the game then decides what stands.
    [TestHook("KyColoredCrystal.pieces.tower")]
    private static string Tower(string prefab, int count, float height, float side)
    {
        Transform player = Player.m_localPlayer.transform;
        Vector3 spot = player.position + player.forward * StackAhead + player.right * side;
        ZoneSystem.instance.GetGroundHeight(spot, out float ground);
        for (int i = 0; i < count; i++)
        {
            Vector3 place = new(spot.x, ground - StackSink + i * height, spot.z);
            Object.Instantiate(Prefab(prefab), place, player.rotation).GetComponent<WearNTear>().OnPlaced();
        }

        string answer = $"built {count}";
        ModLog.Verbose($"PiecesTestHooks.Tower({prefab}): {answer} at {spot}");
        return answer;
    }

    /// Removes every crystal piece around the player (after a relog the lab no longer knows the ones it made).
    [TestHook("KyColoredCrystal.pieces.clear")]
    private static string Clear()
    {
        var pieces = Object.FindObjectsByType<Piece>(FindObjectsSortMode.None)
            .Where(piece => CrystalLookRules.AppliesTo(piece.name)).ToList();
        pieces.ForEach(piece => piece.GetComponent<ZNetView>().ClaimOwnership());
        pieces.ForEach(piece => ZNetScene.instance.Destroy(piece.gameObject));
        string answer = $"cleared {pieces.Count}";
        ModLog.Verbose($"PiecesTestHooks.Clear: {answer}");
        return answer;
    }

    /// How many copies of a piece stand around the player.
    [TestHook("KyColoredCrystal.pieces.standing")]
    private static int Standing(string prefab)
    {
        int standing = Object.FindObjectsByType<WearNTear>(FindObjectsSortMode.None)
            .Count(wear => wear.name == $"{prefab}(Clone)");
        ModLog.Verbose($"PiecesTestHooks.Standing({prefab}): returns {standing}");
        return standing;
    }

    /// "N shown, M hidden": how many arch fillers the hammer's build menu offers (Enable Arch Fillers).
    [TestHook("KyColoredCrystal.pieces.archesInHammer")]
    private static string ArchesInHammer()
    {
        var pieces = ArchFillerRules.Specs()
            .SelectMany(spec => ArchFillerRules.Thicknesses.Select(t => Prefab(ArchFillerRules.PrefabName(spec.Id, t))))
            .Where(prefab => prefab != null).Select(prefab => prefab.GetComponent<Piece>()).ToList();
        int shown = pieces.Count(piece => piece.m_enabled);
        string answer = $"{shown} shown, {pieces.Count - shown} hidden";
        ModLog.Verbose($"PiecesTestHooks.ArchesInHammer: {answer}");
        return answer;
    }

    /// "arches N of M, hammer H, registry R, icons I, mesh W x H x D, support S": the arch fillers in the game, the
    /// hammer, KydlCore's registry, with their Unity icon, the glass mesh size of the full one (two decimals) and the
    /// structure settings (material/supports) of that one.
    [TestHook("KyColoredCrystal.pieces.arches")]
    private static string Arches()
    {
        int known = 0;
        int inHammer = 0;
        int inRegistry = 0;
        int icons = 0;
        int total = 0;
        string mesh = "no mesh";
        string support = "none";
        PieceTable table = Hammer();
        foreach (ArchSpec spec in ArchFillerRules.Specs())
        {
            foreach (int thickness in ArchFillerRules.Thicknesses)
            {
                total++;
                string name = ArchFillerRules.PrefabName(spec.Id, thickness);
                GameObject prefab = Prefab(name);
                known += Count(prefab != null);
                inHammer += Count(table != null && prefab != null && table.m_pieces.Contains(prefab));
                inRegistry += Count(KyItems.Find(name) != null);
                icons += Count(HasIcon(prefab, name));
                mesh = IsReference(spec, thickness, prefab) ? MeshSize(prefab) : mesh;
                support = IsReference(spec, thickness, prefab) ? Structure(name) : support;
            }
        }

        string answer = $"arches {known} of {total}, hammer {inHammer}, registry {inRegistry}, icons {icons}, " +
                        $"{mesh}, support {support}";
        ModLog.Verbose($"PiecesTestHooks.Arches: {answer}, returns (line 80)");
        return answer;
    }

    private static GameObject Prefab(string name)
    {
        GameObject prefab = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(name) : null;
        ModLog.Verbose($"PiecesTestHooks.Prefab: {name} found {prefab != null}, returns (line 1)");
        return prefab;
    }

    private static int Count(bool condition)
    {
        int count = condition ? 1 : 0;
        ModLog.Verbose($"PiecesTestHooks.Count: {condition}, returns {count} (line 2)");
        return count;
    }

    private static bool HasIcon(GameObject prefab, string name)
    {
        Piece piece = prefab != null ? prefab.GetComponent<Piece>() : null;
        bool has = piece != null && piece.m_icon != null && piece.m_icon.name == name.ToLowerInvariant();
        ModLog.Verbose($"PiecesTestHooks.HasIcon: {name} {has}, returns (line 3)");
        return has;
    }

    // The Grausten wall arch at full thickness is the one whose mesh and structure the test reads.
    private static bool IsReference(ArchSpec spec, int thickness, GameObject prefab)
    {
        bool reference = spec.Id == "grausten_wall" && thickness == ArchFillerRules.Thicknesses[0] && prefab != null;
        ModLog.Verbose($"PiecesTestHooks.IsReference: {spec.Id} {thickness}% {reference}, returns (line 4)");
        return reference;
    }

    private static string MeshSize(GameObject prefab)
    {
        MeshFilter filter = prefab.GetComponentInChildren<MeshFilter>(true);
        Transform glass = prefab.transform.Find("New/High");
        Mesh mesh = filter != null ? filter.sharedMesh : null;
        if (glass != null)
        {
            mesh = glass.GetComponent<MeshFilter>().sharedMesh;
        }

        string text = mesh != null
            ? $"mesh {mesh.bounds.size.x:0.00} x {mesh.bounds.size.y:0.00} x {mesh.bounds.size.z:0.00}"
            : "no mesh";
        ModLog.Verbose($"PiecesTestHooks.MeshSize: {prefab.name} {text}, returns (line 100)");
        return text;
    }

    /// "size X x Y x Z": the box of the prefab's colliders in metres (two decimals), for a wall name.
    [TestHook("KyColoredCrystal.pieces.size")]
    private static string Size(string name)
    {
        GameObject prefab = ZNetScene.instance != null && !string.IsNullOrEmpty(name)
            ? ZNetScene.instance.GetPrefab(name)
            : null;
        string answer = "no prefab";
        if (prefab != null)
        {
            BoxCollider[] boxes = prefab.GetComponentsInChildren<BoxCollider>(true);
            if (boxes.Length > 0)
            {
                Bounds box = BoxBounds(boxes[0]);
                foreach (BoxCollider collider in boxes.Skip(1))
                {
                    box.Encapsulate(BoxBounds(collider));
                }

                answer = $"size {box.size.x:0.00} x {box.size.y:0.00} x {box.size.z:0.00}";
            }
        }

        ModLog.Verbose($"PiecesTestHooks.Size: {name} {answer}, returns (line 56)");
        return answer;
    }

    /// The collider's box in prefab space: a prefab is not in the scene, so Collider.bounds would be empty.
    private static Bounds BoxBounds(BoxCollider collider)
    {
        Vector3 half = collider.size * 0.5f;
        Bounds box = new(collider.transform.TransformPoint(collider.center), Vector3.zero);
        for (int corner = 0; corner < BoxCorners; corner++)
        {
            Vector3 offset = new(
                (corner & 1) == 0 ? -half.x : half.x,
                (corner & 2) == 0 ? -half.y : half.y,
                (corner & 4) == 0 ? -half.z : half.z);
            box.Encapsulate(collider.transform.TransformPoint(collider.center + offset));
        }

        ModLog.Verbose($"PiecesTestHooks.BoxBounds: {collider.name} size {box.size}, returns (line 80)");
        return box;
    }

    /// "vanilla M/S, own M/S" with the material type and the supports switch of the vanilla wall and of a 2 x 2 wall.
    [TestHook("KyColoredCrystal.pieces.support")]
    private static string Support()
    {
        string vanilla = Structure(CrystalPieceRules.VanillaName);
        string own = Structure(CrystalPieceRules.PrefabName(2f, 100));
        string answer = $"vanilla {vanilla}, own {own}";
        ModLog.Verbose($"PiecesTestHooks.Support: {answer}, returns (line 66)");
        return answer;
    }

    private static string Structure(string name)
    {
        GameObject prefab = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(name) : null;
        WearNTear wear = prefab != null ? prefab.GetComponent<WearNTear>() : null;
        string text = wear != null ? $"{wear.m_materialType}/{wear.m_supports}" : "none";
        ModLog.Verbose($"PiecesTestHooks.Structure: {name} {text}, returns (line 75)");
        return text;
    }

    private static PieceTable Hammer()
    {
        GameObject hammer = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab("Hammer") : null;
        ItemDrop drop = hammer != null ? hammer.GetComponent<ItemDrop>() : null;
        PieceTable table = drop != null ? drop.m_itemData.m_shared.m_buildPieces : null;
        ModLog.Verbose($"PiecesTestHooks.Hammer: table {table != null}, returns (line 85)");
        return table;
    }
}
