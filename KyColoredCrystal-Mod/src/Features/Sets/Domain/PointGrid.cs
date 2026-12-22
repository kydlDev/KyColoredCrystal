// PointGrid.cs - finds the points near another one without comparing every pair.

using System;
using System.Collections.Generic;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Sets.Domain;

/// <summary>
///     Points sorted into cubes of space. A cube is twice as wide as the search range, so everything in range of a
///     point lies in 8 cubes. A big set next to a big building has millions of pairs; this looks at a few per point.
/// </summary>
internal sealed class PointGrid
{
    // a little wider than asked, so rounding never hides a point that lies exactly at the edge of the range
    private const double Margin = 1.001;
    private const int Cubes = 8;
    private const int AxisBits = 21;
    private const long AxisMask = (1L << AxisBits) - 1;
    private const int None = -1;

    private readonly double _cube;
    private readonly Dictionary<long, int> _first = new();
    private readonly int[] _next;
    private readonly IReadOnlyList<SetPoint> _points;
    private readonly double _reach;

    /// The points of one cube are a chain: _first has its newest point, _next the one before each point.
    internal PointGrid(IReadOnlyList<SetPoint> points, float range)
    {
        _points = points;
        _reach = range * Margin;
        _cube = _reach + _reach;
        _next = new int[points.Count];
        for (int i = 0; i < points.Count; i++)
        {
            long key = Key(Cell(points[i].X), Cell(points[i].Y), Cell(points[i].Z));
            _next[i] = _first.TryGetValue(key, out int before) ? before : None;
            _first[key] = i;
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PointGrid: {points.Count} point(s) in {_first.Count} cube(s), range {range}");
        }
    }

    /// Expected outcome: "found" holds the numbers of all points that can be in range (and some just outside it: the
    /// caller checks the distance); returns how many.
    internal int Near(SetPoint point, List<int> found)
    {
        found.Clear();
        long x = Cell(point.X - _reach);
        long y = Cell(point.Y - _reach);
        long z = Cell(point.Z - _reach);
        for (int i = 0; i < Cubes; i++)
        {
            long key = Key(x + (i & 1), y + ((i >> 1) & 1), z + (i >> 2));
            int number = _first.TryGetValue(key, out int first) ? first : None;
            while (number != None)
            {
                found.Add(number);
                number = _next[number];
            }
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PointGrid.Near({point}): returns {found.Count} of {_points.Count}");
        }

        return found.Count;
    }

    private long Cell(double value)
    {
        long cell = (long)Math.Floor(value / _cube);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PointGrid.Cell({value}): returns {cell}");
        }

        return cell;
    }

    private static long Key(long x, long y, long z)
    {
        long key = ((x & AxisMask) << (AxisBits + AxisBits)) | ((y & AxisMask) << AxisBits) | (z & AxisMask);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PointGrid.Key({x}, {y}, {z}): returns {key}");
        }

        return key;
    }
}
