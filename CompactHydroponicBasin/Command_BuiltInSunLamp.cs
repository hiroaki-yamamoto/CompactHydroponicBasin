using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// Command toggle gizmo that groups all selected Compact Hydroponic Basins
/// into a single palette button and applies target state uniformly.
/// </summary>
public sealed class Command_BuiltInSunLamp : Command_Toggle
{
  private readonly CompBuiltInSunLamp owner;

  /// <summary>
  /// Initializes a new <see cref="Command_BuiltInSunLamp"/> for
  /// <paramref name="owner"/>.
  /// </summary>
  /// <param name="owner">Owning sun lamp component.</param>
  public Command_BuiltInSunLamp(CompBuiltInSunLamp owner)
  {
    this.owner = owner;
    groupable = true;
    alsoClickIfOtherInGroupClicked = false;
  }

  /// <inheritdoc />
  public override bool GroupsWith(Gizmo other)
  {
    return other is Command_BuiltInSunLamp;
  }

  /// <inheritdoc />
  public override bool InheritInteractionsFrom(Gizmo other)
  {
    // Toggling is propagated across all selected basins once inside
    // CompBuiltInSunLamp.ApplyToggleToSelected so mixed states converge.
    return false;
  }

  /// <inheritdoc />
  public override bool Visible => owner.parent?.Spawned ?? false;
}
