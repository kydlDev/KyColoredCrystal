// BrushLook.cs - gives the brush item its own model: the mesh and the colour atlas from the mod's AssetBundle.
// kydl:read-only-observer - it only edits the brush prefab clone's own mesh and material, no creature is touched.

using System;
using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KydlCore.Common;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KyColoredCrystal.Features.Brush.Infrastructure;

/// <summary>
///     Replaces the placeholder (the Club clone) look of the brush with the Blender model. The bundle holds the mesh
///     (KyBrush) and one atlas texture; the clone keeps the game's own material (so the game's shader and lighting are
///     used) and only gets the atlas as its main texture. The mesh is turned so that its long axis and bristle end
///     match the placeholder's head end, because the hand attach point is made for that mesh.
/// </summary>
internal static class BrushLook
{
    private const string MeshAsset = "KyBrush";
    private const string AtlasAsset = "ky_brush_atlas";
    private const string IconAsset = "ky_brush_icon";

    // How shiny the brush is: nearly dull.
    private const float Dullness = 0.1f;
    private static Mesh _handMesh;
    private static Vector3[] _handVertices;
    private static Vector3[] _handNormals;

    /// Applies the model to the prefab. Expected outcome: true when the model was applied, false when the bundle has
    /// none (the placeholder look stays, which is a normal state while Unity has built no bundle).
    internal static bool Apply(GameObject prefab)
    {
        bool applied = false;
        string note = "no prefab";
        if (prefab != null)
        {
            note = "no bundle";
            AssetBundle bundle = Plugin.Bundle;
            Mesh mesh = bundle != null ? FindMesh(bundle) : null;
            Texture2D atlas = bundle != null ? bundle.LoadAsset<Texture2D>(AtlasAsset) : null;
            MeshFilter filter = prefab.GetComponentInChildren<MeshFilter>(true);
            if (mesh != null && atlas != null && filter != null)
            {
                filter.sharedMesh = TrackHandFit(Fitted(mesh, filter.sharedMesh));
                SetMaterial(prefab, atlas);
                applied = true;
                note = "model and atlas applied";
            }
            else if (bundle != null)
            {
                note = $"bundle lacks parts: mesh={mesh != null} atlas={atlas != null} filter={filter != null}";
            }
            else
            {
                note = "no bundle"; // the placeholder look stays
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.Apply: {note}, returns {applied} (line 53)");
        }

        return applied;
    }

    /// The inventory icon is a sprite drawn in Unity (ky_brush_icon, 128 x 128) and shipped in the bundle. Expected
    /// outcome: true when the item now has its own icon, false when the bundle has none (the placeholder icon stays).
    internal static bool SetIcon(ItemDrop drop)
    {
        bool done = false;
        AssetBundle bundle = Plugin.Bundle;
        Sprite icon = bundle != null ? bundle.LoadAsset<Sprite>(IconAsset) : null;
        if (drop != null && icon != null)
        {
            drop.m_itemData.m_shared.m_icons = new[] { icon };
            done = true;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.SetIcon: bundle {bundle != null}, sprite {icon != null}, returns {done} " +
                           "(line 74)");
        }

        return done;
    }

    // The fitted mesh is kept with its fitted vertices; the hand tunables (KydlTools F7) move and turn it live, and the
    // held item shares this mesh, so the change shows at once.
    private static Mesh TrackHandFit(Mesh fitted)
    {
        _handMesh = fitted;
        _handVertices = fitted.vertices;
        _handNormals = fitted.normals;
        foreach (Tunable<float> tunable in HandTunables())
        {
            tunable.SettingChanged -= OnHandChanged;
            tunable.SettingChanged += OnHandChanged;
        }

        ApplyHandFit();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.TrackHandFit: {_handVertices.Length} vertices tracked, returns (line 150)");
        }

        return fitted;
    }

    private static Tunable<float>[] HandTunables()
    {
        Tunable<float>[] all =
        {
            ModSettings.BrushHandX, ModSettings.BrushHandY, ModSettings.BrushHandZ, ModSettings.BrushHandRotX,
            ModSettings.BrushHandRotY, ModSettings.BrushHandRotZ
        };
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.HandTunables: returns {all.Length} values (line 166)");
        }

        return all;
    }

    private static void OnHandChanged(object sender, EventArgs e)
    {
        ApplyHandFit();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.OnHandChanged: sender {sender}, returns (line 175)");
        }
    }

    private static void ApplyHandFit()
    {
        bool applied = _handMesh != null && _handVertices != null;
        if (applied)
        {
            var turn = Quaternion.Euler(ModSettings.BrushHandRotX.Value, ModSettings.BrushHandRotY.Value,
                ModSettings.BrushHandRotZ.Value);
            var shift = new Vector3(ModSettings.BrushHandX.Value, ModSettings.BrushHandY.Value,
                ModSettings.BrushHandZ.Value);
            var vertices = new Vector3[_handVertices.Length];
            var normals = new Vector3[_handNormals.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = turn * _handVertices[i] + shift;
            }

            for (int i = 0; i < normals.Length; i++)
            {
                normals[i] = turn * _handNormals[i];
            }

            _handMesh.vertices = vertices;
            _handMesh.normals = normals;
            _handMesh.RecalculateBounds();
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.ApplyHandFit: returns {applied} (line 200)");
        }
    }

    // The mesh sits as a sub-asset of the FBX; the bundle can hold it under the file name or the mesh name.
    private static Mesh FindMesh(AssetBundle bundle)
    {
        Mesh mesh = bundle.LoadAsset<Mesh>(MeshAsset);
        if (mesh == null)
        {
            Mesh[] all = bundle.LoadAllAssets<Mesh>();
            mesh = all.Length > 0 ? all[0] : null;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.FindMesh: mesh={(mesh != null ? mesh.name : "none")}, returns {mesh != null} " +
                           "(line 76)");
        }

        return mesh;
    }

    // A copy of the brush mesh turned so that its long axis is the placeholder's long axis and its far end is the
    // placeholder's far end (the head). Unity imports the model with the bristles along +Z.
    private static Mesh Fitted(Mesh brush, Mesh placeholder)
    {
        Mesh fitted = Object.Instantiate(brush);
        fitted.name = brush.name;
        if (placeholder != null)
        {
            Turn(fitted, HeadTurn(placeholder.bounds));
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"BrushLook.Fitted: placeholder bounds {placeholder.bounds.center}/" +
                               $"{placeholder.bounds.size}, brush bounds now {fitted.bounds.center}/" +
                               $"{fitted.bounds.size}");
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.Fitted: mesh {fitted.name} with {fitted.vertexCount} vertices, returns " +
                           "(line 120)");
        }

        return fitted;
    }

    // The turn that puts the brush's +Z (bristles) onto the placeholder's long axis, towards its far end.
    private static Quaternion HeadTurn(Bounds pb)
    {
        Vector3 size = pb.size;
        Vector3 headAxis = Vector3.up;
        float headSign = Mathf.Sign(pb.center.y);
        if (size.z > size.y && size.z >= size.x)
        {
            headAxis = Vector3.forward;
            headSign = Mathf.Sign(pb.center.z);
        }
        else if (size.x > size.y && size.x > size.z)
        {
            headAxis = Vector3.right;
            headSign = Mathf.Sign(pb.center.x);
        }
        else
        {
            // longest along y: the head axis stays up
        }

        var turn = Quaternion.FromToRotation(Vector3.forward, headAxis * (headSign == 0f ? 1f : headSign));
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.HeadTurn: head axis {headAxis} sign {headSign}, returns {turn} (line 1)");
        }

        return turn;
    }

    private static void Turn(Mesh mesh, Quaternion turn)
    {
        Vector3[] vertices = mesh.vertices;
        Vector3[] normals = mesh.normals;
        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] = turn * vertices[i];
        }

        for (int i = 0; i < normals.Length; i++)
        {
            normals[i] = turn * normals[i];
        }

        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.RecalculateBounds();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.Turn: {vertices.Length} vertices turned by {turn}, returns (line 2)");
        }
    }

    // One copy of the placeholder's material with the atlas as colour; every renderer uses it. Maps of the club are
    // dropped so the brush does not look like wood.
    private static void SetMaterial(GameObject prefab, Texture2D atlas)
    {
        // only mesh renderers: the club also has particle renderers whose alpha-blended material made it see-through
        MeshRenderer[] renderers = prefab.GetComponentsInChildren<MeshRenderer>(true);
        Material material = null;
        foreach (Renderer renderer in renderers)
        {
            if (material == null && renderer.sharedMaterial != null)
            {
                material = new Material(renderer.sharedMaterial) { name = "ky_brush" };
                material.mainTexture = atlas;
                material.color = Color.white;
                ClearTexture(material, "_BumpMap");
                ClearTexture(material, "_MetallicGlossMap");
                ClearTexture(material, "_EmissionMap");
                Matte(material);
            }

            if (material != null)
            {
                var all = new Material[renderer.sharedMaterials.Length];
                for (int i = 0; i < all.Length; i++)
                {
                    all[i] = material;
                }

                renderer.sharedMaterials = all;
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.SetMaterial: {renderers.Length} renderers, material " +
                           $"{(material != null ? material.shader.name : "none")}, returns (line 155)");
        }
    }

    private static void ClearTexture(Material material, string property)
    {
        bool has = material.HasProperty(property);
        if (has)
        {
            material.SetTexture(property, null);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.ClearTexture: {property} present={has}, returns (line 170)");
        }
    }

    // The club's material is shiny and may glow; the brush is dull dark wood, leather and brass, fully opaque.
    private static void Matte(Material material)
    {
        SetFloat(material, "_Metallic", 0f);
        SetFloat(material, "_Glossiness", Dullness);
        SetFloat(material, "_Smoothness", Dullness);
        SetFloat(material, "_Cutoff", 0f);
        if (material.HasProperty("_EmissionColor"))
        {
            material.SetColor("_EmissionColor", Color.black);
        }

        material.color = Color.white;
        material.renderQueue = -1;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.Matte: shader {material.shader.name} made dull and opaque, returns (line 170)");
        }
    }

    private static void SetFloat(Material material, string property, float value)
    {
        bool has = material.HasProperty(property);
        if (has)
        {
            material.SetFloat(property, value);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.SetFloat: {property} present={has}, returns (line 195)");
        }
    }
}
