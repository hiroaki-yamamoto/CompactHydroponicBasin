using HarmonyLib;
using RimWorld;

namespace CompactHydroponicBasin.Patches;

/// <summary>
/// Applies cumulative Densify harvest yield scaling on Compact Hydroponic
/// Basin cells.
/// </summary>
[HarmonyPatch(typeof(Plant), nameof(Plant.YieldNow))]
public static class Patch_PlantYield
{
  /// <summary>
  /// Multiplies harvested crop yield by the active integer Densify multiplier.
  /// </summary>
  /// <param name="__instance">Plant being harvested.</param>
  /// <param name="__result">Base harvest yield.</param>
  [HarmonyPostfix]
  public static void Postfix(Plant __instance, ref int __result)
  {
    BasinResearchSnapshot research = BasinResearchState.Current;
    if (research.DensifyCount == 0 || __result <= 0 || !__instance.Spawned)
    {
      return;
    }

    if (BasinLookup.GetBasinAt(__instance.Map, __instance.Position) != null)
    {
      __result = BasinMath.ScaleHarvestYield(
        __result,
        research.YieldAndWorkMultiplierInt);
    }
  }
}
