// HubTestHooks.cs - the DrakesTestLab hooks that open and scroll this mod's page in the F6 menu.

using System.Linq;
using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Presentation.Hub.Registration;
using KydlCore.Common;
using KydlCore.Features.Hub.Contracts;
using KydlCore.Ui;
using UnityEngine;
using UnityEngine.UIElements;

namespace KyColoredCrystal.Testing.TestHooks;

/// <summary>For pictures of a page that is longer than the window.</summary>
internal static class HubTestHooks
{
    /// Opens the F6 menu on the Brush tab.
    [TestHook("KyColoredCrystal.hub.brushTab")]
    private static bool OpenBrushTab()
    {
        KyHub.OpenGroup(Plugin.ModGuid, HubTabs.BrushGroup);
        ModLog.Verbose($"HubTestHooks.OpenBrushTab: open {KyHub.IsOpen}");
        return KyHub.IsOpen;
    }

    /// Scrolls the open F6 page: 0 = top, 1 = bottom. Returns how many KydlCore scroll areas were moved.
    [TestHook("KyColoredCrystal.hub.scroll")]
    private static int Scroll(float part)
    {
        var areas = Resources.FindObjectsOfTypeAll<UIDocument>().Where(document => document.rootVisualElement != null)
            .SelectMany(document => document.rootVisualElement.Query("kydl-scroll").ToList())
            .Select(element => element.userData).OfType<UiScroll>().ToList();
        foreach (UiScroll area in areas)
        {
            area.ScrollTo((area.Content.layout.height - area.Root.layout.height) * part);
        }

        ModLog.Verbose($"HubTestHooks.Scroll({part}): {areas.Count} area(s)");
        return areas.Count;
    }
}
