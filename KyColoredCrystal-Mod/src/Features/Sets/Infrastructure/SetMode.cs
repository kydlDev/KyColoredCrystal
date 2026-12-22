// SetMode.cs - the brush's set copy mode: pick pieces, carry them, place them. Only the local player uses it.

using System;
using System.Collections.Generic;
using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Infrastructure;
using KyColoredCrystal.Features.Sets.Domain;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Sets.Infrastructure;

/// <summary>
///     The mode key switches the brush between painting and set copy. In set copy the attack picks or drops the piece
///     in view; the connected key takes everything joined to it; the carry key turns the selection into a preview
///     (again: back to picking); then the attack builds it.
/// </summary>
internal static class SetMode
{
    // one click is one action: the game keeps retrying a queued attack for half a second
    private const float ClickSeconds = 0.6f;
    private static readonly SetSelection Selection = new();
    private static SetGhost _ghost;
    private static float _lastClick = float.NegativeInfinity;
    private static bool _released = true;

    internal static bool On { get; private set; }

    internal static bool Carrying => _ghost != null;

    internal static int Selected => Selection.Pieces.Count;

    /// "turn 22.5, copies 2, up True" of the carried preview, "none" without one (test hook).
    internal static string Preview => _ghost == null
        ? "none"
        : FormattableString.Invariant($"turn {_ghost.Turn}, copies {_ghost.Copies}, up {_ghost.Upwards}");

    /// The brush's attack while set copy is on. Expected outcome: true when the attack was used by set copy.
    internal static bool Attack(Player player)
    {
        bool used = On;
        bool click = used && _released && Time.time - _lastClick >= ClickSeconds;
        if (click)
        {
            _lastClick = Time.time;
            _released = false;
        }

        if (click && _ghost != null)
        {
            SetPlacer.Place(player, _ghost);
        }
        else if (click && Selection.Toggle(BrushActions.LookedAt()))
        {
            BrushActions.Tell(Loc.T("kycoloredcrystal_set_selected") + Selected);
        }
        else
        {
            // painting mode, or nothing to pick in view
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetMode.Attack: returns {used}");
        }

        return used;
    }

    /// Called every frame of the local player. Everything is dropped when the brush leaves the hand.
    internal static void Update(Player player)
    {
        bool holds = BrushActions.Holds(player);
        _released = _released || (!ZInput.GetButton("Attack") && !ZInput.GetButton("JoyAttack"));
        if (ModLog.IsDue("SetMode.Update", RuleLog.DetailSeconds))
        {
            ModLog.Every("SetMode.Update", RuleLog.DetailSeconds,
                $"SetMode.Update: brush {holds}, set copy {On}, selected {Selected}, carrying {Carrying}");
        }

        if (On && !holds)
        {
            Leave();
        }
        else if (holds && ModSettings.SetModeKey.Pressed())
        {
            Switch();
        }
        else if (holds && On)
        {
            Selection.Prune();
            ReadKeys();
        }
        else
        {
            // painting, or no brush
        }
    }

    /// Switches between painting and set copy.
    internal static void Switch()
    {
        if (On)
        {
            Leave();
        }
        else
        {
            On = true;
        }

        BrushActions.Tell(Loc.T(On ? "kycoloredcrystal_set_on" : "kycoloredcrystal_set_off"));
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetMode.Switch: set copy on={On}");
        }
    }

    internal static void Leave()
    {
        Drop();
        Selection.Clear();
        On = false;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetMode.Leave: back to painting, on={On}, selected {Selected}");
        }
    }

    /// Carries the selection as a preview, or goes back to picking. Expected outcome: true when carrying.
    internal static bool Carry()
    {
        if (_ghost != null)
        {
            Drop();
        }
        else if (Selected > 0)
        {
            SetPoint size;
            List<SetEntry> entries = SetPieces.Capture(Selection.Pieces, out size);
            Selection.Clear();
            _ghost = new SetGhost(entries, size);
        }
        else
        {
            BrushActions.Tell(Loc.T("kycoloredcrystal_set_empty"));
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"SetMode.Carry: carrying {Carrying}");
        }

        return Carrying;
    }

    private static void Drop()
    {
        bool had = _ghost != null;
        _ghost?.Destroy();
        _ghost = null;
        if (had && RuleLog.IsOn())
        {
            ModLog.Verbose($"SetMode.Drop: preview dropped, carrying={Carrying}");
        }
    }

    private static void ReadKeys()
    {
        if (ModSettings.SetCarryKey.Pressed())
        {
            Carry();
        }
        else if (_ghost == null)
        {
            if (ModSettings.SetConnectedKey.Pressed())
            {
                Selection.AddConnected(BrushActions.LookedAt());
                BrushActions.Tell(Loc.T("kycoloredcrystal_set_selected") + Selected);
            }
        }
        else
        {
            ReadCarryKeys();
            _ghost.Follow();
        }

        if (ModLog.IsDue("SetMode.ReadKeys", RuleLog.DetailSeconds))
        {
            ModLog.Every("SetMode.ReadKeys", RuleLog.DetailSeconds, $"SetMode.ReadKeys: carrying {Carrying}");
        }
    }

    private static void ReadCarryKeys()
    {
        if (ModSettings.SetTurnLeftKey.Pressed())
        {
            _ghost.TurnBy(-1);
        }

        if (ModSettings.SetTurnRightKey.Pressed())
        {
            _ghost.TurnBy(1);
        }

        if (ModSettings.SetMoreKey.Pressed())
        {
            _ghost.CopiesBy(1);
        }

        if (ModSettings.SetFewerKey.Pressed())
        {
            _ghost.CopiesBy(-1);
        }

        if (ModSettings.SetDirectionKey.Pressed())
        {
            _ghost.FlipDirection();
        }

        if (ModLog.IsDue("SetMode.ReadCarryKeys", RuleLog.DetailSeconds))
        {
            ModLog.Every("SetMode.ReadCarryKeys", RuleLog.DetailSeconds,
                $"SetMode.ReadCarryKeys: turn {_ghost.Turn}, copies {_ghost.Copies}");
        }
    }
}
