// BrushPaintRulesTests.cs - unit tests of the brush's tint mix, the admin check and the wood colour.

using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Look.Domain;

namespace KyColoredCrystal.Tests.Unit;

[TestFixture]
public class BrushPaintRulesTests
{
    private static readonly CrystalLook Red = new(1f, 0f, 0f, 1f, 0.6f, 0.2f);

    [Test]
    public void Mix_Replace_GivesTheBrushLook()
    {
        CrystalLook mixed = BrushRules.Mix(CrystalLookRules.Vanilla, Red, BrushMode.Replace, 0.1f);
        Assert.That(CrystalLookRules.Text(mixed), Is.EqualTo(CrystalLookRules.Text(Red)));
    }

    [Test]
    public void Mix_TintHalf_IsHalfwayBetweenTheOwnLookAndTheBrush()
    {
        CrystalLook mixed = BrushRules.Mix(CrystalLookRules.Vanilla, Red, BrushMode.Tint, 0.5f);
        Assert.That(mixed.Red, Is.EqualTo(1f).Within(1e-5f));
        Assert.That(mixed.Green, Is.EqualTo(0.5f).Within(1e-5f));
        Assert.That(mixed.Blue, Is.EqualTo(0.5f).Within(1e-5f));
        Assert.That(mixed.Opacity, Is.EqualTo((0.376f + 0.6f) / 2f).Within(1e-5f));
    }

    [Test]
    public void Mix_TintZero_ChangesNothing()
    {
        CrystalLook mixed = BrushRules.Mix(CrystalLookRules.Vanilla, Red, BrushMode.Tint, 0f);
        Assert.That(CrystalLookRules.Text(mixed), Is.EqualTo(CrystalLookRules.Text(CrystalLookRules.Vanilla)));
    }

    [TestCase(-3f, 1f)]
    [TestCase(7f, 0f)]
    public void Mix_TintStrength_IsClampedToZeroAndOne(float strength, float expectedGreen)
    {
        Assert.That(BrushRules.Mix(CrystalLookRules.Vanilla, Red, BrushMode.Tint, strength).Green,
            Is.EqualTo(expectedGreen).Within(1e-5f));
    }

    [Test]
    public void Mix_RepeatedTint_BuildsUpTowardsTheBrush()
    {
        CrystalLook once = BrushRules.Mix(CrystalLookRules.Vanilla, Red, BrushMode.Tint, 0.35f);
        CrystalLook twice = BrushRules.Mix(once, Red, BrushMode.Tint, 0.35f);
        Assert.That(twice.Green, Is.LessThan(once.Green));
    }

    [TestCase(true, false, true)]
    [TestCase(true, true, true)]
    [TestCase(false, true, true)]
    [TestCase(false, false, false)]
    public void MayPaint_PlayersAllowedOrAdmin(bool allowed, bool admin, bool expected)
    {
        Assert.That(BrushRules.MayPaint(allowed, admin), Is.EqualTo(expected));
    }

    [TestCase(10f, 9.9f, 0.4f, false)]
    [TestCase(10f, 9.6f, 0.4f, true)]
    [TestCase(0f, float.NegativeInfinity, 0.4f, true)]
    public void StrokeDue_OnlyAfterTheInterval(float now, float last, float interval, bool expected)
    {
        Assert.That(BrushRules.StrokeDue(now, last, interval), Is.EqualTo(expected));
    }

    [TestCase(0f)]
    [TestCase(0.5f)]
    [TestCase(1f)]
    [TestCase(9f)]
    public void WoodColour_IsAlwaysDarkBrown(float grain)
    {
        (float red, float green, float blue) = BrushRules.WoodColour(grain);
        Assert.That(red, Is.InRange(0.17f, 0.42f));
        Assert.That(red, Is.GreaterThan(green));
        Assert.That(green, Is.GreaterThan(blue));
    }
}
