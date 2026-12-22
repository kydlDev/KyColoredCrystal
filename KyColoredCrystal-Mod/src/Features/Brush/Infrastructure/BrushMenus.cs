// BrushMenus.cs - remembers whether a brush colour was chosen in F6, and opens the menu for one single piece.
// kydl:read-only-observer - it only opens a menu page and remembers the clicked piece.

using System;
using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Presentation.Hub.Registration;
using KydlCore.Common;
using KydlCore.Features.Hub.Contracts;

namespace KyColoredCrystal.Features.Brush.Infrastructure;

/// <summary>
///     Two ways to paint (user 2026-12-22). Left click paints with the colour chosen in the F6 menu; opening F6 with
///     the brush in hand forgets it until a new one is saved. Middle click opens the menu for the clicked piece only;
///     its values are gone when the menu closes and never touch the remembered colour.
/// </summary>
internal static class BrushMenus
{
    private static bool _wasOpen;

    /// True while left click has a colour to paint with.
    internal static bool Chosen { get; private set; }

    /// The piece the middle-click menu is for; null when the menu is the normal Brush tab (or the piece is gone).
    internal static Piece Target { get; private set; }

    /// The brush feature starts: a colour other than white in the settings was chosen earlier.
    internal static void Start()
    {
        Chosen = !string.Equals(ModSettings.BrushColor.Value, BrushRules.White, StringComparison.OrdinalIgnoreCase);
        ModSettings.BrushColor.SettingChanged -= OnColourChanged;
        ModSettings.BrushColor.SettingChanged += OnColourChanged;
        ModLog.Verbose($"BrushMenus.Start: chosen={Chosen}");
    }

    internal static void Stop()
    {
        ModSettings.BrushColor.SettingChanged -= OnColourChanged;
        Target = null;
        ModLog.Verbose($"BrushMenus.Stop: chosen={Chosen}");
    }

    /// A design was saved in F6 or copied from a piece.
    internal static void Remember()
    {
        Chosen = true;
        ModLog.Verbose($"BrushMenus.Remember: chosen={Chosen}, colour {ModSettings.BrushColor.Value}");
    }

    /// Expected outcome: true when left click may paint; otherwise the player is told to choose a colour (only when a
    /// crystal piece was clicked).
    internal static bool ReadyToPaint(Piece piece)
    {
        if (!Chosen && IsCrystal(piece))
        {
            BrushActions.Tell(Loc.T("kycoloredcrystal_brush_choose_first"));
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushMenus.ReadyToPaint: returns {Chosen}");
        }

        return Chosen;
    }

    /// Middle click. Expected outcome: true when the menu for this one piece opened.
    internal static bool OpenFor(Piece piece)
    {
        bool crystal = IsCrystal(piece);
        bool may = BrushRules.MayPaint(ModSettings.AllowPlayerPaint.Value, KyAdmin.IsLocalAdmin);
        bool opens = crystal && may;
        if (opens)
        {
            Target = piece;
            KyHub.OpenGroup(Plugin.ModGuid, HubTabs.BrushGroup);
        }
        else if (crystal)
        {
            BrushActions.Tell(Loc.T(BrushRules.LockedText));
        }
        else
        {
            // not a crystal piece: nothing to design
        }

        ModLog.Verbose($"BrushMenus.OpenFor: crystal={crystal}, may={may}, returns {opens}");
        return opens;
    }

    /// Once per frame: sees the menu open and close, whoever opened it.
    internal static void Watch(bool brushInHand)
    {
        bool open = KyHub.IsOpen;
        if (open != _wasOpen)
        {
            _wasOpen = open;
            Chosen = Chosen && !(open && brushInHand && Target == null);
            Target = open ? Target : null;
            ModLog.Verbose($"BrushMenus.Watch: menu open={open}, brush={brushInHand}, chosen={Chosen}");
        }
    }

    private static bool IsCrystal(Piece piece)
    {
        bool crystal = piece != null && CrystalLookRules.AppliesTo(piece.name);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushMenus.IsCrystal: returns {crystal}");
        }

        return crystal;
    }

    private static void OnColourChanged(object sender, EventArgs e)
    {
        Remember();
        ModLog.Verbose($"BrushMenus.OnColourChanged: chosen={Chosen}");
    }
}
