// ArchFillerBuilder.cs - makes one crystal arch filler: the vanilla crystal wall with its glass mesh replaced by the
// extruded outline of an arch opening. kydl:read-only-observer - it only edits the clone it just made; no creature or
// vanilla prefab is touched.

using System;
using System.Collections.Generic;
using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Pieces.Domain;
using KydlCore.Common;
using KydlCore.Features.Items.Contracts;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KyColoredCrystal.Features.Pieces.Infrastructure;

/// <summary>
///     A filler is a clone of the vanilla wall (so it keeps the glass material, the piece and the structure components)
///     with a new glass mesh: the opening's outline of one vanilla arch piece, extruded to the arch's thickness times
///     the variant's percentage. The four snap points move to the arch's snap points, so the filler snaps where the
///     arch does. The collider is the mesh itself.
/// </summary>
internal static class ArchFillerBuilder
{
    private const int Pair = ArchFillerRules.Pair;
    private const int Corners = ArchFillerRules.Corners;
    private const int Last = 2; // third corner of a triangle, z of a snap point
    private const string Holder = "New";
    private static readonly string[] MeshNodes = { "High", "Low" };

    /// Expected outcome: the prefab of the filler, or null when the vanilla wall is not available.
    internal static GameObject Build(ArchSpec spec, int thickness)
    {
        string name = ArchFillerRules.PrefabName(spec.Id, thickness);
        GameObject prefab = KyPrefabs.Clone(name, CrystalPieceRules.VanillaName);
        if (prefab != null)
        {
            Mesh mesh = Extrude(spec, thickness);
            mesh.name = name;
            ReplaceGlass(prefab.transform, mesh);
            MoveSnapPoints(prefab.transform, spec.SnapPoints);
            HideSnow(prefab.transform);
            Name(prefab, spec, thickness);
            Icon(prefab, name);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ArchFillerBuilder.Build: {name} returns {(prefab != null ? "a prefab" : "null")} " +
                           "(line 45)");
        }

        return prefab;
    }

    /// Expected outcome: the contribution that adds the filler to the hammer's KY-Items tab with its recipe.
    internal static KyContribution Contribution(GameObject prefab, ArchSpec spec, int thickness)
    {
        int amount = ArchFillerRules.Amount(ArchFillerRules.Area(spec.Outline), thickness);
        var contribution = new KyContribution
        {
            Id = ArchFillerRules.ItemId(spec.Id, thickness),
            ModGuid = Plugin.ModGuid,
            Kind = KyKind.Piece,
            Prefab = prefab,
            Recipe = new KyRecipe
            {
                Amount = 1,
                CraftingStation = CrystalPieceRules.Station,
                Resources = new[] { new KyResource(CrystalPieceRules.Crystal, amount) }
            },
            RegisterInGame = true
        };
        Piece piece = prefab.GetComponent<Piece>();
        if (piece != null && piece.m_resources != null && piece.m_resources.Length > 0)
        {
            piece.m_resources[0].m_amount = amount;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ArchFillerBuilder.Contribution: {contribution.Id} needs {amount}, returns (line 80)");
        }

        return contribution;
    }

    /// Expected outcome: a mesh of the outline extruded along z (front, back and side faces, flat normals).
    internal static Mesh Extrude(ArchSpec spec, int thickness)
    {
        float half = spec.HalfDepth * thickness / 100f;
        float[] p = spec.Outline;
        int count = p.Length / Pair;
        int[] cap = ArchFillerRules.Triangulate(p);
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int i = 0; i < count; i++)
        {
            vertices.Add(new Vector3(p[i * Pair], p[i * Pair + 1], -half)); // front cap
        }

        for (int i = 0; i < count; i++)
        {
            vertices.Add(new Vector3(p[i * Pair], p[i * Pair + 1], half)); // back cap
        }

        for (int t = 0; t < cap.Length; t += Corners)
        {
            // Unity draws clockwise triangles: the front cap (facing -z) is reversed, the back cap is not
            triangles.Add(cap[t]);
            triangles.Add(cap[t + Last]);
            triangles.Add(cap[t + 1]);
            triangles.Add(count + cap[t]);
            triangles.Add(count + cap[t + 1]);
            triangles.Add(count + cap[t + Last]);
        }

        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;
            int at = vertices.Count;
            vertices.Add(vertices[i]);
            vertices.Add(vertices[next]);
            vertices.Add(vertices[count + next]);
            vertices.Add(vertices[count + i]);
            triangles.AddRange(new[] { at, at + 1, at + Last, at, at + Last, at + Corners });
        }

        var mesh = new Mesh { vertices = vertices.ToArray(), triangles = triangles.ToArray() };
        var uv = new Vector2[vertices.Count];
        for (int i = 0; i < uv.Length; i++)
        {
            uv[i] = new Vector2(vertices[i].x, vertices[i].y);
        }

        mesh.uv = uv;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ArchFillerBuilder.Extrude: {spec.Id} {thickness}% has {mesh.vertexCount} vertices, " +
                           $"{cap.Length / Corners} cap triangle(s), returns (line 131)");
        }

        return mesh;
    }

    // The glass nodes under "New" (High with the collider, Low) take the new mesh at scale 1; the box collider of High
    // gives way to a mesh collider of the same shape.
    private static void ReplaceGlass(Transform root, Mesh mesh)
    {
        Transform holder = root.Find(Holder);
        int nodes = 0;
        if (holder != null)
        {
            holder.localPosition = Vector3.zero;
            foreach (string node in MeshNodes)
            {
                Transform glass = holder.Find(node);
                if (glass == null)
                {
                    continue;
                }

                glass.localScale = Vector3.one;
                glass.GetComponent<MeshFilter>().sharedMesh = mesh;
                nodes++;
                BoxCollider box = glass.GetComponent<BoxCollider>();
                if (box != null)
                {
                    Object.DestroyImmediate(box);
                    glass.gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
                }
            }

            LODGroup group = holder.GetComponent<LODGroup>();
            if (group != null)
            {
                group.RecalculateBounds();
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ArchFillerBuilder.ReplaceGlass: {nodes} glass node(s) of {root.name} got the mesh, " +
                           "returns (line 160)");
        }
    }

    // The vanilla wall has four snap points; the filler gets one per snap point of the arch (extra ones are copies, so
    // they keep the snap tag), the unused ones are switched off.
    private static void MoveSnapPoints(Transform root, float[] points)
    {
        var existing = new List<Transform>();
        foreach (Transform child in root)
        {
            if (child.name.StartsWith("$hud_snappoint", StringComparison.Ordinal))
            {
                existing.Add(child);
            }
        }

        int wanted = points.Length / Corners;
        for (int i = 0; i < wanted; i++)
        {
            Transform point = i < existing.Count ? existing[i] : Object.Instantiate(existing[0], root);
            point.gameObject.SetActive(true);
            point.localPosition = new Vector3(points[i * Corners], points[i * Corners + 1], points[i * Corners + Last]);
        }

        for (int i = wanted; i < existing.Count; i++)
        {
            existing[i].gameObject.SetActive(false);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ArchFillerBuilder.MoveSnapPoints: {wanted} snap point(s) of {root.name} placed, returns " +
                           "(line 181)");
        }
    }

    // The snow beam of the vanilla wall sits on a 1 m wall; it would float over the filler.
    private static void HideSnow(Transform root)
    {
        Transform beam = root.Find("beam_1m_snow");
        if (beam != null)
        {
            beam.gameObject.SetActive(false);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ArchFillerBuilder.HideSnow: {root.name} beam {beam != null}, returns (line 196)");
        }
    }

    private static void Name(GameObject prefab, ArchSpec spec, int thickness)
    {
        Piece piece = prefab.GetComponent<Piece>();
        string shown = $"{Loc.T(ArchFillerRules.NameKey)} {ArchFillerRules.Label(spec, thickness)}";
        if (piece != null)
        {
            piece.m_name = shown;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ArchFillerBuilder.Name: {prefab.name} is shown as {shown}, piece {piece != null}");
        }
    }

    // The icon is drawn in Unity (the same render script as the walls), in the bundle under the lower-case name.
    private static void Icon(GameObject prefab, string name)
    {
        Piece piece = prefab.GetComponent<Piece>();
        string asset = name.ToLowerInvariant();
        AssetBundle bundle = Plugin.Bundle;
        Sprite icon = bundle != null ? bundle.LoadAsset<Sprite>(asset) : null;
        if (piece != null && icon != null)
        {
            piece.m_icon = icon;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ArchFillerBuilder.Icon: {asset} bundle {bundle != null}, sprite {icon != null}, " +
                           "returns (line 228)");
        }
    }
}
