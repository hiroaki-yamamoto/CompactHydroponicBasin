using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// Synchronizes <see cref="BasinResearchState"/> across RimWorld game
/// lifecycle events.
/// </summary>
public sealed class BasinResearchGameComponent : GameComponent
{
  /// <summary>
  /// Initializes the component for the active RimWorld <see cref="Game"/>.
  /// </summary>
  /// <param name="game">Active game instance.</param>
  public BasinResearchGameComponent(Game game)
  {
  }

  /// <inheritdoc />
  public override void ExposeData()
  {
    base.ExposeData();
    if (Scribe.mode == LoadSaveMode.PostLoadInit)
    {
      BasinResearchState.Refresh();
    }
  }

  /// <inheritdoc />
  public override void FinalizeInit()
  {
    base.FinalizeInit();
    BasinResearchState.Refresh();
    BasinResearchState.SyncSpawnedBasins();
  }

  /// <inheritdoc />
  public override void StartedNewGame()
  {
    base.StartedNewGame();
    BasinResearchState.Refresh();
  }

  /// <inheritdoc />
  public override void LoadedGame()
  {
    base.LoadedGame();
    BasinResearchState.Refresh();
    BasinResearchState.SyncSpawnedBasins();
  }
}
