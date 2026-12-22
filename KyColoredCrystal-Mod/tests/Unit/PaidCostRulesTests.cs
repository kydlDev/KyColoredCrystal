// PaidCostRulesTests.cs - what a piece cost, as text and back.

using System.Collections.Generic;
using KyColoredCrystal.Features.Pieces.Domain;

namespace KyColoredCrystal.Tests.Unit;

[TestFixture]
public class PaidCostRulesTests
{
    [TestCase(false, 8, "Crystal:8")]
    [TestCase(true, 8, "free")]
    [TestCase(false, 0, "free")]
    public void Text_SaysWhatWasPaid(bool free, int amount, string want)
    {
        var cost = new Dictionary<string, int> { { "Crystal", amount } };

        Assert.That(PaidCostRules.Text(free, cost), Is.EqualTo(want));
    }

    [Test]
    public void Read_GivesBackEveryPaidItem()
    {
        var cost = new Dictionary<string, int> { { "Crystal", 8 }, { "Wood", 2 } };

        Assert.That(PaidCostRules.Read(PaidCostRules.Text(false, cost)), Is.EqualTo(cost));
    }

    [TestCase("free")]
    [TestCase("")]
    [TestCase(null)]
    [TestCase("Crystal")]
    [TestCase("Crystal:x")]
    [TestCase("Crystal:0")]
    [TestCase("5")]
    [TestCase("a:b:5")]
    public void Read_NothingPaidOrUnreadable_GivesNothing(string text)
    {
        Assert.That(PaidCostRules.Read(text), Is.Empty);
    }

    [TestCase("free", true)]
    [TestCase("Crystal:8", true)]
    [TestCase("", false)]
    [TestCase(null, false)]
    public void IsKnown_OnlyWithAStoredCost(string text, bool want)
    {
        Assert.That(PaidCostRules.IsKnown(text), Is.EqualTo(want));
    }
}
