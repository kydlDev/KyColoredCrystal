using KyColoredCrystal.Features.Brush.Domain;

namespace KyColoredCrystal.Tests.Unit;

[TestFixture]
public class BrushColourCodeTests
{
    [TestCase("#FF0000", "255, 0, 0")]
    [TestCase("#33aaFF", "51, 170, 255")]
    [TestCase("red", "")]
    [TestCase(null, "")]
    public void RgbOf_WritesTheThreeNumbers(string hex, string want)
    {
        Assert.That(BrushColourCode.RgbOf(hex), Is.EqualTo(want));
    }

    [TestCase("255, 0, 0", "#FF0000")]
    [TestCase("51,170,255", "#33AAFF")]
    [TestCase("256, 0, 0", "")]
    [TestCase("-1, 0, 0", "")]
    [TestCase("1, 2", "")]
    [TestCase("1, 2, 3, 4", "")]
    [TestCase("a, b, c", "")]
    [TestCase(null, "")]
    public void HexOf_ReadsThreeNumbersOrNothing(string rgb, string want)
    {
        Assert.That(BrushColourCode.HexOf(rgb), Is.EqualTo(want));
    }

    [TestCase("#FF0000", "0, 0, 255", "#FF0000")]
    [TestCase("#ffffff", "0, 0, 255", "#0000FF")]
    [TestCase("broken", "0, 0, 255", "#0000FF")]
    [TestCase("#FFFFFF", "broken", "#FFFFFF")]
    public void StartHex_ColourCountsUnlessItIsUntouched(string hex, string rgb, string want)
    {
        Assert.That(BrushColourCode.StartHex(hex, rgb), Is.EqualTo(want));
    }

    [Test]
    public void EveryChannelValue_SurvivesTheRoundTrip()
    {
        for (int i = 0; i <= 255; i++)
        {
            string hex = $"#{i:X2}{255 - i:X2}{i:X2}";
            Assert.That(BrushColourCode.HexOf(BrushColourCode.RgbOf(hex)), Is.EqualTo(hex));
        }
    }
}
