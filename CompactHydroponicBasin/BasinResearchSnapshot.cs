namespace CompactHydroponicBasin;

/// <summary>
/// Immutable, thread-safe snapshot of unlocked research flags and precomputed
/// Densify multipliers.
/// </summary>
public sealed class BasinResearchSnapshot
{
  /// <summary>
  /// Default initial state with zero Densify tiers unlocked.
  /// </summary>
  public static readonly BasinResearchSnapshot Initial = new(
    densifyCount: 0,
    sunLampUnlocked: false,
    advancedCultivationUnlocked: false);

  /// <summary>
  /// Initializes a new immutable <see cref="BasinResearchSnapshot"/>.
  /// </summary>
  /// <param name="densifyCount">Completed Densify tier count (0..5).</param>
  /// <param name="sunLampUnlocked">
  /// Whether Built-in Sun Lamp is unlocked.
  /// </param>
  /// <param name="advancedCultivationUnlocked">
  /// Whether Advanced Cultivation is unlocked.
  /// </param>
  public BasinResearchSnapshot(
    int densifyCount,
    bool sunLampUnlocked,
    bool advancedCultivationUnlocked)
  {
    DensifyCount = Math.Clamp(densifyCount, 0, BasinConstants.MaxDensifyTier);
    FertilityMultiplier = BasinMath.ComputeFertilityMultiplier(DensifyCount);
    YieldAndWorkMultiplierInt =
      BasinMath.ComputeYieldAndWorkMultiplierInt(DensifyCount);
    YieldAndWorkMultiplier = YieldAndWorkMultiplierInt;
    InverseYieldAndWorkMultiplier =
      BasinMath.ComputeInverseYieldAndWorkMultiplier(DensifyCount);
    SunLampUnlocked = sunLampUnlocked;
    AdvancedCultivationUnlocked = advancedCultivationUnlocked;
  }

  /// <summary>Number of completed Densify tiers (0..5).</summary>
  public int DensifyCount { get; }

  /// <summary>Relative fertility multiplier (<c>1.4^n</c>).</summary>
  public float FertilityMultiplier { get; }

  /// <summary>Exact integer yield and work multiplier (<c>2^n</c>).</summary>
  public int YieldAndWorkMultiplierInt { get; }

  /// <summary>Floating-point yield and work multiplier (<c>2^n</c>).</summary>
  public float YieldAndWorkMultiplier { get; }

  /// <summary>
  /// Reciprocal work speed multiplier (<c>2^-n</c>) for hot-path scaling.
  /// </summary>
  public float InverseYieldAndWorkMultiplier { get; }

  /// <summary>Whether Built-in Sun Lamp research is finished.</summary>
  public bool SunLampUnlocked { get; }

  /// <summary>Whether Advanced Cultivation research is finished.</summary>
  public bool AdvancedCultivationUnlocked { get; }
}
