// SetGeometry.cs - the maths of a copied set: anchor, turning, repeating, snapping and what is connected.

using System;
using System.Collections.Generic;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Sets.Domain;

/// <summary>Pure maths for copied sets of pieces (R4, T-010). Positions in metres, y up, turns in degrees.</summary>
internal static class SetGeometry
{
    /// Two snap points closer than this are the same joint.
    internal const float Touching = 0.05f;

    /// Expected outcome: the point under the middle of the set: middle of x and z, lowest y; (0, 0, 0) when empty.
    internal static SetPoint Anchor(IReadOnlyList<SetPoint> points)
    {
        var anchor = new SetPoint(0f, 0f, 0f);
        if (points.Count > 0)
        {
            SetPoint low = Lowest(points);
            SetPoint high = Highest(points);
            anchor = new SetPoint((low.X + high.X) * 0.5f, low.Y, (low.Z + high.Z) * 0.5f);
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.Anchor: {points.Count} point(s), returns {anchor}");
        }

        return anchor;
    }

    /// Expected outcome: the width (x), height (y) and depth (z) of the box around the points.
    internal static SetPoint Size(IReadOnlyList<SetPoint> points)
    {
        var size = new SetPoint(0f, 0f, 0f);
        if (points.Count > 0)
        {
            size = Subtract(Highest(points), Lowest(points));
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.Size: {points.Count} point(s), returns {size}");
        }

        return size;
    }

    /// Expected outcome: the offset turned around the y axis; 90 degrees takes +z to +x (as Unity does).
    internal static SetPoint Turn(SetPoint offset, float degrees)
    {
        double radians = degrees * Math.PI / 180.0;
        double cos = Math.Cos(radians);
        double sin = Math.Sin(radians);
        var turned = new SetPoint((float)(offset.X * cos + offset.Z * sin), offset.Y,
            (float)(offset.Z * cos - offset.X * sin));
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.Turn({offset}, {degrees}): returns {turned}");
        }

        return turned;
    }

    internal static SetPoint Add(SetPoint a, SetPoint b)
    {
        var sum = new SetPoint(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.Add({a}, {b}): returns {sum}");
        }

        return sum;
    }

    internal static SetPoint Subtract(SetPoint a, SetPoint b)
    {
        var difference = new SetPoint(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.Subtract({a}, {b}): returns {difference}");
        }

        return difference;
    }

    /// Expected outcome: the offset of repeat number <paramref name="index" /> (0 = the first copy, no offset). The
    /// copies stand side by side along the set's own longest horizontal axis, or on top of each other.
    internal static SetPoint RepeatOffset(SetPoint size, int index, bool upwards)
    {
        float wide = size.X >= size.Z ? size.X : 0f;
        float deep = size.X >= size.Z ? 0f : size.Z;
        var step = upwards ? new SetPoint(0f, size.Y, 0f) : new SetPoint(wide, 0f, deep);
        var offset = new SetPoint(step.X * index, step.Y * index, step.Z * index);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.RepeatOffset({size}, {index}, upwards={upwards}): returns {offset}");
        }

        return offset;
    }

    /// Expected outcome: the shift that puts the closest moving snap point onto a fixed one, or (0, 0, 0) when no pair
    /// is nearer than <paramref name="range" />.
    internal static SetPoint SnapShift(IReadOnlyList<SetPoint> moving, IReadOnlyList<SetPoint> fixedPoints,
        float range)
    {
        var shift = new SetPoint(0f, 0f, 0f);
        float best = range * range;
        foreach (SetPoint from in moving)
        {
            foreach (SetPoint to in fixedPoints)
            {
                SetPoint gap = Subtract(to, from);
                float distance = Squared(gap);
                if (distance < best)
                {
                    best = distance;
                    shift = gap;
                }
            }
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.SnapShift: {moving.Count} against {fixedPoints.Count}, returns {shift}");
        }

        return shift;
    }

    /// Expected outcome: the indices of every piece joined to <paramref name="start" /> through touching snap points
    /// (the start included), at most <paramref name="max" />.
    internal static List<int> Connected(IReadOnlyList<IReadOnlyList<SetPoint>> pieces, int start, int max)
    {
        var found = new List<int>();
        var seen = new HashSet<int> { start };
        var queue = new Queue<int>();
        queue.Enqueue(start);
        while (queue.Count > 0 && found.Count < max)
        {
            int current = queue.Dequeue();
            found.Add(current);
            for (int other = 0; other < pieces.Count; other++)
            {
                if (!seen.Contains(other) && Touch(pieces[current], pieces[other]))
                {
                    seen.Add(other);
                    queue.Enqueue(other);
                }
            }
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.Connected(start={start}, max={max}): returns {found.Count} piece(s)");
        }

        return found;
    }

    private static bool Touch(IReadOnlyList<SetPoint> first, IReadOnlyList<SetPoint> second)
    {
        bool touch = false;
        for (int i = 0; i < first.Count && !touch; i++)
        {
            for (int j = 0; j < second.Count && !touch; j++)
            {
                touch = Squared(Subtract(first[i], second[j])) <= Touching * Touching;
            }
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.Touch: returns {touch}");
        }

        return touch;
    }

    private static float Squared(SetPoint p)
    {
        float squared = p.X * p.X + p.Y * p.Y + p.Z * p.Z;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.Squared({p}): returns {squared}");
        }

        return squared;
    }

    private static SetPoint Lowest(IReadOnlyList<SetPoint> points)
    {
        SetPoint low = points[0];
        foreach (SetPoint p in points)
        {
            low = new SetPoint(Math.Min(low.X, p.X), Math.Min(low.Y, p.Y), Math.Min(low.Z, p.Z));
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.Lowest: returns {low}");
        }

        return low;
    }

    private static SetPoint Highest(IReadOnlyList<SetPoint> points)
    {
        SetPoint high = points[0];
        foreach (SetPoint p in points)
        {
            high = new SetPoint(Math.Max(high.X, p.X), Math.Max(high.Y, p.Y), Math.Max(high.Z, p.Z));
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetGeometry.Highest: returns {high}");
        }

        return high;
    }
}
