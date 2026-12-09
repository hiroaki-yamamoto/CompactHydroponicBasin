using System.Collections.Generic;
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
  private bool sunLampEnabled;
  private CompPowerTrader? powerComp;
  private CompGlower? glowerComp;
  private Texture2D? cachedIcon;

  /// <summary>Gets the typed component properties.</summary>
  public CompProperties_BuiltInSunLamp Props =>
    (CompProperties_BuiltInSunLamp)props;

  /// <summary>
  /// Gets whether the user has toggled the Built-in Sun Lamp on and the
  /// required research has been completed.
  /// </summary>
  public bool SunLampEnabled => BasinMath.ComputeEffectiveSunLampEnabled(
    sunLampEnabled,
    BasinResearchState.Current.SunLampUnlocked);

  /// <summary>
  /// Gets whether the Built-in Sun Lamp is actively emitting light (enabled
  /// and connected to live power).
  /// </summary>
  public bool IsLampLit =>
    SunLampEnabled && powerComp is { PowerOn: true };

  /// <summary>
  /// Gets the total power consumption in watts for the current lamp state.
  /// </summary>
  public float CurrentPowerConsumption
  {
    get
    {
      float basePower = powerComp != null
        ? powerComp.Props.PowerConsumption
        : BasinConstants.BasePowerConsumptionWatts;
      return BasinMath.ComputeBasinPowerConsumption(
        basePower,
        Props.extraPowerConsumption,
        sunLampEnabled,
        BasinResearchState.Current.SunLampUnlocked);
    }
  }

  /// <inheritdoc />
  public override void PostExposeData()
  {
    base.PostExposeData();
    Scribe_Values.Look(ref sunLampEnabled, "sunLampEnabled", false);
  }

  /// <inheritdoc />
  public override void PostSpawnSetup(bool respawningAfterLoad)
  {
    base.PostSpawnSetup(respawningAfterLoad);
    powerComp = parent.GetComp<CompPowerTrader>();
    glowerComp = parent.GetComp<CompGlower>();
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
    if (sunLampEnabled == next)
    {
      SyncPowerAndGlow();
      return;
    }

    sunLampEnabled = next;
    SyncPowerAndGlow();
  }

  /// <summary>
  /// Applies the current power output and updates the map glow grid.
  /// </summary>
  public void SyncPowerAndGlow()
  {
    if (powerComp != null)
    {
      powerComp.PowerOutput = -CurrentPowerConsumption;
    }

    UpdateGlowState();
  }

  /// <inheritdoc />
  public override IEnumerable<Gizmo> CompGetGizmosExtra()
  {
    bool unlocked = BasinResearchState.Current.SunLampUnlocked;
    string desc = "CHBasin_SunLamp_Desc".Translate();
    string lockedReason = "CHBasin_SunLamp_LockedReason".Translate();

    var command = new Command_BuiltInSunLamp(this)
    {
      defaultLabel = "CHBasin_SunLamp_Label".Translate(),
      defaultDesc = unlocked
        ? desc
        : string.Concat(desc, "\n\n", lockedReason),
      icon = ResolveIcon(),
      defaultIconColor = unlocked ? Color.white : Color.gray,
      isActive = () => unlocked && SunLampEnabled,
      toggleAction = () => ApplyToggleToSelected(this),
    };

    if (!unlocked)
    {
      command.Disable(lockedReason);
    }

    yield return command;
  }

  private Texture2D? ResolveIcon()
  {
    if (cachedIcon == null && !string.IsNullOrEmpty(Props.iconPath))
    {
      cachedIcon = ContentFinder<Texture2D>.Get(Props.iconPath, false);
    }

    return cachedIcon;
  }

  private void UpdateGlowState()
  {
    if (parent != null && parent.Spawned && parent.Map != null)
    {
      glowerComp?.UpdateLit(parent.Map);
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
