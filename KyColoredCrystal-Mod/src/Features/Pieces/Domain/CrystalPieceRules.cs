// CrystalPieceRules.cs - pure rules of the mod's own crystal walls: which sizes and thicknesses exist, how they are
// named, what they cost, and how the vanilla wall's parts are moved and scaled to make them.

using System;
using System.Collections.Generic;
using System.Globalization;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Pieces.Domain;

/// <summary>
///     One own wall: its edge length in metres (the vanilla wall is 1 x 1) and its thickness in percent of the vanilla
///     thickness (100 = as vanilla).
/// </summary>
internal readonly struct PieceVariant : IEquatable<PieceVariant>
{
    internal PieceVariant(float size, int thickness)
    {
        Size = size;
        Thickness = thickness;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PieceVariant: size {size}, thickness {thickness}, returns (line 22)");
        }
    }

    internal float Size { get; }

    internal int Thickness { get; }

    public bool Equals(PieceVariant other)
    {
        bool same = Size.CompareTo(other.Size) == 0 && Thickness == other.Thickness;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PieceVariant.Equals: returns {same} (line 1)");
        }

        return same;
    }

    public override bool Equals(object obj)
    {
        bool same = obj is PieceVariant other && Equals(other);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PieceVariant.Equals(object): returns {same} (line 2)");
        }

        return same;
    }

    public override int GetHashCode()
    {
        int hash = Size.GetHashCode() ^ Thickness.GetHashCode();
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PieceVariant.GetHashCode: returns {hash} (line 3)");
        }

        return hash;
    }
}

/// <summary>
///     Pure rules of the own crystal walls (no Unity / Valheim types, guard test ArchitectureRulesTests). The walls are
///     scaled copies of the vanilla crystal_wall_1x1 (R2 b / c): sizes 4, 3, 2, 0.5 and 0.25 m, each at 100, 50 and 25
///     percent thickness, and the vanilla size at 50 and 25 percent.
/// </summary>
internal static class CrystalPieceRules
{
    internal const string Prefix = "KY_crystal_wall";
    internal const string IdPrefix = "kycoloredcrystal:crystal_wall_";
    internal const string VanillaName = "crystal_wall_1x1";
    internal const string Crystal = "Crystal";
    internal const string Station = "piece_workbench";
    internal const string NameKey = "kycoloredcrystal_piece_wall";

    internal const int FullThickness = 100;
    private const int BaseAmount = 2;
    private const float AmountTolerance = 0.0001f;
    private const float Whole = 1f;

    private static readonly float[] Sizes = { 4f, 3f, 2f, 1f, 0.5f, 0.25f };
    private static readonly int[] Thicknesses = { 100, 50, 25 };

    /// Expected outcome: every own wall (the vanilla size at full thickness is the vanilla wall itself, left out).
    internal static IReadOnlyList<PieceVariant> All()
    {
        var all = new List<PieceVariant>();
        foreach (float size in Sizes)
        {
            foreach (int thickness in Thicknesses)
            {
                if (!IsVanilla(size, thickness))
                {
                    all.Add(new PieceVariant(size, thickness));
                }
            }
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalPieceRules.All: returns {all.Count} variant(s) (line 49)");
        }

        return all;
    }

    /// Expected outcome: true for the vanilla wall's own size and thickness.
    internal static bool IsVanilla(float size, int thickness)
    {
        bool vanilla = Math.Abs(size - Whole) < AmountTolerance && thickness == FullThickness;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalPieceRules.IsVanilla(size={size}, thickness={thickness}): returns {vanilla} " +
                            "(line 61)");
        }

        return vanilla;
    }

    /// Expected outcome: the edge text with a point written as an underscore, e.g. "4x4", "0_5x0_5".
    internal static string SizeText(float size)
    {
        string edge = size.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', '_');
        string text = edge + "x" + edge;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalPieceRules.SizeText(size={size}): returns {text} (line 71)");
        }

        return text;
    }

    /// Expected outcome: the prefab name, e.g. "KY_crystal_wall_2x2" and "KY_crystal_wall_2x2_t50".
    internal static string PrefabName(float size, int thickness)
    {
        string name = $"{Prefix}_{SizeText(size)}";
        if (thickness != FullThickness)
        {
            name += $"_t{thickness}";
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalPieceRules.PrefabName(size={size}, thickness={thickness}): returns {name} " +
                            "(line 86)");
        }

        return name;
    }

    /// Expected outcome: the KY-Items id of the wall (the prefab name without its prefix, in lower case).
    internal static string ItemId(float size, int thickness)
    {
        string id = IdPrefix + PrefabName(size, thickness).Substring(Prefix.Length + 1).ToLowerInvariant();
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalPieceRules.ItemId(size={size}, thickness={thickness}): returns {id} (line 98)");
        }

        return id;
    }

    /// Expected outcome: the shown part of the name after "Crystal wall", e.g. "2x2 50%" (the full thickness has none).
    internal static string Label(float size, int thickness)
    {
        string label = SizeText(size).Replace('_', '.');
        if (thickness != FullThickness)
        {
            label += $" {thickness}%";
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalPieceRules.Label(size={size}, thickness={thickness}): returns {label} (line 112)");
        }

        return label;
    }

    /// Expected outcome: crystals needed, two for the vanilla wall's face scaled by area and thickness, at least one.
    internal static int Amount(float size, int thickness)
    {
        double raw = BaseAmount * size * size * thickness / (double)FullThickness;
        int amount = Math.Max(1, (int)Math.Ceiling(raw - AmountTolerance));
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalPieceRules.Amount(size={size}, thickness={thickness}): returns {amount} " +
                            "(line 124)");
        }

        return amount;
    }

    /// Expected outcome: a position or scale of one of the wall's parts after the change: the width and height follow
    /// the size, the depth follows the thickness.
    internal static (float X, float Y, float Z) Fit(float x, float y, float z, float size, int thickness)
    {
        (float X, float Y, float Z) fitted = (x * size, y * size, z * thickness / FullThickness);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalPieceRules.Fit(size={size}, thickness={thickness}): ({x}, {y}, {z}) returns " +
                            $"({fitted.X}, {fitted.Y}, {fitted.Z}) (line 137)");
        }

        return fitted;
    }

    /// Expected outcome: true when the piece name is one of the own walls (the clone's "(Clone)" allowed).
    internal static bool IsOwn(string pieceName)
    {
        bool own = !string.IsNullOrEmpty(pieceName) && pieceName.StartsWith(Prefix, StringComparison.Ordinal);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"CrystalPieceRules.IsOwn(pieceName={RuleLog.Shown(pieceName)}): returns {own} " +
                            "(line 149)");
        }

        return own;
    }
}
