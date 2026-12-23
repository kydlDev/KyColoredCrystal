// ModInstaller.cs - The start and the end of the mod: its page in the F6 menu and its features.

using System.Collections.Generic;
using BepInEx.Configuration;
using KyColoredCrystal.Features.Brush.Infrastructure;
using KyColoredCrystal.Features.Look.Infrastructure;
using KyColoredCrystal.Features.Pieces.Infrastructure;
using KyColoredCrystal.Features.Sets.Infrastructure;
using KyColoredCrystal.Presentation.Hub.Registration;
using KydlCore.Common;
using KydlCore.Core;
using KydlCore.Features.Hub.Contracts;

namespace KyColoredCrystal.Bootstrap;

/// <summary>
///     Starts and stops the mod: its page in the F6 menu and its features (through KydlCore's KyModInstaller).
/// </summary>
internal sealed class ModInstaller : KyModInstaller
{
    private const int SettingsPlace = 100;

    internal ModInstaller(ConfigFile config) : base(Plugin.ModGuid, Plugin.ModName, config)
    {
        ModLog.Verbose($"ModInstaller: made for {Title}");
    }

    internal static ModInstaller Current => Find<ModInstaller>();

    /// <inheritdoc />
    protected override int SettingsOrder => SettingsPlace;

    /// <inheritdoc />
    protected override string SettingsTitle => Loc.T("kycoloredcrystal_tab_settings");

    /// <inheritdoc />
    protected override IEnumerable<IFeature> CreateFeatures()
    {
        IFeature[] features = new IFeature[]
        {
            new LookFeature(),
            new BrushFeature(),
            new SetFeature(),
            new PiecesFeature()
        };
        ModLog.Verbose($"ModInstaller.CreateFeatures: returns {features.Length} feature(s)");
        return features;
    }

    /// <inheritdoc />
    protected override bool RegisterPage()
    {
        bool groupsReady = HubTabs.PrepareGroups();
        bool pageAdded = base.RegisterPage();
        bool added = groupsReady && pageAdded;
        ModLog.Verbose($"ModInstaller.RegisterPage: returns {added}");
        return added;
    }
}
