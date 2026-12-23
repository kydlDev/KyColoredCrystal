// SetSnapBenchmarks.cs - BenchmarkDotNet benchmarks of the set copy's snapping, which runs while the view moves.

using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using KyColoredCrystal.Features.Sets.Domain;

namespace KyColoredCrystal.Tests.Benchmarks;

/// The carried preview is snapped again in every frame in which the view moved. A 60 fps frame has 16.7 ms.
// Runs: every frame
[MemoryDiagnoser]
public class SetSnapBenchmarks
{
    private List<SetPoint> _own;
    private List<SetPoint> _world;

    /// 10 pieces, 200 pieces (the most one can select), and 200 pieces in 10 copies (the most one can carry).
    [Params(10, 200, 2000)]
    public int CarriedPieces { get; set; }

    [Params(200, 1000)] public int PiecesAround { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _own = CrystalWalls.Points(CarriedPieces, new SetPoint(0.3f, 0.1f, 0.2f));
        _world = CrystalWalls.Points(PiecesAround, new SetPoint(0f, 0f, 0f));
    }

    [Benchmark]
    public float SnapToTheWorld()
    {
        return SetGeometry.SnapShift(_own, _world, SetRules.SnapRange).X;
    }
}
