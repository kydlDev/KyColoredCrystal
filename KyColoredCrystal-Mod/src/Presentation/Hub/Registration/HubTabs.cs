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
    internal const string SettingsId = "settings", BrushId = "brush";
    internal const string BrushGroup = "Brush";
    private const string AdminGroup = "Admin";

    private const int SettingsOrder = 100;

    /// True while the brush page is registered (test hooks).
    internal static bool HasBrushPage { get; private set; }

    /// Once from ModInstaller.Install: the mod's title and its settings tab. Expected outcome: the settings tab is
    /// registered.
    internal static bool RegisterModPage(ConfigFile config)
    {
        KyHub.SetModTitle(Plugin.ModGuid, Plugin.ModName);
        KyConfigText.RegisterTabs("Settings", BrushGroup, "Controls",
            AdminGroup); // tab titles come from English.json (1.3.0)
        KyHub.SetGroupVisible(Plugin.ModGuid, AdminGroup, AdminTabShown);
        KyTab settings = KyHub.AddTab(Plugin.ModGuid, SettingsId, Loc.T("kycoloredcrystal_tab_settings"),
            () => KyHub.ConfigEntries(config),
            SettingsOrder);
        ModLog.Verbose("HubTabs: title + settings tab " + (settings != null ? "registered" : "FAILED"));
        return settings != null;
    }

    /// The brush feature's page (its Start): the colour wheel, tint and glass sit at the top of the "Brush" category
    /// tab of the settings and draw all its settings, so there is one Brush tab. Expected outcome: the page is
    /// registered.
    internal static bool AddBrushTab(Func<BrushPage> page)
    {
        HasBrushPage = KyHub.SetGroupPanel(Plugin.ModGuid, BrushGroup,
            () => BrushTabView.Build(k => Loc.T(k), page()), section => section == BrushGroup, true);
        ModLog.Verbose("HubTabs: brush page " + (HasBrushPage ? "registered" : "FAILED"));
        return HasBrushPage;
    }

    /// The brush feature's Stop. Expected outcome: the page is gone (true also when it was never there).
    internal static bool RemoveBrushTab()
    {
        bool removed = KyHub.RemoveGroupPanel(Plugin.ModGuid, BrushGroup);
        HasBrushPage = false;
        ModLog.Verbose($"HubTabs.RemoveBrushTab: page removed {removed}");
        return !HasBrushPage;
    }

    /// The "Admin" category tab is left out for players of a server who are not its admins.
    private static bool AdminTabShown()
    {
        bool shown = ZNet.instance == null || KyAdmin.IsLocalAdmin;
        ModLog.Verbose($"HubTabs.AdminTabShown: returns {shown}");
        return shown;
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
