// CrystalWalls.cs - the input of the set copy benchmarks: a wall of 1 x 1 m crystal pieces with their snap points.

using System.Collections.Generic;
using KyColoredCrystal.Features.Sets.Domain;

namespace KyColoredCrystal.Tests.Benchmarks;

/// Rows of 20 pieces, each with a snap point in its four corners, so neighbours are joined as in a real building.
internal static class CrystalWalls
{
    private const int Row = 20;

    internal static List<SetPoint[]> Pieces(int count, SetPoint shift)
    {
        var pieces = new List<SetPoint[]>(count);
        for (int i = 0; i < count; i++)
        {
            float x = i % Row + shift.X;
            float y = i / Row + shift.Y;
            pieces.Add(new[]
            {
                new SetPoint(x, y, shift.Z), new SetPoint(x + 1f, y, shift.Z), new SetPoint(x, y + 1f, shift.Z),
                new SetPoint(x + 1f, y + 1f, shift.Z)
            });
        }

        return pieces;
    }

    internal static List<SetPoint> Points(int count, SetPoint shift)
    {
        var points = new List<SetPoint>();
        foreach (SetPoint[] piece in Pieces(count, shift))
        {
            points.AddRange(piece);
        }

        return points;
    }
}
