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
    Volatile.Write(ref sunLampComp, ResolveSunLampComp());
    base.PostSpawnSetup(respawningAfterLoad);
  }

  /// <inheritdoc />
  protected override bool ShouldBeLitNow =>
    ResolveSunLampComp() is { IsLampLit: true };

  private CompBuiltInSunLamp? ResolveSunLampComp()
  {
    if (parent is Building_CompactHydroponicBasin basin)
    {
      return basin.SunLampComp;
    }

    CompBuiltInSunLamp? cached = Volatile.Read(ref sunLampComp);
    if (cached != null || parent == null)
    {
      return cached;
    }

    CompBuiltInSunLamp? resolved = parent.GetComp<CompBuiltInSunLamp>();
    if (resolved != null)
    {
      Interlocked.CompareExchange(ref sunLampComp, resolved, null);
    }

    return Volatile.Read(ref sunLampComp);
  }
}
