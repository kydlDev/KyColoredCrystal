// SetConnectedBenchmarks.cs - BenchmarkDotNet benchmarks of "select every joined piece" (one key press).

using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using KyColoredCrystal.Features.Sets.Domain;

namespace KyColoredCrystal.Tests.Benchmarks;

/// Finds the 200 pieces joined to the clicked one among all crystal pieces within 40 m.
// Runs: key press
[MemoryDiagnoser]
public class SetConnectedBenchmarks
{
    private List<SetPoint[]> _pieces;

    [Params(200, 1000, 3000)] public int CrystalsAround { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _pieces = CrystalWalls.Pieces(CrystalsAround, new SetPoint(0f, 0f, 0f));
    }

    [Benchmark]
    public int SelectJoinedPieces()
    {
        return SetGeometry.Connected(_pieces, 0, SetRules.MaxPieces).Count;
    }
}
