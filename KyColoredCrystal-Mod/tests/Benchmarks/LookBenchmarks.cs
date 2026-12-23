// LookBenchmarks.cs - BenchmarkDotNet benchmarks of the saved look: what runs for every crystal piece that loads.

using BenchmarkDotNet.Attributes;
using KyColoredCrystal.Features.Look.Domain;

namespace KyColoredCrystal.Tests.Benchmarks;

/// Reading a saved look and choosing the colour of its texture, for a never painted, a painted and a textured piece.
// Runs: loaded object
[MemoryDiagnoser]
public class LookBenchmarks
{
    [Params("", "0.227;0.482;0.835;1;0.6;0.8", "0.227;0.482;0.835;2;0.6;0.8;5")]
    public string Stored { get; set; }

    [Benchmark]
    public float ReadLookAndTextureColour()
    {
        CrystalLook look = CrystalLookRules.ForRepaint(Stored).Value;
        return look.Pattern == CrystalPattern.None ? look.Red : PatternRules.Colour(look).Red;
    }
}
