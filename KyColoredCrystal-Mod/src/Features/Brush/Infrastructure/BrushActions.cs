// BrushActions.cs - what the brush does in the game: find the piece the player looks at, paint it, copy its look.
// kydl:read-only-observer - it only reads the local player's held item; it never moves, commands or spawns a creature.

using KyColoredCrystal.Configuration;
using KyColoredCrystal.Core;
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
    private const float Reach = 8f;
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
        Transform view = GameCamera.instance != null ? GameCamera.instance.transform : null;
        if (view != null)
        {
            if (_mask == 0)
            {
                _mask = LayerMask.GetMask(HitLayers);
            }

            if (Physics.Raycast(view.position, view.forward, out RaycastHit hit, Reach, _mask,
                    QueryTriggerInteraction.Ignore))
            {
                piece = hit.collider.GetComponentInParent<Piece>();
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushActions.LookedAt: returns {(piece != null ? piece.name : "<nothing>")} (line 56)");
        }

        return piece;
    }

    /// Paints the piece with the look of the brush settings. Expected outcome: true when the look was stored and sent.
    internal static bool Paint(Piece piece)
    {
        bool painted = false;
        string note = "no piece";
        if (piece != null && CrystalLookRules.AppliesTo(piece.name))
        {
            OperationResponse<CrystalLook> look = BrushRules.LookOf(ModSettings.BrushColor.Value,
                ModSettings.BrushOpacity.Value, ModSettings.BrushReflection.Value);
            note = look.Reason;
            if (look.IsSuccess)
            {
                painted = LookStorage.Write(piece.GetComponent<ZNetView>(), CrystalLookRules.Text(look.Value));
            }
            else
            {
                Tell(look.Reason);
            }
        }
        else if (piece != null)
        {
            note = "not a crystal piece";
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
                copied = true;
                Tell("Brush colour copied: " + ModSettings.BrushColor.Value);
            }
        }

        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"BrushActions.Copy: returns {copied} (line 110)");
        }

        return copied;
    }

    private static void Tell(string text)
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
