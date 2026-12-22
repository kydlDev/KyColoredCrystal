// PaidCostRules.cs - pure rule of the refund: what a crystal piece cost when it was built, as text and back.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Pieces.Domain;

/// <summary>
///     A crystal piece keeps what was paid for it ("Crystal:8", or "free"), so breaking it returns exactly that, no
///     matter what building costs by then. A piece without this text (built earlier) is refunded by the game.
/// </summary>
internal static class PaidCostRules
{
    internal const string Free = "free";
    private const char Between = ',';
    private const char Of = ':';
    private const int Fields = 2;

    /// Expected outcome: "Crystal:8" for what was paid, "free" when nothing was.
    internal static string Text(bool free, IEnumerable<KeyValuePair<string, int>> cost)
    {
        string paid = free
            ? string.Empty
            : string.Join(Between.ToString(), cost.Where(part => part.Value > 0).Select(part =>
                part.Key + Of + part.Value.ToString(CultureInfo.InvariantCulture)));
        string text = paid.Length > 0 ? paid : Free;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PaidCostRules.Text(free={free}): returns {text}");
        }

        return text;
    }

    /// Expected outcome: the items to give back; empty for "free" and for parts that cannot be read.
    internal static IReadOnlyList<KeyValuePair<string, int>> Read(string text)
    {
        var items = new List<KeyValuePair<string, int>>();
        foreach (string part in (text ?? string.Empty).Split(Between))
        {
            string[] fields = part.Split(Of);
            bool number = int.TryParse(fields[fields.Length - 1], NumberStyles.None, CultureInfo.InvariantCulture,
                out int amount);
            if (number && fields.Length == Fields && amount > 0)
            {
                items.Add(new KeyValuePair<string, int>(fields[0], amount));
            }
        }

        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PaidCostRules.Read({RuleLog.Shown(text)}): returns {items.Count} item(s)");
        }

        return items;
    }

    /// Expected outcome: true when the piece has a stored cost, so the mod refunds it instead of the game.
    internal static bool IsKnown(string text)
    {
        bool known = !string.Equals(text ?? string.Empty, string.Empty, StringComparison.Ordinal);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"PaidCostRules.IsKnown({RuleLog.Shown(text)}): returns {known}");
        }

        return known;
    }
}
