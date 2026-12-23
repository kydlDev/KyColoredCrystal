// ArchFillerBenchmarks.cs - BenchmarkDotNet benchmarks of the arch filler rules.

using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using KyColoredCrystal.Features.Pieces.Domain;

namespace KyColoredCrystal.Tests.Benchmarks;

/// Triangulation of the arch outlines (game-free rule, skill microbenchmarking, use case 1): the input is a field, the
/// result is returned.
// Runs: game start
[MemoryDiagnoser]
public class ArchFillerBenchmarks
{
    private float[] _outline;

    [Params(0, 3, 7)] public int SpecIndex { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        IReadOnlyList<ArchSpec> specs = ArchFillerRules.Specs();
        _outline = specs[SpecIndex].Outline;
    }

    [Benchmark]
    public int[] Triangulate()
    {
        return ArchFillerRules.Triangulate(_outline);
    }
}
