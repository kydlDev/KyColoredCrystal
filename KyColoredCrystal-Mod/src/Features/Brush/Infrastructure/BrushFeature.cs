// BrushFeature.cs - the brush feature: adds the KY Brush item and lets it paint and copy.
// kydl:read-only-observer - it only reads the local player (held item); its one effect is to cancel that player's
// swing.

using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Sets.Infrastructure;
using KyColoredCrystal.Presentation.Hub.Registration;
using KyColoredCrystal.Presentation.Hub.ViewModels;
using KydlCore.Common;
using KydlCore.Core;
using KydlCore.Features.Hub.Contracts;
using KydlCore.Features.Items.Contracts;
using UnityEngine;

namespace KyColoredCrystal.Features.Brush.Infrastructure;

/// <summary>
///     The adapter of the brush feature. The item is a copy of a vanilla one-hand item (placeholder look until the
///     Blender model exists, T-006), made with no crafting station from leather scraps and wood (D-009, D-011). The
///     attack is taken over: with the brush in hand it paints the piece in view instead of swinging. A second key
///     copies the look of the piece in view into the brush settings. Gate: Enable Mod only.
/// </summary>
internal sealed class BrushFeature : IFeature
{
    internal const string FeatureId = "brush";
    private const float StrokeSeconds = 0.4f;
    private static bool _registered;
    private static float _lastStroke = float.NegativeInfinity;

    // the game starts a queued attack again shortly after a click: only a new press or a held button is a stroke
    private static bool _pressed;
    private static bool _pressedMiddle;

    /// True while the feature runs; the Harmony patches read it before anything else (rule 38: no work when off).
    internal static bool Active { get; private set; }

    public string Id => FeatureId;

    public bool IsEnabled()
    {
        bool enabled = ModSettings.FeatureOn(null);
        if (ModLog.IsDue("BrushFeature.IsEnabled", RuleLog.DetailSeconds))
        {
            ModLog.Every("BrushFeature.IsEnabled", RuleLog.DetailSeconds, $"BrushFeature.IsEnabled: returns {enabled}");
        }

        return enabled;
    }

    public bool Start()
    {
        Active = true;
        BrushMenus.Start();
        bool tab = HubTabs.AddBrushTab(BrushPageModel.Build);
        KyPrefabs.WhenVanillaAvailable(Register);
        ModLog.State("brush feature", "stopped", "started",
            $"the brush paints, its hub tab added {tab}, the item is added when the game is ready");
        return Active && tab;
    }

    public bool Stop()
    {
        Active = false;
        BrushMenus.Stop();
        bool gone = HubTabs.RemoveBrushTab();
        ModLog.State("brush feature", "started", "stopped",
            $"the brush item stays registered but does nothing, hub tab removed {gone}");
        return !Active && gone;
    }

    /// Called from the attack patch. Expected outcome: false when the attack was taken over (the brush painted), true
    /// when the game may swing as usual.
    internal static bool AllowAttack(Humanoid humanoid, bool middle)
    {
        bool allow = true;
        if (Active && humanoid != null && humanoid == Player.m_localPlayer && BrushActions.Holds(humanoid))
        {
            if (middle)
            {
                Design();
            }
            else
            {
                Stroke();
            }

            allow = false;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushFeature.AllowAttack: returns {allow} (line 62)");
        }

        return allow;
    }

    // Left click: selects in set copy, otherwise paints with the colour chosen in F6.
    private static void Stroke()
    {
        bool asked = _pressed || ZInput.GetButton("Attack") || ZInput.GetButton("JoyAttack");
        if (asked && !KyHub.IsOpen && BrushRules.StrokeDue(Time.time, _lastStroke, StrokeSeconds))
        {
            _pressed = false;
            _lastStroke = Time.time;
            if (!SetFeature.Active || !SetMode.Attack(Player.m_localPlayer))
            {
                Piece piece = BrushActions.LookedAt();
                bool painted = BrushMenus.ReadyToPaint(piece) && BrushActions.Paint(piece);
                ModLog.Verbose($"BrushFeature.Stroke: painted={painted}");
            }
        }
    }

    // Middle click: the menu for the piece in view, once per press.
    private static void Design()
    {
        bool asked = _pressedMiddle && !KyHub.IsOpen && !SetMode.On;
        _pressedMiddle = false;
        bool opened = asked && BrushMenus.OpenFor(BrushActions.LookedAt());
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushFeature.Design: asked={asked}, opened={opened}");
        }
    }

    /// Called every frame of the local player. Cheap checks first: nothing happens unless the copy key went down.
    internal static void OnPlayerUpdate(Player player)
    {
        bool copied = false;
        if (Active && player == Player.m_localPlayer)
        {
            ReadButtons(BrushActions.Holds(player));
        }

        if (Active && player == Player.m_localPlayer && SetFeature.Active)
        {
            SetMode.Update(player);
        }

        if (Active && player == Player.m_localPlayer && ModSettings.CopyColorKey.Pressed() &&
            BrushActions.Holds(player) && !SetMode.On)
        {
            copied = BrushActions.Copy(BrushActions.LookedAt());
        }

        if (copied && RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushFeature.OnPlayerUpdate: copied={copied} for {RuleLog.Shown(player)}");
        }
    }

    private static void ReadButtons(bool brushInHand)
    {
        bool down = brushInHand && (ZInput.GetButtonDown("Attack") || ZInput.GetButtonDown("JoyAttack"));
        _pressed = brushInHand && (_pressed || (down && BrushRules.IsNewPress(Time.time, _lastStroke)));
        _pressedMiddle = brushInHand && (_pressedMiddle || ZInput.GetButtonDown("SecondaryAttack") ||
                                         ZInput.GetButtonDown("JoySecondaryAttack"));
        BrushMenus.Watch(brushInHand);
        if (ModLog.IsDue("BrushFeature.ReadButtons", RuleLog.DetailSeconds))
        {
            ModLog.Every("BrushFeature.ReadButtons", RuleLog.DetailSeconds,
                $"BrushFeature.ReadButtons: brush={brushInHand}, pressed={_pressed}, middle={_pressedMiddle}");
        }
    }

    // Makes the item (once) and hands it to KydlCore, which adds it and its recipe to the game.
    private static void Register()
    {
        bool done = _registered;
        string note = "already registered";
        if (!done)
        {
            GameObject prefab = KyPrefabs.Clone(BrushRules.ItemPrefab, BrushRules.BaseItem);
            ItemDrop drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
            if (drop != null)
            {
                drop.m_itemData.m_shared.m_name = BrushRules.DisplayName;
                drop.m_itemData.m_shared.m_description = Loc.T("kycoloredcrystal_brush_description");
                BrushLook.Apply(prefab);
                bool ownIcon = BrushLook.SetIcon(drop);
                ModLog.Verbose($"BrushFeature.Register: own inventory icon {ownIcon}");
                KyContribution contribution = Contribution(prefab);
                // KydlCore 1.3.0: station, level, amount and ingredients are settings (the brush is a mod item, G27)
                bool recipeBound = KyRecipeConfig.Bind(Plugin.Instance.Config, ModSync.Sync, contribution,
                    BrushRules.RecipeSection);
                KyConfigText.Register(Plugin.Instance.Config); // after a later Bind: the new settings get their texts
                KyResult result = KyItems.Contribute(contribution);
                _registered = result.Accepted;
                note = $"{result.Reason}, recipe is a setting: {recipeBound}, key hints: {AddKeyHints()}";
            }
            else
            {
                note = $"base item '{BrushRules.BaseItem}' not found";
                ModLog.Warn($"BrushFeature.Register: {note}");
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushFeature.Register: registered={_registered} ({note})");
        }
    }

    /// KydlCore 1.3.0 key hints: while the brush is held the game's hint panel shows its attack row. Expected outcome:
    /// true when the panel is kept.
    private static bool AddKeyHints()
    {
        bool added = KyKeyHints.Add(BrushRules.ItemPrefab,
            new KyKeyHint { Button = "Attack", GamepadButton = "Attack", Hint = BrushRules.PaintHint },
            new KyKeyHint
            {
                Button = "SecondaryAttack",
                GamepadButton = "SecondaryAttack",
                Hint = BrushRules.PieceHint
            },
            new KyKeyHint { Shortcut = ModSettings.CopyColorKey, Hint = BrushRules.CopyHint },
            new KyKeyHint
            {
                Shortcut = ModSettings.SetModeKey,
                Hint = BrushRules.SetHint,
                Visible = () => SetFeature.Active
            });
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushFeature.AddKeyHints: returns {added} (line 150)");
        }

        return added;
    }

    private static KyContribution Contribution(GameObject prefab)
    {
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushFeature.Contribution: {BrushRules.ItemId} from {RuleLog.Shown(prefab)}, recipe " +
                           $"{BrushRules.LeatherScrapsCount} {BrushRules.LeatherScraps} + {BrushRules.WoodCount} " +
                           $"{BrushRules.Wood}, no crafting station");
        }

        var recipe = new KyRecipe
        {
            Amount = 1,
            CraftingStation = "",
            Resources = new[]
            {
                new KyResource(BrushRules.LeatherScraps, BrushRules.LeatherScrapsCount),
                new KyResource(BrushRules.Wood, BrushRules.WoodCount)
            }
        };
        return new KyContribution
        {
            Id = BrushRules.ItemId,
            ModGuid = Plugin.ModGuid,
            Kind = KyKind.Item,
            DisplayName = BrushRules.DisplayName,
            Prefab = prefab,
            Recipe = recipe,
            RegisterInGame = true
        };
    }
}
