// LookRenderers.cs - puts a crystal look onto the renderers of one piece (colour, opacity, reflection).

using System.Collections.Generic;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Look.Infrastructure;

/// <summary>
///     Writes a <see cref="CrystalLook" /> into a MaterialPropertyBlock of every crystal material of a piece, so the
///     shared vanilla materials stay as they are (batching and every other piece are untouched). The block is read
///     first and written back, so what the game put into it (rain, wear) survives. Main thread only (Unity objects).
/// </summary>
internal static class LookRenderers
{
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int GlossId = Shader.PropertyToID("_Glossiness");
    private static readonly MaterialPropertyBlock Block = new();

    /// Expected outcome: the number of material slots changed (0 = no crystal material on the piece, nothing happened).
    internal static int Apply(GameObject root, CrystalLook look)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookRenderers.Apply(root={RuleLog.Shown(root)}, look={CrystalLookRules.Text(look)})");
        }

        int changed = 0;
        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            changed += ApplyToRenderer(renderer, look);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookRenderers.Apply: returns {changed} (line 41)");
        }

        return changed;
    }

    // The texture is one more material at the end: the game draws the crystal mesh a second time with it.
    private static void Layer(Renderer renderer, CrystalLook look)
    {
        Material wanted = PatternMaterials.For(look.Pattern);
        var materials = new List<Material>(renderer.sharedMaterials);
        bool same = materials.FindAll(PatternMaterials.IsPattern).Count == (wanted != null ? 1 : 0) &&
                    (wanted == null || materials[materials.Count - 1] == wanted);
        if (!same)
        {
            materials.RemoveAll(PatternMaterials.IsPattern);
            if (wanted != null)
            {
                materials.Add(wanted);
            }

            renderer.sharedMaterials = materials.ToArray();
        }

        if (wanted != null)
        {
            (float red, float green, float blue) = PatternRules.Colour(look);
            Block.Clear();
            Block.SetColor(ColorId, new Color(red, green, blue, 1f));
            renderer.SetPropertyBlock(Block, materials.Count - 1);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookRenderers.Layer: {look.Pattern}, changed={!same}, {materials.Count} material(s)");
        }
    }

    private static int ApplyToRenderer(Renderer renderer, CrystalLook look)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookRenderers.ApplyToRenderer(renderer={RuleLog.Shown(renderer)})");
        }

        int changed = 0;
        Material[] materials = renderer.sharedMaterials;
        Material wanted = CrystalMaterials.For(CrystalLookRules.IsSolid(look));
        for (int slot = 0; slot < materials.Length; slot++)
        {
            string name = null;
            if (materials[slot] != null)
            {
                name = materials[slot].name;
            }

            MaterialRole role = CrystalLookRules.RoleOf(name);
            if (role == MaterialRole.None)
            {
                continue;
            }

            // near and far mesh get the same material, so zooming away does not change a painted piece
            if (wanted != null && materials[slot] != wanted)
            {
                materials[slot] = wanted;
                renderer.sharedMaterials = materials;
            }

            renderer.GetPropertyBlock(Block, slot);
            Block.SetFloat(GlossId, look.Reflection);
            Block.SetColor(ColorId, new Color(look.Red, look.Green, look.Blue, look.Opacity));
            renderer.SetPropertyBlock(Block, slot);
            changed++;
        }

        if (changed > 0)
        {
            Layer(renderer, look);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookRenderers.ApplyToRenderer: returns {changed} (line 77)");
        }

        return changed;
    }
}
