// PieceBenchmarks.cs - BenchmarkDotNet benchmarks of the refund and of the strength of a crystal piece.

using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using KyColoredCrystal.Features.Pieces.Domain;

namespace KyColoredCrystal.Tests.Benchmarks;

/// The refund is written once when a piece is built and read once when it breaks; the strength is set at game start.
[MemoryDiagnoser]
public class PieceBenchmarks
{
    private readonly Dictionary<string, int> _cost = new() { ["Crystal"] = 32 };
    private readonly float _height = 0.25f;
    private string _paid;

    [GlobalSetup]
    public void Setup()
    {
        _paid = PaidCostRules.Text(false, _cost);
    }

    // Runs: key press
    [Benchmark]
    public string SaveWhatWasPaid()
    {
        return PaidCostRules.Text(false, _cost);
    }

    // Runs: loaded object
    [Benchmark]
    public int ReadTheRefund()
    {
        return PaidCostRules.Read(_paid).Count;
    }

    // Runs: game start
    [Benchmark]
    public float StrengthOfOnePiece()
    {
        return SupportRules.VerticalLoss(_height);
    }
}
