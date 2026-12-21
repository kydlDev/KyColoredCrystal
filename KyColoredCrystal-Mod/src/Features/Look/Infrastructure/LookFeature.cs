// LookFeature.cs - the look feature: shows the saved look of every crystal piece and takes live repaints.

using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Look.Domain;
using KydlCore.Common;
using KydlCore.Core;
using UnityEngine;

namespace KyColoredCrystal.Features.Look.Infrastructure;

/// <summary>
///     The adapter of the look feature. While it runs, every crystal piece that wakes up (is loaded or placed) reads
///     its saved look from the ZDO and shows it, and listens for the repaint message. Gate: Enable Mod only. A piece
///     that was never painted is not touched at all (the vanilla look, no cost).
/// </summary>
internal sealed class LookFeature : IFeature
{
    internal const string FeatureId = "look";

    /// True while the feature runs; the Harmony patch reads it before anything else (rule 38: no work when off).
    internal static bool Active { get; private set; }

    public string Id => FeatureId;

    public bool IsEnabled()
    {
        bool enabled = ModSettings.FeatureOn(null);
        if (ModLog.IsDue("LookFeature.IsEnabled", RuleLog.DetailSeconds))
        {
            ModLog.Every("LookFeature.IsEnabled", RuleLog.DetailSeconds, $"LookFeature.IsEnabled: returns {enabled}");
        }

        return enabled;
    }

    public bool Start()
    {
        Active = true;
        ModLog.State("look feature", "stopped", "started", "pieces show their saved look from now on");
        return Active;
    }

    public bool Stop()
    {
        Active = false;
        ModLog.State("look feature", "started", "stopped", "pieces already shown keep their look until reloaded");
        return !Active;
    }

    /// Called by the Harmony patch after a piece woke up. Does nothing for other pieces and when the feature is off:
    /// the cheap checks come first and no text is built unless the debug log is on (rule 38).
    internal static void OnPieceAwake(Piece piece)
    {
        bool crystal = Active && piece != null && CrystalLookRules.AppliesTo(piece.name);
        ZNetView view = null;
        if (crystal)
        {
            view = piece.GetComponent<ZNetView>();
        }

        bool attached = view != null && view.IsValid();
        if (attached)
        {
            Attach(piece.gameObject, view);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookFeature.OnPieceAwake: crystal={crystal}, attached={attached}");
        }
    }

    private static void Attach(GameObject root, ZNetView view)
    {
        view.Register<string>(LookStorage.RpcName, (_, text) => Show(root, text));
        string stored = LookStorage.Read(view);
        if (!string.IsNullOrEmpty(stored))
        {
            Show(root, stored);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookFeature.Attach: {root.name} listens, stored look {RuleLog.Shown(stored)}");
        }
    }

    /// Expected outcome: the piece shows the look the text asks for; an empty text sent by a repaint puts the vanilla
    /// look back; unreadable text is reported and ignored.
    private static void Show(GameObject root, string text)
    {
        int slots = 0;
        string note = "piece gone or feature stopped";
        if (root != null && Active)
        {
            OperationResponse<CrystalLook> look = CrystalLookRules.ForRepaint(text);
            note = look.Reason;
            if (look.IsSuccess)
            {
                slots = LookRenderers.Apply(root, look.Value);
            }
            else
            {
                ModLog.Warn($"LookFeature.Show: look ignored - {look.Reason}: {RuleLog.Shown(text)}");
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookFeature.Show: {slots} crystal material slot(s) set ({note})");
        }
    }
}
