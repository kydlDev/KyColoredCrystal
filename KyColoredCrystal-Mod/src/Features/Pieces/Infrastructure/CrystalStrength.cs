// CrystalStrength.cs - the mark on a crystal piece that says how much support it loses per metre.

using KyColoredCrystal.Core;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Pieces.Infrastructure;

/// <summary>Sits on the prefab, so every copy carries it. Read by the patch of the game's support numbers.</summary>
internal sealed class CrystalStrength : MonoBehaviour
{
    [SerializeField] private float _verticalLoss;
    [SerializeField] private Vector3 _centre;

    /// The middle of the piece. The game's crystal wall has its centre of mass at the lower edge, so a wall on top of
    /// another would count as hanging beside it and fall.
    internal Vector3 Centre => _centre;

    internal static void Mark(GameObject prefab, float verticalLoss, Vector3 centre)
    {
        CrystalStrength mark = prefab.GetComponent<CrystalStrength>();
        mark = mark != null ? mark : prefab.AddComponent<CrystalStrength>();
        mark._verticalLoss = verticalLoss;
        mark._centre = centre;
        ModLog.Verbose($"CrystalStrength.Mark: {prefab.name} loses {verticalLoss} per metre, centre {centre}");
    }

    /// Expected outcome: the piece's own share when it carries weight as crystal, otherwise the game's.
    internal static float LossOf(WearNTear wear, float vanilla)
    {
        bool carries = wear.m_supports && wear.m_materialType == WearNTear.MaterialType.Stone;
        float loss = carries && wear.TryGetComponent(out CrystalStrength mark) ? mark._verticalLoss : vanilla;
        if (RuleLog.IsOn())
        {
            ModLog.Verbose($"CrystalStrength.LossOf: carries={carries}, returns {loss}");
        }

        return loss;
    }
}
