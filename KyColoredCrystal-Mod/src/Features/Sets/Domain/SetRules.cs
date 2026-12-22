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
    private const float FullTurn = 360f;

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
        float turned = (degrees + steps * TurnStep) % FullTurn;
        if (turned < 0f)
        {
            turned += FullTurn;
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetRules.Turned({degrees}, {steps}): returns {turned}");
        }

        return turned;
    }

    /// Adds an amount to the materials of the whole set. Expected outcome: how much of that item is needed by now.
    internal static int AddCost(IDictionary<string, int> total, string item, int amount)
    {
        total.TryGetValue(item, out int before);
        int sum = before + amount;
        total[item] = sum;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetRules.AddCost({item}, {amount}): returns {sum}");
        }

        return sum;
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
