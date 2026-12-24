// BrushActions.cs - what the brush does in the game: find the piece the player looks at, paint it, copy its look.
// kydl:read-only-observer - it only reads the local player's held item; it never moves, commands or spawns a creature.

using KyColoredCrystal.Configuration;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Features.Look.Infrastructure;
using KydlCore.Common;
using KydlCore.Core;
using UnityEngine;

namespace KyColoredCrystal.Features.Brush.Infrastructure;

/// <summary>
///     The game side of the brush: the decisions are in <see cref="BrushRules" /> and the look rules, this class only
///     reads the game (what the player holds and looks at), asks them and acts on the answer. Main thread only.
/// </summary>
internal static class BrushActions
{
    private static readonly string[] HitLayers = { "piece", "piece_nonsolid", "static_solid", "Default" };
    private static int _mask;

    /// Expected outcome: true when the humanoid holds the brush in its hands.
    internal static bool Holds(Humanoid humanoid)
    {
        ItemDrop.ItemData weapon = humanoid != null ? humanoid.GetCurrentWeapon() : null;
        bool holds = weapon != null && weapon.m_dropPrefab != null && BrushRules.IsBrush(weapon.m_dropPrefab.name);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushActions.Holds: returns {holds} (line 31)");
        }

        return holds;
    }

    /// Expected outcome: the piece the local player's view points at within reach, or null.
    internal static Piece LookedAt()
    {
        Piece piece = null;
        string seen = "no hit";
        Transform view = GameCamera.instance != null ? GameCamera.instance.transform : null;
        if (view != null)
        {
            if (_mask == 0)
            {
                _mask = LayerMask.GetMask(HitLayers);
            }

            if (Physics.Raycast(view.position, view.forward, out RaycastHit hit, ReachOf(view), _mask,
                    QueryTriggerInteraction.Ignore))
            {
                piece = hit.collider.GetComponentInParent<Piece>();
                seen = $"{hit.collider.name} of {hit.collider.transform.root.name}, layer " +
                       $"{LayerMask.LayerToName(hit.collider.gameObject.layer)}, {hit.distance:0.00} m away";
            }
        }

        if (RuleLog.IsOn())
        {
            Vector3 eye = Player.m_localPlayer != null ? Player.m_localPlayer.GetEyePoint() : Vector3.zero;
            ModLog.Verbose($"BrushActions.LookedAt: returns {(piece != null ? piece.name : "<nothing>")} - {seen}; " +
                           (view != null
                               ? $"camera {view.position:0.00}, direction {view.forward:0.000}, eye {eye:0.00}"
                               : "no camera"));
        }

        return piece;
    }

    /// Expected outcome: how far the brush looks from this camera (it grows when the camera is zoomed out).
    private static float ReachOf(Transform view)
    {
        Player player = Player.m_localPlayer;
        float distance = player != null ? Vector3.Distance(view.position, player.GetEyePoint()) : 0f;
        float reach = BrushRules.ReachFrom(distance);
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushActions.ReachOf: camera {distance:0.00} m from the eyes, returns {reach:0.00}");
        }

        return reach;
    }

    /// Paints the piece with the look of the brush settings. Expected outcome: true when the look was stored and sent.
    internal static bool Paint(Piece piece)
    {
        bool painted = Paint(piece, OwnDesign());
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushActions.Paint: with the brush design, returns {painted}");
        }

        return painted;
    }

    /// The design of the brush settings.
    internal static BrushDesign OwnDesign()
    {
        var design = new BrushDesign
        {
            Hex = ModSettings.BrushColor.Value,
            Opacity = ModSettings.BrushOpacity.Value,
            Reflection = ModSettings.BrushReflection.Value,
            Mode = ModSettings.BrushPaintMode.Value,
            Strength = ModSettings.BrushTint.Value,
            Pattern = ModSettings.BrushTexture.Value,
            Glow = ModSettings.BrushGlow.Value
        };
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushActions.OwnDesign: {design.Hex}, {design.Mode}, strength {design.Strength}");
        }

        return design;
    }

    /// Paints the piece with the given design. Expected outcome: true when the look was stored and sent.
    internal static bool Paint(Piece piece, BrushDesign design)
    {
        bool painted = false;
        string note = "no piece";
        if (piece != null && !BrushRules.MayPaint(ModSettings.AllowPlayerPaint.Value, KyAdmin.IsLocalAdmin))
        {
            note = "the server lets only admins change designs";
            Tell(Loc.T(BrushRules.LockedText));
        }
        else if (piece != null && CrystalLookRules.AppliesTo(piece.name))
        {
            OperationResponse<CrystalLook> look = BrushRules.LookOf(design.Hex, design.Opacity, design.Reflection);
            note = look.Reason;
            if (look.IsSuccess)
            {
                ZNetView view = piece.GetComponent<ZNetView>();
                CrystalLook own = OwnLook(view);
                CrystalLook result = BrushRules.Keep(design.Stroke(look.Value), own,
                    ModSettings.EnableOpacity.Value, ModSettings.EnableReflection.Value,
                    ModSettings.EnableTextures.Value, ModSettings.EnableGlow.Value);
                painted = LookStorage.Write(view, CrystalLookRules.Text(result));
            }
            else
            {
                Tell(Loc.T("kycoloredcrystal_brush_bad_colour"));
            }
        }
        else if (piece != null)
        {
            note = "not a crystal piece";
        }
        else
        {
            // nothing in view: the note stays "no piece"
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushActions.Paint: returns {painted} ({note}) (line 86)");
        }

        return painted;
    }

    /// Copies the look of a piece into the brush settings. Expected outcome: true when the settings were changed.
    internal static bool Copy(Piece piece)
    {
        bool copied = false;
        ZNetView view = piece != null && CrystalLookRules.AppliesTo(piece.name) ? piece.GetComponent<ZNetView>() : null;
        if (view != null && view.IsValid())
        {
            OperationResponse<CrystalLook> look = CrystalLookRules.ForRepaint(LookStorage.Read(view));
            if (look.IsSuccess)
            {
                ModSettings.BrushColor.Value = BrushRules.HexOf(look.Value);
                ModSettings.BrushOpacity.Value = look.Value.Opacity;
                ModSettings.BrushReflection.Value = look.Value.Reflection;
                ModSettings.BrushTexture.Value = look.Value.Pattern;
                ModSettings.BrushGlow.Value = look.Value.Glows;
                copied = true;
                BrushMenus.Remember();
                Tell(Loc.T("kycoloredcrystal_brush_copied") + ModSettings.BrushColor.Value);
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushActions.Copy: returns {copied} (line 110)");
        }

        return copied;
    }

    /// Expected outcome: the look the piece has now (vanilla when it was never painted or its text is unreadable).
    internal static CrystalLook OwnLook(ZNetView view)
    {
        OperationResponse<CrystalLook> stored = CrystalLookRules.ForRepaint(view != null && view.IsValid()
            ? LookStorage.Read(view)
            : "");
        CrystalLook look = stored.IsSuccess ? stored.Value : CrystalLookRules.Vanilla;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushActions.OwnLook: returns {CrystalLookRules.Text(look)} (line 150)");
        }

        return look;
    }

    internal static void Tell(string text)
    {
        Player player = Player.m_localPlayer;
        if (player != null)
        {
            player.Message(MessageHud.MessageType.TopLeft, text);
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushActions.Tell: {RuleLog.Shown(text)} (player {(player != null ? "shown" : "none")})");
        }
    }
}
