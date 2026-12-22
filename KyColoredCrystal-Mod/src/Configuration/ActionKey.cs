// ActionKey.cs - one action of the brush: the keyboard key and the gamepad buttons that start it.

using System;
using HarmonyLib;
using KyColoredCrystal.Core;
using KydlCore.Common;
using KydlCore.Features.Hub.Contracts;

namespace KyColoredCrystal.Configuration;

/// <summary>
///     KydlCore reads both. A key (KyKey) already waits while the game takes no input; the gamepad combo does not, so
///     that is asked here: no action while the F6 menu, the inventory, the map or the chat is open.
/// </summary>
internal sealed class ActionKey
{
    // Player.TakeInput is protected; built on first use, so the settings can be bound in a test without the game
    private static readonly Lazy<Func<Player, bool>> TakesInput = new(() =>
        AccessTools.MethodDelegate<Func<Player, bool>>(AccessTools.Method(typeof(Player), "TakeInput")));

    internal ActionKey(KyKey key, KyPadCombo pad)
    {
        Key = key;
        Pad = pad;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ActionKey: {pad.Id} is {pad.Shown}");
        }
    }

    internal KyKey Key { get; }

    internal KyPadCombo Pad { get; }

    /// Expected outcome: true in the frame the key or the gamepad combo was pressed and the game takes input.
    internal bool Pressed()
    {
        bool key = Key.Pressed();
        bool pad = Pad.Down() && !KyHub.IsOpen && Player.m_localPlayer != null &&
                   TakesInput.Value(Player.m_localPlayer);
        if ((key || pad) && RuleLog.IsOn())
        {
            ModLog.Verbose($"ActionKey.Pressed: {Pad.Id}, keyboard {key}, gamepad {pad}");
        }

        return key || pad;
    }
}
