using HarmonyLib;
using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// Mod entrypoint responsible for applying Harmony patches on startup.
/// </summary>
public sealed class CompactHydroponicBasinMod : Mod
{
  /// <summary>
  /// Initializes the mod and applies all declarative Harmony patches.
  /// </summary>
  /// <param name="content">Mod content pack provided by RimWorld.</param>
  public CompactHydroponicBasinMod(ModContentPack content)
    : base(content)
  {
    var harmony = new Harmony(BasinConstants.HarmonyId);
    harmony.PatchAll(typeof(CompactHydroponicBasinMod).Assembly);
  }
}
