// SetGhost.cs - the preview of the carried set: local stand-ins that follow the view and snap to what is built.
// kydl:read-only-observer - the stand-ins exist only on this screen (no ZDO).

using System.Collections.Generic;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Features.Look.Infrastructure;
using KyColoredCrystal.Features.Sets.Domain;
using KydlCore.Common;
using KydlCore.Core;
using UnityEngine;

namespace KyColoredCrystal.Features.Sets.Infrastructure;

/// <summary>The carried set. Children of one root: position = the set's anchor, rotation = the player's turn.</summary>
internal sealed class SetGhost
{
    private const float Reach = 30f;
    private const float Ahead = 8f;
    private const float MoveStep = 0.02f;
    private static readonly string[] HitLayers = { "piece", "piece_nonsolid", "static_solid", "Default", "terrain" };
    private readonly List<SetEntry> _entries;
    private readonly List<Transform> _ownPoints = new();
    private readonly List<GameObject> _parts = new();
    private readonly SetPoint _size;
    private Vector3 _lastAim;
    private float _lastTurn = -1f;
    private GameObject _root;
    private Vector3 _shift;

    internal SetGhost(List<SetEntry> entries, SetPoint size)
    {
        _entries = entries;
        _size = size;
        Build();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost: made from {entries.Count} piece(s), size {size}");
        }
    }

    internal float Turn { get; private set; }

    internal int Copies { get; private set; } = 1;

    internal bool Upwards { get; private set; }

    /// Expected outcome: every stand-in with the piece data it stands for, in the order they are placed.
    internal IEnumerable<(SetEntry Entry, Transform Part)> Parts()
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.Parts: {_parts.Count} part(s)");
        }

        for (int i = 0; i < _parts.Count; i++)
        {
            yield return (_entries[i % _entries.Count], _parts[i].transform);
        }
    }

    internal void TurnBy(int steps)
    {
        Turn = SetRules.Turned(Turn, steps);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.TurnBy({steps}): turn {Turn}");
        }
    }

    internal void CopiesBy(int step)
    {
        int copies = SetRules.Copies(Copies, step);
        if (copies != Copies)
        {
            Copies = copies;
            Rebuild();
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.CopiesBy({step}): copies {Copies}");
        }
    }

    internal void FlipDirection()
    {
        Upwards = !Upwards;
        Rebuild();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.FlipDirection: upwards {Upwards}");
        }
    }

    /// Follows the view; the snap search runs only when the aim or the turn changed.
    internal void Follow()
    {
        Vector3 aim = Aim();
        bool moved = (aim - _lastAim).sqrMagnitude > MoveStep * MoveStep || !Mathf.Approximately(Turn, _lastTurn);
        if (moved && _root != null)
        {
            _lastAim = aim;
            _lastTurn = Turn;
            _root.transform.SetPositionAndRotation(aim, Quaternion.Euler(0f, Turn, 0f));
            _shift = Snap();
            _root.transform.position = aim + _shift;
        }

        if (moved && RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.Follow: aim {aim}, snap shift {_shift}");
        }
    }

    internal void Destroy()
    {
        if (_root != null)
        {
            Object.Destroy(_root);
            _root = null;
        }

        _parts.Clear();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.Destroy: preview removed, parts left {_parts.Count}");
        }
    }

    private static Vector3 Aim()
    {
        Vector3 aim = Vector3.zero;
        Transform view = GameCamera.instance != null ? GameCamera.instance.transform : null;
        if (view != null)
        {
            aim = Physics.Raycast(view.position, view.forward, out RaycastHit hit, Reach, LayerMask.GetMask(HitLayers),
                QueryTriggerInteraction.Ignore)
                ? hit.point
                : view.position + view.forward * Ahead;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.Aim: returns {aim}");
        }

        return aim;
    }

    private Vector3 Snap()
    {
        var own = new List<SetPoint>();
        foreach (Transform point in _ownPoints)
        {
            own.Add(SetPieces.Point(point.position));
        }

        var around = new List<Transform>();
        var pieces = new List<Piece>();
        float radius = Mathf.Max(_size.X, Mathf.Max(_size.Y, _size.Z)) * Copies + 1f;
        Piece.GetSnapPoints(_root.transform.position, radius, around, pieces);
        var world = new List<SetPoint>(around.Count);
        foreach (Transform point in around)
        {
            if (!point.IsChildOf(_root.transform))
            {
                world.Add(SetPieces.Point(point.position));
            }
        }

        Vector3 shift = SetPieces.Vector(SetGeometry.SnapShift(own, world, SetRules.SnapRange));
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.Snap: {own.Count} own, {world.Count} world point(s), shift {shift}");
        }

        return shift;
    }

    private void Rebuild()
    {
        Destroy();
        Build();
        _lastTurn = -1f;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.Rebuild: {_parts.Count} part(s)");
        }
    }

    private void Build()
    {
        _root = new GameObject("KY_SetGhost");
        _ownPoints.Clear();
        for (int copy = 0; copy < Copies; copy++)
        {
            Vector3 repeat = SetPieces.Vector(SetGeometry.RepeatOffset(_size, copy, Upwards));
            foreach (SetEntry entry in _entries)
            {
                AddPart(entry, repeat);
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.Build: {_parts.Count} part(s), {_ownPoints.Count} snap point(s)");
        }
    }

    private void AddPart(SetEntry entry, Vector3 repeat)
    {
        GameObject prefab = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(entry.Prefab) : null;
        if (prefab != null)
        {
            GameObject part = StandIn(prefab, _root.transform);
            part.transform.localPosition = entry.Offset + repeat;
            part.transform.localRotation = entry.Rotation;
            Still(part);
            OperationResponse<CrystalLook> look = CrystalLookRules.ForRepaint(entry.Look);
            if (look.IsSuccess)
            {
                LookRenderers.Apply(part, look.Value);
            }

            Piece piece = part.GetComponent<Piece>();
            if (piece != null)
            {
                var points = new List<Transform>();
                piece.GetSnapPoints(points);
                _ownPoints.AddRange(points);
            }

            _parts.Add(part);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.AddPart: {entry.Prefab} added {prefab != null}");
        }
    }

    // A copy without saved data: the game must not store it or send it to other players.
    private static GameObject StandIn(GameObject prefab, Transform parent)
    {
        ZNetView.m_forceDisableInit = true;
        GameObject part = Object.Instantiate(prefab, parent);
        ZNetView.m_forceDisableInit = false;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.StandIn: returns {part.name}");
        }

        return part;
    }

    // A stand-in must not collide, be hit, carry weight or be found as a built piece.
    private static void Still(GameObject part)
    {
        foreach (WearNTear wear in part.GetComponentsInChildren<WearNTear>())
        {
            Object.Destroy(wear);
        }

        foreach (Collider collider in part.GetComponentsInChildren<Collider>())
        {
            collider.enabled = false;
        }

        int ghost = LayerMask.NameToLayer("ghost");
        foreach (Transform child in part.GetComponentsInChildren<Transform>())
        {
            child.gameObject.layer = ghost;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetGhost.Still: {part.name} on layer {ghost}");
        }
    }
}
