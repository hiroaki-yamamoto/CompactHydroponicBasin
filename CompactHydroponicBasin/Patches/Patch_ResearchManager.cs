using HarmonyLib;
using RimWorld;

namespace CompactHydroponicBasin.Patches;

/// <summary>
/// Refreshes the lock-free research cache when projects finish or reset.
/// </summary>
[HarmonyPatch(typeof(ResearchManager))]
public static class Patch_ResearchManager
{
  /// <summary>
  /// Refreshes cached research state after project completion.
  /// </summary>
  [HarmonyPostfix]
  [HarmonyPatch(nameof(ResearchManager.FinishProject))]
  public static void FinishProjectPostfix()
  {
    BasinResearchState.Refresh();
  }

  /// <summary>
  /// Refreshes cached research state after debug completing all research.
  /// </summary>
  [HarmonyPostfix]
  [HarmonyPatch(nameof(ResearchManager.DebugSetAllProjectsFinished))]
  public static void DebugSetAllProjectsFinishedPostfix()
  {
    BasinResearchState.Refresh();
  }

  /// <summary>
  /// Refreshes cached research state after resetting progress.
  /// </summary>
  [HarmonyPostfix]
  [HarmonyPatch(nameof(ResearchManager.ResetAllProgress))]
  public static void ResetAllProgressPostfix()
  {
    BasinResearchState.Refresh();
  }
}
