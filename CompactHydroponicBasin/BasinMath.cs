using System.Globalization;

namespace CompactHydroponicBasin;

/// <summary>
/// Represents the harvest ETA state of crops inside a basin.
/// </summary>
public enum BasinEtaStatus
{
  /// <summary>No living plants occupy the basin cells.</summary>
  None = 0,

  /// <summary>All planted crops are currently harvestable.</summary>
  Ready = 1,

  /// <summary>At least one immature plant has zero growth rate.</summary>
  Paused = 2,

  /// <summary>Crops are actively growing toward maturity.</summary>
  Growing = 3,
}

/// <summary>
/// Captures the growth state of a single living plant for pure ETA and yield
/// calculations.
/// </summary>
/// <param name="IsHarvestableNow">
/// Whether the plant can be harvested now.
/// </param>
/// <param name="Growth">Current normalized growth in [0, 1].</param>
/// <param name="GrowthRate">Effective growth rate multiplier.</param>
/// <param name="GrowDays">Base days required to reach full growth.</param>
/// <param name="CurrentScaledYield">
/// Immediate harvest yield from the plant (already scaled by Densify).
/// </param>
/// <param name="FullMatureBaseYield">
/// Unscaled base yield at full 100% maturity.
/// </param>
public readonly record struct PlantGrowthSample(
  bool IsHarvestableNow,
  float Growth,
  float GrowthRate,
  float GrowDays,
  int CurrentScaledYield,
  float FullMatureBaseYield);

/// <summary>
/// Provides pure, allocation-free, thread-safe calculations for Densify
/// scaling, expected harvest yield, harvest ETA, and Built-in Sun Lamp state.
/// </summary>
public static class BasinMath
{
  private static ReadOnlySpan<float> FertilityMultipliers =>
  [
    1.0f,
    1.4f,
    1.96f,
    2.744f,
    3.8416f,
    5.37824f,
  ];

  private static ReadOnlySpan<float> InverseYieldAndWorkMultipliers =>
  [
    1.0f,
    0.5f,
    0.25f,
    0.125f,
    0.0625f,
    0.03125f,
  ];

  /// <summary>
  /// Computes the cumulative fertility multiplier relative to the initial
  /// state in constant time via a precomputed lookup table.
  /// </summary>
  /// <param name="densifyCount">Completed Densify tier count (0..5).</param>
  /// <returns>Relative fertility multiplier (1.00 to 5.37824).</returns>
  public static float ComputeFertilityMultiplier(int densifyCount)
  {
    int clamped = Math.Clamp(densifyCount, 0, BasinConstants.MaxDensifyTier);
    return FertilityMultipliers[clamped];
  }

  /// <summary>
  /// Computes the exact integer cumulative harvest yield and plant work
  /// multiplier (<c>2^n</c>) in constant time.
  /// </summary>
  /// <param name="densifyCount">Completed Densify tier count (0..5).</param>
  /// <returns>Integer multiplier (1, 2, 4, 8, 16, or 32).</returns>
  public static int ComputeYieldAndWorkMultiplierInt(int densifyCount)
  {
    int clamped = Math.Clamp(densifyCount, 0, BasinConstants.MaxDensifyTier);
    return 1 << clamped;
  }

  /// <summary>
  /// Computes the cumulative harvest yield and plant work multiplier.
  /// </summary>
  /// <param name="densifyCount">Completed Densify tier count (0..5).</param>
  /// <returns>Yield and work multiplier (1, 2, 4, 8, 16, or 32).</returns>
  public static float ComputeYieldAndWorkMultiplier(int densifyCount)
  {
    return ComputeYieldAndWorkMultiplierInt(densifyCount);
  }

  /// <summary>
  /// Computes the exact binary floating-point reciprocal of the Densify work
  /// multiplier (<c>2^-n</c>) so hot-path work scaling uses multiplication.
  /// </summary>
  /// <param name="densifyCount">Completed Densify tier count (0..5).</param>
  /// <returns>Reciprocal multiplier (1.0 down to 0.03125).</returns>
  public static float ComputeInverseYieldAndWorkMultiplier(int densifyCount)
  {
    int clamped = Math.Clamp(densifyCount, 0, BasinConstants.MaxDensifyTier);
    return InverseYieldAndWorkMultipliers[clamped];
  }

  /// <summary>
  /// Scales a positive base integer harvest yield by an integer Densify
  /// multiplier without floating-point rounding or 32-bit overflow.
  /// </summary>
  /// <param name="baseYield">Unscaled harvest yield.</param>
  /// <param name="yieldMultiplier">Integer Densify multiplier.</param>
  /// <returns>Scaled harvest yield clamped to [0, int.MaxValue].</returns>
  public static int ScaleHarvestYield(int baseYield, int yieldMultiplier)
  {
    if (baseYield <= 0 || yieldMultiplier <= 0)
    {
      return 0;
    }

    long scaled = (long)baseYield * yieldMultiplier;
    return scaled >= int.MaxValue ? int.MaxValue : (int)scaled;
  }

  /// <summary>
  /// Formats a relative fertility multiplier as a percentage rounded to two
  /// decimal places (e.g., <c>100.00%</c> or <c>537.82%</c>).
  /// </summary>
  /// <param name="fertilityMultiplier">Relative fertility multiplier.</param>
  /// <returns>Formatted percentage string including the trailing %.</returns>
  public static string FormatFertilityPercent(float fertilityMultiplier)
  {
    float percent = fertilityMultiplier * 100f;
    return string.Concat(
      percent.ToString("F2", CultureInfo.InvariantCulture),
      "%");
  }

  /// <summary>
  /// Computes total expected harvest yield for a basin.
  /// </summary>
  /// <param name="plants">
  /// Living plants currently growing on the basin.
  /// </param>
  /// <param name="configuredYield">
  /// Base harvest yield of the configured plant when no crops are sown.
  /// </param>
  /// <param name="basinCellCount">
  /// Total cell count (4 for a 2x2 basin).
  /// </param>
  /// <param name="yieldMultiplier">Active Densify yield multiplier.</param>
  /// <returns>Expected total harvest yield across the basin.</returns>
  public static int ComputeExpectedHarvestYield(
    ReadOnlySpan<PlantGrowthSample> plants,
    float configuredYield,
    int basinCellCount,
    float yieldMultiplier)
  {
    if (yieldMultiplier <= 0f)
    {
      return 0;
    }

    if (plants.IsEmpty)
    {
      if (configuredYield <= 0f || basinCellCount <= 0)
      {
        return 0;
      }

      return RoundClampedNonNegative(
        (double)configuredYield * basinCellCount * yieldMultiplier);
    }

    long total = 0;
    for (int i = 0; i < plants.Length; i++)
    {
      PlantGrowthSample p = plants[i];
      if (p.IsHarvestableNow)
      {
        total += Math.Max(0, p.CurrentScaledYield);
      }
      else if (p.FullMatureBaseYield > 0f)
      {
        total += RoundClampedNonNegative(
          (double)p.FullMatureBaseYield * yieldMultiplier);
      }
    }

    return total >= int.MaxValue ? int.MaxValue : (int)total;
  }

  /// <summary>
  /// Computes the maximum remaining ticks until all planted crops reach
  /// 100% maturity (maximum harvest yield).
  /// </summary>
  /// <param name="plants">
  /// Living plants currently growing on the basin.
  /// </param>
  /// <param name="remainingTicks">
  /// Output remaining ticks when <see cref="BasinEtaStatus.Growing"/>.
  /// </param>
  /// <returns>
  /// The overall <see cref="BasinEtaStatus"/> for the basin.
  /// </returns>
  public static BasinEtaStatus ComputeHarvestEtaTicks(
    ReadOnlySpan<PlantGrowthSample> plants,
    out int remainingTicks)
  {
    remainingTicks = 0;
    if (plants.IsEmpty)
    {
      return BasinEtaStatus.None;
    }

    bool allHarvestable = true;
    int maxTicks = 0;

    for (int i = 0; i < plants.Length; i++)
    {
      PlantGrowthSample p = plants[i];
      if (p.IsHarvestableNow)
      {
        continue;
      }

      allHarvestable = false;
      if (p.GrowthRate <= 0f)
      {
        remainingTicks = 0;
        return BasinEtaStatus.Paused;
      }

      double remainingGrowth = Math.Max(0.0, 1.0 - p.Growth);
      if (remainingGrowth <= 0.0 || p.GrowDays <= 0f)
      {
        continue;
      }

      double effectiveRate =
        (double)p.GrowthRate * BasinConstants.ActiveDaylightFraction;
      double remainingDays = remainingGrowth * p.GrowDays / effectiveRate;
      int ticks = RoundClampedNonNegative(
        remainingDays * BasinConstants.TicksPerDay);
      if (ticks > maxTicks)
      {
        maxTicks = ticks;
      }
    }

    if (allHarvestable)
    {
      return BasinEtaStatus.Ready;
    }

    remainingTicks = maxTicks;
    return BasinEtaStatus.Growing;
  }

  /// <summary>
  /// Determines the unified target Sun Lamp state when toggling multiple
  /// selected basins, based on the primary (first) selected basin.
  /// </summary>
  /// <param name="primaryEnabled">Current state of the primary basin.</param>
  /// <returns>Target state to apply to every selected basin.</returns>
  public static bool ComputeMultiSelectTargetState(bool primaryEnabled)
  {
    return !primaryEnabled;
  }

  /// <summary>
  /// Computes whether the Built-in Sun Lamp is effectively active given its
  /// persisted toggle state and whether the required research is unlocked.
  /// </summary>
  /// <param name="storedEnabled">Persisted per-building toggle state.</param>
  /// <param name="sunLampUnlocked">
  /// Whether the Built-in Sun Lamp research is finished.
  /// </param>
  /// <returns>
  /// <c>true</c> if enabled and unlocked; otherwise <c>false</c>.
  /// </returns>
  public static bool ComputeEffectiveSunLampEnabled(
    bool storedEnabled,
    bool sunLampUnlocked)
  {
    return storedEnabled && sunLampUnlocked;
  }

  /// <summary>
  /// Computes the next persisted Sun Lamp toggle state when the user changes
  /// the toggle, clamping to <c>false</c> while research is locked.
  /// </summary>
  /// <param name="requestedEnabled">Requested toggle state.</param>
  /// <param name="sunLampUnlocked">
  /// Whether the Built-in Sun Lamp research is finished.
  /// </param>
  /// <returns>Next persisted toggle state.</returns>
  public static bool ComputeNextSunLampEnabled(
    bool requestedEnabled,
    bool sunLampUnlocked)
  {
    return requestedEnabled && sunLampUnlocked;
  }

  /// <summary>
  /// Computes total basin power consumption in watts for the current Built-in
  /// Sun Lamp state and research unlock status.
  /// </summary>
  /// <param name="basePowerWatts">Standby basin power draw in watts.</param>
  /// <param name="extraPowerWatts">
  /// Additional power draw when the Built-in Sun Lamp is active.
  /// </param>
  /// <param name="storedEnabled">Persisted per-building toggle state.</param>
  /// <param name="sunLampUnlocked">
  /// Whether the Built-in Sun Lamp research is finished.
  /// </param>
  /// <returns>Total power draw in watts.</returns>
  public static float ComputeBasinPowerConsumption(
    float basePowerWatts,
    float extraPowerWatts,
    bool storedEnabled,
    bool sunLampUnlocked)
  {
    return ComputeEffectiveSunLampEnabled(storedEnabled, sunLampUnlocked)
      ? basePowerWatts + extraPowerWatts
      : basePowerWatts;
  }

  private static int RoundClampedNonNegative(double value)
  {
    if (double.IsNaN(value) || value <= 0.0)
    {
      return 0;
    }

    if (double.IsInfinity(value) || value >= int.MaxValue)
    {
      return int.MaxValue;
    }

    double rounded = Math.Round(value, MidpointRounding.AwayFromZero);
    return rounded >= int.MaxValue ? int.MaxValue : (int)rounded;
  }
}
