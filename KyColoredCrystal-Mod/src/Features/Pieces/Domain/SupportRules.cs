// SupportRules.cs - pure rule of the crystal's strength: every piece size can be stacked to 16 metres.

using System;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Pieces.Domain;

/// <summary>
///     The game takes a share of the support away per metre between two pieces (plus 0.1 m per joint), so with stone's
///     share small pieces end below 16 m and the big ones just reach it. Here the share follows from the piece height:
///     as many pieces as 16 m need are held, one more is not.
/// </summary>
internal static class SupportRules
{
    internal const float MaxHeight = 16f;

    /// Stone holds from 1000 down to 100: a tenth of the full support is the least that still stands.
    private const double LeastShare = 0.1;

    private const float JointGap = 0.1f;
    private const double HalfStep = 0.5;
    private const float Tolerance = 0.001f;

    /// Expected outcome: how many pieces of this height stand on each other (1 m: 16, 4 m: 4, 3 m: 6 to reach 16 m).
    internal static int Stack(float height)
    {
        int pieces = height > Tolerance ? (int)Math.Ceiling(MaxHeight / height - Tolerance) : 0;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SupportRules.Stack(height={height}): returns {pieces}");
        }

        return pieces;
    }

    /// Expected outcome: the share of support lost per metre that lets exactly Stack(height) pieces stand.
    internal static float VerticalLoss(float height)
    {
        double steps = Math.Max(1, Stack(height)) - HalfStep;
        float loss = (float)((1.0 - Math.Pow(LeastShare, 1.0 / steps)) / (height + JointGap));
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SupportRules.VerticalLoss(height={height}): returns {loss}");
        }

        return loss;
    }
}
