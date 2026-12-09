using System.Collections.Immutable;
using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// Thread-safe, lock-free cache of Compact Hydroponic Basin research state
/// and resolved Def references.
/// </summary>
public static class BasinResearchState
{
  private static BasinResearchSnapshot current = BasinResearchSnapshot.Initial;

  /// <summary>
  /// Gets the current immutable research snapshot in constant time.
  /// </summary>
  public static BasinResearchSnapshot Current => Volatile.Read(ref current);

  /// <summary>
  /// Atomically publishes a new immutable research snapshot.
  /// </summary>
  /// <param name="next">Snapshot to publish.</param>
  /// <returns>
  /// <c>true</c> if <see cref="BasinResearchSnapshot.SunLampUnlocked"/>
  /// changed relative to the previous snapshot; otherwise <c>false</c>.
  /// </returns>
  public static bool Publish(BasinResearchSnapshot next)
  {
    ArgumentNullException.ThrowIfNull(next);
    BasinResearchSnapshot previous = Interlocked.Exchange(ref current, next);
    return previous.SunLampUnlocked != next.SunLampUnlocked;
  }

  /// <summary>
  /// Recomputes the research snapshot from <see cref="DefDatabase{T}"/> and
  /// atomically publishes it.
  /// </summary>
  /// <returns>
  /// <c>true</c> if <see cref="BasinResearchSnapshot.SunLampUnlocked"/>
  /// changed relative to the previous snapshot; otherwise <c>false</c>.
  /// </returns>
  public static bool Refresh()
  {
    if (!CurrentGameHasResearchManager())
    {
      return Reset();
    }

    int densify = 0;
    ImmutableArray<string> tierNames = BasinConstants.DensifyResearchDefNames;
    for (int i = 0; i < tierNames.Length; i++)
    {
      ResearchProjectDef? proj = DefCache.ResolveDensifyDef(i, tierNames[i]);
      if (proj is { IsFinished: true })
      {
        densify++;
      }
    }

    ResearchProjectDef? sunLamp = DefCache.ResolveSunLampDef();
    ResearchProjectDef? advCult = DefCache.ResolveAdvCultDef();

    var next = new BasinResearchSnapshot(
      densifyCount: densify,
      sunLampUnlocked: sunLamp is { IsFinished: true },
      advancedCultivationUnlocked: advCult is { IsFinished: true });
    return Publish(next);
  }

  /// <summary>
  /// Resets the cached state back to the initial unresearched snapshot.
  /// </summary>
  /// <returns>
  /// <c>true</c> if <see cref="BasinResearchSnapshot.SunLampUnlocked"/>
  /// changed relative to the previous snapshot; otherwise <c>false</c>.
  /// </returns>
  public static bool Reset()
  {
    return Publish(BasinResearchSnapshot.Initial);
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

    ThingDef? basinDef = DefCache.ResolveBasinThingDef();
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

  /// <summary>
  /// Lazily caches RimWorld Def references in a nested type so pure runtime
  /// reads and unit tests never trigger <c>Assembly-CSharp</c> type loading.
  /// </summary>
  private static class DefCache
  {
    private static readonly ResearchProjectDef?[] DensifyDefs =
      new ResearchProjectDef?[BasinConstants.DensifyResearchDefNames.Length];
    private static ResearchProjectDef? sunLampDef;
    private static ResearchProjectDef? advCultDef;
    private static ThingDef? basinThingDef;

    internal static ResearchProjectDef? ResolveDensifyDef(
      int index,
      string defName)
    {
      return ResolveResearchDef(ref DensifyDefs[index], defName);
    }

    internal static ResearchProjectDef? ResolveSunLampDef()
    {
      return ResolveResearchDef(
        ref sunLampDef,
        BasinConstants.ResearchSunLampDefName);
    }

    internal static ResearchProjectDef? ResolveAdvCultDef()
    {
      return ResolveResearchDef(
        ref advCultDef,
        BasinConstants.ResearchAdvCultDefName);
    }

    internal static ThingDef? ResolveBasinThingDef()
    {
      ThingDef? cached = Volatile.Read(ref basinThingDef);
      if (cached != null)
      {
        return cached;
      }

      ThingDef? resolved = DefDatabase<ThingDef>.GetNamedSilentFail(
        BasinConstants.BuildingDefName);
      if (resolved != null)
      {
        Interlocked.CompareExchange(ref basinThingDef, resolved, null);
        return Volatile.Read(ref basinThingDef);
      }

      return null;
    }

    private static ResearchProjectDef? ResolveResearchDef(
      ref ResearchProjectDef? cacheSlot,
      string defName)
    {
      ResearchProjectDef? cached = Volatile.Read(ref cacheSlot);
      if (cached != null)
      {
        return cached;
      }

      ResearchProjectDef? resolved =
        DefDatabase<ResearchProjectDef>.GetNamedSilentFail(defName);
      if (resolved != null)
      {
        Interlocked.CompareExchange(ref cacheSlot, resolved, null);
        return Volatile.Read(ref cacheSlot);
      }

      return null;
    }
  }
}
