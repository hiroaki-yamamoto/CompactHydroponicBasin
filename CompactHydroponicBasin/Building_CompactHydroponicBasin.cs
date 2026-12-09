using System.Runtime.InteropServices;
using System.Text;
using RimWorld;
using Verse;

namespace CompactHydroponicBasin;

/// <summary>
/// A 2x2 hydroponic basin hosting four crops with research-scaled fertility,
/// harvest yield, work duration, and an optional Built-in Sun Lamp.
/// </summary>
public class Building_CompactHydroponicBasin : Building_PlantGrower
{
  private CompBuiltInSunLamp? sunLampComp;

  /// <summary>
  /// Gets the cached Built-in Sun Lamp component attached to this basin.
  /// </summary>
  public CompBuiltInSunLamp? SunLampComp
  {
    get
    {
      CompBuiltInSunLamp? cached = Volatile.Read(ref sunLampComp);
      if (cached != null)
      {
        return cached;
      }

      CompBuiltInSunLamp? resolved = GetComp<CompBuiltInSunLamp>();
      if (resolved != null)
      {
        Interlocked.CompareExchange(ref sunLampComp, resolved, null);
      }

      return Volatile.Read(ref sunLampComp);
    }
  }

  /// <inheritdoc />
  public override void SpawnSetup(Map map, bool respawningAfterLoad)
  {
    base.SpawnSetup(map, respawningAfterLoad);
    Volatile.Write(ref sunLampComp, GetComp<CompBuiltInSunLamp>());
  }

  /// <inheritdoc />
  public override string GetInspectString()
  {
    StringBuilder sb = new(256);
    string baseText = base.GetInspectString();
    if (!string.IsNullOrWhiteSpace(baseText))
    {
      sb.Append(baseText.TrimEnd());
      sb.AppendLine();
    }

    BasinResearchSnapshot research = BasinResearchState.Current;
    ThingDef? selectedPlant = GetPlantDefToGrow();
    string plantedLabel = selectedPlant != null
      ? selectedPlant.LabelCap.ToString()
      : "CHBasin_Inspect_NothingPlanted".Translate().ToString();

    sb.AppendLine(
      "CHBasin_Inspect_Planted".Translate(plantedLabel).ToString());
    sb.AppendLine(
      "CHBasin_Inspect_Fertility".Translate(
        BasinMath.FormatFertilityPercent(research.FertilityMultiplier))
        .ToString());

    Span<PlantGrowthSample> stackSamples =
      stackalloc PlantGrowthSample[BasinConstants.BasinCellCount];
    int sampleCount = CollectPlantSamples(
      stackSamples,
      out List<PlantGrowthSample>? overflowSamples);
    ReadOnlySpan<PlantGrowthSample> samples = overflowSamples != null
      ? CollectionsMarshal.AsSpan(overflowSamples)
      : stackSamples[..sampleCount];

    float configuredYield = selectedPlant?.plant?.harvestYield ?? 0f;
    int expectedYield = BasinMath.ComputeExpectedHarvestYield(
      samples,
      configuredYield,
      BasinConstants.BasinCellCount,
      research.YieldAndWorkMultiplier);

    sb.AppendLine(
      "CHBasin_Inspect_ExpectedYield".Translate(expectedYield).ToString());

    BasinEtaStatus etaStatus = BasinMath.ComputeHarvestEtaTicks(
      samples,
      out int remainingTicks);
    string etaText = FormatEtaText(etaStatus, remainingTicks);
    sb.Append("CHBasin_Inspect_Eta".Translate(etaText).ToString());

    return sb.ToString();
  }

  private int CollectPlantSamples(
    Span<PlantGrowthSample> stackBuffer,
    out List<PlantGrowthSample>? overflowBuffer)
  {
    overflowBuffer = null;
    if (!Spawned)
    {
      return 0;
    }

    int count = 0;
    foreach (Plant plant in PlantsOnMe)
    {
      if (plant == null || plant.Destroyed)
      {
        continue;
      }

      var sample = new PlantGrowthSample(
        IsHarvestableNow: plant.HarvestableNow,
        Growth: plant.Growth,
        GrowthRate: plant.GrowthRate,
        GrowDays: plant.def.plant.growDays,
        CurrentScaledYield: plant.YieldNow(),
        FullMatureBaseYield: plant.def.plant.harvestYield);

      if (overflowBuffer != null)
      {
        overflowBuffer.Add(sample);
      }
      else if (count < stackBuffer.Length)
      {
        stackBuffer[count++] = sample;
      }
      else
      {
        overflowBuffer = new List<PlantGrowthSample>(stackBuffer.Length + 4);
        for (int i = 0; i < count; i++)
        {
          overflowBuffer.Add(stackBuffer[i]);
        }

        overflowBuffer.Add(sample);
      }
    }

    return overflowBuffer?.Count ?? count;
  }

  private static string FormatEtaText(
    BasinEtaStatus status,
    int remainingTicks)
  {
    return status switch
    {
      BasinEtaStatus.None => "CHBasin_Inspect_EtaNone".Translate().ToString(),
      BasinEtaStatus.Ready =>
        "CHBasin_Inspect_EtaReady".Translate().ToString(),
      BasinEtaStatus.Paused =>
        "CHBasin_Inspect_EtaPaused".Translate().ToString(),
      _ => GenDate.ToStringTicksToPeriod(remainingTicks),
    };
  }
}
