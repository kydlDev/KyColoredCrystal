// ArchFillerRulesTests.cs - the names, costs and outline triangles of the crystal arch fillers.

using System.Collections.Generic;
using System.Linq;
using KyColoredCrystal.Features.Pieces.Domain;

namespace KyColoredCrystal.Tests.Unit;

[TestFixture]
public class ArchFillerRulesTests
{
    [TestCase("grausten_wall", 100, "KY_arch_grausten_wall")]
    [TestCase("grausten_wall", 50, "KY_arch_grausten_wall_t50")]
    [TestCase("grausten_wall", 25, "KY_arch_grausten_wall_t25")]
    public void PrefabName_FollowsIdAndThickness(string id, int thickness, string expected)
    {
        Assert.That(ArchFillerRules.PrefabName(id, thickness), Is.EqualTo(expected));
    }

    [Test]
    public void ItemId_IsNamespaced_AndDiffersPerThickness()
    {
        var ids = new HashSet<string>();
        foreach (int thickness in ArchFillerRules.Thicknesses)
        {
            ids.Add(ArchFillerRules.ItemId("grausten_wall", thickness));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ids, Has.Count.EqualTo(3));
            Assert.That(ArchFillerRules.ItemId("grausten_wall", 50),
                Is.EqualTo("kycoloredcrystal:arch_grausten_wall_t50"));
        }
    }

    [Test]
    public void Label_LeavesOutTheThicknessAtFull()
    {
        ArchSpec spec = ArchFillerRules.Specs()[0];

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ArchFillerRules.Label(spec, 100), Is.EqualTo("Grausten wall arch"));
            Assert.That(ArchFillerRules.Label(spec, 25), Is.EqualTo("Grausten wall arch 25%"));
        }
    }

    [Test]
    public void Specs_OutlineIsCounterClockwise_AndSnapPointsComeInTriples()
    {
        foreach (ArchSpec spec in ArchFillerRules.Specs())
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(ArchFillerRules.Area(spec.Outline), Is.GreaterThan(0f), spec.Id);
                Assert.That(spec.Outline.Length % 2, Is.EqualTo(0), spec.Id);
                Assert.That(spec.SnapPoints.Length % 3, Is.EqualTo(0), spec.Id);
                Assert.That(spec.SnapPoints.Length / 3, Is.InRange(1, 10), spec.Id);
            }
        }
    }

    [Test]
    public void Specs_HasTheEightVanillaArches_WithDifferentIds()
    {
        var ids = new HashSet<string>();
        foreach (ArchSpec spec in ArchFillerRules.Specs())
        {
            ids.Add(spec.Id);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ArchFillerRules.Specs(), Has.Count.EqualTo(8));
            Assert.That(ids, Has.Count.EqualTo(8));
        }
    }

    [Test]
    public void Specs_OutlinesAreSimplePolygons_ThatTriangulate()
    {
        foreach (ArchSpec spec in ArchFillerRules.Specs())
        {
            Assert.That(ArchFillerRules.Triangulate(spec.Outline),
                Has.Length.EqualTo((spec.Outline.Length / 2 - 2) * 3),
                spec.Id);
        }
    }

    [Test]
    public void Triangulate_CoversTheWholeOutline()
    {
        foreach (ArchSpec spec in ArchFillerRules.Specs())
        {
            int[] triangles = ArchFillerRules.Triangulate(spec.Outline);
            float sum = 0f;
            for (int t = 0; t < triangles.Length; t += 3)
            {
                sum += TriangleArea(spec.Outline, triangles[t], triangles[t + 1], triangles[t + 2]);
            }

            using (Assert.EnterMultipleScope())
            {
                Assert.That(triangles.Length / 3, Is.EqualTo(spec.Outline.Length / 2 - 2), spec.Id);
                Assert.That(sum, Is.EqualTo(ArchFillerRules.Area(spec.Outline)).Within(0.001f), spec.Id);
            }
        }
    }

    [Test]
    public void Triangulate_Square_GivesTwoTriangles_AndAConcavePolygonStillCoversItsArea()
    {
        float[] square = { 0f, 0f, 1f, 0f, 1f, 1f, 0f, 1f };
        float[] arrow = { 0f, 0f, 2f, 0f, 2f, 2f, 1f, 1f, 0f, 2f }; // concave at (1, 1)
        int[] a = ArchFillerRules.Triangulate(square);
        int[] b = ArchFillerRules.Triangulate(arrow);
        float sum = 0f;
        for (int t = 0; t < b.Length; t += 3)
        {
            sum += TriangleArea(arrow, b[t], b[t + 1], b[t + 2]);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(a, Has.Length.EqualTo(6));
            Assert.That(b, Has.Length.EqualTo(9));
            Assert.That(sum, Is.EqualTo(ArchFillerRules.Area(arrow)).Within(0.001f));
        }
    }

    [Test]
    public void Triangulate_Square_ClipsTheFirstEarFirst()
    {
        int[] square = ArchFillerRules.Triangulate(new[] { 0f, 0f, 1f, 0f, 1f, 1f, 0f, 1f });
        Assert.That(square, Is.EqualTo(new[] { 3, 0, 1, 1, 2, 3 }));
    }

    [Test]
    public void Triangulate_ClockwiseOutline_GivesNothing()
    {
        int[] clockwise = ArchFillerRules.Triangulate(new[] { 0f, 0f, 0f, 1f, 1f, 1f, 1f, 0f });
        Assert.That(clockwise, Is.Empty);
    }

    [Test]
    public void Triangulate_CollinearPoint_NeverMakesAFlatTriangle()
    {
        float[] outline = { 0f, 0f, 1f, 0f, 2f, 0f, 2f, 1f, 0f, 1f };
        int[] triangles = ArchFillerRules.Triangulate(outline);
        var areas = new List<float>();
        for (int t = 0; t < triangles.Length; t += 3)
        {
            areas.Add(TriangleArea(outline, triangles[t], triangles[t + 1], triangles[t + 2]));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(areas, Has.Count.EqualTo(3));
            Assert.That(areas, Is.All.GreaterThan(0.01f));
            Assert.That(areas.Sum(), Is.EqualTo(2f).Within(0.001f));
        }
    }

    [Test]
    public void Triangulate_LShape_NoTriangleHoldsAnotherCorner_AndAreaMatches()
    {
        float[] outline = { 0f, 0f, 3f, 0f, 3f, 1f, 1f, 1f, 1f, 3f, 0f, 3f };
        int[] triangles = ArchFillerRules.Triangulate(outline);
        var areas = new List<float>();
        for (int t = 0; t < triangles.Length; t += 3)
        {
            areas.Add(TriangleArea(outline, triangles[t], triangles[t + 1], triangles[t + 2]));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(areas, Has.Count.EqualTo(4));
            Assert.That(areas, Is.All.GreaterThan(0.01f));
            Assert.That(areas.Sum(), Is.EqualTo(5f).Within(0.001f));
        }
    }

    [Test]
    public void CentreOf_IsHalfWayBetweenTheOutermostPoints()
    {
        ArchSpec spec = new("test", "Test arch", 0.5f, new[] { 1f, 2f, 5f, 2f, 5f, 4f, 2f, 10f }, new[] { 0f, 0f, 0f });
        (float x, float y) = ArchFillerRules.CentreOf(spec);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(x, Is.EqualTo(3f).Within(0.0001f));
            Assert.That(y, Is.EqualTo(6f).Within(0.0001f));
            Assert.That(ArchFillerRules.HeightOf(spec), Is.EqualTo(8f).Within(0.0001f));
        }
    }

    [TestCase(1.0f, 100, 2)]
    [TestCase(1.1f, 100, 3)]
    [TestCase(1.1f, 50, 2)]
    [TestCase(1.1f, 25, 1)]
    [TestCase(0.01f, 25, 1)]
    public void Amount_FollowsAreaAndThickness(float area, int thickness, int expected)
    {
        Assert.That(ArchFillerRules.Amount(area, thickness), Is.EqualTo(expected));
    }

    private static float TriangleArea(float[] p, int a, int b, int c)
    {
        float cross = (p[b * 2] - p[a * 2]) * (p[c * 2 + 1] - p[a * 2 + 1]) -
                      (p[b * 2 + 1] - p[a * 2 + 1]) * (p[c * 2] - p[a * 2]);
        return cross * 0.5f;
    }
}
