using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// Glower component that emits a subtle 1-tile ambient bleed only while the
/// sibling <see cref="CompBuiltInSunLamp"/> is enabled and powered.
/// </summary>
public sealed class CompBuiltInSunLampGlower : CompGlower
{
  private CompBuiltInSunLamp? sunLampComp;

  /// <inheritdoc />
  public override void PostSpawnSetup(bool respawningAfterLoad)
  {
    sunLampComp = parent.GetComp<CompBuiltInSunLamp>();
    base.PostSpawnSetup(respawningAfterLoad);
  }

  /// <inheritdoc />
  protected override bool ShouldBeLitNow
  {
    get
    {
      sunLampComp ??= parent.GetComp<CompBuiltInSunLamp>();
      return sunLampComp is { IsLampLit: true };
    }
  }
}
