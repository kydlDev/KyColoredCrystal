using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Look.Domain;

namespace KyColoredCrystal.Tests.Unit;

[TestFixture]
public class PatternRulesTests
{
    [TestCase(0.3f, 0f, 0f, true)]
    [TestCase(0f, 0f, 1f, true)]
    [TestCase(1f, 1f, 1f, false)]
    [TestCase(1f, 0.85f, 0.25f, false)]
    public void Colour_IsLighterOnDarkCrystal_AndDarkerOnBright(float red, float green, float blue, bool lighter)
    {
        (float r, float g, float b) = PatternRules.Colour(new CrystalLook(red, green, blue, 1f, 1f, 1f));

        Assert.That(r + g + b > red + green + blue, Is.EqualTo(lighter));
        Assert.That(new[] { r, g, b }, Is.All.InRange(0f, 1f));
    }

    [TestCase(CrystalPattern.Bubbles, "0.5;0.5;0.5;1;0.4;0.9;1")]
    [TestCase(CrystalPattern.Stars, "0.5;0.5;0.5;1;0.4;0.9;5")]
    [TestCase(CrystalPattern.Honeycomb, "0.5;0.5;0.5;1;0.4;0.9;8")]
    [TestCase(CrystalPattern.None, "0.5;0.5;0.5;1;0.4;0.9")]
    public void Texture_IsStoredAndReadBack(CrystalPattern pattern, string want)
    {
        CrystalLook look = new CrystalLook(0.5f, 0.5f, 0.5f, 1f, 0.4f, 0.9f).With(pattern);

        Assert.That(CrystalLookRules.Text(look), Is.EqualTo(want));
        Assert.That(CrystalLookRules.Read(want).Value.Pattern, Is.EqualTo(pattern));
    }

    [TestCase(9f)]
    [TestCase(-1f)]
    [TestCase(0.2f)]
    public void Of_UnknownNumber_IsPlainCrystal(float stored)
    {
        Assert.That(PatternRules.Of(stored), Is.EqualTo(CrystalPattern.None));
    }

    [TestCase(true, CrystalPattern.Stars)]
    [TestCase(false, CrystalPattern.Frosted)]
    public void Keep_TexturesSwitchedOff_KeepsThePiecesOwn(bool textures, CrystalPattern want)
    {
        CrystalLook own = CrystalLookRules.Vanilla.With(CrystalPattern.Frosted);
        CrystalLook painted = CrystalLookRules.Vanilla.With(CrystalPattern.Stars);

        Assert.That(BrushRules.Keep(painted, own, true, true, textures).Pattern, Is.EqualTo(want));
        Assert.That(BrushRules.Mix(painted, BrushMode.Tint, 0.5f).Pattern, Is.EqualTo(CrystalPattern.Stars));
    }
}
