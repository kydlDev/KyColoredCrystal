// SetGridPropertyTests.cs - property tests (FsCheck): the fast search of the set copy finds what the slow one finds.

using System;
using System.Collections.Generic;
using System.Linq;
using FsCheck;
using KyColoredCrystal.Features.Sets.Domain;
using KyColoredCrystal.Tests.Common;

namespace KyColoredCrystal.Tests.Unit;

/// The simple method (every point with every other one) is the reference; positions lie on both sides of zero.
[TestFixture]
public class SetGridPropertyTests
{
    private const float Rounding = 0.00001f;

    // steps of 0.13 m do not meet the edge of a search range, where rounding decides
    private static Arbitrary<SetPoint[]> Points(int most, int width)
    {
        Gen<float> axis = Gen.Choose(-width, width).Select(step => step * 0.13f);
        Gen<SetPoint> point = from x in axis
                              from y in axis
                              from z in axis
                              select new SetPoint(x, y, z);
        return Gen.Choose(0, most).SelectMany(count => Gen.ArrayOf(count, point)).ToArbitrary();
    }

    // a point every half metre in a cube of 8 x 8 x 8 m around zero
    private static List<SetPoint> Lattice()
    {
        var axis = Enumerable.Range(-8, 17).Select(step => step * 0.5f).ToList();
        return axis.SelectMany(x => axis.SelectMany(y => axis.Select(z => new SetPoint(x, y, z)))).ToList();
    }

    // the distance on the axis on which the two points are farthest apart
    private static float Farthest(SetPoint a, SetPoint b)
    {
        SetPoint gap = SetGeometry.Subtract(a, b);
        return Math.Max(Math.Abs(gap.X), Math.Max(Math.Abs(gap.Y), Math.Abs(gap.Z)));
    }

    private static float Length(SetPoint p)
    {
        return p.X * p.X + p.Y * p.Y + p.Z * p.Z;
    }

    private static bool Touch(SetPoint[] first, SetPoint[] second)
    {
        float most = SetGeometry.Touching * SetGeometry.Touching;
        return Array.Exists(first, a => Array.Exists(second, b => Length(SetGeometry.Subtract(a, b)) <= most));
    }

    private static List<int> ConnectedSlowly(SetPoint[][] pieces, int start, int max)
    {
        var found = new List<int>();
        var seen = new HashSet<int> { start };
        var queue = new Queue<int>(seen);
        while (queue.Count > 0 && found.Count < max)
        {
            int current = queue.Dequeue();
            found.Add(current);
            foreach (int other in Enumerable.Range(0, pieces.Length)
                         .Where(i => !seen.Contains(i) && Touch(pieces[current], pieces[i])).ToList())
            {
                seen.Add(other);
                queue.Enqueue(other);
            }
        }

        return found;
    }

    [Test]
    public void Property_Snap_IsAsShortAsTheShortestOfAllPairs()
    {
        Props.Check(Prop.ForAll(Points(20, 12), Points(40, 12), (moving, world) =>
        {
            float limit = SetRules.SnapRange * SetRules.SnapRange;
            float shortest = moving.SelectMany(from => world.Select(to => Length(SetGeometry.Subtract(to, from))))
                .Where(length => length < limit).DefaultIfEmpty(0f).Min();
            float snapped = Length(SetGeometry.SnapShift(moving, world, SetRules.SnapRange));
            return snapped >= shortest - Rounding && snapped <= shortest + Rounding;
        }));
    }

    [Test]
    public void Property_Grid_FindsEveryPointInRange_AndNoneFarAway()
    {
        List<SetPoint> world = Lattice();
        var grid = new PointGrid(world, SetRules.SnapRange);
        var found = new List<int>();
        Props.Check(Prop.ForAll(Points(1, 25).Generator.Where(points => points.Length == 1).ToArbitrary(), at =>
        {
            int count = grid.Near(at[0], found);
            bool inRange = Enumerable.Range(0, world.Count).Where(i => Farthest(world[i], at[0]) <= SetRules.SnapRange)
                .All(found.Contains);
            bool nothingFar = found.All(i => Farthest(world[i], at[0]) < SetRules.SnapRange * 3.1f);
            return inRange && nothingFar && count == found.Distinct().Count();
        }), 60);
    }

    [Test]
    public void Grid_FindsPointsExactlyAtTheEdgeOfTheRange()
    {
        var found = new List<int>();
        for (int i = 0; i < 2500; i++)
        {
            float x = i * 0.0004f;
            SetPoint[] ends = new[] { new SetPoint(x - 0.5f, 0f, 0f), new SetPoint(x + 0.5f, 0f, 0f) };
            Assert.That(new PointGrid(ends, 0.5f).Near(new SetPoint(x, 0f, 0f), found), Is.EqualTo(2), $"x = {x}");
        }
    }

    [Test]
    public void Property_Connected_SelectsTheSamePiecesInTheSameOrder()
    {
        Props.Check(Prop.ForAll(Points(90, 3), Gen.Choose(1, 30).ToArbitrary(), (points, max) =>
        {
            SetPoint[][] pieces = Enumerable.Range(0, points.Length / 3)
                .Select(i => points.Skip(i * 3).Take(3).ToArray()).ToArray();
            return pieces.Length == 0 || SetGeometry.Connected(pieces, 0, max)
                .SequenceEqual(ConnectedSlowly(pieces, 0, max));
        }));
    }
}
