// BrushLook.cs - gives the brush item its own model: the mesh and the colour atlas from the mod's AssetBundle.
// kydl:read-only-observer - it only edits the brush prefab clone's own mesh and material, no creature is touched.

using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Domain;
using KydlCore.Common;
using UnityEngine;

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
    private const float IconTilt = 45f;
    private const int IconSize = 128;
    private const float IconDistance = 1.15f;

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
                filter.sharedMesh = Fitted(mesh, filter.sharedMesh);
                SetMaterial(prefab, atlas);
                applied = true;
                note = "model and atlas applied";
            }
            else if (bundle != null)
            {
                note = $"bundle lacks parts: mesh={mesh != null} atlas={atlas != null} filter={filter != null}";
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.Apply: {note}, returns {applied} (line 53)");
        }

        return applied;
    }

    /// KydlCore's KyIcons draws the brush model into the item's own inventory icon (the placeholder had the Club's).
    /// Expected outcome: true when the item now has its own icon (the sprite is named "KY_Brush_icon").
    internal static bool SetIcon(ItemDrop drop)
    {
        bool done = false;
        if (drop != null)
        {
            var request = new KyIconRequest(drop.gameObject)
            {
                Rotation = Quaternion.Euler(0f, 0f, IconTilt), Width = IconSize, Height = IconSize,
                DistanceMultiplier = IconDistance
            };
            Sprite icon = KyIcons.Render(request);
            if (icon != null)
            {
                drop.m_itemData.m_shared.m_icons = new[] { icon };
                done = true;
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.SetIcon: returns {done} (line 74)");
        }

        return done;
    }

    // The mesh sits as a sub-asset of the FBX; the bundle can hold it under the file name or the mesh name.
    private static Mesh FindMesh(AssetBundle bundle)
    {
        Mesh mesh = bundle.LoadAsset<Mesh>(MeshAsset);
        if (mesh == null)
        {
            foreach (Mesh candidate in bundle.LoadAllAssets<Mesh>())
            {
                mesh = candidate;
                break;
            }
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
            Bounds pb = placeholder.bounds;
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

            var turn = Quaternion.FromToRotation(Vector3.forward, headAxis * (headSign == 0f ? 1f : headSign));
            Vector3[] vertices = fitted.vertices;
            Vector3[] normals = fitted.normals;
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = turn * vertices[i];
                if (i < normals.Length)
                {
                    normals[i] = turn * normals[i];
                }
            }

            fitted.vertices = vertices;
            fitted.normals = normals;
            fitted.RecalculateBounds();
            if (RuleLog.IsOn())
            {
                ModLog.Verbose($"BrushLook.Fitted: placeholder bounds {pb.center}/{pb.size}, head axis {headAxis} " +
                               $"sign {headSign}, brush bounds now {fitted.bounds.center}/{fitted.bounds.size}");
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.Fitted: mesh {fitted.name} with {fitted.vertexCount} vertices, returns " +
                           "(line 120)");
        }

        return fitted;
    }

    // One copy of the placeholder's material with the atlas as colour; every renderer uses it. Maps of the club are
    // dropped so the brush does not look like wood.
    private static void SetMaterial(GameObject prefab, Texture2D atlas)
    {
        Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
        Material material = null;
        foreach (Renderer renderer in renderers)
        {
            if (material == null && renderer.sharedMaterial != null)
            {
                material = new Material(renderer.sharedMaterial) { name = "ky_brush" };
                material.mainTexture = WoodHandle(atlas);
                material.color = Color.white;
                ClearTexture(material, "_BumpMap");
                ClearTexture(material, "_MetallicGlossMap");
                ClearTexture(material, "_EmissionMap");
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

    // The atlas's top half is the handle and was pale cream. A readable copy gets a dark brown wood grain there (the
    // rest, leather and metal, stays as drawn). The grain is the old stripes plus a wavy streak pattern.
    private static Texture2D WoodHandle(Texture2D atlas)
    {
        int width = atlas.width;
        int height = atlas.height;
        var target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(atlas, target);
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        var copy = new Texture2D(width, height, TextureFormat.RGBA32, true) { name = "ky_brush_wood" };
        copy.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(target);
        Color32[] pixels = copy.GetPixels32();
        for (int y = height / 2; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color32 old = pixels[y * width + x];
                float light = Mathf.Clamp01(((old.r + old.g + old.b) / 765f - 0.7f) / 0.25f);
                float streak = 0.5f + 0.5f * Mathf.Sin(x * 0.7f + Mathf.PerlinNoise(x * 0.05f, y * 0.02f) * 6f);
                (float red, float green, float blue) = BrushRules.WoodColour(0.55f * light + 0.45f * streak);
                pixels[y * width + x] = new Color(red, green, blue, 1f);
            }
        }

        copy.SetPixels32(pixels);
        copy.Apply(true);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushLook.WoodHandle: {width}x{height} atlas, top half made wood, returns (line 190)");
        }

        return copy;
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
}
