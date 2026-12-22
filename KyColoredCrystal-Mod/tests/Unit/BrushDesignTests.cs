// BrushDesignTests.cs - the look one stroke of a brush design wants.

using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Look.Domain;

namespace KyColoredCrystal.Tests.Unit;

[TestFixture]
public class BrushDesignTests
{
    [TestCase(false, true, 5, "1;0;0;2;0.5;0.25;5")]
    [TestCase(false, false, 0, "1;0;0;1;0.5;0.25")]
    [TestCase(true, true, 1, "1;0.5;0.5;2;0.5;0.25;1")]
    public void Stroke_CarriesEveryPartOfTheDesign(bool tint, bool glow, int pattern, string want)
    {
        var design = new BrushDesign
        {
            Hex = "#FF0000",
            Opacity = 0.5f,
            Reflection = 0.25f,
            Mode = tint ? BrushMode.Tint : BrushMode.Replace,
            Strength = 0.5f,
            Pattern = (CrystalPattern)pattern,
            Glow = glow
        };

        CrystalLook look = BrushRules.LookOf(design.Hex, design.Opacity, design.Reflection).Value;

        Assert.That(CrystalLookRules.Text(design.Stroke(look)), Is.EqualTo(want));
    }
}
