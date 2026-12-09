using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// Provides fast O(1) spatial lookups for Compact Hydroponic Basins.
/// </summary>
public static class BasinLookup
{
  /// <summary>
  /// Returns the <see cref="Building_CompactHydroponicBasin"/> occupying
  /// <paramref name="cell"/>, or <c>null</c> if none is present.
  /// </summary>
  /// <param name="map">Target map.</param>
  /// <param name="cell">Target map cell.</param>
  /// <returns>The basin edifice at <paramref name="cell"/>, if any.</returns>
  public static Building_CompactHydroponicBasin? GetBasinAt(
    Map? map,
    IntVec3 cell)
  {
    if (map == null || !cell.InBounds(map))
    {
      return null;
    }

    return cell.GetEdifice(map) as Building_CompactHydroponicBasin;
  }

  /// <summary>
  /// Checks whether a lit Built-in Sun Lamp covers <paramref name="cell"/>.
  /// </summary>
  /// <param name="map">Target map.</param>
  /// <param name="cell">Target map cell.</param>
  /// <returns><c>true</c> if an active lit sun lamp covers the cell.</returns>
  public static bool IsSunLampLitAt(Map? map, IntVec3 cell)
  {
    if (!BasinResearchState.Current.SunLampUnlocked)
    {
      return false;
    }

    Building_CompactHydroponicBasin? basin = GetBasinAt(map, cell);
    return basin?.SunLampComp is { IsLampLit: true };
  }
}
