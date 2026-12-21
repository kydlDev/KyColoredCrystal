// SetPieces.cs - reads the game for the set copy: crystal pieces, their snap points and what a set is made of.
// kydl:read-only-observer - it only reads pieces.

using System.Collections.Generic;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Features.Look.Infrastructure;
using KyColoredCrystal.Features.Sets.Domain;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Sets.Infrastructure;

/// <summary>One copied piece: prefab, place from the set's anchor, turn and look.</summary>
internal sealed class SetEntry
{
    internal string Look;
    internal Vector3 Offset;
    internal string Prefab;
    internal Quaternion Rotation;
}

/// <summary>The game side of reading pieces for the set copy. Main thread only.</summary>
internal static class SetPieces
{
    private static readonly List<Transform> Points = new();

    /// Expected outcome: true for a placed crystal piece (the vanilla wall or one of this mod's).
    internal static bool IsCrystal(Piece piece)
    {
        ZNetView view = piece != null ? piece.GetComponent<ZNetView>() : null;
        bool crystal = view != null && view.IsValid() && CrystalLookRules.AppliesTo(piece.name);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetPieces.IsCrystal: returns {crystal}");
        }

        return crystal;
    }

    internal static SetPoint Point(Vector3 v)
    {
        var point = new SetPoint(v.x, v.y, v.z);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetPieces.Point: returns {point}");
        }

        return point;
    }

    internal static Vector3 Vector(SetPoint p)
    {
        var vector = new Vector3(p.X, p.Y, p.Z);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetPieces.Vector: returns {vector}");
        }

        return vector;
    }

    /// Expected outcome: the world positions of the piece's snap points (its own position when it has none).
    internal static List<SetPoint> SnapPoints(Piece piece)
    {
        Points.Clear();
        piece.GetSnapPoints(Points);
        var result = new List<SetPoint>(Points.Count);
        foreach (Transform point in Points)
        {
            result.Add(Point(point.position));
        }

        if (result.Count == 0)
        {
            result.Add(Point(piece.transform.position));
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetPieces.SnapPoints: returns {result.Count} point(s)");
        }

        return result;
    }

    /// Expected outcome: every placed crystal piece within the radius of the position.
    internal static List<Piece> Near(Vector3 position, float radius)
    {
        var all = new List<Piece>();
        Piece.GetAllPiecesInRadius(position, radius, all);
        all.RemoveAll(piece => !IsCrystal(piece));
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetPieces.Near: returns {all.Count} crystal piece(s)");
        }

        return all;
    }

    /// Expected outcome: the copy of the pieces, offsets measured from the point under the middle of their snap points.
    internal static List<SetEntry> Capture(IReadOnlyList<Piece> pieces, out SetPoint size)
    {
        var points = new List<SetPoint>();
        foreach (Piece piece in pieces)
        {
            points.AddRange(SnapPoints(piece));
        }

        Vector3 anchor = Vector(SetGeometry.Anchor(points));
        size = SetGeometry.Size(points);
        var entries = new List<SetEntry>(pieces.Count);
        foreach (Piece piece in pieces)
        {
            entries.Add(new SetEntry
            {
                Prefab = Utils.GetPrefabName(piece.gameObject),
                Offset = piece.transform.position - anchor,
                Rotation = piece.transform.rotation,
                Look = LookStorage.Read(piece.GetComponent<ZNetView>())
            });
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetPieces.Capture: {entries.Count} piece(s), anchor {anchor}, size {size}");
        }

        return entries;
    }
}
