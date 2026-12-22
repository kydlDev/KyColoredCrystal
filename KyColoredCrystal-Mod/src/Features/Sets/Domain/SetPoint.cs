// SetPoint.cs - a position in metres, without Unity types so the set rules can be unit tested.

using System;
using System.Globalization;
using KyColoredCrystal.Core;

namespace KyColoredCrystal.Features.Sets.Domain;

/// <summary>A position or offset in metres; y is up.</summary>
internal readonly struct SetPoint : IEquatable<SetPoint>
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

    public bool Equals(SetPoint other)
    {
        bool same = (X, Y, Z).Equals((other.X, other.Y, other.Z));
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetPoint.Equals: returns {same}");
        }

        return same;
    }

    public override bool Equals(object obj)
    {
        bool same = obj is SetPoint other && Equals(other);
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetPoint.Equals(object): returns {same}");
        }

        return same;
    }

    public override int GetHashCode()
    {
        int hash = (X, Y, Z).GetHashCode();
        if (RuleLog.IsOn())
        {
            RuleLog.Verbose($"SetPoint.GetHashCode: returns {hash}");
        }

        return hash;
    }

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
