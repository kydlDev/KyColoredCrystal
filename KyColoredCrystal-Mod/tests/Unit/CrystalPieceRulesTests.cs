// CrystalPieceRulesTests.cs - the names, costs and part changes of the mod's own crystal walls.

using System.Collections.Generic;
using KyColoredCrystal.Features.Pieces.Domain;

namespace KyColoredCrystal.Tests.Unit;

[TestFixture]
public class CrystalPieceRulesTests
{
    [Test]
    public void All_HasSeventeenWalls_AndNotTheVanillaOne()
    {
        IReadOnlyList<PieceVariant> all = CrystalPieceRules.All();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(all, Has.Count.EqualTo(17));
            Assert.That(all, Does.Not.Contain(new PieceVariant(1f, 100)));
            Assert.That(all, Does.Contain(new PieceVariant(1f, 50)));
            Assert.That(all, Does.Contain(new PieceVariant(0.25f, 25)));
        }
    }

    [TestCase(4f, 100, "KY_crystal_wall_4x4")]
    [TestCase(0.5f, 50, "KY_crystal_wall_0_5x0_5_t50")]
    [TestCase(0.25f, 25, "KY_crystal_wall_0_25x0_25_t25")]
    [TestCase(1f, 50, "KY_crystal_wall_1x1_t50")]
    public void PrefabName_FollowsSizeAndThickness(float size, int thickness, string expected)
    {
        Assert.That(CrystalPieceRules.PrefabName(size, thickness), Is.EqualTo(expected));
    }

    [Test]
    public void PrefabNames_AreAllDifferent_AndIdsAreLowerCase()
    {
        var names = new HashSet<string>();
        foreach (PieceVariant variant in CrystalPieceRules.All())
        {
            Assert.That(names.Add(CrystalPieceRules.PrefabName(variant.Size, variant.Thickness)), Is.True);
            string id = CrystalPieceRules.ItemId(variant.Size, variant.Thickness);
            Assert.That(id, Is.EqualTo(id.ToLowerInvariant()));
        }
    }

    [TestCase(4f, 100, 32)]
    [TestCase(3f, 50, 9)]
    [TestCase(2f, 25, 2)]
    [TestCase(1f, 50, 1)]
    [TestCase(0.25f, 25, 1)]
    public void Amount_FollowsAreaAndThickness_AtLeastOne(float size, int thickness, int expected)
    {
        Assert.That(CrystalPieceRules.Amount(size, thickness), Is.EqualTo(expected));
    }

    [Test]
    public void Fit_ScalesWidthAndHeightBySize_AndDepthByThickness()
    {
        (float x, float y, float z) = CrystalPieceRules.Fit(0.5f, 1f, 0.3f, 2f, 50);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(x, Is.EqualTo(1f).Within(0.0001f));
            Assert.That(y, Is.EqualTo(2f).Within(0.0001f));
            Assert.That(z, Is.EqualTo(0.15f).Within(0.0001f));
        }
    }

    [Test]
    public void Label_AndIsOwn()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(CrystalPieceRules.Label(2f, 50), Is.EqualTo("2x2 50%"));
            Assert.That(CrystalPieceRules.Label(0.5f, 100), Is.EqualTo("0.5x0.5"));
            Assert.That(CrystalPieceRules.IsOwn("KY_crystal_wall_2x2(Clone)"), Is.True);
            Assert.That(CrystalPieceRules.IsOwn("crystal_wall_1x1"), Is.False);
        }
    }

    [Test]
    public void PieceVariant_Equality_ComparesSizeAndThickness()
    {
        var a = new PieceVariant(2f, 50);
        Assert.That(a.Equals(new PieceVariant(2f, 50)), Is.True);
        Assert.That(a.Equals((object)new PieceVariant(2f, 50)), Is.True);
        Assert.That(a.GetHashCode(), Is.EqualTo(new PieceVariant(2f, 50).GetHashCode()));
        Assert.That(a.Equals(new PieceVariant(2f, 25)), Is.False);
        Assert.That(a.Equals(new PieceVariant(3f, 50)), Is.False);
        Assert.That(a.Equals("text"), Is.False);
    }
}
