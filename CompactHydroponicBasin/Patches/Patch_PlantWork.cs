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
  /// Multiplies work done per tick by the exact reciprocal of the active
  /// Densify work multiplier.
  /// </summary>
  /// <param name="plant">Target plant being worked on.</param>
  /// <param name="__result">Work progress per tick.</param>
  [HarmonyPostfix]
  public static void Postfix(Plant plant, ref float __result)
  {
    BasinResearchSnapshot research = BasinResearchState.Current;
    if (research.DensifyCount == 0
        || __result <= 0f
        || plant == null
        || !plant.Spawned)
    {
      return;
    }

    if (BasinLookup.GetBasinAt(plant.Map, plant.Position) != null)
    {
      __result *= research.InverseYieldAndWorkMultiplier;
    }
  }
}
