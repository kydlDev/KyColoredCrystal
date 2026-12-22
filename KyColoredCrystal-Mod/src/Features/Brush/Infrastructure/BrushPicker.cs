// BrushPicker.cs - the first click after taking the brush in hand opens the Brush tab for the clicked piece.
// kydl:read-only-observer - it only opens a menu page and remembers the clicked piece.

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
///     The player picks the brush colour before the first stroke: the first click on a crystal piece opens the Brush
///     tab, Save there also paints that piece, and the next clicks paint. Putting the brush away starts over.
/// </summary>
internal static class BrushPicker
{
    private static bool _opened;

    /// The piece clicked to open the tab; null when none (or it is gone).
    internal static Piece Target { get; private set; }

    /// Expected outcome: true when the click opened the tab (it does not paint then).
    internal static bool Click(Piece piece)
    {
        bool crystal = piece != null && CrystalLookRules.AppliesTo(piece.name);
        bool may = BrushRules.MayPaint(ModSettings.AllowPlayerPaint.Value, KyAdmin.IsLocalAdmin);
        bool opens = BrushRules.ClickOpensTab(ModSettings.BrushOpensTab.Value, _opened, crystal && may);
        Target = opens ? piece : null;
        if (opens)
        {
            _opened = true;
            KyHub.OpenGroup(Plugin.ModGuid, HubTabs.BrushGroup);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushPicker.Click: crystal={crystal}, may={may}, returns {opens}");
        }

        return opens;
    }

    /// The brush left the hand: the next time it is taken the first click opens the tab again.
    internal static void PutAway()
    {
        if (_opened)
        {
            _opened = false;
            Target = null;
            ModLog.Verbose($"BrushPicker.PutAway: opened={_opened}, the next first click opens the tab again");
        }
    }
}
