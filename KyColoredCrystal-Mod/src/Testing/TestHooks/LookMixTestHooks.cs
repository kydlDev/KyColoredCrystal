// LookMixTestHooks.cs - TEST ONLY: every crystal of the support towers gets its own look; what does a frame cost?

using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Features.Look.Infrastructure;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Testing.TestHooks;

/// <summary>
///     TEST ONLY (user 2026-12-24: mix every colour, texture, glow, opacity and reflection in the support scene and
///     move all of them). Frame times of the same towers: plain, painted, moving and moving while all are repainted.
/// </summary>
internal static class LookMixTestHooks
{
    private const string PlainStanding = "plain standing", PlainMoving = "plain moving", Painting = "painting";
    private const string MixedStanding = "mixed standing", MixedMoving = "mixed moving", Repainting = "repainting";
    private const float PhaseSeconds = 4f;
    private const float RepaintSeconds = 0.5f;
    private const float MoveMetres = 2f;
    private const float MovesPerSecond = 3f;
    private const float HueStep = 0.618f;
    private const float HueShift = 0.07f;
    private const float MillisecondsPerSecond = 1000f;
    private static readonly float[] Opacities = { 0.2f, 0.376f, 0.6f, 0.85f, 1f };
    private static readonly float[] Reflections = { 0f, 0.5f, 0.9f, 1f };
    private static readonly Dictionary<string, List<float>> Frames = new();
    private static readonly Dictionary<Piece, CrystalLook> Given = new();
    private static readonly Dictionary<Piece, Vector3> Homes = new();
    private static List<Piece> _pieces = new();
    private static bool _running;
    private static int _round;

    /// Starts all phases with every crystal around. Expected outcome: "started with N piece(s)".
    [TestHook("KyColoredCrystal.mix.start")]
    private static string Begin()
    {
        _pieces = Object.FindObjectsByType<Piece>(FindObjectsSortMode.InstanceID)
            .Where(piece => CrystalLookRules.AppliesTo(piece.name)).ToList();
        Frames.Clear();
        Given.Clear();
        Homes.Clear();
        _pieces.ForEach(piece => Homes[piece] = piece.transform.position);
        _round = 0;
        _running = true;
        Player.m_localPlayer.StartCoroutine(Run());
        string answer = $"started with {_pieces.Count} piece(s)";
        ModLog.Info($"LookMix: {answer}");
        return answer;
    }

    /// Are all phases over?
    [TestHook("KyColoredCrystal.mix.done")]
    private static bool Done()
    {
        bool done = !_running && Frames.Count > 0;
        ModLog.Verbose($"LookMixTestHooks.Done: returns {done}");
        return done;
    }

    /// The frame times of every phase in milliseconds: "phase average (longest)".
    [TestHook("KyColoredCrystal.mix.result")]
    private static string Result()
    {
        string answer = string.Join("; ", Frames.Select(phase => string.Format(CultureInfo.InvariantCulture,
            "{0} {1:0.00} (longest {2:0.0})", phase.Key, phase.Value.Average(), phase.Value.Max())));
        ModLog.Info($"LookMix result, frame ms: {answer}");
        return answer;
    }

    /// The average frame time of a phase in milliseconds.
    [TestHook("KyColoredCrystal.mix.average")]
    private static float Average(string phase)
    {
        float average = Frames[phase].Average();
        ModLog.Verbose($"LookMixTestHooks.Average({phase}): returns {average}");
        return average;
    }

    /// How many milliseconds a frame of one phase takes longer than a frame of another (0 when it is not slower).
    [TestHook("KyColoredCrystal.mix.added")]
    private static float Added(string phase, string than)
    {
        float added = Mathf.Max(0f, Average(phase) - Average(than));
        ModLog.Verbose($"LookMixTestHooks.Added({phase}, {than}): returns {added}");
        return added;
    }

    /// "kept N of M, L different": pieces that store and draw the look they got last, and how many looks there are.
    [TestHook("KyColoredCrystal.mix.kept")]
    private static string Kept()
    {
        int kept = Given.Count(pair => pair.Key != null && HasLook(pair.Key, pair.Value));
        int different = Given.Values.Select(CrystalLookRules.Text).Distinct().Count();
        string answer = $"kept {kept} of {_pieces.Count}, {different} different";
        ModLog.Info($"LookMix: {answer}");
        return answer;
    }

    private static bool HasLook(Piece piece, CrystalLook look)
    {
        bool stored = LookStorage.Read(piece.GetComponent<ZNetView>()) == CrystalLookRules.Text(look);
        var layers = piece.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials)
            .Where(PatternMaterials.IsLayer).Distinct().ToList();
        bool glow = layers.Contains(PatternMaterials.Glow()) == look.Glows;
        Material pattern = PatternMaterials.For(look.Pattern);
        bool texture = pattern == null ? !layers.Exists(PatternMaterials.IsPattern) : layers.Contains(pattern);
        ModLog.Verbose($"LookMixTestHooks.HasLook({piece.name}): stored {stored}, glow {glow}, texture {texture}");
        return stored && glow && texture;
    }

    private static IEnumerator Run()
    {
        ModLog.Verbose("LookMixTestHooks.Run: starts");
        yield return Watch(PlainStanding, false, false);
        yield return Watch(PlainMoving, true, false);
        PaintAll();
        yield return null;
        Frames[Painting] = new List<float> { Time.unscaledDeltaTime * MillisecondsPerSecond };
        yield return Watch(MixedStanding, false, false);
        yield return Watch(MixedMoving, true, false);
        yield return Watch(Repainting, true, true);
        _running = false;
        ModLog.Info($"LookMix: over after {_round} round(s) of paint");
    }

    private static IEnumerator Watch(string phase, bool move, bool repaint)
    {
        ModLog.Verbose($"LookMixTestHooks.Watch: {phase}");
        var frames = new List<float>();
        float start = Time.unscaledTime;
        float nextPaint = start;
        HoldTogether(!move);
        while (Time.unscaledTime - start < PhaseSeconds)
        {
            if (move)
            {
                MoveAll(Mathf.Sin((Time.unscaledTime - start) * MovesPerSecond) * MoveMetres);
            }

            if (repaint && Time.unscaledTime >= nextPaint)
            {
                PaintAll();
                nextPaint += RepaintSeconds;
            }

            yield return null;
            frames.Add(Time.unscaledDeltaTime * MillisecondsPerSecond);
        }

        MoveAll(0f);
        HoldTogether(true);
        Frames[phase] = frames;
    }

    // a moved piece would lose its support and break: the check rests while the towers move
    private static void HoldTogether(bool check)
    {
        foreach (Piece piece in _pieces.Where(piece => piece != null))
        {
            piece.GetComponent<WearNTear>().m_noSupportWear = check;
        }

        ModLog.Verbose($"LookMixTestHooks.HoldTogether: support check {check}");
    }

    private static void MoveAll(float metres)
    {
        foreach (Piece piece in _pieces.Where(piece => piece != null))
        {
            piece.transform.position = Homes[piece] + Vector3.right * metres;
        }

        if (RuleLog.IsOn())
        {
            ModLog.Every("LookMixTestHooks.MoveAll", 1f, $"LookMixTestHooks.MoveAll: {metres} m");
        }
    }

    // painted like the brush does it: stored in the piece and sent to every player
    private static void PaintAll()
    {
        for (int i = 0; i < _pieces.Count; i++)
        {
            if (_pieces[i] != null)
            {
                Given[_pieces[i]] = LookOf(i, _round);
                LookStorage.Write(_pieces[i].GetComponent<ZNetView>(), CrystalLookRules.Text(Given[_pieces[i]]));
            }
        }

        _round++;
        ModLog.Verbose($"LookMixTestHooks.PaintAll: round {_round}, {_pieces.Count} piece(s)");
    }

    private static CrystalLook LookOf(int index, int round)
    {
        const int plainAndTextures = PatternRules.Last + 1;
        int mixed = index + round;
        var colour = Color.HSVToRGB(Mathf.Repeat(index * HueStep + round * HueShift, 1f), 0.8f, 0.9f);
        float glow = mixed / plainAndTextures % 2 == 0 ? CrystalLookRules.VanillaGlow : CrystalLookRules.GlowOn;
        var look = new CrystalLook(colour.r, colour.g, colour.b, glow, Opacities[mixed % Opacities.Length],
            Reflections[mixed % Reflections.Length], (CrystalPattern)(mixed % plainAndTextures));
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"LookMixTestHooks.LookOf({index}, {round}): returns {CrystalLookRules.Text(look)}");
        }

        return look;
    }
}
