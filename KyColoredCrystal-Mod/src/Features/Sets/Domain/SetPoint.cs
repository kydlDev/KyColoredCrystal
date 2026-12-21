// SetPoint.cs - a position in metres, without Unity types so the set rules can be unit tested.

using System.Globalization;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Sets.Domain;

/// <summary>A position or offset in metres; y is up.</summary>
internal readonly struct SetPoint
{
    internal SetPoint(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetPoint: made ({X}, {Y}, {Z})");
        }
    }

    internal float X { get; }

    internal float Y { get; }

    internal float Z { get; }

    public override string ToString()
    {
        string text = string.Format(CultureInfo.InvariantCulture, "({0:0.###}, {1:0.###}, {2:0.###})", X, Y, Z);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetPoint.ToString: returns {text}");
        }

        return text;
    }
}
