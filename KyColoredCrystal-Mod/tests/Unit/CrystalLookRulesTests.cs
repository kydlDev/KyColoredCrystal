// CrystalLookRulesTests.cs - unit tests of the crystal look rules.

using KyColoredCrystal.Features.Look.Domain;
using KydlCore.Core;

namespace KyColoredCrystal.Tests.Unit;

/// Every branch of the crystal look rules: range check, clamping, the stored text and its reading.
public class CrystalLookRulesTests
{
    [Test]
    public void Decide_LookInsideRanges_IsKeptAsItIs()
    {
        var look = new CrystalLook(0.2f, 0.4f, 0.6f, 2f, 0.5f, 0.7f);
        OperationResponse<CrystalLook> r = CrystalLookRules.Decide(look);
        Assert.That(r.Status, Is.EqualTo(ResponseStatus.Success));
        Assert.That(r.Reason, Is.EqualTo(CrystalLookRules.InRange));
        Assert.That(CrystalLookRules.Text(r.Value), Is.EqualTo(CrystalLookRules.Text(look)));
    }

    [TestCase(new[] { -1f, 0.5f, 0.5f, 1f, 0.5f, 0.5f }, new[] { 0f, 0.5f, 0.5f, 1f, 0.5f, 0.5f })]
    [TestCase(new[] { 0.5f, 2f, 0.5f, 1f, 0.5f, 0.5f }, new[] { 0.5f, 1f, 0.5f, 1f, 0.5f, 0.5f })]
    [TestCase(new[] { 0.5f, 0.5f, 9f, 1f, 0.5f, 0.5f }, new[] { 0.5f, 0.5f, 1f, 1f, 0.5f, 0.5f })]
    [TestCase(new[] { 0.5f, 0.5f, 0.5f, 9f, 0.5f, 0.5f },
        new[] { 0.5f, 0.5f, 0.5f, CrystalLookRules.MaxGlow, 0.5f, 0.5f })]
    [TestCase(new[] { 0.5f, 0.5f, 0.5f, 1f, -0.1f, 0.5f }, new[] { 0.5f, 0.5f, 0.5f, 1f, 0f, 0.5f })]
    [TestCase(new[] { 0.5f, 0.5f, 0.5f, 1f, 0.5f, 1.5f }, new[] { 0.5f, 0.5f, 0.5f, 1f, 0.5f, 1f })]
    public void Decide_ValueOutsideItsRange_IsClampedAndSaysSo(float[] input, float[] output)
    {
        OperationResponse<CrystalLook> response = CrystalLookRules.Decide(new CrystalLook(input[0], input[1], input[2],
            input[3], input[4], input[5]));
        var expected = new CrystalLook(output[0], output[1], output[2], output[3], output[4], output[5]);
        Assert.That(response.Status, Is.EqualTo(ResponseStatus.Success));
        Assert.That(response.Reason, Is.EqualTo(CrystalLookRules.Clamped));
        Assert.That(CrystalLookRules.Text(response.Value), Is.EqualTo(CrystalLookRules.Text(expected)));
    }

    [TestCase(float.NaN, 0f, 0f, 0f, 0f, 0f)]
    [TestCase(0f, float.PositiveInfinity, 0f, 0f, 0f, 0f)]
    [TestCase(0f, 0f, float.NegativeInfinity, 0f, 0f, 0f)]
    [TestCase(0f, 0f, 0f, float.NaN, 0f, 0f)]
    [TestCase(0f, 0f, 0f, 0f, float.NaN, 0f)]
    [TestCase(0f, 0f, 0f, 0f, 0f, float.PositiveInfinity)]
    public void Decide_AnyValueNotANumber_IsRejected(float r, float g, float b, float glow, float opacity,
        float reflection)
    {
        OperationResponse<CrystalLook> response = CrystalLookRules.Decide(new CrystalLook(r, g, b, glow, opacity,
            reflection));
        Assert.That(response.Status, Is.EqualTo(ResponseStatus.Rejected));
        Assert.That(response.Reason, Is.EqualTo(CrystalLookRules.NotANumber));
    }

    [Test]
    public void Vanilla_IsInsideEveryRange()
    {
        OperationResponse<CrystalLook> response = CrystalLookRules.Decide(CrystalLookRules.Vanilla);
        Assert.That(response.Reason, Is.EqualTo(CrystalLookRules.InRange));
    }

    [Test]
    public void Text_ThenRead_GivesTheSameLook()
    {
        var look = new CrystalLook(0.1f, 0.25f, 0.9f, 3.5f, 0.123f, 0.456f);
        OperationResponse<CrystalLook> r = CrystalLookRules.Read(CrystalLookRules.Text(look));
        Assert.That(r.Status, Is.EqualTo(ResponseStatus.Success));
        Assert.That(r.Reason, Is.EqualTo(CrystalLookRules.Stored));
        Assert.That(CrystalLookRules.Text(r.Value), Is.EqualTo(CrystalLookRules.Text(look)));
    }

    [Test]
    public void Text_UsesInvariantCulture()
    {
        string text = CrystalLookRules.Text(new CrystalLook(0.5f, 0.5f, 0.5f, 1.5f, 0.25f, 0.75f));
        Assert.That(text, Is.EqualTo("0.5;0.5;0.5;1.5;0.25;0.75"));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("1;1;1;1;1")]
    [TestCase("1;1;1;1;1;1;1;1")]
    [TestCase("1;1;x;1;1;1")]
    public void Read_TextThatIsNotALook_IsRejected(string text)
    {
        OperationResponse<CrystalLook> r = CrystalLookRules.Read(text);
        Assert.That(r.Status, Is.EqualTo(ResponseStatus.Rejected));
        Assert.That(r.Reason, Is.EqualTo(CrystalLookRules.BadText));
    }

    [Test]
    public void Read_StoredValuesOutsideTheRange_AreClamped()
    {
        OperationResponse<CrystalLook> r = CrystalLookRules.Read("2;-1;0.5;99;0.5;0.5");
        Assert.That(r.Status, Is.EqualTo(ResponseStatus.Success));
        Assert.That(CrystalLookRules.Text(r.Value), Is.EqualTo("1;0;0.5;4;0.5;0.5"));
    }

    [TestCase("crystal_wall_1x1", true)]
    [TestCase("crystal_wall_1x1(Clone)", true)]
    [TestCase("stone_wall_4x2", false)]
    [TestCase("crystal_wall", false)]
    [TestCase("", false)]
    [TestCase(null, false)]
    public void AppliesTo_OnlyTheCrystalWall(string pieceName, bool expected)
    {
        Assert.That(CrystalLookRules.AppliesTo(pieceName), Is.EqualTo(expected));
    }

    [TestCase("crystal_window", "Glass")]
    [TestCase("crystal_window (Instance)", "Glass")]
    [TestCase("crystal_window_lod", "Far")]
    [TestCase("crystal_window_lod (Instance)", "Far")]
    [TestCase("snow_flat", "None")]
    [TestCase("", "None")]
    [TestCase(null, "None")]
    public void RoleOf_FarMaterialIsNotMistakenForTheGlass(string materialName, string expected)
    {
        Assert.That(CrystalLookRules.RoleOf(materialName).ToString(), Is.EqualTo(expected));
    }

    [TestCase(null)]
    [TestCase("")]
    public void ForRepaint_EmptyText_PutsTheVanillaLookBack(string text)
    {
        OperationResponse<CrystalLook> r = CrystalLookRules.ForRepaint(text);
        Assert.That(r.Status, Is.EqualTo(ResponseStatus.Success));
        Assert.That(r.Reason, Is.EqualTo(CrystalLookRules.VanillaBack));
        Assert.That(CrystalLookRules.Text(r.Value), Is.EqualTo(CrystalLookRules.Text(CrystalLookRules.Vanilla)));
    }

    [Test]
    public void ForRepaint_Text_IsReadLikeAStoredLook()
    {
        Assert.That(CrystalLookRules.ForRepaint("0;0;0;1;1;1").Reason, Is.EqualTo(CrystalLookRules.Stored));
        Assert.That(CrystalLookRules.ForRepaint("nonsense").Status, Is.EqualTo(ResponseStatus.Rejected));
    }

    [Test]
    public void Read_StoredNaN_IsRejectedAsNotANumber()
    {
        OperationResponse<CrystalLook> r = CrystalLookRules.Read("NaN;1;1;1;1;1");
        Assert.That(r.Status, Is.EqualTo(ResponseStatus.Rejected));
        Assert.That(r.Reason, Is.EqualTo(CrystalLookRules.NotANumber));
    }

    [Test]
    public void Equality_SameValues_AreEqualWithTheSameHash()
    {
        var a = new CrystalLook(0.2f, 0.4f, 0.6f, 1f, 0.5f, 0.7f);
        var b = new CrystalLook(0.2f, 0.4f, 0.6f, 1f, 0.5f, 0.7f);
        var other = new CrystalLook(0.2f, 0.4f, 0.6f, 1f, 0.5f, 0.8f);
        Assert.That(a.Equals(b), Is.True);
        Assert.That(a.Equals((object)b), Is.True);
        Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        Assert.That(a.GetHashCode(), Is.Not.EqualTo(0));
        Assert.That(a.Equals(other), Is.False);
        Assert.That(a.Equals("text"), Is.False);
    }

    [TestCase(1f, true)]
    [TestCase(0.99f, false)]
    [TestCase(0.376f, false)]
    public void IsSolid_OnlyAtFullOpacity(float opacity, bool want)
    {
        Assert.That(CrystalLookRules.IsSolid(new CrystalLook(1f, 1f, 1f, 1f, opacity, 0.9f)), Is.EqualTo(want));
    }
}
