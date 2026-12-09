using System.Collections.Generic;
using System.Threading;
using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// Immutable snapshot of unlocked research flags and Densify multipliers.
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
    YieldAndWorkMultiplier =
      BasinMath.ComputeYieldAndWorkMultiplier(DensifyCount);
    SunLampUnlocked = sunLampUnlocked;
    AdvancedCultivationUnlocked = advancedCultivationUnlocked;
  }

  /// <summary>Number of completed Densify tiers (0..5).</summary>
  public int DensifyCount { get; }

  /// <summary>Relative fertility multiplier (<c>1.4^n</c>).</summary>
  public float FertilityMultiplier { get; }

  /// <summary>Yield and work multiplier (<c>2^n</c>).</summary>
  public float YieldAndWorkMultiplier { get; }

  /// <summary>Whether Built-in Sun Lamp research is finished.</summary>
  public bool SunLampUnlocked { get; }

  /// <summary>Whether Advanced Cultivation research is finished.</summary>
  public bool AdvancedCultivationUnlocked { get; }
}

/// <summary>
/// Thread-safe, lock-free cache of Compact Hydroponic Basin research state.
/// </summary>
public static class BasinResearchState
{
  private static BasinResearchSnapshot current = BasinResearchSnapshot.Initial;

  /// <summary>
  /// Gets the current immutable research snapshot in $O(1)$ time.
  /// </summary>
  public static BasinResearchSnapshot Current => Volatile.Read(ref current);

  /// <summary>
  /// Recomputes the research snapshot from <see cref="DefDatabase{T}"/> and
  /// atomically publishes it.
  /// </summary>
  public static void Refresh()
  {
    if (!CurrentGameHasResearchManager())
    {
      Reset();
      return;
    }

    int densify = 0;
    string[] tierNames = BasinConstants.DensifyResearchDefNames;
    for (int i = 0; i < tierNames.Length; i++)
    {
      ResearchProjectDef? proj =
        DefDatabase<ResearchProjectDef>.GetNamedSilentFail(tierNames[i]);
      if (proj is { IsFinished: true })
      {
        densify++;
      }
    }

    ResearchProjectDef? sunLamp =
      DefDatabase<ResearchProjectDef>.GetNamedSilentFail(
        BasinConstants.ResearchSunLampDefName);
    ResearchProjectDef? advCult =
      DefDatabase<ResearchProjectDef>.GetNamedSilentFail(
        BasinConstants.ResearchAdvCultDefName);

    var next = new BasinResearchSnapshot(
      densifyCount: densify,
      sunLampUnlocked: sunLamp is { IsFinished: true },
      advancedCultivationUnlocked: advCult is { IsFinished: true });
    Volatile.Write(ref current, next);
  }

  /// <summary>
  /// Resets the cached state back to the initial unresearched snapshot.
  /// </summary>
  public static void Reset()
  {
    Volatile.Write(ref current, BasinResearchSnapshot.Initial);
  }

  /// <summary>
  /// Synchronizes power draw and ambient glow for all spawned basins across
  /// active maps.
  /// </summary>
  public static void SyncSpawnedBasins()
  {
    if (Verse.Current.Game == null)
    {
      return;
    }

    List<Map>? maps = Find.Maps;
    if (maps == null || maps.Count == 0)
    {
      return;
    }

    ThingDef? basinDef = DefDatabase<ThingDef>.GetNamedSilentFail(
      BasinConstants.BuildingDefName);
    if (basinDef == null)
    {
      return;
    }

    for (int i = 0; i < maps.Count; i++)
    {
      List<Thing>? basins = maps[i].listerThings?.ThingsOfDef(basinDef);
      if (basins == null)
      {
        continue;
      }

      for (int j = 0; j < basins.Count; j++)
      {
        if (basins[j] is Building_CompactHydroponicBasin basin)
        {
          basin.SunLampComp?.SyncPowerAndGlow();
        }
      }
    }
  }

  private static bool CurrentGameHasResearchManager()
  {
    return Verse.Current.Game != null && Find.ResearchManager != null;
  }
}

/// <summary>
/// Synchronizes <see cref="BasinResearchState"/> across game lifecycle events.
/// </summary>
public sealed class BasinResearchGameComponent : GameComponent
{
  /// <summary>
  /// Initializes the component for the active RimWorld <see cref="Game"/>.
  /// </summary>
  /// <param name="game">Active game instance.</param>
  public BasinResearchGameComponent(Game game)
  {
  }

  /// <inheritdoc />
  public override void ExposeData()
  {
    base.ExposeData();
    if (Scribe.mode == LoadSaveMode.PostLoadInit)
    {
      BasinResearchState.Refresh();
    }
  }

  /// <inheritdoc />
  public override void FinalizeInit()
  {
    base.FinalizeInit();
    BasinResearchState.Refresh();
    BasinResearchState.SyncSpawnedBasins();
  }

  /// <inheritdoc />
  public override void StartedNewGame()
  {
    base.StartedNewGame();
    BasinResearchState.Refresh();
  }

  /// <inheritdoc />
  public override void LoadedGame()
  {
    base.LoadedGame();
    BasinResearchState.Refresh();
    BasinResearchState.SyncSpawnedBasins();
  }
}
