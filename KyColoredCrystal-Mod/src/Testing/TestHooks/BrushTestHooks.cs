// BrushTestHooks.cs - the DrakesTestLab hooks of the brush and the saved look of a piece.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using KyColoredCrystal.Bootstrap;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Brush.Infrastructure;
using KyColoredCrystal.Features.Look.Infrastructure;
using KyColoredCrystal.Presentation.Hub.ViewModels;
using KyColoredCrystal.Ui;
using KydlCore.Common;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace KyColoredCrystal.Testing.TestHooks;

/// <summary>
///     Hooks that read what the brush and the look storage really hold: the recipe settings KydlCore's KyRecipeConfig
///     made, and the look text in a piece's ZDO. Reads only; the painting itself is done by a real attack key press in
///     the suite. A hook that cannot answer logs why (ModLog.IsDue throttle).
/// </summary>
internal static class BrushTestHooks
{
    /// How many brush recipe settings the Admin category holds: station, level, amount, resources = 4.
    [TestHook("KyColoredCrystal.brush.recipeSettings")]
    private static int RecipeSettings()
    {
        int count = Plugin.Instance == null
            ? 0
            : Plugin.Instance.Config.Keys.Count(d => d.Section == BrushRules.RecipeSection);
        ModLog.Verbose($"BrushTestHooks.RecipeSettings: {count} setting(s) in [{BrushRules.RecipeSection}]");
        return count;
    }

    /// One wall per colour in two rows in front of the player: four colours, the upper row glows, the lower does not.
    [TestHook("KyColoredCrystal.look.showcase")]
    private static string Showcase()
    {
        string[] colours = { "0.75;0.06;0.12", "0.05;0.40;0.85", "0.10;0.65;0.25", "1;0.75;0.2" };
        Transform player = Player.m_localPlayer.transform;
        GameObject wall = ZNetScene.instance.GetPrefab("KY_crystal_wall_2x2");
        for (int i = 0; i < colours.Length * 2; i++)
        {
            Vector3 spot = player.position + player.forward * 7f + player.right * ((i % 4 - 1.5f) * 2.3f) +
                           Vector3.up * (i / 4 * 2.1f);
            GameObject built = Object.Instantiate(wall, spot, player.rotation);
            LookStorage.Write(built.GetComponent<ZNetView>(), $"{colours[i % 4]};{1 + i / 4};0.75;0.8");
        }

        string answer = $"built {colours.Length * 2}";
        ModLog.Verbose($"BrushTestHooks.Showcase: {answer}");
        return answer;
    }

    /// Sets the time of day (0 = midnight, 0.5 = noon) for a picture; below 0 = the game's own time again.
    [TestHook("KyColoredCrystal.look.time")]
    private static string Time(float day)
    {
        EnvMan.instance.m_debugTimeOfDay = day >= 0f;
        EnvMan.instance.m_debugTime = day;
        ModLog.Verbose($"BrushTestHooks.Time: {day}");
        return $"time {day}";
    }

    /// Every layer of this mod on the piece, in drawing order ("" = plain crystal).
    [TestHook("KyColoredCrystal.look.layers")]
    private static string Layers(GameObject piece)
    {
        string answer = string.Join(", ", piece.GetComponentsInChildren<Renderer>(true)
            .SelectMany(r => r.sharedMaterials).Where(PatternMaterials.IsLayer).Select(m => m.name).Distinct());
        ModLog.Verbose($"BrushTestHooks.Layers: '{answer}'");
        return answer;
    }

    /// The texture material drawn on the piece ("" = plain crystal).
    [TestHook("KyColoredCrystal.look.texture")]
    private static string Texture(GameObject piece)
    {
        string answer = piece == null
            ? "<no piece>"
            : string.Join(", ", piece.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials)
                .Where(PatternMaterials.IsPattern).Select(material => material.name).Distinct());
        ModLog.Verbose($"BrushTestHooks.Texture: '{answer}'");
        return answer;
    }

    /// Does left click have a colour to paint with?
    [TestHook("KyColoredCrystal.brush.chosen")]
    private static bool Chosen()
    {
        ModLog.Verbose($"BrushTestHooks.Chosen: returns {BrushMenus.Chosen}");
        return BrushMenus.Chosen;
    }

    /// Picks a colour in the open menu of one piece and presses its Save.
    [TestHook("KyColoredCrystal.brush.savePiece")]
    private static bool SavePiece(string hex)
    {
        BrushPage page = BrushPageModel.Build();
        page.OnHex(hex);
        page.OnSave(BrushPage.Piece);
        ModLog.Verbose($"BrushTestHooks.SavePiece: {hex}, one piece {page.HasTarget}");
        return page.HasTarget;
    }

    /// The crystal materials the piece shows near and far, e.g. "crystal_window_lod" when both are the solid one.
    [TestHook("KyColoredCrystal.look.materials")]
    private static string Materials(GameObject piece)
    {
        string answer = string.Join(", ", piece.GetComponentsInChildren<Renderer>(true)
            .Select(r => r.sharedMaterial != null ? r.sharedMaterial.name : "none")
            .Where(name => name.StartsWith("crystal_window")).Distinct());
        ModLog.Verbose($"BrushTestHooks.Materials: {answer}");
        return answer;
    }

    /// Does the brush item have its own icon (drawn in Unity, named ky_brush_icon), not the Club's?
    [TestHook("KyColoredCrystal.brush.ownIcon")]
    private static bool OwnIcon()
    {
        GameObject prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(BrushRules.ItemPrefab) : null;
        ItemDrop drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
        Sprite[] icons = drop != null ? drop.m_itemData.m_shared.m_icons : null;
        bool own = icons != null && icons.Length > 0 && icons[0] != null && icons[0].name == "ky_brush_icon";
        string first = icons != null && icons.Length > 0 && icons[0] != null ? icons[0].name : "<none>";
        ModLog.Verbose($"BrushTestHooks.OwnIcon: returns {own} (first icon {first})");
        return own;
    }

    /// The brush material's shader and its colour / float values, so a too bright item can be explained from the log.
    [TestHook("KyColoredCrystal.brush.material")]
    private static string MaterialInfo()
    {
        GameObject prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(BrushRules.ItemPrefab) : null;
        Renderer renderer = prefab != null ? prefab.GetComponentInChildren<MeshRenderer>(true) : null;
        Material material = renderer != null ? renderer.sharedMaterial : null;
        string answer = "no material";
        if (material != null)
        {
            Shader shader = material.shader;
            var parts = new List<string>();
            for (int i = 0; i < shader.GetPropertyCount(); i++)
            {
                string part = Property(shader, material, i);
                if (part != null)
                {
                    parts.Add(part);
                }
            }

            answer = $"shader {shader.name}; {string.Join("; ", parts)}";
        }

        ModLog.Verbose($"BrushTestHooks.MaterialInfo: {answer}, returns (line 52)");
        return answer;
    }

    // "name=value" of a colour, number or texture property of the material, null for the other kinds.
    private static string Property(Shader shader, Material material, int index)
    {
        string name = shader.GetPropertyName(index);
        ShaderPropertyType type = shader.GetPropertyType(index);
        string text;
        if (type == ShaderPropertyType.Color)
        {
            text = $"{name}={material.GetColor(name)}";
        }
        else if (type == ShaderPropertyType.Float || type == ShaderPropertyType.Range)
        {
            text = $"{name}={material.GetFloat(name):0.##}";
        }
        else if (type == ShaderPropertyType.Texture)
        {
            Texture texture = material.GetTexture(name);
            text = $"{name}={(texture != null ? texture.name : "-")}";
        }
        else
        {
            text = null; // vectors and the rest are not read
        }

        ModLog.Verbose($"BrushTestHooks.Property: {name} {text}, returns (line 1)");
        return text;
    }

    /// One GameProbe screen picture (the same as the PageUp key: lands in _testruns\ <session>
    ///     \screenshots). Returns "requested" or why not (GameProbe is a dev-only mod, reached by reflection).
    [TestHook("KyColoredCrystal.brush.shot")]
    private static string Shot()
    {
        Type api = AccessTools.TypeByName("Kydl.GameProbe.ProbeApi");
        MethodInfo method = api == null ? null : AccessTools.Method(api, "Screenshot");
        string answer = method == null ? "GameProbe not loaded" : "requested: " + method.Invoke(null, null);
        ModLog.Verbose($"BrushTestHooks.Shot: returns {answer} (line 50)");
        return answer;
    }

    /// Writes the brush's inventory icon as a PNG (a readable copy of the sprite) to BepInEx\KyColoredCrystal-shots and
    /// returns its path with the size and how many pixels are not see-through, so a blank icon shows as 0.
    [TestHook("KyColoredCrystal.brush.iconPng")]
    private static string IconPng()
    {
        GameObject prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(BrushRules.ItemPrefab) : null;
        ItemDrop drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
        Sprite[] icons = drop != null ? drop.m_itemData.m_shared.m_icons : null;
        string answer = "no icon";
        if (icons != null && icons.Length > 0 && icons[0] != null)
        {
            Texture2D source = icons[0].texture;
            var target = RenderTexture.GetTemporary(source.width, source.height, 0);
            Graphics.Blit(source, target);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            int solid = copy.GetPixels32().Count(p => p.a > 8);
            string dir = Path.Combine(Paths.BepInExRootPath, "KyColoredCrystal-shots");
            Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, "brush-icon.png");
            // the PNG encoder is in a Unity module this project does not reference: reached by reflection
            MethodInfo encode = AccessTools.Method(AccessTools.TypeByName("UnityEngine.ImageConversion"),
                "EncodeToPNG", new[] { typeof(Texture2D) });
            File.WriteAllBytes(file, (byte[])encode.Invoke(null, new object[] { copy }));
            answer = $"{file} {source.width}x{source.height} solid pixels {solid}";
        }

        ModLog.Verbose($"BrushTestHooks.IconPng: returns {answer} (line 79)");
        return answer;
    }

    /// The look text stored in the ZDO of the piece (a tag or prefab of the lab), "" when it was never painted.
    [TestHook("KyColoredCrystal.look.stored")]
    private static string Stored(GameObject piece)
    {
        ZNetView view = piece != null ? piece.GetComponent<ZNetView>() : null;
        string text = view != null && view.IsValid() ? LookStorage.Read(view) : "<no piece>";
        if (ModLog.IsDue("BrushTestHooks.Stored", 1f))
        {
            ModLog.Every("BrushTestHooks.Stored", 1f, $"BrushTestHooks.Stored: '{text}' for {piece}");
        }

        return text;
    }
}
