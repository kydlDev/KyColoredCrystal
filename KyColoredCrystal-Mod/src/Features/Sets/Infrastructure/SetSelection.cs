// SetSelection.cs - the pieces chosen for the copy, each with an outline so the player sees them.
// kydl:read-only-observer - it only draws an outline on the local screen.

using System.Collections.Generic;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Sets.Domain;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Sets.Infrastructure;

/// <summary>The selection of the set copy. Main thread only.</summary>
internal sealed class SetSelection
{
    private const float ConnectedRadius = 40f;
    private const float OutlinePixels = 3f;
    private static readonly Color OutlineColor = new(1f, 0.85f, 0.2f, 1f);
    private readonly List<Piece> _pieces = new();

    internal IReadOnlyList<Piece> Pieces => _pieces;

    /// Adds or removes the piece. Expected outcome: true when the selection changed.
    internal bool Toggle(Piece piece)
    {
        bool changed = SetPieces.IsCrystal(piece) && SetRules.Toggle(_pieces, piece);
        if (changed)
        {
            Mark(piece, _pieces.Contains(piece));
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetSelection.Toggle: returns {changed}, {_pieces.Count} selected");
        }

        return changed;
    }

    /// Adds every crystal piece joined to this one by snap points. Expected outcome: how many were added.
    internal int AddConnected(Piece start)
    {
        int before = _pieces.Count;
        if (SetPieces.IsCrystal(start))
        {
            List<Piece> near = SetPieces.Near(start.transform.position, ConnectedRadius);
            var points = new List<IReadOnlyList<SetPoint>>(near.Count);
            foreach (Piece piece in near)
            {
                points.Add(SetPieces.SnapPoints(piece));
            }

            int from = near.IndexOf(start);
            List<int> joined = from >= 0
                ? SetGeometry.Connected(points.Count, from, SetRules.MaxPieces,
                    (one, other) => SetGeometry.Touch(points[one], points[other]))
                : new List<int>();
            foreach (int index in joined)
            {
                Piece piece = near[index];
                if (!_pieces.Contains(piece) && SetRules.Toggle(_pieces, piece))
                {
                    Mark(piece, _pieces.Contains(piece));
                }
            }
        }

        int added = _pieces.Count - before;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetSelection.AddConnected: returns {added}");
        }

        return added;
    }

    /// Drops pieces that were removed from the world, then empties the list and its outlines when asked.
    internal void Prune()
    {
        int gone = _pieces.RemoveAll(piece => piece == null);
        if (gone > 0 && RuleLog.IsOn())
        {
            ModLog.Verbose($"SetSelection.Prune: {gone} piece(s) no longer exist");
        }
    }

    internal void Clear()
    {
        foreach (Piece piece in _pieces)
        {
            if (piece != null)
            {
                Mark(piece, false);
            }
        }

        int count = _pieces.Count;
        _pieces.Clear();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetSelection.Clear: {count} piece(s) let go");
        }
    }

    private static void Mark(Piece piece, bool selected)
    {
        if (selected)
        {
            KyOutline.Show(piece.gameObject, OutlineColor, OutlinePixels, false);
        }
        else
        {
            KyOutline.Hide(piece.gameObject);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetSelection.Mark: {piece.name} selected={selected}");
        }
    }
}
