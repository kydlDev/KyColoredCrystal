// LookStorage.cs - where a piece keeps its look: a string in its ZDO, and the message that refreshes everybody.

using KyColoredCrystal.Core;
using KydlCore.Common;

namespace KyColoredCrystal.Features.Look.Infrastructure;

/// <summary>
///     The look of a piece is the text of <c>CrystalLookRules.Text</c> in the piece's ZDO. The server saves every ZDO
///     value with the world, so a player who joins later reads it when the piece loads, whether or not the painter or
///     the owner is online (D-013). Painting claims ownership first (only the owner's writes are sent), then writes,
///     then sends one routed message to every player who has the piece, so they refresh at once.
/// </summary>
internal static class LookStorage
{
    internal const string RpcName = "KyColoredCrystal_Look";
    internal const string ZdoKey = "KyColoredCrystal_look";
    private static readonly int KeyHash = ZdoKey.GetStableHashCode();

    /// Expected outcome: the stored look text, "" when the piece was never painted.
    internal static string Read(ZNetView view)
    {
        string text = view.GetZDO().GetString(KeyHash);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookStorage.Read: returns {RuleLog.Shown(text)} (line 25)");
        }

        return text;
    }

    /// Expected outcome: true when the text was stored and the refresh message was sent; false for a piece without a
    /// valid ZDO or without a running routed-RPC system (nothing is changed then).
    internal static bool Write(ZNetView view, string text)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookStorage.Write(view={RuleLog.Shown(view)}, text={RuleLog.Shown(text)})");
        }

        bool stored = view != null && view.IsValid() && ZRoutedRpc.instance != null;
        if (stored)
        {
            view.ClaimOwnership();
            ZDO zdo = view.GetZDO();
            zdo.Set(KeyHash, text);
            ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody, zdo.m_uid, RpcName, text);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookStorage.Write: returns {stored} (line 52)");
        }

        return stored;
    }
}
