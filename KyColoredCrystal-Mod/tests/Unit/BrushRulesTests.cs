// BrushRulesTests.cs - unit tests of the pure brush rules (colour text <-> look, item names).

using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Look.Domain;
using KydlCore.Core;

namespace KyColoredCrystal.Tests.Unit;

[TestFixture]
public class BrushRulesTests
{
    [TestCase("KY_Brush", true)]
    [TestCase("KY_Brush(Clone)", true)]
    [TestCase("Club", false)]
    [TestCase("", false)]
    [TestCase(null, false)]
    public void IsBrush_OnlyTheBrushPrefab(string name, bool expected)
    {
        Assert.That(BrushRules.IsBrush(name), Is.EqualTo(expected));
    }

    [Test]
    public void LookOf_White_IsTheVanillaColour()
    {
        OperationResponse<CrystalLook> r = BrushRules.LookOf("#FFFFFF", 0.376f, 0.9f);
        Assert.That(r.IsSuccess, Is.True);
        Assert.That(r.Reason, Is.EqualTo(BrushRules.Made));
        Assert.That(CrystalLookRules.Text(r.Value), Is.EqualTo(CrystalLookRules.Text(CrystalLookRules.Vanilla)));
    }

    [Test]
    public void LookOf_Red_HasOnlyTheRedChannel()
    {
        CrystalLook look = BrushRules.LookOf("#FF0000", 0.5f, 0.2f).Value;
        Assert.That(look.Red, Is.EqualTo(1f));
        Assert.That(look.Green, Is.EqualTo(0f));
        Assert.That(look.Blue, Is.EqualTo(0f));
        Assert.That(look.Opacity, Is.EqualTo(0.5f));
        Assert.That(look.Reflection, Is.EqualTo(0.2f));
    }

    [TestCase("")]
    [TestCase(null)]
    [TestCase("FFFFFF")]
    [TestCase("#FFF")]
    [TestCase("#GGGGGG")]
    [TestCase("#FFFFFFFF")]
    public void LookOf_BadColour_IsRejected(string hex)
    {
        OperationResponse<CrystalLook> r = BrushRules.LookOf(hex, 1f, 1f);
        Assert.That(r.Status, Is.EqualTo(ResponseStatus.Rejected));
        Assert.That(r.Reason, Is.EqualTo(BrushRules.BadHex));
    }

    [Test]
    public void LookOf_OutOfRangeOpacity_IsClamped()
    {
        Assert.That(BrushRules.LookOf("#102030", 7f, -3f).Value.Opacity, Is.EqualTo(1f));
        Assert.That(BrushRules.LookOf("#102030", 7f, -3f).Value.Reflection, Is.EqualTo(0f));
    }

    [TestCase("#102030")]
    [TestCase("#FFFFFF")]
    [TestCase("#000000")]
    [TestCase("#ABCDEF")]
    public void HexOf_RoundTrips(string hex)
    {
        CrystalLook look = BrushRules.LookOf(hex, 0.4f, 0.4f).Value;
        Assert.That(BrushRules.HexOf(look), Is.EqualTo(hex));
    }

    [TestCase(true, true, 1f, 1f)]
    [TestCase(false, true, 0.25f, 1f)]
    [TestCase(true, false, 1f, 0.5f)]
    public void Keep_SwitchedOffValuesStayThePiecesOwn(bool opacity, bool reflection, float wantOpacity,
        float wantReflection)
    {
        var own = new CrystalLook(0f, 0f, 0f, 0f, 0.25f, 0.5f);
        var painted = new CrystalLook(1f, 1f, 1f, 0f, 1f, 1f);

        CrystalLook kept = BrushRules.Keep(painted, own, opacity, reflection);

        Assert.That(kept, Is.EqualTo(new CrystalLook(1f, 1f, 1f, 0f, wantOpacity, wantReflection)));
    }

    [Test]
    public void Keep_GlowSwitchedOn_TakesTheBrushGlow()
    {
        var own = new CrystalLook(0f, 0f, 0f, 0f, 0.25f, 0.5f);
        var painted = new CrystalLook(1f, 1f, 1f, 2f, 1f, 1f);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(BrushRules.Keep(painted, own, true, true).Glow, Is.EqualTo(2f));
            Assert.That(BrushRules.Keep(painted, own, true, true, true, false).Glow, Is.Zero);
        }
    }

    [TestCase(0f, 8f)]
    [TestCase(4f, 8f)]
    [TestCase(4.5f, 8.5f)]
    [TestCase(8f, 12f)]
    public void ReachFrom_GrowsWithTheZoom(float cameraDistance, float reach)
    {
        Assert.That(BrushRules.ReachFrom(cameraDistance), Is.EqualTo(reach).Within(0.001f));
    }

    [Test]
    public void ClickAndStroke_ExactlyAtTheirTimeLimit()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(BrushRules.IsNewPress(BrushRules.SameClickSeconds, 0f), Is.False, "still the same click");
            Assert.That(BrushRules.StrokeDue(1f, 0.5f, 0.5f), Is.True, "the interval has passed");
        }
    }

    [Test]
    public void WoodColour_RunsFromDarkToMidBrown_AndIsClampedOutside()
    {
        (float Red, float Green, float Blue) dark = BrushRules.WoodColour(0f), mid = BrushRules.WoodColour(1f);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(dark.Red, Is.EqualTo(0.17f).Within(0.0001f));
            Assert.That(mid.Red, Is.EqualTo(0.42f).Within(0.0001f));
            Assert.That(BrushRules.WoodColour(-1f), Is.EqualTo(dark));
            Assert.That(BrushRules.WoodColour(2f), Is.EqualTo(mid));
        }
    }
}
