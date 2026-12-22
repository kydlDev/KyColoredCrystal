// LookRenderers.cs - puts a crystal look onto the renderers of one piece (colour, opacity, reflection).

using System.Collections.Generic;
using System.Linq;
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

    // Glow and texture are extra materials at the end: the game draws the crystal mesh once more for each of them.
    private static void Layer(Renderer renderer, CrystalLook look)
    {
        Material glow = look.Glows ? PatternMaterials.Glow() : null;
        Material pattern = PatternMaterials.For(look.Pattern);
        var materials = new List<Material>(renderer.sharedMaterials);
        var layers = new List<Material> { glow, pattern };
        layers.RemoveAll(layer => layer == null);
        bool same = materials.FindAll(PatternMaterials.IsLayer).SequenceEqual(layers);
        if (!same)
        {
            materials.RemoveAll(PatternMaterials.IsLayer);
            materials.AddRange(layers);
            renderer.sharedMaterials = materials.ToArray();
        }

        if (glow != null)
        {
            Tint(renderer, materials.IndexOf(glow), (look.Red, look.Green, look.Blue));
        }

        if (pattern != null)
        {
            Tint(renderer, materials.IndexOf(pattern), PatternRules.Colour(look));
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookRenderers.Layer: {look.Pattern}, glow {look.Glows}, changed={!same}, " +
                           $"{materials.Count} material(s)");
        }
    }

    private static void Tint(Renderer renderer, int slot, (float Red, float Green, float Blue) colour)
    {
        Block.Clear();
        Block.SetColor(ColorId, new Color(colour.Red, colour.Green, colour.Blue, 1f));
        renderer.SetPropertyBlock(Block, slot);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookRenderers.Tint: slot {slot} {colour}");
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
