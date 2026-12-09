using HarmonyLib;
using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// Mod entrypoint responsible for applying Harmony patches once on startup.
/// </summary>
public sealed class CompactHydroponicBasinMod : Mod
{
  private static int patchesApplied;

  /// <summary>
  /// Initializes the mod and applies all declarative Harmony patches once.
  /// </summary>
  /// <param name="content">Mod content pack provided by RimWorld.</param>
  public CompactHydroponicBasinMod(ModContentPack content)
    : base(content)
  {
    if (Interlocked.Exchange(ref patchesApplied, 1) == 0)
    {
      var harmony = new Harmony(BasinConstants.HarmonyId);
      harmony.PatchAll(typeof(CompactHydroponicBasinMod).Assembly);
    }
  }
}
