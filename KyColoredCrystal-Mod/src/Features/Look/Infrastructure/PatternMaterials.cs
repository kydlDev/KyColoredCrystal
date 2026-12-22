// PatternMaterials.cs - one shared material per crystal texture, made from the shader in the mod's AssetBundle.

using System.Linq;
using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Look.Infrastructure;

/// <summary>
///     Every piece with the same texture shares one material; the colour comes from the piece's property block. The
///     movement is in the shader, so no piece is touched per frame. Without the shader pieces show plain crystal.
/// </summary>
internal static class PatternMaterials
{
    private const string ShaderName = "KyColoredCrystal/Pattern";
    private const string GlowShader = "KyColoredCrystal/Glow";
    private const string LayerPrefix = "KCC_";
    private const string NamePrefix = LayerPrefix + "Pattern_";
    private const string GlowName = LayerPrefix + "Glow";
    private static readonly int PatternId = Shader.PropertyToID("_Pattern");
    private static readonly Material[] Made = new Material[PatternRules.Last + 1];
    private static Material _glow;

    /// Expected outcome: the one glow material every glowing piece shares; null when its shader cannot be used.
    internal static Material Glow()
    {
        if (_glow == null)
        {
            _glow = Make(GlowShader, GlowName);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PatternMaterials.Glow: returns {RuleLog.Shown(_glow)}");
        }

        return _glow;
    }

    /// Expected outcome: true for any layer this mod draws over the crystal (texture or glow).
    internal static bool IsLayer(Material material)
    {
        bool layer = material != null && material.name.StartsWith(LayerPrefix);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PatternMaterials.IsLayer: returns {layer}");
        }

        return layer;
    }

    /// Expected outcome: the material of the texture; null for None and when the shader cannot be used.
    internal static Material For(CrystalPattern pattern)
    {
        int index = (int)pattern;
        if (pattern != CrystalPattern.None && Made[index] == null)
        {
            Made[index] = Make(ShaderName, NamePrefix + pattern);
            if (Made[index] != null)
            {
                Made[index].SetFloat(PatternId, index - 1);
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PatternMaterials.For({pattern}): returns {RuleLog.Shown(Made[index])}");
        }

        return Made[index];
    }

    /// Expected outcome: true for a texture layer of this mod.
    internal static bool IsPattern(Material material)
    {
        bool pattern = material != null && material.name.StartsWith(NamePrefix);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PatternMaterials.IsPattern: returns {pattern}");
        }

        return pattern;
    }

    private static Material Make(string shaderName, string name)
    {
        Shader shader = Plugin.Bundle == null
            ? null
            : Plugin.Bundle.LoadAllAssets<Shader>().FirstOrDefault(found => found.name == shaderName);
        Material material = null;
        if (shader != null && shader.isSupported)
        {
            material = new Material(shader) { name = name, enableInstancing = true };
        }
        else
        {
            ModLog.Warn($"PatternMaterials.Make: no usable shader for {name} (found {shader != null}), " +
                        "plain crystal is shown");
        }

        ModLog.Verbose($"PatternMaterials.Make({name}): returns {RuleLog.Shown(material)}");
        return material;
    }
}
