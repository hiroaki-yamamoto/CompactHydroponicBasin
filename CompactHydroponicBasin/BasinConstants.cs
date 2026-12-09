using System.Collections.Immutable;

namespace CompactHydroponicBasin;

/// <summary>
/// Centralizes Def names and gameplay constants for Compact Hydroponic Basin.
/// </summary>
public static class BasinConstants
{
  /// <summary>Harmony instance identifier.</summary>
  public const string HarmonyId = "hiroakiyamamoto.compacthydroponicbasin";

  /// <summary>ThingDef name for the Compact Hydroponic Basin.</summary>
  public const string BuildingDefName = "CHB_CompactHydroponicBasin";

  /// <summary>ResearchDef name unlocking the basin building.</summary>
  public const string ResearchBasinDefName = "CHB_Res_Basin";

  /// <summary>ResearchDef name unlocking the Built-in Sun Lamp.</summary>
  public const string ResearchSunLampDefName = "CHB_Res_SunLamp";

  /// <summary>ResearchDef name unlocking non-hydroponic plants.</summary>
  public const string ResearchAdvCultDefName = "CHB_Res_AdvCult";

  /// <summary>
  /// Immutable list of ResearchDef names for Densify tiers 1 through 5.
  /// </summary>
  public static readonly ImmutableArray<string> DensifyResearchDefNames =
  [
    "CHB_Res_Densify1",
    "CHB_Res_Densify2",
    "CHB_Res_Densify3",
    "CHB_Res_Densify4",
    "CHB_Res_Densify5",
  ];

  /// <summary>Maximum number of Densify research tiers.</summary>
  public const int MaxDensifyTier = 5;

  /// <summary>Number of soil/plant cells in the 2x2 basin footprint.</summary>
  public const int BasinCellCount = 4;

  /// <summary>Base fertility matching vanilla Hydroponics Basin.</summary>
  public const float BaseFertility = 2.8f;

  /// <summary>Multiplicative fertility factor per Densify tier.</summary>
  public const float FertilityFactorPerTier = 1.4f;

  /// <summary>Multiplicative yield and work factor per Densify tier.</summary>
  public const float YieldAndWorkFactorPerTier = 2.0f;

  /// <summary>Base standby power draw in watts.</summary>
  public const float BasePowerConsumptionWatts = 50f;

  /// <summary>
  /// Additional power draw in watts when Built-in Sun Lamp is on.
  /// </summary>
  public const float SunLampExtraPowerWatts = 2900f;

  /// <summary>
  /// Fraction of each RimWorld day during which plants grow.
  /// </summary>
  public const float ActiveDaylightFraction = 0.55f;

  /// <summary>Number of RimWorld ticks per in-game day.</summary>
  public const int TicksPerDay = 60000;
}
