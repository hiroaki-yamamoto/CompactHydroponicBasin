using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CompactHydroponicBasin.Tests;

/// <summary>
/// Unit tests for pure domain calculations in <see cref="BasinMath"/> and
/// <see cref="BasinResearchSnapshot"/>.
/// </summary>
[TestClass]
public sealed class BasinMathTests
{
  /// <summary>
  /// Verifies multiplicative Densify tier scaling and boundary clamping.
  /// </summary>
  [TestMethod]
  [DataRow(-1, 1.00f, "100.00%", 1f)]
  [DataRow(0, 1.00f, "100.00%", 1f)]
  [DataRow(1, 1.40f, "140.00%", 2f)]
  [DataRow(2, 1.96f, "196.00%", 4f)]
  [DataRow(3, 2.744f, "274.40%", 8f)]
  [DataRow(4, 3.8416f, "384.16%", 16f)]
  [DataRow(5, 5.37824f, "537.82%", 32f)]
  [DataRow(99, 5.37824f, "537.82%", 32f)]
  public void DensifyMultipliers_StackMultiplicatively_AndClampBounds(
    int densifyCount,
    float expectedFertilityMult,
    string expectedFertilityString,
    float expectedYieldWorkMult)
  {
    float fert = BasinMath.ComputeFertilityMultiplier(densifyCount);
    float yieldWork = BasinMath.ComputeYieldAndWorkMultiplier(densifyCount);
    string formatted = BasinMath.FormatFertilityPercent(fert);

    Assert.AreEqual(expectedFertilityMult, fert, 0.0001f);
    Assert.AreEqual(expectedYieldWorkMult, yieldWork, 0.0001f);
    Assert.AreEqual(expectedFertilityString, formatted);
  }

  /// <summary>
  /// Verifies projected yield for empty basins with and without a crop.
  /// </summary>
  [TestMethod]
  public void ComputeExpectedHarvestYield_UsesConfiguredCropWhenEmpty()
  {
    List<PlantGrowthSample> empty = [];

    int baseYield = BasinMath.ComputeExpectedHarvestYield(
      empty,
      configuredYield: 6f,
      basinCellCount: BasinConstants.BasinCellCount,
      yieldMultiplier: 1f);
    int maxYield = BasinMath.ComputeExpectedHarvestYield(
      empty,
      configuredYield: 6f,
      basinCellCount: BasinConstants.BasinCellCount,
      yieldMultiplier: 32f);
    int unsetYield = BasinMath.ComputeExpectedHarvestYield(
      empty,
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
    List<PlantGrowthSample> plants =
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
    List<PlantGrowthSample> plants =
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
    List<PlantGrowthSample> plants =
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
    List<PlantGrowthSample> plants =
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
    Assert.AreEqual(1.0f, initial.YieldAndWorkMultiplier);
    Assert.IsFalse(initial.SunLampUnlocked);
    Assert.IsFalse(initial.AdvancedCultivationUnlocked);

    var max = new BasinResearchSnapshot(
      densifyCount: 5,
      sunLampUnlocked: true,
      advancedCultivationUnlocked: true);
    Assert.AreEqual(5, max.DensifyCount);
    Assert.AreEqual(5.37824f, max.FertilityMultiplier, 0.0001f);
    Assert.AreEqual(32f, max.YieldAndWorkMultiplier);
    Assert.IsTrue(max.SunLampUnlocked);
    Assert.IsTrue(max.AdvancedCultivationUnlocked);
  }
}
