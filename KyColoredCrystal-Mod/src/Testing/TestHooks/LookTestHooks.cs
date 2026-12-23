// LookTestHooks.cs - the DrakesTestLab hooks of a piece's look: the stored text, the drawn materials, test pictures.

using System.Linq;
using KyColoredCrystal.Features.Look.Infrastructure;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Testing.TestHooks;

/// <summary>What a crystal piece has saved and what is really drawn on it.</summary>
internal static class LookTestHooks
{
    // the picture of the glow test: four colours next to each other, two rows
    private const int Columns = 4;
    private const int Rows = 2;
    private const float Middle = 1.5f;
    private const float Ahead = 7f;
    private const float Wide = 2.3f;
    private const float High = 2.1f;

    /// One wall per colour in two rows in front of the player: four colours, the upper row glows, the lower does not.
    [TestHook("KyColoredCrystal.look.showcase")]
    private static string Showcase()
    {
        string[] colours = { "0.75;0.06;0.12", "0.05;0.40;0.85", "0.10;0.65;0.25", "1;0.75;0.2" };
        Transform player = Player.m_localPlayer.transform;
        GameObject wall = ZNetScene.instance.GetPrefab("KY_crystal_wall_2x2");
        for (int i = 0; i < colours.Length * Rows; i++)
        {
            int row = i / colours.Length;
            Vector3 spot = player.position + player.forward * Ahead + player.right * ((i % Columns - Middle) * Wide) +
                           Vector3.up * (row * High);
            GameObject built = Object.Instantiate(wall, spot, player.rotation);
            LookStorage.Write(built.GetComponent<ZNetView>(), $"{colours[i % Columns]};{1 + row};0.75;0.8");
        }

        string answer = $"built {colours.Length * Rows}";
        ModLog.Verbose($"LookTestHooks.Showcase: {answer}");
        return answer;
    }

    /// Sets the time of day (0 = midnight, 0.5 = noon) for a picture; below 0 = the game's own time again.
    [TestHook("KyColoredCrystal.look.time")]
    private static string Time(float day)
    {
        EnvMan.instance.m_debugTimeOfDay = day >= 0f;
        EnvMan.instance.m_debugTime = day;
        ModLog.Verbose($"LookTestHooks.Time: {day}");
        return $"time {day}";
    }

    /// Every layer of this mod on the piece, in drawing order ("" = plain crystal).
    [TestHook("KyColoredCrystal.look.layers")]
    private static string Layers(GameObject piece)
    {
        string answer = string.Join(", ", piece.GetComponentsInChildren<Renderer>(true)
            .SelectMany(r => r.sharedMaterials).Where(PatternMaterials.IsLayer).Select(m => m.name).Distinct());
        ModLog.Verbose($"LookTestHooks.Layers: '{answer}'");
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
        ModLog.Verbose($"LookTestHooks.Texture: '{answer}'");
        return answer;
    }

    /// The crystal materials the piece shows near and far, e.g. "crystal_window_lod" when both are the solid one.
    [TestHook("KyColoredCrystal.look.materials")]
    private static string Materials(GameObject piece)
    {
        string answer = string.Join(", ", piece.GetComponentsInChildren<Renderer>(true)
            .Select(r => r.sharedMaterial != null ? r.sharedMaterial.name : "none")
            .Where(name => name.StartsWith("crystal_window")).Distinct());
        ModLog.Verbose($"LookTestHooks.Materials: {answer}");
        return answer;
    }

    /// The look text stored in the ZDO of the piece (a tag or prefab of the lab), "" when it was never painted.
    [TestHook("KyColoredCrystal.look.stored")]
    private static string Stored(GameObject piece)
    {
        ZNetView view = piece != null ? piece.GetComponent<ZNetView>() : null;
        string text = view != null && view.IsValid() ? LookStorage.Read(view) : "<no piece>";
        if (ModLog.IsDue("LookTestHooks.Stored", 1f))
        {
            ModLog.Every("LookTestHooks.Stored", 1f, $"LookTestHooks.Stored: '{text}' for {piece}");
        }

        return text;
    }
}
