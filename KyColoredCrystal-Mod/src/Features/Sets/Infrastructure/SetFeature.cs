// SetFeature.cs - the set copy feature: a mode of the KY Brush that copies placed crystal pieces (R4, T-010).

using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KydlCore.Common;
using KydlCore.Core;

namespace KyColoredCrystal.Features.Sets.Infrastructure;

/// <summary>The set copy, on and off with the mod (gate: Enable Mod). The work is in SetMode.</summary>
internal sealed class SetFeature : IFeature
{
    internal const string FeatureId = "sets";

    /// True while the feature runs; the brush's per-frame hand-over reads it first.
    internal static bool Active { get; private set; }

    public string Id => FeatureId;

    public bool IsEnabled()
    {
        bool enabled = ModSettings.FeatureOn(ModSettings.EnableCopyPaste);
        if (ModLog.IsDue("SetFeature.IsEnabled", RuleLog.DetailSeconds))
        {
            ModLog.Every("SetFeature.IsEnabled", RuleLog.DetailSeconds, $"SetFeature.IsEnabled: returns {enabled}");
        }

        return enabled;
    }

    public bool Start()
    {
        Active = true;
        KyKeyHints.Redraw(); // the set copy row of the brush hints shows again
        ModLog.State("set copy feature", "stopped", "started", "the KY Brush can copy sets of crystal pieces");
        return Active;
    }

    public bool Stop()
    {
        SetMode.Leave();
        Active = false;
        KyKeyHints.Redraw();
        ModLog.State("set copy feature", "started", "stopped", "selection and preview dropped");
        return !Active;
    }
}
