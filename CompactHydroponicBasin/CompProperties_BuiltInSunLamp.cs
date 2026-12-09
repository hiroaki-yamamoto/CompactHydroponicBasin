using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// Configuration properties for <see cref="CompBuiltInSunLamp"/>.
/// </summary>
public sealed class CompProperties_BuiltInSunLamp : CompProperties
{
  /// <summary>
  /// Additional power draw in watts while the Built-in Sun Lamp is enabled.
  /// </summary>
  public float extraPowerConsumption = BasinConstants.SunLampExtraPowerWatts;

  /// <summary>
  /// Texture path for the command palette toggle button.
  /// </summary>
  public string iconPath = "UI/Commands/BuiltInSunLamp";

  /// <summary>
  /// Initializes a new instance of
  /// <see cref="CompProperties_BuiltInSunLamp"/>.
  /// </summary>
  public CompProperties_BuiltInSunLamp()
  {
    compClass = typeof(CompBuiltInSunLamp);
  }
}
