// PiecesFeature.cs - the pieces feature: adds the mod's own crystal walls (sizes and thicknesses) to the hammer.
// kydl:read-only-observer - it only adds new prefabs; no player or creature is touched.

using System;
using System.Collections.Generic;
using HarmonyLib;
using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Pieces.Domain;
using KydlCore.Common;
using KydlCore.Core;
using KydlCore.Features.Items.Contracts;
using UnityEngine;

namespace KyColoredCrystal.Features.Pieces.Infrastructure;

/// <summary>
///     The adapter of the pieces feature (R2 b / c): once the game's prefabs exist, every own wall is cloned from the
///     vanilla crystal_wall_1x1, scaled, and handed to KydlCore, which puts it in the hammer's KY-Items tab. Gate:
///     Enable Mod only. Players without the mod see vanilla walls only (D-005).
/// </summary>
internal sealed class PiecesFeature : IFeature
{
    internal const string FeatureId = "pieces";
    private const float Half = 0.5f;
    private static readonly List<GameObject> Walls = new();
    private static readonly List<GameObject> Arches = new();
    private static bool _registered;

    internal static bool Active { get; private set; }

    public string Id => FeatureId;

    public bool IsEnabled()
    {
        bool enabled = ModSettings.FeatureOn(null);
        if (ModLog.IsDue("PiecesFeature.IsEnabled", RuleLog.DetailSeconds))
        {
            ModLog.Every("PiecesFeature.IsEnabled", RuleLog.DetailSeconds,
                $"PiecesFeature.IsEnabled: returns {enabled}");
        }

        return enabled;
    }

    public bool Start()
    {
        Active = true;
        ModSettings.CrystalSupport.SettingChanged -= OnSupportChanged;
        ModSettings.CrystalSupport.SettingChanged += OnSupportChanged;
        ModSettings.EnableArchFillers.SettingChanged -= OnArchSwitchChanged;
        ModSettings.EnableArchFillers.SettingChanged += OnArchSwitchChanged;
        ModSettings.FreeCrafting.SettingChanged -= OnFreeChanged;
        ModSettings.FreeCrafting.SettingChanged += OnFreeChanged;
        KyPrefabs.WhenVanillaAvailable(Register);
        ApplySupport(); // after Enable Mod was off and on again the walls follow the setting again
        ModLog.State("pieces feature", "stopped", "started", "the own walls are added when the game is ready");
        return Active;
    }

    public bool Stop()
    {
        Active = false;
        ModSettings.CrystalSupport.SettingChanged -= OnSupportChanged;
        ModSettings.EnableArchFillers.SettingChanged -= OnArchSwitchChanged;
        ModSettings.FreeCrafting.SettingChanged -= OnFreeChanged;
        ApplyFreeCrafting();
        ApplySupport();
        ModLog.State("pieces feature", "started", "stopped", "the own walls stay registered until the game restarts");
        return !Active;
    }

    private static void Register()
    {
        int accepted = 0;
        int total = 0;
        if (!_registered)
        {
            var failed = new List<string>();
            foreach (PieceVariant variant in CrystalPieceRules.All())
            {
                total++;
                GameObject prefab = CrystalPieceBuilder.Build(variant);
                if (prefab == null)
                {
                    failed.Add(CrystalPieceRules.PrefabName(variant.Size, variant.Thickness));
                    continue;
                }

                Walls.Add(prefab);
                CrystalStrength.Mark(prefab, SupportRules.VerticalLoss(variant.Size),
                    Vector3.up * (variant.Size * Half));
                KyResult result = KyItems.Contribute(CrystalPieceBuilder.Contribution(prefab, variant));
                if (result.Accepted)
                {
                    accepted++;
                }
                else
                {
                    failed.Add($"{prefab.name}: {result.Reason}");
                }
            }

            (int armed, int tried) = RegisterArches(failed);
            accepted += armed;
            total += tried;
            GameObject vanilla = KyPrefabs.Get(CrystalPieceRules.VanillaName);
            if (vanilla != null)
            {
                Walls.Add(vanilla);
                CrystalStrength.Mark(vanilla, SupportRules.VerticalLoss(1f), Vector3.up * Half);
            }

            ApplySupport();
            ApplyArchSwitch();
            _registered = failed.Count == 0;
            if (failed.Count > 0)
            {
                ModLog.Warn($"PiecesFeature.Register: {failed.Count} wall(s) not added: {string.Join("; ", failed)}");
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PiecesFeature.Register: {accepted} of {total} wall(s) accepted, registered {_registered}");
        }
    }

    // One filler per vanilla arch piece and thickness; the same hand-over to KydlCore as the walls.
    private static (int Accepted, int Total) RegisterArches(List<string> failed)
    {
        int accepted = 0;
        int total = 0;
        foreach (ArchSpec spec in ArchFillerRules.Specs())
        {
            foreach (int thickness in ArchFillerRules.Thicknesses)
            {
                total++;
                GameObject prefab = ArchFillerBuilder.Build(spec, thickness);
                if (prefab == null)
                {
                    failed.Add(ArchFillerRules.PrefabName(spec.Id, thickness));
                    continue;
                }

                Walls.Add(prefab);
                Arches.Add(prefab);
                (float x, float y) = ArchFillerRules.CentreOf(spec);
                CrystalStrength.Mark(prefab, SupportRules.VerticalLoss(ArchFillerRules.HeightOf(spec)),
                    new Vector3(x, y, 0f));
                KyResult result = KyItems.Contribute(ArchFillerBuilder.Contribution(prefab, spec, thickness));
                accepted += result.Accepted ? 1 : 0;
                if (!result.Accepted)
                {
                    failed.Add($"{prefab.name}: {result.Reason}");
                }
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"PiecesFeature.RegisterArches: {accepted} of {total} filler(s) accepted, returns (line 140)");
        }

        return (accepted, total);
    }

    private static void OnFreeChanged(object sender, EventArgs e)
    {
        int changed = ApplyFreeCrafting();
        ModLog.Verbose($"PiecesFeature.OnFreeChanged: {changed} piece(s) follow the setting");
    }

    /// Expected outcome: how many of the mod's own pieces (not the game's crystal wall) follow the admin's switch.
    internal static int ApplyFreeCrafting()
    {
        bool free = Active && ModSettings.FreeCrafting.Value;
        int changed = FreeCrafting.Apply(Walls.FindAll(wall =>
            wall != null && wall.name != CrystalPieceRules.VanillaName), free);
        ModLog.Verbose($"PiecesFeature.ApplyFreeCrafting: free={free}, returns {changed}");
        return changed;
    }

    private static void OnArchSwitchChanged(object sender, EventArgs e)
    {
        int changed = ApplyArchSwitch();
        ModLog.Verbose($"PiecesFeature.OnArchSwitchChanged: {changed} filler(s) follow the setting");
    }

    // Off: the hammer leaves the fillers out of its build menu (placed ones stay). Returns how many were set.
    private static int ApplyArchSwitch()
    {
        bool on = ModSettings.EnableArchFillers.Value;
        int set = 0;
        foreach (GameObject prefab in Arches)
        {
            Piece piece = prefab != null ? prefab.GetComponent<Piece>() : null;
            if (piece != null)
            {
                piece.m_enabled = on;
                set++;
            }
        }

        Player player = Player.m_localPlayer;
        if (player != null)
        {
            AccessTools.Method(typeof(Player), "UpdateAvailablePiecesList").Invoke(player, null);
        }

        ModLog.Verbose($"PiecesFeature.ApplyArchSwitch: on={on}, returns {set}");
        return set;
    }

    private static void OnSupportChanged(object sender, EventArgs e)
    {
        int changed = ApplySupport();
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PiecesFeature.OnSupportChanged: {changed} wall(s) follow the setting, returns {changed}");
        }
    }

    // Stone-like support while the feature runs and the setting is on; the vanilla values otherwise.
    private static int ApplySupport()
    {
        bool on = Active && ModSettings.CrystalSupport.Value;
        int changed = SupportApplier.Apply(Walls, on);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"PiecesFeature.ApplySupport: on={on}, returns {changed}");
        }

        return changed;
    }
}
