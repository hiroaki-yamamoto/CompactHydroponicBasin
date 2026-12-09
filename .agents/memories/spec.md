---
id: spec
importance: high
tags: rimworld, mod, specification, hydroponics, csharp, xml
title: Compact Hydroponic Basin Detailed Specification
---

# 1. Overview

This document defines the detailed technical specification for the
**Compact Hydroponic Basin** RimWorld mod, derived from
[requirements.md](./requirements.md).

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
        ThingDef/
          Buildings_CHBasin.xml
      Keyed/
        CHBasin_Keys.xml
    English/
      DefInjected/
        ResearchProjectDef/
          ResearchProjects_CHBasin.xml
        ThingDef/
          Buildings_CHBasin.xml
      Keyed/
        CHBasin_Keys.xml
    Japanese/
      DefInjected/
        ResearchProjectDef/
          ResearchProjects_CHBasin.xml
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
| Construction work `120`, Construction skill `4` | Sec. 4.1 |
| Overview: crop, fertility, yield, ETA | Sec. 5.2 |
| Initial power `50W`; `+2,900W` when Sun Lamp ON | Sec. 4.1, 5.3 |
| Linkable building & multi-select palette apply | Sec. 4.1, 5.3, 8 |
| 8 Research projects & multiplicative Densify | Sec. 4.2, 5.1, 5.4 |

---

# 3. Assets & Localization

## 3.1 Metadata (`About/About.xml`)

- **Name**: `Compact Hydroponic Basin`
- **PackageId**: `hiroakiyamamoto.compacthydroponicbasin`
- **SupportedVersions**: `<li>1.7</li>`
- **ModDependencies**: Harmony (`brrainz.harmony`)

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
  - Recommended resolution: `128x128` RGBA PNG suitable for RimWorld
    `Command_Toggle` buttons.

## 3.3 Localization & Fallback Rules

RimWorld loads `Languages/English/` as the canonical fallback whenever the
active game language lacks a matching `Keyed` or `DefInjected` entry.

1. **English (`Languages/English/`)**: Full `Keyed` and `DefInjected`
   definitions (also serving as fallback for any unsupported locale).
2. **Japanese (`Languages/Japanese/`)**: Full translations of building label,
   description, research titles/descriptions, inspect strings, and tooltips.
3. **Traditional Chinese (`Languages/ChineseTraditional/`)**: Full
   translations matching RimWorld's `ChineseTraditional` folder convention.

### Keyed String Keys (`CHBasin_Keys.xml`)

| Key | Purpose |
| --- | --- |
| `CHBasin_SunLamp_Label` | Command button label ("Built-in Sun Lamp") |
| `CHBasin_SunLamp_Desc` | Command tooltip description (unlocked/locked) |
| `CHBasin_SunLamp_LockedReason` | Unlock requirement suffix when locked |
| `CHBasin_Inspect_Planted` | Overview line for currently planted crop |
| `CHBasin_Inspect_NothingPlanted` | Fallback text when no crop is selected |
| `CHBasin_Inspect_Fertility` | Overview line for final fertility (`{0}%`) |
| `CHBasin_Inspect_ExpectedYield` | Overview line for expected harvest yield |
| `CHBasin_Inspect_Eta` | Overview line for ETA until harvestable |
| `CHBasin_Inspect_EtaReady` | Status text when crop is ready to harvest |
| `CHBasin_Inspect_EtaPaused` | Status text when growth is stalled |
| `CHBasin_Inspect_EtaNone` | Status text when no plants are growing |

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
- **`size`**: `(2,2)`
- **`altitudeLayer`**: `Building`
- **`passability`**: `PassThroughOnly`
- **`pathCost`**: `30`
- **`fillPercent`**: `0.30`
- **`rotatable`**: `true`
- **`selectable`**: `true`
- **`tickerType`**: `Rare` (or `Normal` if glower/power checks require tick;
  prefer `Rare` + event-driven updates where possible; see Sec. 5.3)
- **`designationCategory`**: `Production`
- **`researchPrerequisites`**:
  - `<li>CHB_Res_CompactHydroponicBasin</li>`
- **`statBases`**:
  - `WorkToBuild`: `120`
  - `MaxHitPoints`: `100` (see Sec. 8 for balance confirmation)
  - `Flammability`: `0.5`
- **`building`**:
  - `constructionSkillPrerequisite`: `4`
  - `fertility`: `2.8` (matches vanilla Hydroponics Basin baseline)
  - `sowTag`: `Hydroponic`
  - `defaultPlantToGrow`: `Plant_Rice`
  - `buildingTags`: `<li>Production</li>`
  - `canPlaceOverImpassablePlant`: `false`
- **`comps`**:
  - `CompProperties_Forbiddable`
  - `CompProperties_Power`:
    - `compClass`: `CompPowerTrader`
    - `basePowerConsumption`: `50`
    - `transmitsPower`: `true` (enables power-grid linking between basins)
  - `CompProperties_Breakdownable`
  - `CompactHydroponicBasin.CompProperties_BuiltInSunLamp`:
    - `extraPowerConsumption`: `2900`
    - `iconPath`: `UI/Commands/BuiltInSunLamp`
  - `CompProperties_Glower`:
    - `glowRadius`: `2.6` (covers the `2x2` footprint plus 1-tile bleed)
    - `overlightRadius`: `0` (prevents unintended plant overlighting)
    - `glowColor`: `(255, 240, 200, 0)` (subtle warm ambient light)

## 4.2 Research Tree (`ResearchTabs` & `ResearchProjects`)

Define a dedicated `ResearchTabDef` (`CHB_ResearchTab`, label
`Compact Hydroponic Basin`) so research nodes never collide with other mods.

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
`techLevel = Industrial`:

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
- $\text{YieldMultiplier}(n) = 2.0^{n}$ ($2^{5} = 32 \rightarrow 3,200\%$)
- $\text{SowWorkMultiplier}(n) = 2.0^{n}$
- $\text{HarvestWorkMultiplier}(n) = 2.0^{n}$

---

# 5. C# Architecture & Behavior Specification

All C# code resides in namespace `CompactHydroponicBasin`. Design follows SOLID
principles, avoids runtime reflection in execution paths, and uses thread-safe
caching for research multipliers.

## 5.1 Research Cache (`BasinResearchState`)

To achieve $O(1)$ lookup during ticks, rendering, and inspect UI without
scanning `ResearchProjectDef` lists repeatedly:

- Maintain a static or `GameComponent`-backed cache (`BasinResearchState`)
  holding:
  - `int DensifyCount` (`0..5`, counting completed `CHB_Res_Densify1..5`)
  - `float FertilityMultiplier` ($1.4^{n}$)
  - `float YieldAndWorkMultiplier` ($2^{n}$)
  - `bool SunLampUnlocked` (`CHB_Res_SunLamp.IsFinished`)
  - `bool AdvancedCultivationUnlocked` (`CHB_Res_AdvCult.IsFinished`)
- **Synchronization**: Store cached state as an immutable snapshot object
  swapped via `Volatile.Write` / `Volatile.Read` (or `Interlocked.Exchange`),
  making concurrent reads completely lock-free and thread-safe.
- **Invalidation Hooks**:
  - Refresh snapshot on `GameComponent.FinalizeInit()`,
    `StartedNewGame()`, `LoadedGame()`, and via Harmony postfix on
    `ResearchManager.FinishProject` (and debug-finish hooks if applicable).

## 5.2 Building Class (`Building_CompactHydroponicBasin`)

Subclass `Building_PlantGrower`:

1. **4-Tile Plant Hosting & Rendering**:
   - Because `size` is `(2,2)`, `Building_PlantGrower` covers 4 cells via
     `GenAdj.CellsOccupiedBy(this)`.
   - Each cell hosts one `Plant` instance, rendering 4 distinct plants across
     the `2x2` area and preserving vanilla growth-stage sprites and Blight
     overlays.
2. **Blight & Power Decay**:
   - Do not suppress `Plant.BlightableNow` or `Blight`; crops remain fully
     susceptible to Blight just like vanilla hydroponics.
   - When `CompPowerTrader.PowerOn` is `false`, `Building_PlantGrower`'s
     standard unpowered behavior applies (crops stop growing and take decay
     damage over time).
3. **Overview / Inspect String (`GetInspectString()`)**:
   - Preserve or replace base grower status cleanly so the inspect pane
     displays all four required items:
     - **Currently Planted**: Label of `GetPlantDefToGrow()` (or localized
       "None" if unset).
     - **Final Fertility**:
       `$"{(BasinResearchState.Current.FertilityMultiplier * 100f):F2}%"`
       (initial `100.00%`, max `537.82%`).
     - **Expected Harvest Yield**:
       - If live plants exist in the 4 occupied cells: sum
         `Mathf.RoundToInt(plant.YieldNow() * YieldAndWorkMultiplier)` (or
         projected full-maturity yield `plant.def.plant.harvestYield
         * YieldAndWorkMultiplier` per occupied cell if immature, clearly
         labeled; specifically compute per-cell expected yield using
         `plant.def.plant.harvestYield * YieldAndWorkMultiplier` when
         `plant.Growth < plant.def.plant.harvestMinGrowth` or current
         `YieldNow` scaled by `YieldAndWorkMultiplier` once mature).
       - If no plants are currently sown but a crop is configured: compute
         `4 * plantDef.plant.harvestYield * YieldAndWorkMultiplier` as the
         projected full-basin yield.
     - **ETA Until Harvestable**:
       - Inspect all living `Plant` instances on the 4 occupied cells.
       - If no plants exist: display `CHBasin_Inspect_EtaNone`.
       - If all planted crops are `HarvestableNow`: display
         `CHBasin_Inspect_EtaReady`.
       - For each non-harvestable plant, compute remaining growth
         `rem = Mathf.Max(0f, plant.def.plant.harvestMinGrowth - plant.Growth)`
         (or `1.0f - plant.Growth` for full `100%` maturity; use `1.0f` for
         maximum yield consistency, or `harvestMinGrowth` if matching
         harvestable threshold—target `1.0f` unless `harvestMinGrowth` is
         explicitly desired; see Sec. 8).
       - Using `plant.GrowthRate` (ticks per day factor; 1 RimWorld day =
         `60,000` ticks, active daylight growth fraction `0.55f` per day due
         to `Plant.Resting` night window):
         - If `GrowthRate <= 0f`: report `CHBasin_Inspect_EtaPaused`.
         - Otherwise, `remainingDays = rem * plant.def.plant.growDays /
           (plant.GrowthRate * 0.55f)` and format as human-readable duration
           (e.g., `X.X days` or `X hours`, using
           `GenDate.ToStringTicksToPeriod` with
           `Mathf.RoundToInt(remainingDays * 60000f)`).
         - Across the 4 cells, take `max(remainingTicks)` so the ETA reflects
           when the entire basin batch is ready.

## 5.3 Built-in Sun Lamp Component (`CompBuiltInSunLamp`)

Attached to `CHB_CompactHydroponicBasin`:

- **Persistent State**:
  - `private bool sunLampEnabled;`
  - Serialized via `Scribe_Values.Look(ref sunLampEnabled, "sunLampEnabled",
    false)`.
  - Invariant: if `!BasinResearchState.Current.SunLampUnlocked`,
    `sunLampEnabled` remains `false`.
- **Command Palette Button (`CompGetGizmosExtra()`)**:
  - Returns a custom `Command_Toggle` (or subclass `Command_BuiltInSunLamp`)
    with `icon = ContentFinder<Texture2D>.Get(Props.iconPath)`.
  - **Before `CHB_Res_SunLamp` is completed**:
    - `isActive = () => false`
    - `defaultIconColor = Color.gray` (or `disabledColor` grayed-out style)
    - Call `Disable(reason)` using `CHBasin_SunLamp_LockedReason`
    - `defaultDesc` combines `CHBasin_SunLamp_Desc` and unlock requirement
      tooltip.
  - **After `CHB_Res_SunLamp` is completed**:
    - Full-color icon (`Color.white`)
    - `isActive = () => sunLampEnabled`
    - `toggleAction` toggles `sunLampEnabled`, updates power consumption, and
      updates glower state.
    - `defaultDesc` shows `CHBasin_SunLamp_Desc` only (no unlock text).
- **Multi-Selection Behavior**:
  - Implement `InheritInteractionsFrom(Gizmo other)` / `GroupsWith(Gizmo
    other)` on the custom `Command_Toggle` subclass so all selected
    `CompactHydroponicBasin` instances group into one command button.
  - When clicked while multiple basins are selected:
    - Determine target state from the first selected (primary) basin:
      `targetState = !primary.SunLampEnabled`.
    - Apply `targetState` to every selected basin in `Find.Selector` (ensuring
      mixed ON/OFF selections converge cleanly to the same state instead of
      inverting relative differences).
- **Power & Light Bleed Synchronization**:
  - `PowerConsumption`: `50f + (sunLampEnabled ? 2900f : 0f)`.
  - Update `CompPowerTrader.PowerOutput = -PowerConsumption` whenever
    `sunLampEnabled` changes, on `PostSpawnSetup`, and on `PostLoadInit`.
  - **Glower Control (`CompGlower`)**:
    - Subtle 1-tile light bleed is active iff `sunLampEnabled &&
      powerComp.PowerOn`.
    - Override/patch `CompGlower.ShouldBeLitNow` (via a lightweight
      `CompGlower` subclass `CompBuiltInSunLampGlower`—no Harmony patch needed
      for this part!) to return `parent.GetComp<CompBuiltInSunLamp>()
      ?.IsGlowerActive ?? false`.
    - Call `glower.UpdateLit(parent.Map)` on toggle and on `ReceiveCompSignal`
      (`PowerTurnedOn` / `PowerTurnedOff`).

## 5.4 Harmony Patches

All Harmony patches use declarative `[HarmonyPatch]` classes initialized once
at startup. Hot paths perform $O(1)$ map edifice lookups
(`cell.GetEdifice(map)` is `Building_CompactHydroponicBasin`) with zero
allocations and zero reflection.

1. **Built-in Sun Lamp 100% Plant Light**:
   - **Target**: `Plant.GrowthRateFactor_Light` getter (and `GlowGrid` /
     `Plant.Resting` check if UI inspect string reads ground glow).
   - **Behavior**: If the plant's cell edifice is a
     `Building_CompactHydroponicBasin` whose `CompBuiltInSunLamp.IsLampLit`
     is `true` (`sunLampEnabled && PowerOn`), return `1.0f` (`100%` Light)
     regardless of room roof or external Sun Lamp presence.
   - **Why Patch Instead of `overlightRadius`**: Using `overlightRadius` on
     `CompGlower` would flood adjacent tiles with bright `100%` sun-lamp
     light, violating the "subtle light bleed" requirement. Decoupling growth
     light (`1.0f`) from `CompGlower` (`overlightRadius = 0`) satisfies both.
2. **Densify Fertility Scaling**:
   - **Target**: `FertilityGrid.CalculateFertilityAt` (or `Plant`'s fertility
     factor query `Plant.GrowthRateFactor_Fertility`).
   - **Behavior**: When the cell's edifice is
     `Building_CompactHydroponicBasin`, return base fertility `2.8f *
     BasinResearchState.Current.FertilityMultiplier`.
   - **Note**: Patching `FertilityGrid.CalculateFertilityAt` automatically
     updates both `Plant.GrowthRateFactor_Fertility` and the map's fertility
     overlay tooltip. Verify exact method signature in `Krafs.Rimworld.Ref`
     `1.7.5028`.
3. **Densify Harvest Yield Scaling**:
   - **Target**: `Plant.YieldNow()`.
   - **Behavior**: If `this.Spawned` and `Position.GetEdifice(Map) is
     Building_CompactHydroponicBasin`, multiply the computed integer yield by
     `Mathf.RoundToInt(BasinResearchState.Current.YieldAndWorkMultiplier)`
     (or `(int)(baseResult * multiplier)`).
4. **Densify Cultivation & Harvest Work Scaling**:
   - **Target**: `JobDriver_PlantWork` (shared base for `JobDriver_Sow` and
     `JobDriver_Harvest`) work progress / `sowWork` & `harvestWork` resolution.
   - **Behavior**: When the target cell's edifice is
     `Building_CompactHydroponicBasin`, multiply required work by
     `BasinResearchState.Current.YieldAndWorkMultiplier` (e.g., `32.0f` at
     Densify 5) so both actual pawn work duration and the progress bar scale
     accurately to `3,200%`.
5. **Advanced Cultivation Plant Unlock**:
   - **Target**: `PlantUtility.CanSowOnGrower(ThingDef plantDef, object obj)`
     and `Command_SetPlantToGrow` plant selection list generation.
   - **Behavior**:
     - When `obj` is `Building_CompactHydroponicBasin`:
       - If `!BasinResearchState.Current.AdvancedCultivationUnlocked`: allow
         only plants with `sowTags.Contains("Hydroponic")`.
       - If `BasinResearchState.Current.AdvancedCultivationUnlocked`: allow any
         plant with `plant.Sowable` (non-wild, player-plantable crops such as
         `"Ground"` / `"Hydroponic"` plants; see Sec. 8 for tree/fungus edge
         cases).

---

# 6. Edge Cases & Non-Functional Guarantees

1. **Power Loss While Sun Lamp Is ON**:
   - `sunLampEnabled` remains `true` so the lamp resumes automatically when
     power is restored, while `IsLampLit` becomes `false` immediately so both
     `CompGlower` bleed and `100%` growth light stop while unpowered.
2. **Research Completed Mid-Growth**:
   - Because `BasinResearchState` updates immediately on research completion
     and patches read the cached multiplier dynamically:
     - Remaining work on already-planted crops adjusts to the new work
       multiplier; already-grown crops yield the upgraded harvest amount.
3. **Deconstruction / Minification**:
   - If the building is deconstructed or destroyed, any `Plant` instances on
     its 4 cells follow standard `Building_PlantGrower.DeSpawn` behavior.
4. **Performance & Thread Safety**:
   - No `System.Reflection` in any tick, render, or patch body.
   - All hot-path lookups are $O(1)$ (`Map.edificeGrid` + volatile snapshot).
   - No per-frame string allocations outside `GetInspectString` (which RimWorld
     calls only while the building is selected).

---

# 7. Verification & Testing Plan

## 7.1 Automated Unit Tests

Create a companion test project (e.g., `CompactHydroponicBasin.Tests`) testing
pure domain logic decoupled from Unity runtime types:

- Densify multiplier calculation for tiers `0..5` (verifying `537.82%`
  fertility and `3,200%` yield/work).
- Inspect string formatting & 2-decimal rounding (`100.00%` -> `537.82%`).
- Expected yield & ETA math across 0, partial, mixed, and ready plant states.
- Multi-select target-state convergence logic.

## 7.2 In-Game Verification Checklist (RimWorld 1.7 Dev Mode)

1. **Build & Research Progression**:
   - Confirm `Compact Hydroponic Basin` requires `Hydroponics`, Construction
     skill `4`, work `120`, and occupies `2x2` tiles with directional sprites.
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
   - When multiple basins are selected: clicking command applies to all.
4. **Advanced Cultivation (`800`)**:
   - Non-hydroponic crops (e.g., Corn, Devilstrand) become plantable.
5. **Densify 1–5 (`1,000` each)**:
   - Verify multiplicative stacking up to `537.82%` fertility, `3,200%` yield,
     and `3,200%` sow/harvest work.
6. **Localization**:
   - Switch RimWorld language across English, Japanese, Traditional Chinese,
     and an unsupported language (verifying English fallback).

---

# 8. Open Design Decisions

1. **Material Construction Cost (`costList`)**:
   - `requirements.md` specifies `WorkToBuild = 120` and Construction skill `4`
     but omits material costs. Default proposal: match vanilla Hydroponics
     Basin (`100 Steel`, `1 Component`) unless adjusted for `2x2` balance.
2. **Semantics of "Linkable"**:
   - This spec implements power-grid linking (`transmitsPower = true`) and
     multi-selection command propagation. Confirm whether adjacent basins
     should also auto-sync crop selection or Sun Lamp state across adjacent
     basins.
3. **Scope of "Non-Hydroponic Plants" (`Advanced Cultivation`)**:
   - Confirm whether `Advanced Cultivation` should permit all `Sowable`
     soil crops (`"Ground"`), and whether trees (`IsTree`) or dark-loving
     fungi (`Nutrifungus`) should be included or excluded.
4. **ETA Target Threshold**:
   - Confirm whether ETA targets `100%` maturity (`Growth == 1.0`, maximum
     yield) or `harvestMinGrowth` (earliest harvestable point).
