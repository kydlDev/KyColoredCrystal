// SettingsTests.cs - checks the player config layout and the Tunable contract KydlTools reads.

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using KyColoredCrystal.Tests.Common;

namespace KyColoredCrystal.Tests.Integration;

/// <summary>
///     User rule: the player config holds only what a player should change, everything else is a Tunable (dev-only,
///     shown by KydlTools). KydlTools finds Tunables by reflection (type name "Tunable`1", properties Section / Name /
///     Description / Default / Value / External): these tests keep that contract from breaking.
/// </summary>
[TestFixture]
public class SettingsTests
{
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static List<object> Tunables()
    {
        var list = new List<object>();
        foreach (FieldInfo f in ModAssembly.Type("KyColoredCrystal.Configuration.ModSettings").GetFields(Static))
        {
            if (f.FieldType.IsGenericType && f.FieldType.GetGenericTypeDefinition().Name == "Tunable`1")
            {
                list.Add(f.GetValue(null));
            }
        }

        return list;
    }

    [Test]
    public void Tunables_HaveTheMembersKydlToolsReads()
    {
        foreach (object t in Tunables())
        {
            foreach (string p in new[] { "Section", "Name", "Description", "Default", "Value", "External" })
            {
                Assert.That(t.GetType().GetProperty(p), Is.Not.Null,
                    "Tunable property " + p + " missing (KydlTools reads it)");
            }
        }
    }

    [Test]
    public void Tunables_StartAtTheirFixedValue()
    {
        foreach (object t in Tunables())
        {
            Type ty = t.GetType();
            Assert.That(ty.GetProperty("Value").GetValue(t, null),
                Is.EqualTo(ty.GetProperty("Default").GetValue(t, null)), t.ToString());
        }
    }

    [Test]
    public void PlayerConfig_HasDebugLogSwitch()
    {
        string src = File.ReadAllText(Path.Combine(TestPaths.Src, "Configuration", "ModSettings.cs"));

        Assert.That(Regex.IsMatch(src, @"Bind\(\s*""DebugLog""\s*,\s*""Enable""\s*,\s*false"), Is.True,
            "[DebugLog] Enable (off by default) is required in every mod");
    }

    [Test]
    public void PlayerConfig_HasEnableMod()
    {
        string src = File.ReadAllText(Path.Combine(TestPaths.Src, "Configuration", "ModSettings.cs"));

        Assert.That(Regex.IsMatch(src, @"Bind\(\s*""General""\s*,\s*""Enable Mod""\s*,"), Is.True,
            "[General] Enable Mod (on by default) is the global switch of every mod");
    }

    [Test]
    public void PlayerConfig_EnableModIsTheFirstSettingOfGeneral()
    {
        // user, 2026-11-17: [General] Enable Mod is the first setting of every mod in the F6 hub (the order the entries
        // are bound in) and in the F1 configuration manager (the Order tag of ConfigOrder.First)
        string src = File.ReadAllText(Path.Combine(TestPaths.Src, "Configuration", "ModSettings.cs"));

        Match first = Regex.Match(src, @"\.Bind\(\s*""General""\s*,\s*""(?<k>[^""]+)""");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(first.Success && first.Groups["k"].Value == "Enable Mod", Is.True,
                "the first [General] entry bound must be 'Enable Mod'");
            Assert.That(
                Regex.IsMatch(src, @"""Enable Mod""\s*,\s*(?:\w+\.)?Old\([^)]*\)\s*,\s*ConfigOrder\.First\("), Is.True,
                "'Enable Mod' carries the F1 order tag (ConfigOrder.First)");
        }
    }

    [Test]
    public void PlayerConfig_CategorySwitchesAreInGeneral()
    {
        // PROJECT_RULES 11 (user, 2026-11-16): the switch of every category is [General] "Enable <Category>"; the only
        // "Enable" that stays in its own section is [DebugLog] Enable
        string src = File.ReadAllText(Path.Combine(TestPaths.Src, "Configuration", "ModSettings.cs"));

        foreach (Match m in Regex.Matches(src, @"\.Bind\(\s*""(?<s>[^""]+)""\s*,\s*""(?<k>[^""]+)"""))
        {
            string section = m.Groups["s"].Value;
            string key = m.Groups["k"].Value;
            if (key == "Enable")
            {
                Assert.That(section, Is.EqualTo("DebugLog"),
                    "[" + section +
                    "] Enable: the switch of a category lives in [General] as 'Enable <Category>' (PROJECT_RULES 11)");
            }

            if (section == "General" && key.StartsWith("Enable ") && key != "Enable Mod")
            {
                Assert.That(Regex.IsMatch(key, @"^Enable [A-Z]"), Is.True,
                    "[General] " + key + ": the category name after 'Enable ' starts with a capital letter");
            }
        }
    }

    [Test]
    public void PlayerConfig_NamesSayAppearanceNotLook()
    {
        // user, 2026-11-16: config sections and keys are called "Appearance", never "Look"
        string src = File.ReadAllText(Path.Combine(TestPaths.Src, "Configuration", "ModSettings.cs"));

        foreach (Match m in Regex.Matches(src, @"\.Bind\(\s*""(?<s>[^""]+)""\s*,\s*""(?<k>[^""]+)"""))
        {
            Assert.That(
                Regex.IsMatch(m.Groups["s"].Value + " " + m.Groups["k"].Value, @"\bLook\b", RegexOptions.IgnoreCase),
                Is.False,
                "config name '" + m.Groups["s"].Value + " / " + m.Groups["k"].Value +
                "': use 'Appearance', not 'Look'");
        }
    }

    [Test]
    public void PlayerConfig_HidesNothing_AndTheBrushTabDrawsEveryBrushSetting()
    {
        // user, 2026-12-22: no exception list, the F6 Brush tab reflects the [Brush] category, none skipped
        string src = File.ReadAllText(Path.Combine(TestPaths.Src, "Configuration", "ModSettings.cs"));
        string ui = Path.GetFullPath(Path.Combine(TestPaths.ModDir, "..", "KyColoredCrystal-Unity", "Assets",
            "KyColoredCrystal_UI", "Runtime"));
        string page = File.ReadAllText(Path.Combine(ui, "BrushPage.cs"));
        string view = File.ReadAllText(Path.Combine(ui, "BrushTabView.cs"));
        MatchCollection settings = Regex.Matches(src, @"\.Bind\(\s*""Brush""\s*,\s*""(?<k>[^""]+)""");

        Assert.That(settings, Is.Not.Empty);
        Assert.That(src, Does.Not.Contain("Browsable"), "every player setting is shown and checked for its text");
        foreach (Match m in settings)
        {
            Match name = Regex.Match(page, @"(?<c>\w+Setting) = """ + Regex.Escape(m.Groups["k"].Value) + @"""");
            Assert.That(name.Success && view.Contains("page.Name(BrushPage." + name.Groups["c"].Value + ")"), Is.True,
                "[Brush] " + m.Groups["k"].Value + " is not drawn on the Brush tab");
        }
    }

    [Test]
    public void PlayerConfig_EveryKeyHasItsOwnGamepadCombo()
    {
        // user, 2026-12-22: gamepad support in a category of its own
        string src = File.ReadAllText(Path.Combine(TestPaths.Src, "Configuration", "ModSettings.cs"));
        MatchCollection actions = Regex.Matches(src,
            @"Action\(c, ""(?<key>[^""]+)"", KeyCode\.\w+,\s*""(?<name>[^""]+)"",\s*""(?<button>Joy\w+)""");
        var names = new HashSet<string>();
        var buttons = new HashSet<string>();
        foreach (Match m in actions)
        {
            Assert.That(names.Add(m.Groups["name"].Value), Is.True, m.Value);
            Assert.That(buttons.Add(m.Groups["button"].Value), Is.True, "used twice: " + m.Value);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(src, Does.Contain("PadSection = \"Gamepad controls\""));
            Assert.That(Regex.Matches(src, "KyKey ").Count, Is.EqualTo(1), "a key is bound without a gamepad combo");
            Assert.That(names, Has.Count.EqualTo(Regex.Matches(src, "static ActionKey ").Count - 1));
        }
    }

    [Test]
    public void PlayerConfig_HasNoMenuKey()
    {
        string src = File.ReadAllText(Path.Combine(TestPaths.Src, "Configuration", "ModSettings.cs"));

        // The one exception (user, 2026-11-26; KydlTools D-033): KydlTools is the user's development mod, never
        // released, and KEEPS its F7 menu key.
        if (TestPaths.IsKydlTools)
        {
            Assert.That(Regex.IsMatch(src, @"Bind\(\s*""General""\s*,\s*""MenuKey""\s*,\s*KeyCode\.F7"), Is.True,
                "KydlTools keeps its F7 menu key ([General] MenuKey = F7)");
            return;
        }

        Assert.That(Regex.IsMatch(src, @"Bind\(\s*""[^""]*""\s*,\s*""MenuKey"""), Is.False,
            "no mod has its own menu key: the menu is tabs in the KY hub (F6, KydlCore)");
        Assert.That(Regex.IsMatch(src, @"ConfigEntry<KeyCode>\s+MenuKey"), Is.False,
            "no MenuKey entry (KydlCore owns the hub key)");
    }

    [Test]
    public void ConfigDescriptions_DoNotTalkAboutOldVersions()
    {
        string src = File.ReadAllText(Path.Combine(TestPaths.Src, "Configuration", "ModSettings.cs"));

        foreach (Match m in Regex.Matches(src, @"Bind\([^;]*?""(?<d>[^""]{20,})"""))
        {
            Assert.That(
                Regex.IsMatch(m.Groups["d"].Value, @"\b(previous|formerly|renamed|old value|used to|before version)\b",
                    RegexOptions.IgnoreCase), Is.False, m.Groups["d"].Value);
        }
    }
}
