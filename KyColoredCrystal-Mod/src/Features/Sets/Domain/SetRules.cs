// SetRules.cs - the decisions of the set copy: what may be selected, how many, and what the copy costs.

using System;
using System.Collections.Generic;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Sets.Domain;

/// <summary>Selection and cost rules of the set copy (R4, T-010).</summary>
internal static class SetRules
{
    internal const int MaxPieces = 200;
    internal const int MaxCopies = 10;
    internal const float SnapRange = 0.5f;
    internal const float TurnStep = 22.5f;

    /// Adds the piece, or takes it out when it is already selected. Expected outcome: true when the selection changed
    /// (false only when it is full).
    internal static bool Toggle<T>(IList<T> selected, T piece)
    {
        bool had = selected.Remove(piece);
        bool added = !had && selected.Count < MaxPieces;
        if (added)
        {
            selected.Add(piece);
        }

        bool changed = had || added;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetRules.Toggle: had={had} added={added}, returns {changed}");
        }

        return changed;
    }

    /// Expected outcome: the number of copies after a step up or down, kept in 1..MaxCopies.
    internal static int Copies(int current, int step)
    {
        int copies = Math.Min(MaxCopies, Math.Max(1, current + step));
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetRules.Copies({current}, {step}): returns {copies}");
        }

        return copies;
    }

    /// Expected outcome: the turn after a step, in 0..360.
    internal static float Turned(float degrees, int steps)
    {
        float turned = (degrees + steps * TurnStep) % 360f;
        if (turned < 0f)
        {
            turned += 360f;
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetRules.Turned({degrees}, {steps}): returns {turned}");
        }

        return turned;
    }

    /// Expected outcome: the materials for all copies: the amounts of every piece summed per item, times the copies.
    internal static Dictionary<string, int> Cost(IEnumerable<KeyValuePair<string, int>> perPiece, int copies)
    {
        var total = new Dictionary<string, int>();
        foreach (KeyValuePair<string, int> need in perPiece)
        {
            total.TryGetValue(need.Key, out int sum);
            total[need.Key] = sum + need.Value * copies;
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetRules.Cost(copies={copies}): returns {total.Count} material(s)");
        }

        return total;
    }

    /// Expected outcome: the first material the player has too little of, or "" when everything is there.
    internal static string Missing(IReadOnlyDictionary<string, int> cost, Func<string, int> have)
    {
        string missing = "";
        foreach (KeyValuePair<string, int> need in cost)
        {
            if (missing.Length == 0 && have(need.Key) < need.Value)
            {
                missing = need.Key;
            }
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetRules.Missing: returns '{missing}'");
        }

        return missing;
    }
}
