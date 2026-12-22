// RulePropertyTests.cs - property tests (FsCheck): rules of the mod's own code that must hold for every input.

using System;
using System.Collections.Generic;
using System.Linq;
using FsCheck;
using KyColoredCrystal.Features.Brush.Domain;
using KyColoredCrystal.Features.Look.Domain;
using KyColoredCrystal.Features.Pieces.Domain;
using KyColoredCrystal.Features.Sets.Domain;
using KyColoredCrystal.Tests.Common;
using KydlCore.Core;

namespace KyColoredCrystal.Tests.Unit;

/// The stored look, the brush, the set copy, the refund and the strength of the pieces, each with generated inputs.
[TestFixture]
public class RulePropertyTests
{
    private const float Rounding = 0.00001f;
    private const int LastPattern = PatternRules.Last;

    // half the values inside 0..1, half anywhere a float can be, so both the kept and the clamped branch are reached
    private static Gen<float> Value()
    {
        return Gen.OneOf(Gen.Choose(0, 1000).Select(i => i / 1000f), Props.AnyFiniteFloat());
    }

    private static Arbitrary<CrystalLook> Looks()
    {
        Gen<CrystalLook> gen = from v in Gen.ArrayOf(6, Value())
                               from pattern in Gen.Choose(0, LastPattern)
                               select new CrystalLook(v[0], v[1], v[2], v[3], v[4], v[5], (CrystalPattern)pattern);
        return gen.ToArbitrary();
    }

    private static Arbitrary<int> Between(int low, int high)
    {
        return Gen.Choose(low, high).ToArbitrary();
    }

    private static bool Inside(float value, float max)
    {
        return value >= 0f && value <= max;
    }

    private static bool LiesBetween(float value, float low, float high)
    {
        return value >= low - Rounding && value <= high + Rounding;
    }

    [Test]
    public void Property_AnyLook_EndsInsideItsRanges_AndSurvivesSavingAndReading()
    {
        Props.Check(Prop.ForAll(Looks(), look =>
        {
            CrystalLook kept = CrystalLookRules.Decide(look).Value;
            OperationResponse<CrystalLook> read = CrystalLookRules.Read(CrystalLookRules.Text(kept));
            float[] shares = { kept.Red, kept.Green, kept.Blue, kept.Opacity, kept.Reflection };
            bool inside = shares.All(share => Inside(share, 1f)) && Inside(kept.Glow, CrystalLookRules.MaxGlow);
            bool same = read.Reason == CrystalLookRules.Stored && read.Value.Equals(kept);
            return inside && same && read.Value.Pattern == look.Pattern;
        }));
    }

    [Test]
    public void Property_AnyStoredText_IsReadOrRefused_NeverThrows()
    {
        Props.Check(Prop.ForAll(Props.TextFrom("0123456789.;-+eE,NaN ", 40).ToArbitrary(), text =>
        {
            OperationResponse<CrystalLook> read = CrystalLookRules.Read(text);
            return read.Status == ResponseStatus.Rejected ||
                   (Inside(read.Value.Opacity, 1f) && Enum.IsDefined(typeof(CrystalPattern), read.Value.Pattern));
        }));
    }

    [Test]
    public void Property_AnyHexColour_ComesBackTheSame()
    {
        Props.Check(Prop.ForAll(Between(0, 0xFFFFFF), number =>
        {
            string hex = "#" + number.ToString("X6");
            return BrushRules.HexOf(BrushRules.LookOf(hex, 0.5f, 0.5f).Value) == hex;
        }));
    }

    [Test]
    public void Property_Tint_LiesBetweenGlassAndBrushColour_AndReplaceIsTheBrush()
    {
        Props.Check(Prop.ForAll(Looks(), Value().ToArbitrary(), (look, strength) =>
        {
            CrystalLook brush = CrystalLookRules.Decide(look).Value;
            CrystalLook tinted = BrushRules.Mix(brush, BrushMode.Tint, strength);
            bool red = LiesBetween(tinted.Red, brush.Red, CrystalLookRules.Vanilla.Red);
            bool green = LiesBetween(tinted.Green, brush.Green, CrystalLookRules.Vanilla.Green);
            bool blue = LiesBetween(tinted.Blue, brush.Blue, CrystalLookRules.Vanilla.Blue);
            return red && green && blue && BrushRules.Mix(brush, BrushMode.Replace, strength).Equals(brush);
        }));
    }

    [Test]
    public void Property_SetCopy_TurnsAndCopiesStayInRange_AndTurningBackUndoesIt()
    {
        Props.Check(Prop.ForAll(Between(0, 15), Between(-100, 100), (start, steps) =>
        {
            float from = start * SetRules.TurnStep;
            float turned = SetRules.Turned(from, steps);
            int copies = SetRules.Copies(start, steps);
            bool turnInRange = turned >= 0f && turned < 360f;
            bool undone = Math.Abs(SetRules.Turned(turned, -steps) - from) < Rounding;
            return turnInRange && undone && copies >= 1 && copies <= SetRules.MaxCopies;
        }));
    }

    [Test]
    public void Property_SetCopy_ClickingTheSamePieceTwice_LeavesTheSelectionAsItWas()
    {
        var selections = Gen.ArrayOf(Gen.Choose(0, 50)).Select(ids => ids.Distinct().ToArray())
            .ToArbitrary();
        Props.Check(Prop.ForAll(selections, Between(0, 60), (ids, piece) =>
        {
            var selected = new List<int>(ids);
            SetRules.Toggle(selected, piece);
            SetRules.Toggle(selected, piece);
            return new HashSet<int>(ids).SetEquals(selected) && selected.Count == ids.Length;
        }));
    }

    [Test]
    public void Property_Refund_GivesBackExactlyWhatWasPaid()
    {
        Props.Check(Prop.ForAll(Between(0, 999), Between(0, 999), (crystal, wood) =>
        {
            var cost = new Dictionary<string, int> { ["Crystal"] = crystal, ["Wood"] = wood };
            var back = PaidCostRules.Read(PaidCostRules.Text(false, cost))
                .ToDictionary(item => item.Key, item => item.Value);
            return back.Count == cost.Count(item => item.Value > 0) && back.All(item => cost[item.Key] == item.Value);
        }));
    }

    [Test]
    public void Property_Strength_EveryPieceHeightReachesSixteenMetres_AndNotOnePieceMore()
    {
        // the game: each piece keeps (1 - loss * distance) of the support below it, a tenth is the least that stands
        Props.Check(Prop.ForAll(Between(25, 800), centimetres =>
        {
            float height = centimetres / 100f;
            int stack = SupportRules.Stack(height);
            double kept = 1.0 - SupportRules.VerticalLoss(height) * (height + 0.1);
            return stack * height >= SupportRules.MaxHeight - 0.01f * height && Math.Pow(kept, stack - 1) > 0.1 &&
                   Math.Pow(kept, stack) < 0.1;
        }));
    }
}
