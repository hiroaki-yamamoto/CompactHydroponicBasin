using System.Collections.Concurrent;
using RimWorld;
using UnityEngine;
using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// Controls the Built-in Sun Lamp toggle state, extra power consumption,
/// and 1-tile ambient glower synchronization for a basin.
/// </summary>
public sealed class CompBuiltInSunLamp : ThingComp
{
  private static readonly ConcurrentDictionary<string, Texture2D> IconCache =
    new(StringComparer.Ordinal);

  private bool sunLampEnabled;
  private CompPowerTrader? powerComp;
  private CompGlower? glowerComp;

  /// <summary>Gets the typed component properties.</summary>
  public CompProperties_BuiltInSunLamp Props =>
    (CompProperties_BuiltInSunLamp)props;

  /// <summary>
  /// Gets whether the user has toggled the Built-in Sun Lamp on and the
  /// required research has been completed.
  /// </summary>
  public bool SunLampEnabled => BasinMath.ComputeEffectiveSunLampEnabled(
    Volatile.Read(ref sunLampEnabled),
    BasinResearchState.Current.SunLampUnlocked);

  /// <summary>
  /// Gets whether the Built-in Sun Lamp is actively emitting light (enabled
  /// and connected to live power).
  /// </summary>
  public bool IsLampLit =>
    SunLampEnabled && ResolvePowerComp() is { PowerOn: true };

  /// <summary>
  /// Gets the total power consumption in watts for the current lamp state.
  /// </summary>
  public float CurrentPowerConsumption
  {
    get
    {
      CompPowerTrader? power = ResolvePowerComp();
      float basePower = power != null
        ? power.Props.PowerConsumption
        : BasinConstants.BasePowerConsumptionWatts;
      return ComputePowerConsumption(basePower);
    }
  }

  /// <summary>
  /// Computes total power consumption in watts for a given standby power
  /// draw.
  /// </summary>
  /// <param name="basePowerWatts">Standby basin power draw in watts.</param>
  /// <returns>Total power draw in watts.</returns>
  public float ComputePowerConsumption(float basePowerWatts)
  {
    return BasinMath.ComputeBasinPowerConsumption(
      basePowerWatts,
      Props.extraPowerConsumption,
      Volatile.Read(ref sunLampEnabled),
      BasinResearchState.Current.SunLampUnlocked);
  }

  /// <inheritdoc />
  public override void PostExposeData()
  {
    base.PostExposeData();
    bool enabled = Volatile.Read(ref sunLampEnabled);
    Scribe_Values.Look(ref enabled, "sunLampEnabled", false);
    Volatile.Write(ref sunLampEnabled, enabled);
  }

  /// <inheritdoc />
  public override void PostSpawnSetup(bool respawningAfterLoad)
  {
    base.PostSpawnSetup(respawningAfterLoad);
    Volatile.Write(ref powerComp, parent.GetComp<CompPowerTrader>());
    Volatile.Write(ref glowerComp, parent.GetComp<CompGlower>());
    SyncPowerAndGlow();
  }

  /// <inheritdoc />
  public override void PostMapInit()
  {
    base.PostMapInit();
    SyncPowerAndGlow();
  }

  /// <inheritdoc />
  public override void ReceiveCompSignal(string signal)
  {
    base.ReceiveCompSignal(signal);
    if (signal == CompPowerTrader.PowerTurnedOnSignal
        || signal == CompPowerTrader.PowerTurnedOffSignal)
    {
      UpdateGlowState();
    }
  }

  /// <summary>
  /// Sets the Built-in Sun Lamp toggle state if research is unlocked and
  /// synchronizes power draw and ambient glow.
  /// </summary>
  /// <param name="enabled">Desired toggle state.</param>
  public void SetSunLampEnabled(bool enabled)
  {
    bool next = BasinMath.ComputeNextSunLampEnabled(
      enabled,
      BasinResearchState.Current.SunLampUnlocked);
    Volatile.Write(ref sunLampEnabled, next);
    SyncPowerAndGlow();
  }

  /// <summary>
  /// Applies the current power output and updates the map glow grid.
  /// </summary>
  public void SyncPowerAndGlow()
  {
    CompPowerTrader? power = ResolvePowerComp();
    if (power != null)
    {
      power.PowerOutput = -ComputePowerConsumption(
        power.Props.PowerConsumption);
    }

    UpdateGlowState();
  }

  /// <inheritdoc />
  public override IEnumerable<Gizmo> CompGetGizmosExtra()
  {
    bool unlocked = BasinResearchState.Current.SunLampUnlocked;
    string desc = "CHBasin_SunLamp_Desc".Translate();
    string? lockedReason = unlocked
      ? null
      : "CHBasin_SunLamp_LockedReason".Translate().ToString();

    var command = new Command_BuiltInSunLamp(this)
    {
      defaultLabel = "CHBasin_SunLamp_Label".Translate(),
      defaultDesc = unlocked
        ? desc
        : string.Concat(desc, "\n\n", lockedReason),
      icon = ResolveIcon(),
      defaultIconColor = unlocked ? Color.white : Color.gray,
      isActive = () => SunLampEnabled,
      toggleAction = () => ApplyToggleToSelected(this),
    };

    if (!unlocked)
    {
      command.Disable(lockedReason);
    }

    yield return command;
  }

  private CompPowerTrader? ResolvePowerComp()
  {
    CompPowerTrader? cached = Volatile.Read(ref powerComp);
    if (cached != null || parent == null)
    {
      return cached;
    }

    CompPowerTrader? resolved = parent.GetComp<CompPowerTrader>();
    if (resolved != null)
    {
      Interlocked.CompareExchange(ref powerComp, resolved, null);
    }

    return Volatile.Read(ref powerComp);
  }

  private CompGlower? ResolveGlowerComp()
  {
    CompGlower? cached = Volatile.Read(ref glowerComp);
    if (cached != null || parent == null)
    {
      return cached;
    }

    CompGlower? resolved = parent.GetComp<CompGlower>();
    if (resolved != null)
    {
      Interlocked.CompareExchange(ref glowerComp, resolved, null);
    }

    return Volatile.Read(ref glowerComp);
  }

  private Texture2D? ResolveIcon()
  {
    string iconPath = Props.iconPath;
    if (string.IsNullOrEmpty(iconPath))
    {
      return null;
    }

    if (IconCache.TryGetValue(iconPath, out Texture2D? cached))
    {
      return cached;
    }

    Texture2D? loaded = ContentFinder<Texture2D>.Get(iconPath, false);
    if (loaded != null)
    {
      IconCache.TryAdd(iconPath, loaded);
    }

    return loaded;
  }

  private void UpdateGlowState()
  {
    if (parent != null && parent.Spawned && parent.Map != null)
    {
      ResolveGlowerComp()?.UpdateLit(parent.Map);
    }
  }

  private static void ApplyToggleToSelected(CompBuiltInSunLamp primary)
  {
    bool targetState =
      BasinMath.ComputeMultiSelectTargetState(primary.SunLampEnabled);
    List<object> selected = Find.Selector.SelectedObjectsListForReading;
    bool appliedToPrimary = false;

    for (int i = 0; i < selected.Count; i++)
    {
      if (selected[i] is Building_CompactHydroponicBasin basin
          && basin.SunLampComp is { } lamp)
      {
        if (ReferenceEquals(lamp, primary))
        {
          appliedToPrimary = true;
        }

        lamp.SetSunLampEnabled(targetState);
      }
    }

    if (!appliedToPrimary)
    {
      primary.SetSunLampEnabled(targetState);
    }
  }
}
