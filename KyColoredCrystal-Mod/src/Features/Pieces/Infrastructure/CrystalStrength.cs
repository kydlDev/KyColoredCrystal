// CrystalStrength.cs - the mark on a crystal piece that says how much support it loses per metre.

using KyColoredCrystal.Core;
using KydlCore.Common;
using UnityEngine;

namespace KyColoredCrystal.Features.Pieces.Infrastructure;

/// <summary>Sits on the prefab, so every copy carries it. Read by the patch of the game's support numbers.</summary>
internal sealed class CrystalStrength : MonoBehaviour
{
    [SerializeField] private float _verticalLoss;

    internal static void Mark(GameObject prefab, float verticalLoss)
    {
        CrystalStrength mark = prefab.GetComponent<CrystalStrength>();
        mark = mark != null ? mark : prefab.AddComponent<CrystalStrength>();
        mark._verticalLoss = verticalLoss;
        ModLog.Verbose($"CrystalStrength.Mark: {prefab.name} loses {verticalLoss} per metre");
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
