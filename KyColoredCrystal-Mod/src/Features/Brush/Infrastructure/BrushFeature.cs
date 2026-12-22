// BrushFeature.cs - the brush feature: the brush in the hand paints, opens the menu and copies.
// kydl:read-only-observer - it only reads the local player (held item); its one effect is to cancel that player's
// swing.

using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Sets.Infrastructure;
using KyColoredCrystal.Presentation.Hub.Registration;
using KyColoredCrystal.Presentation.Hub.ViewModels;
using KydlCore.Common;
using KydlCore.Core;
using KydlCore.Features.Hub.Contracts;
using UnityEngine;

namespace KyColoredCrystal.Features.Brush.Infrastructure;

/// <summary>
///     The adapter of the brush feature. The attack is taken over: with the brush in hand it paints the piece in view
///     instead of swinging, the second attack opens the menu for that piece, and a key copies its look into the brush
///     settings. The item itself is made by <see cref="BrushItem" />. Gate: Enable Mod only.
/// </summary>
internal sealed class BrushFeature : IFeature
{
    internal const string FeatureId = "brush";
    private const float StrokeSeconds = 0.4f;
    private static float _lastStroke = float.NegativeInfinity;

    // the game starts a queued attack again shortly after a click: only a new press or a held button is a stroke
    private static bool _pressed;
    private static bool _pressedMiddle;

    /// True while the feature runs; the Harmony patches read it before anything else (rule 38: no work when off).
    internal static bool Active { get; private set; }

    public string Id => FeatureId;

    public bool IsEnabled()
    {
        bool enabled = ModSettings.FeatureOn(null);
        if (ModLog.IsDue("BrushFeature.IsEnabled", RuleLog.DetailSeconds))
        {
            ModLog.Every("BrushFeature.IsEnabled", RuleLog.DetailSeconds, $"BrushFeature.IsEnabled: returns {enabled}");
        }

        return enabled;
    }

    public bool Start()
    {
        Active = true;
        BrushMenus.Start();
        bool tab = HubTabs.AddBrushTab(BrushPageModel.Build);
        KyPrefabs.WhenVanillaAvailable(BrushItem.Register);
        ModLog.State("brush feature", "stopped", "started",
            $"the brush paints, its hub tab added {tab}, the item is added when the game is ready");
        return Active && tab;
    }

    public bool Stop()
    {
        Active = false;
        BrushMenus.Stop();
        bool gone = HubTabs.RemoveBrushTab();
        ModLog.State("brush feature", "started", "stopped",
            $"the brush item stays registered but does nothing, hub tab removed {gone}");
        return !Active && gone;
    }

    /// Called from the attack patch. Expected outcome: false when the attack was taken over (the brush painted), true
    /// when the game may swing as usual.
    internal static bool AllowAttack(Humanoid humanoid, bool middle)
    {
        bool allow = true;
        if (Active && humanoid != null && humanoid == Player.m_localPlayer && BrushActions.Holds(humanoid))
        {
            if (middle)
            {
                Design();
            }
            else
            {
                Stroke();
            }

            allow = false;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushFeature.AllowAttack: returns {allow} (line 62)");
        }

        return allow;
    }

    // Left click: selects in set copy, otherwise paints with the colour chosen in F6.
    private static void Stroke()
    {
        bool asked = _pressed || ZInput.GetButton("Attack") || ZInput.GetButton("JoyAttack");
        if (asked && !KyHub.IsOpen && BrushRules.StrokeDue(Time.time, _lastStroke, StrokeSeconds))
        {
            _pressed = false;
            _lastStroke = Time.time;
            if (!SetFeature.Active || !SetMode.Attack(Player.m_localPlayer))
            {
                Piece piece = BrushActions.LookedAt();
                bool painted = BrushMenus.ReadyToPaint(piece) && BrushActions.Paint(piece);
                ModLog.Verbose($"BrushFeature.Stroke: painted={painted}");
            }
        }
    }

    // Middle click: the menu for the piece in view, once per press.
    private static void Design()
    {
        bool asked = _pressedMiddle && !KyHub.IsOpen && !SetMode.On;
        _pressedMiddle = false;
        bool opened = asked && BrushMenus.OpenFor(BrushActions.LookedAt());
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushFeature.Design: asked={asked}, opened={opened}");
        }
    }

    /// Called every frame for every player; only the local one is read.
    internal static void OnPlayerUpdate(Player player)
    {
        bool copied = Active && player == Player.m_localPlayer && UpdateLocal(player);
        if (copied && RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushFeature.OnPlayerUpdate: copied={copied} for {RuleLog.Shown(player)}");
        }
    }

    // Expected outcome: true when the copy key took over a look in this frame. The key is asked first, so a press made
    // without the brush is used up and does not copy later.
    private static bool UpdateLocal(Player player)
    {
        bool holds = BrushActions.Holds(player);
        ReadButtons(holds);
        if (SetFeature.Active)
        {
            SetMode.Update(player);
        }

        bool asked = ModSettings.CopyColorKey.Pressed() && holds && !SetMode.On;
        bool copied = asked && BrushActions.Copy(BrushActions.LookedAt());
        if (asked && RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushFeature.UpdateLocal: copy key, returns {copied}");
        }

        return copied;
    }

    private static void ReadButtons(bool brushInHand)
    {
        bool down = brushInHand && (ZInput.GetButtonDown("Attack") || ZInput.GetButtonDown("JoyAttack"));
        _pressed = brushInHand && (_pressed || (down && BrushRules.IsNewPress(Time.time, _lastStroke)));
        _pressedMiddle = brushInHand && (_pressedMiddle || ZInput.GetButtonDown("SecondaryAttack") ||
                                         ZInput.GetButtonDown("JoySecondaryAttack"));
        BrushMenus.Watch(brushInHand);
        if (ModLog.IsDue("BrushFeature.ReadButtons", RuleLog.DetailSeconds))
        {
            ModLog.Every("BrushFeature.ReadButtons", RuleLog.DetailSeconds,
                $"BrushFeature.ReadButtons: brush={brushInHand}, pressed={_pressed}, middle={_pressedMiddle}");
        }
    }
}
