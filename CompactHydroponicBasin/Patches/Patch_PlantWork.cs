using HarmonyLib;
using RimWorld;

namespace CompactHydroponicBasin.Patches;

/// <summary>
/// Scales sowing and harvesting work speed on Compact Hydroponic Basin cells
/// inversely with the Densify work multiplier so required work scales up.
/// </summary>
[HarmonyPatch(
  typeof(JobDriver_PlantWork),
  nameof(JobDriver_PlantWork.WorkDonePerTick))]
public static class Patch_PlantWork
{
  /// <summary>
  /// Divides work done per tick by the active Densify work multiplier.
  /// </summary>
  /// <param name="plant">Target plant being worked on.</param>
  /// <param name="__result">Work progress per tick.</param>
  [HarmonyPostfix]
  public static void Postfix(Plant plant, ref float __result)
  {
    if (plant == null || !plant.Spawned || __result <= 0f)
    {
      return;
    }

    float mult = BasinResearchState.Current.YieldAndWorkMultiplier;
    if (mult > 1f
        && BasinLookup.GetBasinAt(plant.Map, plant.Position) != null)
    {
      __result /= mult;
    }
  }
}
