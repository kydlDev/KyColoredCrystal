// SetRulesTests.cs - selection, cost and maths of the set copy.

using System.Collections.Generic;
using KyColoredCrystal.Features.Sets.Domain;

namespace KyColoredCrystal.Tests.Unit;

[TestFixture]
public class SetRulesTests
{
    [Test]
    public void Toggle_AddsThenRemoves_AndRefusesWhenFull()
    {
        var selected = new List<int>();
        Assert.That(SetRules.Toggle(selected, 7), Is.True);
        Assert.That(selected, Is.EqualTo(new[] { 7 }));
        Assert.That(SetRules.Toggle(selected, 7), Is.True);
        Assert.That(selected, Is.Empty);
        for (int i = 0; i < SetRules.MaxPieces; i++)
        {
            SetRules.Toggle(selected, i);
        }

        Assert.That(SetRules.Toggle(selected, 999), Is.False);
        Assert.That(selected, Has.Count.EqualTo(200));
        Assert.That(SetRules.Toggle(selected, 0), Is.True);
        Assert.That(selected, Has.Count.EqualTo(199));
    }

    [TestCase(1, -1, 1)]
    [TestCase(1, 1, 2)]
    [TestCase(10, 1, 10)]
    [TestCase(5, -1, 4)]
    public void Copies_StayInRange(int current, int step, int expected)
    {
        Assert.That(SetRules.Copies(current, step), Is.EqualTo(expected));
    }

    [TestCase(0f, 1, 22.5f)]
    [TestCase(0f, -1, 337.5f)]
    [TestCase(337.5f, 1, 0f)]
    [TestCase(45f, -2, 0f)]
    public void Turned_StaysInTheCircle(float degrees, int steps, float expected)
    {
        Assert.That(SetRules.Turned(degrees, steps), Is.EqualTo(expected).Within(0.001f));
    }

    [Test]
    public void AddCost_SumsPerItem_AndMissingNamesTheFirstShortItem()
    {
        var cost = new Dictionary<string, int>();
        Assert.That(SetRules.AddCost(cost, "Crystal", 6), Is.EqualTo(6));
        Assert.That(SetRules.AddCost(cost, "Wood", 3), Is.EqualTo(3));
        Assert.That(SetRules.AddCost(cost, "Crystal", 3), Is.EqualTo(9));
        Assert.That(cost["Crystal"], Is.EqualTo(9));
        Assert.That(cost["Wood"], Is.EqualTo(3));
        Assert.That(SetRules.Missing(cost, _ => 9), Is.EqualTo(""));
        Assert.That(SetRules.Missing(cost, name => name == "Wood" ? 2 : 9), Is.EqualTo("Wood"));
        Assert.That(SetRules.Missing(cost, name => name == "Crystal" ? 8 : 9), Is.EqualTo("Crystal"));
    }

    [Test]
    public void Anchor_IsUnderTheMiddle_AndSizeIsTheBox()
    {
        SetPoint[] points = new[] { new SetPoint(1f, 2f, 3f), new SetPoint(5f, 4f, -1f), new SetPoint(2f, 6f, 0f) };
        SetPoint anchor = SetGeometry.Anchor(points);
        SetPoint size = SetGeometry.Size(points);
        Assert.That(anchor.ToString(), Is.EqualTo("(3, 2, 1)"));
        Assert.That(size.ToString(), Is.EqualTo("(4, 4, 4)"));
        Assert.That(SetGeometry.Anchor(new SetPoint[0]).ToString(), Is.EqualTo("(0, 0, 0)"));
        Assert.That(SetGeometry.Size(new SetPoint[0]).ToString(), Is.EqualTo("(0, 0, 0)"));
    }

    [TestCase(90f, 0f, 2f, 2f, 0f)]
    [TestCase(90f, 2f, 0f, 0f, -2f)]
    [TestCase(180f, 2f, 1f, -2f, -1f)]
    public void Turn_MatchesUnity(float degrees, float x, float z, float ex, float ez)
    {
        SetPoint turned = SetGeometry.Turn(new SetPoint(x, 5f, z), degrees);
        Assert.That(turned.X, Is.EqualTo(ex).Within(0.001f));
        Assert.That(turned.Z, Is.EqualTo(ez).Within(0.001f));
        Assert.That(turned.Y, Is.EqualTo(5f));
    }

    [Test]
    public void AddAndSubtract_WorkPerAxis()
    {
        var small = new SetPoint(1f, 2f, 3f);
        var large = new SetPoint(10f, 20f, 30f);
        Assert.That(SetGeometry.Add(small, large).ToString(), Is.EqualTo("(11, 22, 33)"));
        Assert.That(SetGeometry.Subtract(large, small).ToString(), Is.EqualTo("(9, 18, 27)"));
    }

    [TestCase(4f, 2f, 1f, 2, false, "(8, 0, 0)")]
    [TestCase(1f, 2f, 4f, 2, false, "(0, 0, 8)")]
    [TestCase(3f, 2f, 3f, 1, false, "(3, 0, 0)")]
    [TestCase(4f, 2f, 1f, 3, true, "(0, 6, 0)")]
    [TestCase(4f, 2f, 1f, 0, false, "(0, 0, 0)")]
    public void RepeatOffset_GoesAlongTheLongestSide(float x, float y, float z, int index, bool up, string expected)
    {
        Assert.That(SetGeometry.RepeatOffset(new SetPoint(x, y, z), index, up).ToString(), Is.EqualTo(expected));
    }

    [Test]
    public void SnapShift_TakesTheClosestPairInRange()
    {
        SetPoint[] moving = new[] { new SetPoint(0f, 0f, 0f), new SetPoint(1f, 0f, 0f) };
        SetPoint[] fixedPoints = new[] { new SetPoint(0f, 0.4f, 0f), new SetPoint(1f, 0.2f, 0f) };
        Assert.That(SetGeometry.SnapShift(moving, fixedPoints, 0.5f).ToString(), Is.EqualTo("(0, 0.2, 0)"));
        Assert.That(SetGeometry.SnapShift(moving, fixedPoints, 0.1f).ToString(), Is.EqualTo("(0, 0, 0)"));
    }

    [Test]
    public void Connected_FollowsTouchingPoints_UpToTheLimit()
    {
        var pieces = new List<IReadOnlyList<SetPoint>>
        {
            new[] { new SetPoint(0f, 0f, 0f), new SetPoint(1f, 0f, 0f) },
            new[] { new SetPoint(2f, 0f, 0f), new SetPoint(3f, 0f, 0f) },
            new[] { new SetPoint(1.01f, 0f, 0f), new SetPoint(2f, 0f, 0f) },
            new[] { new SetPoint(9f, 0f, 0f) }
        };
        Assert.That(Joined(pieces, 0, 10), Is.EqualTo(new[] { 0, 2, 1 }));
        Assert.That(Joined(pieces, 0, 2), Is.EqualTo(new[] { 0, 2 }));
        Assert.That(Joined(pieces, 3, 10), Is.EqualTo(new[] { 3 }));
    }

    [TestCase(1f, 2f, 3f, true)]
    [TestCase(9f, 2f, 3f, false)]
    [TestCase(1f, 9f, 3f, false)]
    [TestCase(1f, 2f, 9f, false)]
    public void SetPoint_IsEqualOnlyWhenEveryAxisIs(float x, float y, float z, bool same)
    {
        var point = new SetPoint(1f, 2f, 3f);
        var other = new SetPoint(x, y, z);
        Assert.That(point.Equals(other), Is.EqualTo(same));
        Assert.That(point.Equals((object)other), Is.EqualTo(same));
        Assert.That(point.GetHashCode() == other.GetHashCode(), Is.EqualTo(same));
        Assert.That(point.Equals("(1, 2, 3)"), Is.False);
    }

    private static List<int> Joined(List<IReadOnlyList<SetPoint>> pieces, int start, int max)
    {
        return SetGeometry.Connected(pieces.Count, start, max,
            (one, other) => SetGeometry.Touch(pieces[one], pieces[other]));
    }
}
