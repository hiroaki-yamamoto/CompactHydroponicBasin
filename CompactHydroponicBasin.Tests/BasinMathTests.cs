using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CompactHydroponicBasin.Tests;

/// <summary>
/// Unit tests for pure domain calculations in <see cref="BasinMath"/>,
/// <see cref="BasinResearchSnapshot"/>, and <see cref="BasinResearchState"/>.
/// </summary>
[TestClass]
public sealed class BasinMathTests
{
  /// <summary>
  /// Verifies multiplicative Densify tier scaling, exact integer/reciprocal
  /// values, and boundary clamping.
  /// </summary>
  [TestMethod]
  [DataRow(-1, 1.00f, "100.00%", 1, 1f, 1.0f)]
  [DataRow(0, 1.00f, "100.00%", 1, 1f, 1.0f)]
  [DataRow(1, 1.40f, "140.00%", 2, 2f, 0.5f)]
  [DataRow(2, 1.96f, "196.00%", 4, 4f, 0.25f)]
  [DataRow(3, 2.744f, "274.40%", 8, 8f, 0.125f)]
  [DataRow(4, 3.8416f, "384.16%", 16, 16f, 0.0625f)]
  [DataRow(5, 5.37824f, "537.82%", 32, 32f, 0.03125f)]
  [DataRow(99, 5.37824f, "537.82%", 32, 32f, 0.03125f)]
  public void DensifyMultipliers_StackMultiplicatively_AndClampBounds(
    int densifyCount,
    float expectedFertilityMult,
    string expectedFertilityString,
    int expectedYieldWorkInt,
    float expectedYieldWorkMult,
    float expectedInverseMult)
  {
    float fert = BasinMath.ComputeFertilityMultiplier(densifyCount);
    int yieldWorkInt = BasinMath.ComputeYieldAndWorkMultiplierInt(
      densifyCount);
    float yieldWork = BasinMath.ComputeYieldAndWorkMultiplier(densifyCount);
    float inverse = BasinMath.ComputeInverseYieldAndWorkMultiplier(
      densifyCount);
    string formatted = BasinMath.FormatFertilityPercent(fert);

    Assert.AreEqual(expectedFertilityMult, fert, 0.0001f);
    Assert.AreEqual(expectedYieldWorkInt, yieldWorkInt);
    Assert.AreEqual(expectedYieldWorkMult, yieldWork, 0.0001f);
    Assert.AreEqual(expectedInverseMult, inverse, 0.000001f);
    Assert.AreEqual(expectedFertilityString, formatted);
  }

  /// <summary>
  /// Verifies exact integer yield scaling handles normal, non-positive, and
  /// overflowing inputs safely.
  /// </summary>
  [TestMethod]
  [DataRow(0, 32, 0)]
  [DataRow(-5, 32, 0)]
  [DataRow(6, 0, 0)]
  [DataRow(6, 1, 6)]
  [DataRow(6, 32, 192)]
  [DataRow(int.MaxValue, 2, int.MaxValue)]
  public void ScaleHarvestYield_ComputesExactOrClampedValue(
    int baseYield,
    int multiplier,
    int expected)
  {
    Assert.AreEqual(
      expected,
      BasinMath.ScaleHarvestYield(baseYield, multiplier));
  }

  /// <summary>
  /// Verifies projected yield for empty basins with and without a crop.
  /// </summary>
  [TestMethod]
  public void ComputeExpectedHarvestYield_UsesConfiguredCropWhenEmpty()
  {
    int baseYield = BasinMath.ComputeExpectedHarvestYield(
      [],
      configuredYield: 6f,
      basinCellCount: BasinConstants.BasinCellCount,
      yieldMultiplier: 1f);
    int maxYield = BasinMath.ComputeExpectedHarvestYield(
      [],
      configuredYield: 6f,
      basinCellCount: BasinConstants.BasinCellCount,
      yieldMultiplier: 32f);
    int unsetYield = BasinMath.ComputeExpectedHarvestYield(
      [],
      configuredYield: 0f,
      basinCellCount: BasinConstants.BasinCellCount,
      yieldMultiplier: 32f);

    Assert.AreEqual(24, baseYield);
    Assert.AreEqual(768, maxYield);
    Assert.AreEqual(0, unsetYield);
  }

  /// <summary>
  /// Verifies expected yield sums mature scaled yields and immature ones.
  /// </summary>
  [TestMethod]
  public void ComputeExpectedHarvestYield_HandlesMixedPlants()
  {
    PlantGrowthSample[] plants =
    [
      new(true, 0.85f, 2.8f, 3.0f, 160, 6f),
      new(false, 0.40f, 2.8f, 3.0f, 0, 6f),
      new(false, 0.20f, 2.8f, 3.0f, 0, 6f),
    ];

    int total = BasinMath.ComputeExpectedHarvestYield(
      plants,
      configuredYield: 6f,
      basinCellCount: 4,
      yieldMultiplier: 32f);

    // 160 + (6 * 32) + (6 * 32) = 544
    Assert.AreEqual(544, total);
  }

  /// <summary>Verifies ETA reports None when no plants are growing.</summary>
  [TestMethod]
  public void ComputeHarvestEtaTicks_ReturnsNoneWhenNoPlants()
  {
    BasinEtaStatus status = BasinMath.ComputeHarvestEtaTicks(
      [],
      out int remainingTicks);

    Assert.AreEqual(BasinEtaStatus.None, status);
    Assert.AreEqual(0, remainingTicks);
  }

  /// <summary>
  /// Verifies ETA reports Ready when all plants are harvestable.
  /// </summary>
  [TestMethod]
  public void ComputeHarvestEtaTicks_ReturnsReadyWhenAllHarvestable()
  {
    PlantGrowthSample[] plants =
    [
      new(true, 0.75f, 2.8f, 3.0f, 5, 6f),
      new(true, 1.00f, 2.8f, 3.0f, 6, 6f),
    ];

    BasinEtaStatus status = BasinMath.ComputeHarvestEtaTicks(
      plants,
      out int remainingTicks);

    Assert.AreEqual(BasinEtaStatus.Ready, status);
    Assert.AreEqual(0, remainingTicks);
  }

  /// <summary>
  /// Verifies ETA reports Paused when an immature plant has zero growth rate.
  /// </summary>
  [TestMethod]
  public void ComputeHarvestEtaTicks_ReturnsPausedWhenGrowthRateZero()
  {
    PlantGrowthSample[] plants =
    [
      new(true, 0.80f, 2.8f, 3.0f, 5, 6f),
      new(false, 0.30f, 0f, 3.0f, 0, 6f),
    ];

    BasinEtaStatus status = BasinMath.ComputeHarvestEtaTicks(
      plants,
      out int remainingTicks);

    Assert.AreEqual(BasinEtaStatus.Paused, status);
    Assert.AreEqual(0, remainingTicks);
  }

  /// <summary>
  /// Verifies ETA computes maximum remaining ticks to 100% maturity.
  /// </summary>
  [TestMethod]
  public void ComputeHarvestEtaTicks_ReturnsMaxRemainingTicksToFullMaturity()
  {
    PlantGrowthSample[] plants =
    [
      new(true, 0.90f, 2.8f, 3.0f, 5, 6f),
      new(false, 0.50f, 2.0f, 2.2f, 0, 6f),
      new(false, 0.25f, 2.0f, 2.2f, 0, 6f),
    ];

    BasinEtaStatus status = BasinMath.ComputeHarvestEtaTicks(
      plants,
      out int remainingTicks);

    // Slowest immature plant: (1.0 - 0.25) * 2.2 / (2.0 * 0.55)
    // = 1.5 days = 90,000 ticks.
    Assert.AreEqual(BasinEtaStatus.Growing, status);
    Assert.AreEqual(90000, remainingTicks);
  }

  /// <summary>
  /// Verifies ETA clamps extremely slow growth rates instead of overflowing.
  /// </summary>
  [TestMethod]
  public void ComputeHarvestEtaTicks_ClampsOverflowToIntMaxValue()
  {
    PlantGrowthSample[] plants =
    [
      new(false, 0.0f, 1e-9f, 100.0f, 0, 6f),
    ];

    BasinEtaStatus status = BasinMath.ComputeHarvestEtaTicks(
      plants,
      out int remainingTicks);

    Assert.AreEqual(BasinEtaStatus.Growing, status);
    Assert.AreEqual(int.MaxValue, remainingTicks);
  }

  /// <summary>
  /// Verifies multi-select sun lamp target state inverts primary basin state.
  /// </summary>
  [TestMethod]
  [DataRow(true, false)]
  [DataRow(false, true)]
  public void ComputeMultiSelectTargetState_InvertsPrimaryState(
    bool primaryEnabled,
    bool expectedTarget)
  {
    Assert.AreEqual(
      expectedTarget,
      BasinMath.ComputeMultiSelectTargetState(primaryEnabled));
  }

  /// <summary>
  /// Verifies initial and tier-5 <see cref="BasinResearchSnapshot"/> values.
  /// </summary>
  [TestMethod]
  public void BasinResearchSnapshot_InitialAndMaxValuesMatchSpec()
  {
    BasinResearchSnapshot initial = BasinResearchSnapshot.Initial;
    Assert.AreEqual(0, initial.DensifyCount);
    Assert.AreEqual(1.0f, initial.FertilityMultiplier);
    Assert.AreEqual(1, initial.YieldAndWorkMultiplierInt);
    Assert.AreEqual(1.0f, initial.YieldAndWorkMultiplier);
    Assert.AreEqual(1.0f, initial.InverseYieldAndWorkMultiplier);
    Assert.IsFalse(initial.SunLampUnlocked);
    Assert.IsFalse(initial.AdvancedCultivationUnlocked);

    var max = new BasinResearchSnapshot(
      densifyCount: 5,
      sunLampUnlocked: true,
      advancedCultivationUnlocked: true);
    Assert.AreEqual(5, max.DensifyCount);
    Assert.AreEqual(5.37824f, max.FertilityMultiplier, 0.0001f);
    Assert.AreEqual(32, max.YieldAndWorkMultiplierInt);
    Assert.AreEqual(32f, max.YieldAndWorkMultiplier);
    Assert.AreEqual(0.03125f, max.InverseYieldAndWorkMultiplier, 0.000001f);
    Assert.IsTrue(max.SunLampUnlocked);
    Assert.IsTrue(max.AdvancedCultivationUnlocked);
  }

  /// <summary>
  /// Verifies <see cref="BasinResearchState.Publish"/> reports sun lamp unlock
  /// transitions accurately and resets cleanly.
  /// </summary>
  [TestMethod]
  public void BasinResearchState_Publish_ReportsSunLampUnlockTransitions()
  {
    BasinResearchState.Reset();
    try
    {
      var unlocked = new BasinResearchSnapshot(3, true, false);
      var sameUnlock = new BasinResearchSnapshot(5, true, true);

      Assert.IsTrue(BasinResearchState.Publish(unlocked));
      Assert.IsFalse(BasinResearchState.Publish(sameUnlock));
      Assert.AreEqual(5, BasinResearchState.Current.DensifyCount);
      Assert.IsTrue(BasinResearchState.Reset());
      Assert.IsFalse(BasinResearchState.Reset());
    }
    finally
    {
      BasinResearchState.Reset();
    }
  }

  /// <summary>
  /// Verifies concurrent reads and publishes on
  /// <see cref="BasinResearchState"/> always observe valid immutable
  /// snapshots without throwing.
  /// </summary>
  [TestMethod]
  public void BasinResearchState_ConcurrentReadsAndPublishes_AreThreadSafe()
  {
    BasinResearchState.Reset();
    try
    {
      BasinResearchSnapshot[] states =
      [
        BasinResearchSnapshot.Initial,
        new(2, true, false),
        new(5, true, true),
      ];

      Parallel.For(0, 1000, i =>
      {
        if ((i & 7) == 0)
        {
          BasinResearchState.Publish(states[i % states.Length]);
        }

        BasinResearchSnapshot snap = BasinResearchState.Current;
        Assert.IsNotNull(snap);
        Assert.IsTrue(
          snap.DensifyCount >= 0
          && snap.DensifyCount <= BasinConstants.MaxDensifyTier);
      });
    }
    finally
    {
      BasinResearchState.Reset();
    }
  }
}
