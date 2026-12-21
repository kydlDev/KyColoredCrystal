// BrushPreview.cs - shows a brush look on the piece the player looks at, on this client only, for a few seconds.
// kydl:read-only-observer - it only changes the local look of one piece; nothing is stored, sent or spawned.

using System.Collections;
using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Features.Look.Infrastructure;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Brush.Infrastructure;

/// <summary>
///     The Preview buttons of the Brush tab: the look is put on the piece in the player's view through the same
///     renderer code the saved look uses, but not written to the piece (no network, no save). After a few seconds, or
///     when another preview starts, the piece shows its stored look again. Main thread only.
/// </summary>
internal static class BrushPreview
{
    private const float Seconds = 6f;
    private static Piece _shown;
    private static Coroutine _revert;

    /// Expected outcome: true when a piece in view showed the look (false: nothing in view or not a crystal piece).
    internal static bool Show(CrystalLook look)
    {
        Restore();
        Piece piece = BrushActions.LookedAt();
        bool shown = piece != null && CrystalLookRules.AppliesTo(piece.name) &&
                     LookRenderers.Apply(piece.gameObject, look) > 0;
        if (shown)
        {
            _shown = piece;
            _revert = Plugin.Instance.StartCoroutine(RevertLater());
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPreview.Show(look={CrystalLookRules.Text(look)}): returns {shown} (line 41)");
        }

        return shown;
    }

    /// Expected outcome: the previewed piece shows its stored look again (nothing to do when none is previewed).
    internal static void Restore()
    {
        Piece piece = _shown;
        _shown = null;
        if (_revert != null && Plugin.Instance != null)
        {
            Plugin.Instance.StopCoroutine(_revert);
        }

        _revert = null;
        if (piece != null)
        {
            ZNetView view = piece.GetComponent<ZNetView>();
            LookRenderers.Apply(piece.gameObject, BrushActions.OwnLook(view));
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPreview.Restore: piece {(piece != null ? piece.name : "<none>")}, returns (line 66)");
        }
    }

    private static IEnumerator RevertLater()
    {
        yield return new WaitForSeconds(Seconds);
        _revert = null;
        Restore();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPreview.RevertLater: {Seconds} s passed, returns (line 80)");
        }
    }
}
