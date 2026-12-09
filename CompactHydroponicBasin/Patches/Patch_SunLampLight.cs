using HarmonyLib;
using RimWorld;
using Verse;

namespace CompactHydroponicBasin.Patches;

/// <summary>
/// Provides constant 100% light to crops on a lit Compact Hydroponic Basin
/// without overlighting adjacent tiles.
/// </summary>
[HarmonyPatch]
public static class Patch_SunLampLight
{
  /// <summary>
  /// Overrides ground glow to 100% on cells occupied by a lit basin.
  /// </summary>
  /// <param name="c">Target map cell.</param>
  /// <param name="___map">Owning map instance.</param>
  /// <param name="__result">Computed ground glow value.</param>
  [HarmonyPostfix]
  [HarmonyPatch(typeof(GlowGrid), nameof(GlowGrid.GroundGlowAt))]
  public static void GroundGlowAtPostfix(
    IntVec3 c,
    Map ___map,
    ref float __result)
  {
    if (__result < 1f && BasinLookup.IsSunLampLitAt(___map, c))
    {
      __result = 1f;
    }
  }

  /// <summary>
  /// Ensures plants growing on a lit basin receive a 100% light factor.
  /// </summary>
  /// <param name="__instance">Plant instance.</param>
  /// <param name="__result">Computed light growth factor.</param>
  [HarmonyPostfix]
  [HarmonyPatch(
    typeof(Plant),
    nameof(Plant.GrowthRateFactor_Light),
    MethodType.Getter)]
  public static void GrowthRateFactorLightPostfix(
    Plant __instance,
    ref float __result)
  {
    if (__result < 1f
        && __instance.Spawned
        && BasinLookup.IsSunLampLitAt(__instance.Map, __instance.Position))
    {
      __result = 1f;
    }
  }
}
