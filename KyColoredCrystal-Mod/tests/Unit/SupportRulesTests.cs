// SupportRulesTests.cs - every wall size reaches 16 metres.

using KyColoredCrystal.Features.Pieces.Domain;

namespace KyColoredCrystal.Tests.Unit;

[TestFixture]
public class SupportRulesTests
{
    [TestCase(0.25f, 64)]
    [TestCase(0.5f, 32)]
    [TestCase(1f, 16)]
    [TestCase(2f, 8)]
    [TestCase(3f, 6)]
    [TestCase(4f, 4)]
    public void Stack_ReachesSixteenMetres_AndNotOnePieceMore(float height, int want)
    {
        // the game's own sum: the lowest piece has 1000, each piece above loses the share times the distance
        float kept = 1f - SupportRules.VerticalLoss(height) * (height + 0.1f);
        float support = 1000f;
        int standing = 0;
        while (support >= 100f)
        {
            standing++;
            support *= kept;
        }

        Assert.That(SupportRules.Stack(height), Is.EqualTo(want));
        Assert.That(standing, Is.EqualTo(want));
    }

    [Test]
    public void EveryArchFiller_HasAHeight()
    {
        foreach (ArchSpec spec in ArchFillerRules.Specs())
        {
            Assert.That(ArchFillerRules.HeightOf(spec), Is.InRange(0.5f, 5f), spec.Id);
        }
    }

    [TestCase(0f)]
    [TestCase(-1f)]
    [TestCase(0.001f)]
    public void Stack_APieceWithoutHeight_IsNoStack(float height)
    {
        Assert.That(SupportRules.Stack(height), Is.Zero);
    }
}
