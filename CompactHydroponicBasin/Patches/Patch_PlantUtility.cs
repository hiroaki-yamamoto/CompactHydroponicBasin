using HarmonyLib;
using RimWorld;
using Verse;

namespace CompactHydroponicBasin.Patches;

/// <summary>
/// Unlocks all sowable plants (including soil crops, trees, and fungi) on
/// Compact Hydroponic Basins after Advanced Cultivation is researched.
/// </summary>
[HarmonyPatch(typeof(PlantUtility), nameof(PlantUtility.CanSowOnGrower))]
public static class Patch_PlantUtility
{
  /// <summary>
  /// Permits any sowable plant on a Compact Hydroponic Basin once Advanced
  /// Cultivation has been researched.
  /// </summary>
  /// <param name="plantDef">Candidate plant ThingDef.</param>
  /// <param name="obj">Target grower object.</param>
  /// <param name="__result">Vanilla sowability check result.</param>
  [HarmonyPostfix]
  public static void Postfix(ThingDef plantDef, object obj, ref bool __result)
  {
    if (__result
        || !BasinResearchState.Current.AdvancedCultivationUnlocked
        || obj is not Building_CompactHydroponicBasin)
    {
      return;
    }

    if (plantDef?.plant is { Sowable: true })
    {
      __result = true;
    }
  }
}
