// ModSettings.cs - the player config entries and the dev-only Tunable values of the mod.

using System;
using System.Collections;
using System.Reflection;
using BepInEx.Configuration;
using HarmonyLib;
using KyColoredCrystal.Core;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Look.Domain;
using KydlCore.Common;
using UnityEngine;
using KyAttributes = KydlCore.Common.ConfigurationManagerAttributes;

namespace KyColoredCrystal.Configuration;

/// <summary>
///     All settings in one place (user rule, every mod):
///     * PLAYER CONFIG (BepInEx entries below, bound once from Plugin.Awake): only what a player should change. Clear
///     descriptions, ranges, drop-downs (enums). Descriptions never mention older versions, old names or old values.
///     * DEV-ONLY values (Tunable fields below): fixed values chosen by the user, NOT in the player's file. The user's
///     KydlTools mod (F7) finds every static Tunable here by itself and lets the user change it in game - nothing to
///     register. When the user settles a value in game, it becomes the new fixed value / default here.
/// </summary>
internal static class ModSettings
{
    // vanilla crystal glass values and the default tint share
    private const float VanillaOpacity = 0.376f;
    private const float VanillaReflection = 0.9f;
    private const float DefaultTint = 0.35f;

    // Old(...) takes its arguments as (section, key) pairs.
    private const int SectionKeyPair = 2;

    /// The category (and F6 tab) of the gamepad buttons, user 2026-12-22.
    internal const string PadSection = "Gamepad controls";

    // every KydlDev mod: hold LT + LB and press a button
    private const string PadHold = "JoyLTrigger+JoyLBumper+";

    // --- dev-only fixed values (Tunables): not in the config file, KydlTools changes them for testing how the brush
    // sits in the hand: the defaults are the user's chosen fit (2026-12-21); KydlTools F7 still changes them
    internal static readonly Tunable<float> BrushHandX = new("Brush", "HandOffsetX", 0.024f, -0.15f, 0.15f,
        "Brush in hand: shift along the item's X axis (metres)");

    internal static readonly Tunable<float> BrushHandY = new("Brush", "HandOffsetY", 0f, -0.15f, 0.15f,
        "Brush in hand: shift along the item's Y axis (metres)");

    internal static readonly Tunable<float> BrushHandZ = new("Brush", "HandOffsetZ", -0.131f, -0.15f, 0.15f,
        "Brush in hand: shift along the item's Z axis (metres)");

    internal static readonly Tunable<float> BrushHandRotX = new("Brush", "HandRotationX", 0f, -180f, 180f,
        "Brush in hand: turn around the item's X axis (degrees)");

    internal static readonly Tunable<float> BrushHandRotY = new("Brush", "HandRotationY", 0f, -180f, 180f,
        "Brush in hand: turn around the item's Y axis (degrees)");

    internal static readonly Tunable<float> BrushHandRotZ = new("Brush", "HandRotationZ", 0f, -180f, 180f,
        "Brush in hand: turn around the item's Z axis (degrees)");

    // The global switch of the mod: [General] Enable Mod
    internal static ConfigEntry<bool> EnableMod { get; private set; }

    // No MenuKey: the menu is a set of tabs in the KY hub (F6), see HubTabs. One functionality has one [General] switch
    // "Enable <Category>" (PROJECT_RULES 11).
    internal static ConfigEntry<bool> DebugLog { get; private set; }

    /// Is the mod switched on ([General] Enable Mod)? Off = inert: no effects; nothing built is removed.
    internal static bool On => EnableMod == null || EnableMod.Value;

    // [Brush]: what the KY Brush paints (D-008: colour, opacity and reflection are the player's; glow waits, D-012).
    internal static ConfigEntry<string> BrushColor { get; private set; }
    internal static ConfigEntry<float> BrushOpacity { get; private set; }
    internal static ConfigEntry<float> BrushReflection { get; private set; }
    internal static ConfigEntry<BrushMode> BrushPaintMode { get; private set; }
    internal static ConfigEntry<float> BrushTint { get; private set; }
    internal static ConfigEntry<CrystalPattern> BrushTexture { get; private set; }
    internal static ConfigEntry<bool> BrushGlow { get; private set; }
    internal static ActionKey CopyColorKey { get; private set; }

    internal static ActionKey SetModeKey { get; private set; }

    internal static ActionKey SetConnectedKey { get; private set; }

    internal static ActionKey SetCarryKey { get; private set; }

    internal static ActionKey SetTurnLeftKey { get; private set; }

    internal static ActionKey SetTurnRightKey { get; private set; }

    internal static ActionKey SetMoreKey { get; private set; }

    internal static ActionKey SetFewerKey { get; private set; }

    internal static ActionKey SetDirectionKey { get; private set; }

    // [General]: one switch per functionality (PROJECT_RULES 11), read where used
    internal static ConfigEntry<bool> EnableArchFillers { get; private set; }
    internal static ConfigEntry<bool> EnableCopyPaste { get; private set; }
    internal static ConfigEntry<bool> EnableTextures { get; private set; }
    internal static ConfigEntry<bool> EnableGlow { get; private set; }
    internal static ConfigEntry<bool> EnableOpacity { get; private set; }
    internal static ConfigEntry<bool> EnableReflection { get; private set; }

    // [Admin]: the server's say over who may paint (admin-only entry, decided by the server)
    internal static ConfigEntry<bool> AllowPlayerPaint { get; private set; }

    // [Admin]: the mod's own pieces cost nothing for everybody
    internal static ConfigEntry<bool> FreeCrafting { get; private set; }

    /// On: crystal walls carry weight like stone_wall_4x2 (R8). Off: vanilla, no support.
    internal static ConfigEntry<bool> CrystalSupport { get; private set; }

    /// The gate of one feature (IFeature.IsEnabled): Enable Mod AND its own [General] Enable {Feature} (null = a mod
    /// with one feature: Enable Mod only). Read at call time, never cached, so a config change applies at once.
    internal static bool FeatureOn(ConfigEntry<bool> ownEnable)
    {
        bool on = On && (ownEnable == null || ownEnable.Value);
        if (ModLog.IsDue("ModSettings.FeatureOn", RuleLog.DetailSeconds))
        {
            ModLog.Every("ModSettings.FeatureOn", RuleLog.DetailSeconds,
                $"ModSettings.FeatureOn: returns {on} - enableMod={On}, " +
                $"own={(ownEnable == null ? "<none>" : ownEnable.Value.ToString())}");
        }

        return on;
    }

    /// The value the player had in an entry that moved (still in the file as an orphan before DropRemoved deletes it):
    /// the first of the given (section, key, section, key, ...) pairs that holds a bool; true when there is none.
    private static bool Old(ConfigFile c, params string[] sectionAndKey)
    {
        IDictionary dict = Orphans(c);
        bool found = false;
        bool value = true;
        for (int i = 0; dict != null && !found && i + 1 < sectionAndKey.Length; i += SectionKeyPair)
        {
            found = OrphanBool(dict, new ConfigDefinition(sectionAndKey[i], sectionAndKey[i + 1]), out bool b);
            value = found ? b : value;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose(
                $"ModSettings.Old: returns {value} - found={found} in {sectionAndKey.Length / SectionKeyPair} " +
                $"section/key pair(s), orphans {(dict != null ? dict.Count : 0)} (no orphan holding a bool = true)");
        }

        return value;
    }

    /// <summary>
    ///     Expected outcome: the config file's orphaned entries (moved or removed settings still in the file), or null
    ///     when this BepInEx build does not have them.
    /// </summary>
    private static IDictionary Orphans(ConfigFile c)
    {
        // OrphanedEntries is not public in every BepInEx 5 build (ConfigTools.DropRemoved reaches it the same way)
        PropertyInfo orphans = AccessTools.Property(typeof(ConfigFile), "OrphanedEntries");
        IDictionary dict = orphans != null ? orphans.GetValue(c, null) as IDictionary : null;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ModSettings.Orphans: returns {(dict != null ? dict.Count + " entries" : "<none>")}");
        }

        return dict;
    }

    /// <summary>Expected outcome: true when the orphan <paramref name="def" /> holds a bool, given in value.</summary>
    private static bool OrphanBool(IDictionary dict, ConfigDefinition def, out bool value)
    {
        value = false;
        bool found = dict.Contains(def) && bool.TryParse((dict[def] as string ?? "").Trim(), out value);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ModSettings.OrphanBool: returns {found} - [{def.Section}] {def.Key} = {value}");
        }

        return found;
    }

    /// Expected outcome: every player entry is bound (returns that check).
    internal static bool Bind(ConfigFile c)
    {
        string[]
            savedLines =
                ConfigTools.Capture(c); // before the first Bind: every Bind saves the file with what BepInEx parsed

        EnableMod = c.Bind("General", "Enable Mod", Old(c, "General", "Enable mod", "General", "EnableAll"),
            ConfigOrder.First(
                "Switches the whole mod on / off while playing. Off: no effects from this mod; things already built " +
                "stay in the world."));
        BindSwitches(c);
        CrystalSupport = c.Bind("General", "Crystal walls bear weight", true,
            new ConfigDescription(
                "Crystal walls (the vanilla one and this mod's own) hold up a building like stone walls do and can " +
                "be stacked 16 m high. Off: they carry nothing, as in vanilla. Pieces already placed change after " +
                "the world is reloaded. Decided by the server.", null, new KyAttributes { IsAdminOnly = true }));
        BindBrush(c);
        AllowPlayerPaint = c.Bind("Admin", "Players can change designs", true,
            new ConfigDescription(
                "On a server: when off, only admins can change the design (colour, opacity, reflection) of built " +
                "pieces with the KY Brush. Players still see every design. Decided by the server.", null,
                new KyAttributes { IsAdminOnly = true }));
        FreeCrafting = c.Bind("Admin", "Free crafting for everybody", false,
            new ConfigDescription(
                "The pieces of this mod (crystal walls and arch fillers) cost no materials for any player. The " +
                "workbench is still needed. A piece built for free returns nothing when it breaks. Decided by the " +
                "server.", null, new KyAttributes { IsAdminOnly = true }));
        DebugLog = c.Bind("DebugLog", "Enable", false,
            "Writes detailed lines about everything the mod does to the BepInEx log (for bug reports). Leave off " +
            "while playing normally.");

        ConfigTools.ApplyCommaFix(c, savedLines); // after every Bind: "3,5" typed by hand means 3.5, not 35
        ConfigTools.DropRemoved(c);

        EnableMod.SettingChanged += (s, e) => ModLog.Info("Config: Enable Mod = " + EnableMod.Value +
                                                          (EnableMod.Value
                                                              ? ", the mod is on"
                                                              : ", the mod is inert (no effects)"));
        ModLog.Verbose("Config: bound (Enable Mod " + EnableMod.Value + ", debug log " + DebugLog.Value + ")");
        return EnableMod != null && DebugLog != null;
    }

    /// Expected outcome: the functionality switches are bound (returns that check).
    private static bool BindSwitches(ConfigFile c)
    {
        EnableArchFillers = Switch(c, "Enable Arch Fillers",
            "Shows the arch filler pieces in the hammer. Off: they are hidden there; placed ones stay.");
        EnableCopyPaste = Switch(c, "Enable Copy-Paste",
            "The KY Brush can copy a set of placed crystal pieces and build it again.");
        EnableTextures = Switch(c, "Enable Textures", "The KY Brush can put textures on crystal. Off: a stroke " +
                                                      "keeps the piece's own texture.");
        EnableGlow = Switch(c, "Enable Glow",
            "The KY Brush can make crystal glow a little. Off: a stroke keeps the piece as it is, glowing or not.");
        EnableOpacity = Switch(c, "Enable Opacity Adjustments",
            "The KY Brush changes how solid the glass is. Off: a stroke keeps the piece's own opacity.");
        EnableReflection = Switch(c, "Enable Reflection Adjustments",
            "The KY Brush changes how shiny the glass is. Off: a stroke keeps the piece's own reflection.");
        ConfigEntry<bool>[] switches =
        {
            EnableArchFillers, EnableCopyPaste, EnableTextures, EnableGlow, EnableOpacity, EnableReflection
        };
        bool bound = Array.TrueForAll(switches, entry => entry != null);
        ModLog.Verbose($"ModSettings.BindSwitches: returns {bound}");
        return bound;
    }

    private static ConfigEntry<bool> Switch(ConfigFile c, string name, string description)
    {
        ConfigEntry<bool> entry = c.Bind("General", name, true, description);
        ModLog.Verbose($"ModSettings.Switch: '{name}' = {entry.Value}");
        return entry;
    }

    /// Expected outcome: the [Brush] entries and the keys are bound (returns that check).
    private static bool BindBrush(ConfigFile c)
    {
        // The Brush tab of the F6 hub draws every one of these (BrushTabView), named as in the file.
        BrushColor = c.Bind("Brush", "Colour", "#FFFFFF",
            new ConfigDescription(
                "The colour the KY Brush paints, as a HEX value #RRGGBB (for example #FF0000 is red). White keeps " +
                "the vanilla colour."));
        BrushOpacity = c.Bind("Brush", "Opacity", VanillaOpacity,
            new ConfigDescription("How solid the painted glass is: 0 is invisible, 1 is solid (not see-through at " +
                                  "all). Vanilla is 0.38.",
                new AcceptableValueRange<float>(0f, 1f)));
        BrushReflection = c.Bind("Brush", "Reflection", VanillaReflection,
            new ConfigDescription("How shiny the painted glass is: 0 is dull, 1 is a mirror. Vanilla is 0.9.",
                new AcceptableValueRange<float>(0f, 1f)));
        BrushPaintMode = c.Bind("Brush", "Paint Mode", BrushMode.Replace,
            new ConfigDescription(
                "Replace: the piece gets the brush colour. Tint: the original glass is coloured, as strong as set by " +
                "Tint Strength; painting again changes nothing."));
        BrushTint = c.Bind("Brush", "Tint Strength", DefaultTint,
            new ConfigDescription("How strong Tint colours the original glass: 0 is untouched, 1 is the full " +
                                  "brush colour. Only used in Tint mode.",
                new AcceptableValueRange<float>(0f, 1f)));
        BrushTexture = c.Bind("Brush", "Texture", CrystalPattern.None,
            new ConfigDescription("The texture the KY Brush puts on crystal. Bubbles and Stars move. It is light " +
                                  "on dark crystal and dark on bright crystal."));
        BrushGlow = c.Bind("Brush", "Glow", false,
            new ConfigDescription("Painted crystal glows a little in its own colour. It lights up nothing around it."));
        CopyColorKey = Action(c, "Brush copy colour key", KeyCode.V, "Copy design", "JoyButtonX",
            "Copies the look of the crystal piece you look at into the brush settings (hold the brush)");
        SetModeKey = Action(c, "Set copy mode key", KeyCode.B, "Set copy mode", "JoyButtonY",
            "Switches the brush between painting and copying a set of crystal pieces (hold the brush)");
        SetConnectedKey = Action(c, "Set copy connected key", KeyCode.H, "Set copy connected", "JoyButtonA",
            "Set copy: selects every crystal piece joined to the one you look at");
        SetCarryKey = Action(c, "Set copy carry key", KeyCode.G, "Set copy carry", "JoyButtonB",
            "Set copy: picks up the selection as a preview; press again to go back to selecting");
        SetTurnLeftKey = Action(c, "Set copy turn left key", KeyCode.LeftArrow, "Set copy turn left", "JoyDPadLeft",
            "Set copy: turns the preview left");
        SetTurnRightKey = Action(c, "Set copy turn right key", KeyCode.RightArrow, "Set copy turn right",
            "JoyDPadRight", "Set copy: turns the preview right");
        SetMoreKey = Action(c, "Set copy more copies key", KeyCode.UpArrow, "Set copy more copies", "JoyDPadUp",
            "Set copy: one more copy in the preview");
        SetFewerKey = Action(c, "Set copy fewer copies key", KeyCode.DownArrow, "Set copy fewer copies",
            "JoyDPadDown", "Set copy: one copy fewer");
        SetDirectionKey = Action(c, "Set copy direction key", KeyCode.U, "Set copy direction", "JoyRStick",
            "Set copy: copies go side by side or on top of each other");
        object[] entries =
        {
            BrushColor, BrushOpacity, BrushReflection, CopyColorKey, BrushPaintMode, BrushTint, BrushTexture, BrushGlow,
            SetModeKey, SetConnectedKey, SetCarryKey, SetTurnLeftKey, SetTurnRightKey, SetMoreKey, SetFewerKey,
            SetDirectionKey
        };
        bool bound = Array.TrueForAll(entries, entry => entry != null);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ModSettings.BindBrush: returns {bound} (line 135)");
        }

        return bound;
    }

    // One action of the brush: its keyboard key in [Controls] and its gamepad buttons in [Gamepad controls].
    private static ActionKey Action(ConfigFile c, string keyName, KeyCode key, string padName, string padButton,
        string what)
    {
        KyKey keyboard = KyKey.Bind(c, "Controls", keyName, new KeyboardShortcut(key), what).Context("brush");
        var pad = KyPadCombo.Bind(c, PadSection, padName, PadHold + padButton, what);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"ModSettings.Action: '{keyName}' is {key}, '{padName}' is {pad.Shown}");
        }

        return new ActionKey(keyboard, pad);
    }
}
