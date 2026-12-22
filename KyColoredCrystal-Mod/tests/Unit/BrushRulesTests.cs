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

    [TestCase(true, false, true, true)]
    [TestCase(false, false, true, false)]
    [TestCase(true, true, true, false)]
    [TestCase(true, false, false, false)]
    public void ClickOpensTab_OnlyTheFirstClickOnAPaintablePiece(bool wanted, bool before, bool paintable, bool want)
    {
        Assert.That(BrushRules.ClickOpensTab(wanted, before, paintable), Is.EqualTo(want));
    }
}
