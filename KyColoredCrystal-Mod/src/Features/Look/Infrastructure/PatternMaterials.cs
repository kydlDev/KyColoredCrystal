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
    private const string NamePrefix = "KCC_Pattern_";
    private static readonly int PatternId = Shader.PropertyToID("_Pattern");
    private static readonly Material[] Made = new Material[PatternRules.Last + 1];

    /// Expected outcome: the material of the texture; null for None and when the shader cannot be used.
    internal static Material For(CrystalPattern pattern)
    {
        int index = (int)pattern;
        if (pattern != CrystalPattern.None && Made[index] == null)
        {
            Made[index] = Make(pattern);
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

    private static Material Make(CrystalPattern pattern)
    {
        Shader shader = Plugin.Bundle == null
            ? null
            : Plugin.Bundle.LoadAllAssets<Shader>().FirstOrDefault(found => found.name == ShaderName);
        Material material = null;
        if (shader != null && shader.isSupported)
        {
            material = new Material(shader) { name = NamePrefix + pattern, enableInstancing = true };
            material.SetFloat(PatternId, (int)pattern - 1);
        }
        else
        {
            ModLog.Warn($"PatternMaterials.Make: no usable shader for {pattern} (found {shader != null}), " +
                        "plain crystal is shown");
        }

        ModLog.Verbose($"PatternMaterials.Make({pattern}): returns {RuleLog.Shown(material)}");
        return material;
    }
}
