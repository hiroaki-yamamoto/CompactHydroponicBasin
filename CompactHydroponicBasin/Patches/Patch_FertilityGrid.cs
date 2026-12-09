using HarmonyLib;
using RimWorld;
using Verse;

namespace CompactHydroponicBasin.Patches;

/// <summary>
/// Applies cumulative Densify fertility multipliers on Compact Hydroponic
/// Basin cells.
/// </summary>
[HarmonyPatch(typeof(FertilityGrid), "CalculateFertilityAt")]
public static class Patch_FertilityGrid
{
  /// <summary>
  /// Scales basin cell fertility by the active Densify multiplier.
  /// </summary>
  /// <param name="loc">Target map cell.</param>
  /// <param name="___map">Owning map instance.</param>
  /// <param name="__result">Computed fertility value.</param>
  [HarmonyPostfix]
  public static void Postfix(IntVec3 loc, Map ___map, ref float __result)
  {
    BasinResearchSnapshot research = BasinResearchState.Current;
    if (research.DensifyCount == 0 && __result > 0f)
    {
      return;
    }

    Building_CompactHydroponicBasin? basin =
      BasinLookup.GetBasinAt(___map, loc);
    if (basin != null)
    {
      float baseFertility = basin.def.fertility > 0f
        ? basin.def.fertility
        : BasinConstants.BaseFertility;
      __result = baseFertility * research.FertilityMultiplier;
    }
  }
}
