// HubTabs.cs - what this mod declares to the KydlCore KY hub (F6).

using System;
using BepInEx.Configuration;
using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Ui;
using KydlCore.Common;
using KydlCore.Features.Hub.Contracts;

namespace KyColoredCrystal.Presentation.Hub.Registration;

/// <summary>
///     What this mod puts into the KY hub of KydlCore (F6) - the mod DECLARES its page here, KydlCore draws it . There
///     is NO menu key, window or input lock in this mod: KydlCore owns them. Row 1 of the hub shows this mod
///     (SetModTitle), row 2 its tabs. The settings tab is always there; a feature's own tab is added by its Start and
///     removed by its Stop (FeatureRegistry), so a feature that is switched off leaves no stale tab behind. What a tab
///     DRAWS is a view in the Unity project
///     (KyColoredCrystal-Unity/Assets/KyColoredCrystal_UI/Runtime);
///     what it SHOWS (values, callbacks) comes from src/Presentation/Hub/ViewModels.
/// </summary>
internal static class HubTabs
{
    internal const string ExampleId = "example", SettingsId = "settings", BrushId = "brush";

    // the brush tab sits after the example tab and before the settings tab
    private const int BrushOrder = 10;

    // the example tab takes the default order 0 (first); the settings tab goes last
    private const int SettingsOrder = 100;

    /// Once from ModInstaller.Install: the mod's title and its settings tab. Expected outcome: the settings tab is
    /// registered.
    internal static bool RegisterModPage(ConfigFile config)
    {
        KyHub.SetModTitle(Plugin.ModGuid, Plugin.ModName);
        KyConfigText.RegisterTabs("Settings", "Brush"); // the tab title is translatable through English.json (1.3.0)
        KyTab settings = KyHub.AddTab(Plugin.ModGuid, SettingsId, Loc.T("kycoloredcrystal_tab_settings"),
            () => KyHub.ConfigEntries(config),
            SettingsOrder);
        ModLog.Verbose("HubTabs: title + settings tab " + (settings != null ? "registered" : "FAILED"));
        return settings != null;
    }

    /// The example feature's tab (its Start). `page` builds the view model each time the tab is opened. Expected
    /// outcome: the tab is registered.
    internal static bool AddExampleTab(Func<ExamplePage> page)
    {
        KyTab tab = KyHub.AddTab(Plugin.ModGuid, ExampleId, Loc.T("kycoloredcrystal_tab_example"),
            () => ExampleTabView.Build(k => Loc.T(k), page()));
        ModLog.Verbose("HubTabs: example tab " + (tab != null ? "registered" : "FAILED"));
        return tab != null;
    }

    /// The brush feature's tab (its Start): colour wheel, opacity, reflection. Expected outcome: the tab is registered.
    internal static bool AddBrushTab(Func<BrushPage> page)
    {
        KyTab tab = KyHub.AddTab(Plugin.ModGuid, BrushId, Loc.T("kycoloredcrystal_tab_brush"),
            () => BrushTabView.Build(k => Loc.T(k), page()), BrushOrder);
        ModLog.Verbose("HubTabs: brush tab " + (tab != null ? "registered" : "FAILED"));
        return tab != null;
    }

    /// The brush feature's Stop. Expected outcome: the tab is gone (true also when it was never there).
    internal static bool RemoveBrushTab()
    {
        bool removed = RemoveTab(BrushId);
        ModLog.Verbose($"HubTabs.RemoveBrushTab: returns {removed} - tab={BrushId}");
        return removed;
    }

    /// The example feature's Stop. Expected outcome: the tab is gone (true also when it was never there).
    internal static bool RemoveExampleTab()
    {
        bool removed = RemoveTab(ExampleId);
        ModLog.Verbose($"HubTabs.RemoveExampleTab: returns {removed} - tab={ExampleId}");
        return removed;
    }

    /// Mod unload: every tab of this mod is removed. Expected outcome: the settings tab is gone.
    internal static bool UnregisterModPage()
    {
        bool removed = RemoveTab(SettingsId);
        ModLog.Verbose($"HubTabs.UnregisterModPage: returns {removed} - tab={SettingsId}");
        return removed;
    }

    private static bool RemoveTab(string id)
    {
        bool removed = KyHub.RemoveTab(Plugin.ModGuid, id);
        bool gone = !KyHub.HasTab(Plugin.ModGuid, id);
        ModLog.Verbose("HubTabs: tab '" + id + "' " + (removed
            ? "removed"
            : "was not " +
              "registered") + (gone ? "" : " - STILL THERE"));
        return gone;
    }
}
