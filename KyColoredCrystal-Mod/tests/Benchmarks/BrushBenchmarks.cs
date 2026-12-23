// BrushBenchmarks.cs - BenchmarkDotNet benchmarks of one brush stroke and of the check behind every click.

using BenchmarkDotNet.Attributes;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Look.Domain;

namespace KyColoredCrystal.Tests.Benchmarks;

/// What the mod calculates for one painted piece, from the brush settings to the text that is saved on the piece.
// Runs: key press
[MemoryDiagnoser]
public class BrushBenchmarks
{
    private const float Strength = 0.35f;
    private BrushDesign _design;
    private string _stored;

    [Params("crystal_wall_1x1(Clone)", "KY_arch_stone_t50(Clone)", "wood_wall(Clone)")]
    public string PieceName { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _design = new BrushDesign
        {
            Hex = "#3A7BD5",
            Opacity = 0.6f,
            Reflection = 0.8f,
            Mode = BrushMode.Tint,
            Strength = Strength,
            Pattern = CrystalPattern.Stars,
            Glow = true
        };
        _stored = CrystalLookRules.Text(CrystalLookRules.Vanilla.With(CrystalPattern.Bubbles));
    }

    [Benchmark]
    public string PaintOnePiece()
    {
        string saved = null;
        if (CrystalLookRules.AppliesTo(PieceName))
        {
            CrystalLook own = CrystalLookRules.ForRepaint(_stored).Value;
            CrystalLook brush = BrushRules.LookOf(_design.Hex, _design.Opacity, _design.Reflection).Value;
            saved = CrystalLookRules.Text(BrushRules.Keep(_design.Stroke(brush), own, true, true));
        }

        return saved;
    }
}
