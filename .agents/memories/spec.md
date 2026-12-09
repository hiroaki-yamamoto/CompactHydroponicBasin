---
id: spec
importance: high
tags: rimworld, mod, specification, hydroponics, csharp, xml
title: Compact Hydroponic Basin Detailed Specification
---

# 1. Overview

This document defines the detailed technical specification for the
**Compact Hydroponic Basin** RimWorld mod, derived from
[requirements.md](./requirements.md) and aligned with the current
implementation.

## 1.1 Target Platform & Dependencies

- **Game Version**: RimWorld `1.7` (`Krafs.Rimworld.Ref` `1.7.5028`)
- **Runtime / Target Framework**: `.NET 10.0` (`net10.0`)
- **Patching Library**: `Lib.Harmony` `3.0.0-rc.10` (`ExcludeAssets="runtime"`)
- **Build Output**: `1.7/Assemblies/CompactHydroponicBasin.dll` (Release)

## 1.2 Mod Directory Layout

```text
CompactHydroponicBasin/
  About/
    About.xml
  1.7/
    Assemblies/
      CompactHydroponicBasin.dll
  Defs/
    ResearchProjectDefs/
      ResearchProjects_CHBasin.xml
      ResearchTabs_CHBasin.xml
    ThingDefs_Buildings/
      Buildings_CHBasin.xml
  Languages/
    ChineseTraditional/
      DefInjected/
        ResearchProjectDef/
          ResearchProjects_CHBasin.xml
        ResearchTabDef/
          ResearchTabs_CHBasin.xml
        ThingDef/
          Buildings_CHBasin.xml
      Keyed/
        CHBasin_Keys.xml
    English/
      DefInjected/
        ResearchProjectDef/
          ResearchProjects_CHBasin.xml
        ResearchTabDef/
          ResearchTabs_CHBasin.xml
        ThingDef/
          Buildings_CHBasin.xml
      Keyed/
        CHBasin_Keys.xml
    Japanese/
      DefInjected/
        ResearchProjectDef/
          ResearchProjects_CHBasin.xml
        ResearchTabDef/
          ResearchTabs_CHBasin.xml
        ThingDef/
          Buildings_CHBasin.xml
      Keyed/
        CHBasin_Keys.xml
  Textures/
    Things/
      Building/
        CHBasin/
          CHBasin_east.png
          CHBasin_north.png
          CHBasin_south.png
          CHBasin_west.png
    UI/
      Commands/
        BuiltInSunLamp.png
```

---

# 2. Traceability Matrix

| Requirement | Specification Section |
| --- | --- |
| Named "Compact Hydroponic Basin" + description | Sec. 3.1, 4.1 |
| UI in English, Japanese, Traditional Chinese | Sec. 3.3 |
| English fallback when locale is unavailable | Sec. 3.3 |
| Existing textures in `CHBasin` as `2x2` building | Sec. 3.2, 4.1 |
| Four plants rendered + vanilla growth stages | Sec. 4.1, 5.2 |
| Command icon for Built-in Sun Lamp toggle | Sec. 3.2, 5.3 |
| Subtle 1-tile light bleed when Sun Lamp is ON | Sec. 4.1, 5.3, 5.4 |
| Initial behavior matches standard hydroponics | Sec. 4.1, 5.1, 5.4 |
| Crops susceptible to Blight | Sec. 5.2 |
| Construction work `120`, skill `4`, cost | Sec. 4.1 |
| Overview: crop, fertility, yield, ETA | Sec. 5.2 |
| Initial power `50W`; `+2,900W` when Sun Lamp ON | Sec. 4.1, 5.3, 5.4 |
| No power transmission; multi-select command | Sec. 4.1, 5.3 |
| Uninstallable and reinstallable (minifiable) | Sec. 4.1, 6 |
| 8 Research projects & multiplicative Densify | Sec. 4.2, 5.1, 5.4 |

---

# 3. Assets & Localization

## 3.1 Metadata (`About/About.xml`)

- **Name**: `Compact Hydroponic Basin`
- **PackageId**: `hiroakiyamamoto.compacthydroponicbasin`
- **SupportedVersions**: `<li>1.7</li>`
- **ModDependencies**: Harmony (`brrainz.harmony`), `loadAfter` Harmony

## 3.2 Textures

- **Building Graphic (`Graphic_Multi`)**:
  - Path: `Textures/Things/Building/CHBasin/CHBasin`
  - Existing directional assets:
    - `CHBasin_north.png`
    - `CHBasin_east.png`
    - `CHBasin_south.png`
    - `CHBasin_west.png`
  - `drawSize`: `(2,2)` matching the `2x2` cell footprint.
- **Command Palette Icon**:
  - Path: `Textures/UI/Commands/BuiltInSunLamp.png`
  - RGBA PNG suitable for RimWorld `Command_Toggle` buttons.

## 3.3 Localization & Fallback Rules

RimWorld loads `Languages/English/` as the canonical fallback whenever the
active game language lacks a matching `Keyed` or `DefInjected` entry.

1. **English (`Languages/English/`)**: Full `Keyed` and `DefInjected`
   definitions (also serving as fallback for any unsupported locale).
2. **Japanese (`Languages/Japanese/`)**: Full translations of building label,
   description, research tab, research titles/descriptions, inspect strings,
   and tooltips.
3. **Traditional Chinese (`Languages/ChineseTraditional/`)**: Full
   translations matching RimWorld's `ChineseTraditional` folder convention.

### Keyed String Keys (`CHBasin_Keys.xml`)

| Key | Purpose |
| --- | --- |
| `CHBasin_SunLamp_Label` | Command button label ("Built-in Sun Lamp") |
| `CHBasin_SunLamp_Desc` | Command tooltip description (unlocked/locked) |
| `CHBasin_SunLamp_LockedReason` | Unlock requirement suffix when locked |
| `CHBasin_Inspect_Planted` | Overview line for configured crop (`{0}`) |
| `CHBasin_Inspect_NothingPlanted` | Fallback text when no crop is selected |
| `CHBasin_Inspect_Fertility` | Overview line for final fertility (`{0}`) |
| `CHBasin_Inspect_ExpectedYield` | Overview line for expected yield (`{0}`) |
| `CHBasin_Inspect_Eta` | Overview line for ETA until harvestable (`{0}`) |
| `CHBasin_Inspect_EtaReady` | Status text when crop is ready to harvest |
| `CHBasin_Inspect_EtaPaused` | Status text when growth is stalled |
| `CHBasin_Inspect_EtaNone` | Status text when no plants are growing |

Note: `CHBasin_Inspect_Fertility` takes a pre-formatted percentage string
(including the trailing `%`) produced by `BasinMath.FormatFertilityPercent`.

---

# 4. XML Def Specifications

## 4.1 Building `ThingDef` (`CHB_CompactHydroponicBasin`)

Defined in `Defs/ThingDefs_Buildings/Buildings_CHBasin.xml`, inheriting from
`BuildingBase`:

- **`defName`**: `CHB_CompactHydroponicBasin`
- **`label`**: `Compact Hydroponic Basin`
- **`thingClass`**: `CompactHydroponicBasin.Building_CompactHydroponicBasin`
- **`graphicData`**:
  - `texPath`: `Things/Building/CHBasin/CHBasin`
  - `graphicClass`: `Graphic_Multi`
  - `drawSize`: `(2,2)`
  - `damageData.rect`: `(0.05,0.05,0.9,0.9)`
- **`size`**: `(2,2)`
- **`altitudeLayer`**: `LowPlant`
- **`passability`**: `PassThroughOnly`
- **`pathCost`**: `30`
- **`fillPercent`**: `0.30`
- **`castEdgeShadows`**: `true`
- **`rotatable`**: `true`
- **`selectable`**: `true`
- **`neverMultiSelect`**: `false`
- **`tickerType`**: `Rare`
- **`designationCategory`**: `Production`
- **`minifiedDef`**: `MinifiedThing`
- **`thingCategories`**:
  - `<li>BuildingsProduction</li>`
- **`fertility`**: `2.8` (matches vanilla Hydroponics Basin baseline)
- **`terrainAffordanceNeeded`**: `Light`
- **`constructionSkillPrerequisite`**: `4`
- **`researchPrerequisites`**:
  - `<li>CHB_Res_Basin</li>`
- **`costList`**:
  - `Steel`: `100`
  - `ComponentIndustrial`: `5`
  - `ComponentSpacer`: `1`
- **`statBases`**:
  - `WorkToBuild`: `120`
  - `MaxHitPoints`: `100`
  - `Flammability`: `0.5`
  - `Mass`: `25`
- **`building`**:
  - `uninstallWork`: `120`
  - `sowTag`: `Hydroponic`
  - `defaultPlantToGrow`: `Plant_Rice`
  - `buildingTags`: `<li>Production</li>`
  - `canPlaceOverImpassablePlant`: `false`
  - Does not set `allowWireConnection` (building does not act as a power
    transmitter).
- **`comps`**:
  - `CompProperties_Forbiddable`
  - `CompProperties_Power`:
    - `compClass`: `CompPowerTrader`
    - `basePowerConsumption`: `50`
    - Does not set `transmitsPower`.
  - `CompProperties_Breakdownable`
  - `CompactHydroponicBasin.CompProperties_BuiltInSunLamp`:
    - `extraPowerConsumption`: `2900`
    - `iconPath`: `UI/Commands/BuiltInSunLamp`
  - `CompProperties_Glower`:
    - `compClass`: `CompactHydroponicBasin.CompBuiltInSunLampGlower`
    - `glowRadius`: `2.6` (covers the `2x2` footprint plus 1-tile bleed)
    - `overlightRadius`: `0` (prevents unintended plant overlighting)
    - `glowColor`: `(255,240,200,0)` (subtle warm ambient light)

## 4.2 Research Tree (`ResearchTabs` & `ResearchProjects`)

Define a dedicated `ResearchTabDef` (`CHB_ResearchTab`, label
`Compact Hydroponic Basin`, `visibleByDefault = true`) so research nodes never
collide with other mods.

```mermaid
flowchart LR
  H["Hydroponics (Vanilla)"] --> CHB["Compact Hydroponic Basin (300)"]
  CHB --> BSL["Built-in Sun Lamp (500)"]
  BSL --> AC["Advanced Cultivation (800)"]
  CHB --> D1["Densify 1 (1,000)"]
  D1 --> D2["Densify 2 (1,000)"]
  D2 --> D3["Densify 3 (1,000)"]
  D3 --> D4["Densify 4 (1,000)"]
  D4 --> D5["Densify 5 (1,000)"]
```

All eight `ResearchProjectDef` nodes in
`Defs/ResearchProjectDefs/ResearchProjects_CHBasin.xml` use
`techLevel = Industrial` and `tab = CHB_ResearchTab`:

| `defName` | Label | Prereq | Cost |
| --- | --- | --- | --- |
| `CHB_Res_Basin` | Compact Hydroponic Basin | `Hydroponics` | `300` |
| `CHB_Res_SunLamp` | Built-in Sun Lamp | `CHB_Res_Basin` | `500` |
| `CHB_Res_AdvCult` | Advanced Cultivation | `CHB_Res_SunLamp` | `800` |
| `CHB_Res_Densify1` | Densify 1 | `CHB_Res_Basin` | `1000` |
| `CHB_Res_Densify2` | Densify 2 | `CHB_Res_Densify1` | `1000` |
| `CHB_Res_Densify3` | Densify 3 | `CHB_Res_Densify2` | `1000` |
| `CHB_Res_Densify4` | Densify 4 | `CHB_Res_Densify3` | `1000` |
| `CHB_Res_Densify5` | Densify 5 | `CHB_Res_Densify4` | `1000` |

### Cumulative Densify Progression

All Densify tiers stack multiplicatively ($n \in \{0..5\}$ completed tiers):

| Tier | Rel. Fert. | Game Fert. | Yield | Sow | Harvest |
| --- | --- | --- | --- | --- | --- |
| `0` (Init) | `100.00%` | `280.00%` (`2.80`) | `100%` | `100%` | `100%` |
| `1` | `140.00%` | `392.00%` (`3.92`) | `200%` | `200%` | `200%` |
| `2` | `196.00%` | `548.80%` (`5.49`) | `400%` | `400%` | `400%` |
| `3` | `274.40%` | `768.32%` (`7.68`) | `800%` | `800%` | `800%` |
| `4` | `384.16%` | `1,075.65%` (`10.76`) | `1,600%` | `1,600%` | `1,600%` |
| `5` | `537.82%` | `1,505.91%` (`15.06`) | `3,200%` | `3,200%` | `3,200%` |

Exact formulas:
- $\text{FertilityMultiplier}(n) = 1.4^{n}$
  ($1.4^{5} = 5.37824 \rightarrow 537.82\%$)
- $\text{EffectiveFertility}(n) = 2.8 \times 1.4^{n}$
- $\text{YieldMultiplier}(n) = 2^{n}$ ($2^{5} = 32 \rightarrow 3,200\%$)
- $\text{SowWorkMultiplier}(n) = 2^{n}$
  (implemented via exact reciprocal $2^{-n}$ applied to work per tick)
- $\text{HarvestWorkMultiplier}(n) = 2^{n}$

---

# 5. C# Architecture & Behavior Specification

All C# code resides in namespace `CompactHydroponicBasin` (with Harmony
patches under `CompactHydroponicBasin.Patches`). Design follows SOLID
principles, avoids runtime reflection in execution paths, uses allocation-free
hot paths, and enforces thread safety across all shared state.

## 5.1 Research Cache (`BasinResearchSnapshot`, `BasinResearchState`,
## `BasinResearchGameComponent`)

To achieve $O(1)$ lock-free lookup during ticks, rendering, and inspect UI
without scanning `ResearchProjectDef` lists repeatedly:

- **`BasinResearchSnapshot`**: Pure immutable value object storing:
  - `int DensifyCount` (`0..5`, clamped)
  - `float FertilityMultiplier` ($1.4^{n}$)
  - `int YieldAndWorkMultiplierInt` ($2^{n}$, exact integer)
  - `float YieldAndWorkMultiplier` ($2^{n}$)
  - `float InverseYieldAndWorkMultiplier` ($2^{-n}$, exact binary float)
  - `bool SunLampUnlocked`
  - `bool AdvancedCultivationUnlocked`
- **`BasinResearchState`**: Static lock-free cache:
  - `Current`: Reads the active immutable `BasinResearchSnapshot` via
    `Volatile.Read`.
  - `Publish(BasinResearchSnapshot)` / `Reset()` / `Refresh()`: Atomically
    swaps the snapshot via `Interlocked.Exchange` and returns `true` when
    `SunLampUnlocked` changed relative to the previous snapshot.
  - Lazily caches resolved `ResearchProjectDef` and `ThingDef` references in a
    nested `DefCache` class using `Volatile.Read` /
    `Interlocked.CompareExchange`, avoiding repeated `DefDatabase` lookups and
    preventing `Assembly-CSharp` type loading during pure unit tests.
  - `SyncSpawnedBasins()`: Iterates active maps' `listerThings` for
    `CHB_CompactHydroponicBasin` and invokes `SyncPowerAndGlow()`.
- **`BasinResearchGameComponent`** (`GameComponent`):
  - `ExposeData()`: Refreshes on `LoadSaveMode.PostLoadInit`.
  - `FinalizeInit()` and `LoadedGame()`: Refreshes and calls
    `SyncSpawnedBasins()`.
  - `StartedNewGame()`: Refreshes snapshot.

## 5.2 Building Class (`Building_CompactHydroponicBasin`)

Subclass `Building_PlantGrower`:

1. **4-Tile Plant Hosting & Rendering**:
   - Because `size` is `(2,2)`, `Building_PlantGrower` covers 4 cells via
     `GenAdj.CellsOccupiedBy(this)`.
   - Each cell hosts one `Plant` instance, rendering 4 distinct plants across
     the `2x2` area and preserving vanilla growth-stage sprites and Blight
     overlays.
2. **Thread-Safe Component Access (`SunLampComp`)**:
   - Caches `CompBuiltInSunLamp` via `Volatile.Read`, `Volatile.Write`, and
     `Interlocked.CompareExchange`.
3. **Blight & Power Decay**:
   - Does not suppress `Plant.BlightableNow` or `Blight`; crops remain fully
     susceptible to Blight just like vanilla hydroponics.
   - When `CompPowerTrader.PowerOn` is `false`, `Building_PlantGrower`'s
     standard unpowered behavior applies.
4. **Overview / Inspect String (`GetInspectString()`)**:
   - Preserves `base.GetInspectString()` and appends all four required items:
     - **Configured Plant**: `GetPlantDefToGrow().LabelCap` (or localized
       `CHBasin_Inspect_NothingPlanted` if unset).
     - **Final Fertility**:
       `BasinMath.FormatFertilityPercent(research.FertilityMultiplier)`
       (initial `100.00%`, max `537.82%`).
     - **Expected Harvest Yield**:
       - Collects living `Plant` samples from `PlantsOnMe` into a stack
         buffer (`stackalloc PlantGrowthSample[BasinConstants.BasinCellCount]`,
         falling back to a `List` only if a mod expands the footprint beyond 4
         cells) so inspection is both thread-safe and allocation-free.
       - If no plants exist: rounds `configuredYield * 4 * yieldMultiplier`
         (`MidpointRounding.AwayFromZero`, clamped to `[0, int.MaxValue]`).
       - If living plants exist: sums `plant.YieldNow()` (already scaled by
         Densify) for `HarvestableNow` plants plus rounded
         `plant.def.plant.harvestYield * yieldMultiplier` for immature plants.
     - **ETA Until Harvestable**:
       - If no living plants exist: `CHBasin_Inspect_EtaNone`.
       - If all living plants are `HarvestableNow`:
         `CHBasin_Inspect_EtaReady`.
       - If any immature plant has `GrowthRate <= 0`:
         `CHBasin_Inspect_EtaPaused`.
       - Otherwise computes per immature plant
         `remainingDays = max(0, 1.0 - Growth) * growDays / (GrowthRate *
         0.55)` in `double` precision, converts to ticks (`60,000` ticks/day,
         `AwayFromZero`, clamped to `int.MaxValue`), takes the maximum across
         all immature plants, and formats via `GenDate.ToStringTicksToPeriod`.

## 5.3 Built-in Sun Lamp (`CompBuiltInSunLamp`, `CompBuiltInSunLampGlower`,
## `Command_BuiltInSunLamp`)

Attached to `CHB_CompactHydroponicBasin`:

- **Persistent & Effective State**:
  - `sunLampEnabled` (`bool`, accessed via `Volatile.Read` / `Volatile.Write`)
    is serialized via `Scribe_Values.Look(ref enabled, "sunLampEnabled",
    false)`.
  - Effective state `SunLampEnabled` is `storedEnabled && SunLampUnlocked`,
    gating power and light without mutating the persisted toggle flag during
    load ordering or research resets.
  - `SetSunLampEnabled(bool)` clamps the requested state to `false` while
    research is locked and immediately calls `SyncPowerAndGlow()`.
  - `IsLampLit` is `SunLampEnabled && ResolvePowerComp() is { PowerOn: true }`.
- **Command Palette Button (`CompGetGizmosExtra()`)**:
  - Returns `Command_BuiltInSunLamp` (`Command_Toggle` subclass) with icon
    cached globally per `iconPath` in a thread-safe
    `ConcurrentDictionary<string, Texture2D>`.
  - **Before `CHB_Res_SunLamp` is completed**:
    - `isActive = () => SunLampEnabled` (always `false` while locked)
    - `defaultIconColor = Color.gray`
    - Calls `Disable(lockedReason)` using `CHBasin_SunLamp_LockedReason`
    - `defaultDesc` combines `CHBasin_SunLamp_Desc` and
      `CHBasin_SunLamp_LockedReason`.
  - **After `CHB_Res_SunLamp` is completed**:
    - `defaultIconColor = Color.white`
    - `defaultDesc` shows `CHBasin_SunLamp_Desc` only (skipping locked-reason
      translation).
- **Multi-Selection Behavior**:
  - `Command_BuiltInSunLamp` sets `groupable = true`,
    `alsoClickIfOtherInGroupClicked = false`, `GroupsWith(other)` matches
    `Command_BuiltInSunLamp`, and `InheritInteractionsFrom(other)` returns
    `false`.
  - Clicking toggles once in `ApplyToggleToSelected(primary)`: computes
    `targetState = !primary.SunLampEnabled` and applies it to every selected
    `Building_CompactHydroponicBasin` in
    `Find.Selector.SelectedObjectsListForReading`.
- **Power & Light Bleed Synchronization**:
  - `ComputePowerConsumption(basePowerWatts)`:
    `SunLampEnabled ? basePowerWatts + extraPowerConsumption : basePowerWatts`
    (`50W` standby, `2,950W` when active).
  - `SyncPowerAndGlow()` sets `powerComp.PowerOutput = -power` and calls
    `glowerComp.UpdateLit(parent.Map)`. Triggered on `PostSpawnSetup`,
    `PostMapInit`, toggle changes, and `BasinResearchState.SyncSpawnedBasins`.
  - `ReceiveCompSignal` refreshes glow on `PowerTurnedOnSignal` and
    `PowerTurnedOffSignal`.
  - `CompBuiltInSunLampGlower` subclasses `CompGlower` and overrides
    `ShouldBeLitNow` to return `ResolveSunLampComp() is { IsLampLit: true }`
    (thread-safe lookup preferring
    `Building_CompactHydroponicBasin.SunLampComp`).

## 5.4 Harmony Patches (`CompactHydroponicBasin.Patches`)

Applied once on startup in `CompactHydroponicBasinMod` guarded by
`Interlocked.Exchange`. Hot paths perform early returns on cached research
flags before $O(1)$ edifice lookups (`BasinLookup`) with zero allocations and
zero runtime reflection.

1. **`Patch_SunLampLight`**:
   - Targets `GlowGrid.GroundGlowAt` and `Plant.GrowthRateFactor_Light`
     (Getter).
   - If `__result < 1f` and `BasinLookup.IsSunLampLitAt(map, cell)` is `true`
     (which immediately short-circuits when `!SunLampUnlocked`), sets
     `__result = 1f`.
   - Decoupling growth light (`1f`) from `CompGlower` (`overlightRadius = 0`)
     satisfies both 100% crop light and subtle 1-tile ambient bleed.
2. **`Patch_FertilityGrid`**:
   - Target: `FertilityGrid.CalculateFertilityAt`.
   - Short-circuits when `DensifyCount == 0 && __result > 0f`.
   - Otherwise, when the cell's edifice is `Building_CompactHydroponicBasin`,
     sets `__result = baseFertility * research.FertilityMultiplier`.
3. **`Patch_PlantYield`**:
   - Target: `Plant.YieldNow`.
   - Short-circuits when `DensifyCount == 0 || __result <= 0 || !Spawned`.
   - Otherwise, when on a `Building_CompactHydroponicBasin`, scales `__result`
     via exact overflow-safe integer multiplication using
     `BasinMath.ScaleHarvestYield` with `YieldAndWorkMultiplierInt`.
4. **`Patch_PlantWork`**:
   - Target: `JobDriver_PlantWork.WorkDonePerTick` (shared static work-rate
     calculation for sowing and harvesting).
   - Short-circuits when `DensifyCount == 0 || __result <= 0f || plant == null
     || !plant.Spawned`.
   - Otherwise, when on a `Building_CompactHydroponicBasin`, multiplies
     `__result *= research.InverseYieldAndWorkMultiplier` ($2^{-n}$), scaling
     effective required work and progress bars accurately up to `3,200%`.
5. **`Patch_PlantUtility`**:
   - Target: `PlantUtility.CanSowOnGrower`.
   - Short-circuits when `__result` is already `true`,
     `!AdvancedCultivationUnlocked`, or `obj` is not
     `Building_CompactHydroponicBasin`.
   - Sets `__result = true` for any plant with `plant.Sowable` (including soil
     crops, trees, and fungi). Because `Command_SetPlantToGrow` delegates to
     `PlantUtility.CanSowOnGrower`, no separate command patch is required.
6. **`Patch_PowerTrader`**:
   - Target: `CompPowerTrader.SetUpPowerVars`.
   - When the parent is a `Building_CompactHydroponicBasin` with
     `SunLampEnabled == true`, re-applies
     `-lamp.ComputePowerConsumption(__instance.Props.PowerConsumption)` so
     vanilla power-variable resets do not drop the Built-in Sun Lamp draw.
7. **`Patch_ResearchManager`**:
   - Targets `ResearchManager.ExposeData` (`PostLoadInit`),
     `ResearchManager.FinishProject`,
     `ResearchManager.DebugSetAllProjectsFinished`, and
     `ResearchManager.ResetAllProgress`.
   - Refreshes `BasinResearchState`, and invokes
     `BasinResearchState.SyncSpawnedBasins()` whenever `SunLampUnlocked`
     transitions or progress is reset.

## 5.5 Constants, Pure Math & Lookups

- **`BasinConstants`**: Holds Def names, gameplay constants, and an immutable
  `ImmutableArray<string> DensifyResearchDefNames`.
- **`BasinMath`**: Pure, allocation-free, thread-safe domain functions using
  precomputed `ReadOnlySpan<float>` lookup tables (`FertilityMultipliers`,
  `InverseYieldAndWorkMultipliers`), bit shifts (`1 << clamped`),
  `ReadOnlySpan<PlantGrowthSample>` inputs, and overflow-safe rounding.
- **`BasinLookup`**: $O(1)$ `GetBasinAt(Map?, IntVec3)` and
  `IsSunLampLitAt(Map?, IntVec3)` helpers.

---

# 6. Edge Cases & Non-Functional Guarantees

1. **Power Loss While Sun Lamp Is ON**:
   - `sunLampEnabled` remains `true` so the lamp resumes automatically when
     power is restored, while `IsLampLit` becomes `false` immediately so both
     `CompGlower` bleed and `100%` growth light stop while unpowered.
2. **Research Completed or Reset Mid-Game**:
   - `BasinResearchState` updates atomically on research completion or reset.
   - Work speed, fertility, and harvest yield reflect the new multipliers
     immediately; if `SunLampUnlocked` changes, all spawned basins resync
     power draw and ambient glow.
3. **Deconstruction / Minification**:
   - If the building is deconstructed, minified (uninstalled), or destroyed,
     any `Plant` instances on its 4 cells follow standard
     `Building_PlantGrower.DeSpawn` behavior.
   - When minified and reinstalled, `sunLampEnabled` and the configured
     `plantDefToGrow` persist, and `CompBuiltInSunLamp.PostSpawnSetup` /
     `PostMapInit` re-synchronizes power consumption and glower state.
4. **Performance & Thread Safety**:
   - Zero `System.Reflection` in any tick, render, or patch body.
   - All shared mutable state uses `Volatile`, `Interlocked`, or
     `ConcurrentDictionary`; `BasinResearchSnapshot` and
     `BasinConstants.DensifyResearchDefNames` are immutable.
   - Hot-path patches short-circuit on cached research flags before $O(1)$
     `Map.edificeGrid` lookups.
   - `GetInspectString` uses `stackalloc` for standard 4-cell basins,
     eliminating per-instance list storage and concurrent mutation hazards.

---

# 7. Verification & Testing Plan

## 7.1 Automated Unit Tests

`CompactHydroponicBasin.Tests` (MSTest `3.8.2`, `net10.0`) validates pure
domain logic, concurrency, and XML definitions without requiring the Unity
runtime:

- **`BasinMathTests`**:
  - Densify multiplier lookup tables, exact integers, reciprocals, fertility
    percentage formatting (`100.00%` -> `537.82%`), and boundary clamping.
  - Overflow-safe integer yield scaling (`ScaleHarvestYield`).
  - Expected harvest yield across empty, unset, and mixed mature/immature
    basins.
  - Harvest ETA across empty, ready, paused, growing, and overflow-clamped
    plant states.
  - Multi-select target-state inversion.
  - `BasinResearchSnapshot` invariants and `BasinResearchState` transition
    reporting plus multi-threaded `Parallel.For` concurrent read/publish
    safety.
- **`CompBuiltInSunLampTests`**:
  - Effective sun lamp gating (`storedEnabled && sunLampUnlocked`), next-state
    clamping, and standby (`50 W`) vs active (`2,950 W`) wattage calculation.
- **`BuildingDefTests`**:
  - `LowPlant` altitude layer, non-transmitting power configuration,
    `neverMultiSelect = false`, core stats/components (`2x2`, `2.8` fertility,
    skill `4`, work `120`, `MinifiedThing`, `50W`/`2,900W`,
    `CompBuiltInSunLampGlower`, `overlightRadius = 0`).
  - All 8 `ResearchProjectDef` entries (costs, `Industrial` tech level, and
    prerequisite chain).

## 7.2 In-Game Verification Checklist (RimWorld 1.7 Dev Mode)

1. **Build & Research Progression**:
   - Confirm `Compact Hydroponic Basin` requires `Hydroponics`, Construction
     skill `4`, work `120`, cost (`100` Steel, `5` Components, `1` Advanced
     Component), and occupies `2x2` tiles with directional sprites.
2. **Initial State**:
   - Verify `50W` power draw, `100.00%` fertility in Overview, 4 plants
     rendered across `2x2`, vanilla hydroponic-only plant list, and Blight
     susceptibility.
3. **Built-in Sun Lamp**:
   - Before research: button is OFF, grayed out, disabled, tooltip shows
     description + unlock requirement.
   - After research (`500`): button is colored, toggleable, tooltip shows
     description only.
   - When ON indoors without external Sun Lamp: crops receive `100%` light,
     power draw becomes `2,950W`, and a subtle 1-tile light bleed renders.
   - When multiple basins are selected: clicking command applies uniformly
     to all selected basins.
4. **Advanced Cultivation (`800`)**:
   - Non-hydroponic crops (e.g., Corn, Devilstrand, trees, fungi) become
     plantable.
5. **Densify 1-5 (`1,000` each)**:
   - Verify multiplicative stacking up to `537.82%` fertility, `3,200%` yield,
     and `3,200%` sow/harvest work.
6. **Localization**:
   - Switch RimWorld language across English, Japanese, Traditional Chinese,
     and an unsupported language (verifying English fallback).

---

# 8. Confirmed Design Decisions

1. **Material Construction Cost (`costList`)**:
   - `100 Steel`, `5 ComponentIndustrial` (Components), and `1 ComponentSpacer`
     (Advanced Component).
2. **Scope of "Non-Hydroponic Plants" (`Advanced Cultivation`)**:
   - Permit all `plant.Sowable` plants, including soil crops, trees
     (`IsTree`), and fungi (`Nutrifungus`).
3. **ETA Target Threshold**:
   - Target `100%` maturity (`Growth == 1.0f`, maximum yield).
