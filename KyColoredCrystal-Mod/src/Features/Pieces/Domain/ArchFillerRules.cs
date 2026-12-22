// ArchFillerRules.cs - pure rules of the crystal arch fillers: the opening of each vanilla arch piece as a polygon, how
// a filler is named, what it costs, and how the polygon is cut into triangles.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Pieces.Domain;

/// <summary>
///     One vanilla arch piece the mod fills: a short id, the shown name, the outline of its opening in the arch's own
///     coordinates (metres, counter-clockwise, measured from the game's mesh, docs/ArchOpenings.md), half the arch's
///     thickness, and the arch's snap points (the filler gets the same ones, so it snaps where the arch does).
/// </summary>
internal sealed class ArchSpec
{
    internal ArchSpec(string id, string label, float halfDepth, float[] outline, float[] snapPoints)
    {
        Id = id;
        Label = label;
        HalfDepth = halfDepth;
        Outline = outline;
        SnapPoints = snapPoints;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchSpec: {id} {label}, {outline.Length / ArchFillerRules.Pair} outline point(s), " +
                            "returns (line 29)");
        }
    }

    internal string Id { get; }

    internal string Label { get; }

    /// Half of the arch's thickness: the filler at 100 % spans -HalfDepth..+HalfDepth.
    internal float HalfDepth { get; }

    /// x, y pairs of the opening outline, counter-clockwise.
    internal float[] Outline { get; }

    /// x, y, z triples of the snap points.
    internal float[] SnapPoints { get; }
}

/// <summary>The arch fillers: which exist, what they are called and cost, and the triangles of their outline.</summary>
internal static class ArchFillerRules
{
    /// Floats per outline point (x, y).
    internal const int Pair = 2;

    /// Floats per snap point (x, y, z) and corners per triangle.
    internal const int Corners = 3;

    internal const string Prefix = "KY_arch";
    internal const string IdPrefix = "kycoloredcrystal:arch_";
    internal const string NameKey = "kycoloredcrystal_piece_arch";

    internal static readonly int[] Thicknesses = { 100, 50, 25 };

    /// Expected outcome: the height of the filled opening in metres.
    internal static float HeightOf(ArchSpec spec)
    {
        float low = float.MaxValue;
        float high = float.MinValue;
        for (int i = 1; i < spec.Outline.Length; i += Pair)
        {
            low = Math.Min(low, spec.Outline[i]);
            high = Math.Max(high, spec.Outline[i]);
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.HeightOf({spec.Id}): returns {high - low}");
        }

        return high - low;
    }

    /// Expected outcome: the middle of the filled opening (x, y), half way between its outermost points.
    internal static (float X, float Y) CentreOf(ArchSpec spec)
    {
        var xs = new List<float>();
        var ys = new List<float>();
        for (int i = 0; i + 1 < spec.Outline.Length; i += Pair)
        {
            xs.Add(spec.Outline[i]);
            ys.Add(spec.Outline[i + 1]);
        }

        (float X, float Y) centre = ((xs.Min() + xs.Max()) / Pair, (ys.Min() + ys.Max()) / Pair);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.CentreOf({spec.Id}): returns {centre}");
        }

        return centre;
    }

    /// Expected outcome: the fillers of the vanilla arch pieces measured so far.
    internal static IReadOnlyList<ArchSpec> Specs()
    {
        // Stryker disable all : measured vanilla numbers and names, checked by the geometry tests and the lab The
        // outlines are the empty area under the lower edge of each arch (docs/ArchOpenings.md), counter-clockwise, in
        // the arch's own coordinates; the snap points are the arch's own (x, y, z), so a filler snaps like it.
        var list = new List<ArchSpec>
        {
            new("grausten_wall", "Grausten wall arch", 0.17f,
                new[] { -1.04f, 0f, 0.52f, 0f, 0.35f, 0.49f, -0.05f, 0.96f, -0.51f, 1.36f, -1.04f, 1.72f },
                new[] { 1f, 2f, 0f, -1f, 2f, 0f, 1f, 1f, 0f, 1f, 0f, 0f }),
            new("grausten_pillar_small", "Grausten pillar arch (small)", 0.25f,
                new[] { -1.00f, 0f, -0.24f, 0f, -0.30f, 0.16f, -0.52f, 0.45f, -0.74f, 0.66f, -1.00f, 0.74f },
                new[] { -1f, 1f, 0f, 0f, 0f, 0f }),
            new("grausten_pillar", "Grausten pillar arch", 0.5f,
                new[]
                {
                    -2.01f, 0f, -0.49f, 0f, -0.51f, 0.04f, -0.63f, 0.35f, -1.03f, 0.90f, -1.49f, 1.30f, -2.01f, 1.48f
                },
                new[]
                {
                    -2f, 2f, 0f, -2f, 2.5f, 0f, -2f, 2f, -0.5f, -2f, 2f, 0.5f, -2f, 1.5f, 0f, 0f, 0f, 0f, -0.5f, 0f,
                    0f, 0f, 0f, -0.5f, 0f, 0f, 0.5f, 0.5f, 0f, 0f
                }),
            new("stone", "Stone arch", 0.5f,
                new[]
                {
                    -1.00f, -0.53f, 0.88f, -0.53f, 0.70f, -0.47f, 0.40f, -0.06f, 0.24f, 0.10f, -0.26f, 0.25f,
                    -0.92f, 0.33f, -0.98f, 0.40f, -1.00f, 0.48f
                },
                new[]
                {
                    1f, 0.5f, 0.5f, 1f, 0.5f, -0.5f, 1f, -0.5f, 0.5f, 1f, -0.5f, -0.5f, -1f, 0.5f, 0.5f,
                    -1f, 0.5f, -0.5f
                }),
            new("blackmarble", "Blackmarble arch", 0.5f,
                new[] { 0.00f, -1.00f, 1.00f, -1.00f, 1.00f, 0.01f, 0.51f, -0.01f, 0.19f, -0.17f, 0.01f, -0.50f },
                new[]
                {
                    1f, 1f, 0.5f, 1f, 1f, -0.5f, 0f, -1f, 0.5f, 0f, -1f, -0.5f, -1f, 1f, 0.5f, -1f, 1f, -0.5f,
                    -1f, -1f, 0.5f, -1f, -1f, -0.5f
                }),
            new("ashwood_wall", "Ashwood wall arch", 0.11f,
                new[]
                {
                    -0.47f, 0f, 0.50f, 0f, 0.49f, 0.99f, 0.17f, 0.94f, -0.15f, 0.74f, -0.35f, 0.50f, -0.43f, 0.30f,
                    -0.45f, 0.10f
                },
                new[] { -0.5f, 0f, 0f, 0.5f, 1f, 0f, -0.5f, 1f, 0f }),
            new("ashwood_big", "Ashwood arch (big)", 0.2f,
                new[]
                {
                    0.18f, 0f, 2.03f, 0f, 2.03f, 1.81f, 1.94f, 1.80f, 1.56f, 1.58f, 1.00f, 1.09f, 0.50f, 0.52f,
                    0.20f, 0.09f
                },
                new[] { 0f, 0f, 0f, 2f, 2f, 0f, 0f, 2f, 0f }),
            new("darkwood", "Darkwood arch", 0.25f,
                new[]
                {
                    0.20f, 0f, 2.01f, 0f, 2.01f, 1.80f, 1.98f, 1.80f, 1.52f, 1.70f, 0.86f, 1.20f, 0.52f, 0.76f,
                    0.22f, 0.08f
                },
                new[] { 0f, 0f, 0f, 2f, 2f, 0f, 0f, 2f, 0f })
        };
        // Stryker restore all
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.Specs: returns {list.Count} spec(s) (line 64)");
        }

        return list;
    }

    /// Expected outcome: "KY_arch_grausten_wall" at 100 %, "KY_arch_grausten_wall_t50" otherwise.
    internal static string PrefabName(string id, int thickness)
    {
        string name = $"{Prefix}_{id}";
        if (thickness != CrystalPieceRules.FullThickness)
        {
            name += $"_t{thickness}";
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.PrefabName(id={id}, thickness={thickness}): returns {name} (line 82)");
        }

        return name;
    }

    /// Expected outcome: the namespaced KY-Items id, e.g. "kycoloredcrystal:arch_grausten_wall_t50".
    internal static string ItemId(string id, int thickness)
    {
        string text = IdPrefix + PrefabName(id, thickness).Substring(Prefix.Length + 1);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.ItemId(id={id}, thickness={thickness}): returns {text} (line 95)");
        }

        return text;
    }

    /// Expected outcome: "Grausten wall arch 50%" (the thickness is left out at 100 %).
    internal static string Label(ArchSpec spec, int thickness)
    {
        string text = thickness == CrystalPieceRules.FullThickness
            ? spec.Label
            : $"{spec.Label} {thickness.ToString(CultureInfo.InvariantCulture)}%";
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.Label(id={spec.Id}, thickness={thickness}): returns {text} (line 107)");
        }

        return text;
    }

    /// Expected outcome: the area of the polygon in square metres (positive for counter-clockwise points).
    internal static float Area(float[] outline)
    {
        float twice = 0f;
        int count = outline.Length / Pair;
        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;
            twice += outline[i * Pair] * outline[next * Pair + 1] - outline[next * Pair] * outline[i * Pair + 1];
        }

        float area = twice * 0.5f;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.Area: {count} point(s), returns {area:0.###} (line 124)");
        }

        return area;
    }

    /// Expected outcome: the crystal needed: 2 per square metre at the vanilla thickness, scaled by the thickness
    /// percentage, rounded up, at least 1 (the same rate as the own walls).
    internal static int Amount(float area, int thickness)
    {
        int amount = Math.Max(1, (int)Math.Ceiling(2.0 * area * thickness / 100.0 - 1e-6));
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.Amount(area={area:0.##}, thickness={thickness}): returns {amount} " +
                            "(line 138)");
        }

        return amount;
    }

    /// Expected outcome: triangle corner indices (three per triangle) of the counter-clockwise polygon, by ear
    /// clipping;
    /// an empty array when the outline is not a simple polygon.
    internal static int[] Triangulate(float[] outline)
    {
        int count = outline.Length / Pair;
        var remaining = new List<int>();
        for (int i = 0; i < count; i++)
        {
            remaining.Add(i);
        }

        var triangles = new List<int>();
        int guard = count * count;
        while (remaining.Count > Corners && guard-- > 0)
        {
            ClipOneEar(outline, remaining, triangles);
        }

        if (remaining.Count == Corners)
        {
            triangles.AddRange(remaining);
        }

        int[] result = remaining.Count == Corners ? triangles.ToArray() : Array.Empty<int>();
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.Triangulate: {count} point(s), " +
                            $"returns {result.Length / Corners} triangle(s) " +
                            "(line 166)");
        }

        return result;
    }

    private static void ClipOneEar(float[] p, List<int> remaining, List<int> triangles)
    {
        int n = remaining.Count;
        int ear = -1;
        for (int i = 0; i < n && ear < 0; i++)
        {
            bool isEar = IsEar(p, remaining, remaining[(i + n - 1) % n], remaining[i], remaining[(i + 1) % n]);
            ear = isEar ? i : -1;
        }

        if (ear >= 0)
        {
            triangles.Add(remaining[(ear + n - 1) % n]);
            triangles.Add(remaining[ear]);
            triangles.Add(remaining[(ear + 1) % n]);
            remaining.RemoveAt(ear);
        }
        else
        {
            remaining.Add(remaining[0]); // not a simple polygon: stops the loop through the guard
            remaining.RemoveAt(0);
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.ClipOneEar: ear at {ear}, {remaining.Count} point(s) left (line 1)");
        }
    }

    private static bool IsEar(float[] p, List<int> remaining, int a, int b, int c)
    {
        float cross = (p[b * Pair] - p[a * Pair]) * (p[c * Pair + 1] - p[a * Pair + 1]) -
                      (p[b * Pair + 1] - p[a * Pair + 1]) * (p[c * Pair] - p[a * Pair]);
        bool ear = cross > 0f;
        foreach (int other in remaining)
        {
            bool corner = other == a || other == b || other == c;
            ear = ear && (corner || !Inside(p, other, a, b, c));
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.IsEar: corner {b} cross {cross:0.####}, returns {ear} (line 2)");
        }

        return ear;
    }

    private static bool Inside(float[] p, int point, int a, int b, int c)
    {
        bool inside = Side(p, point, a, b) >= 0f && Side(p, point, b, c) >= 0f && Side(p, point, c, a) >= 0f;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.Inside: point {point} in triangle {a},{b},{c} returns {inside} (line 3)");
        }

        return inside;
    }

    private static float Side(float[] p, int point, int from, int to)
    {
        float side = (p[to * Pair] - p[from * Pair]) * (p[point * Pair + 1] - p[from * Pair + 1]) -
                     (p[to * Pair + 1] - p[from * Pair + 1]) * (p[point * Pair] - p[from * Pair]);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"ArchFillerRules.Side: point {point} of edge {from}-{to} returns {side:0.####} (line 4)");
        }

        return side;
    }
}
