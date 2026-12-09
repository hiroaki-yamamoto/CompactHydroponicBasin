using HarmonyLib;
using RimWorld;

namespace CompactHydroponicBasin.Patches;

/// <summary>
/// Preserves Built-in Sun Lamp extra power draw across power var resets.
/// </summary>
[HarmonyPatch(typeof(CompPowerTrader), nameof(CompPowerTrader.SetUpPowerVars))]
public static class Patch_PowerTrader
{
  /// <summary>Re-applies sun lamp power output after vanilla setup.</summary>
  /// <param name="__instance">Power trader component instance.</param>
  [HarmonyPostfix]
  public static void Postfix(CompPowerTrader __instance)
  {
    if (__instance.parent is Building_CompactHydroponicBasin
        {
          SunLampComp: { SunLampEnabled: true } lamp,
        })
    {
      __instance.PowerOutput = -lamp.ComputePowerConsumption(
        __instance.Props.PowerConsumption);
    }
  }
}
