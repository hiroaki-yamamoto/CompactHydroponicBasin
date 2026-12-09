# Compact Hydroponic Basin

[![Test](https://github.com/hiroaki-yamamoto/CompactHydroponicBasin/actions/workflows/test.yml/badge.svg)](https://github.com/hiroaki-yamamoto/CompactHydroponicBasin/actions/workflows/test.yml)

> [!NOTE]
> **This mod was developed with the assistance of AI coding tools.**
> The source code, tests, and this document were written and reviewed with AI
> support. If you find a problem, please see
> [Contributing](#contributing) below.

A RimWorld mod that adds a 2x2 hydroponic basin with a built-in sun lamp,
plus research for growing nearly anything and for stacking absurd yield
bonuses.

## Overview

Growing crops indoors in RimWorld goes like this. You build a hydroponics
basin, which is a tub of nutrient water that does not need soil. Then you
discover that the plants still want sunlight, as if the tub had only paid for
half of the arrangement. So you put a sun lamp nearby, wire it up, and
rearrange the whole room so every basin sits inside the lamp's circle of
approval. One colonist stands in the corner reconsidering their life choices.
The rice, meanwhile, behaves as though it grows on an *indoor* sun that only
rises when the circuit breaker allows it.

This mod ends the interior-decorating phase of your agricultural career.
The **Compact Hydroponic Basin** carries its own tiny sun, with an
on/off switch, which makes it the first star in the galaxy that answers to a
power button. It is also a 2x2 object holding four crops, so it is four basins
that finally agreed to share a bathtub. You can then research your way into
growing trees in it.
Trees. Indoors. In a tub. Nobody is allowed to look at that too closely.

## Features

- **2x2 basin hosting four crops.** Each crop is drawn and grown separately
  with the usual vanilla growth-stage sprites.
- **Built-in Sun Lamp.** Toggle it from the command palette and the crops
  receive a constant 100% light without a separate sun lamp. It emits a faint
  warm glow in a 1-tile radius around the basin.
- **Advanced Cultivation.** Plant any sowable crop, including soil crops,
  trees, and fungi.
- **Densify 1-5.** Five stacking tiers raise fertility and harvest yield, at
  the price of longer sowing and harvesting work.
- **Informative overview panel.** Select the basin to see the planted crop,
  final fertility, expected harvest yield, and the ETA until everything is
  harvestable.
- **Minifiable.** Uninstall it and move it elsewhere. The sun lamp state and
  the selected crop are kept.
- **Dedicated research tab.** All research of this mod sits in its own
  "Compact Hydroponic Basin" tab.
- **Multi-select friendly.** Toggling the sun lamp with several basins
  selected applies the change to all of them.

## Requirements

| Item | Details |
| --- | --- |
| RimWorld | 1.7 |
| [Harmony](https://github.com/pardeike/HarmonyRimWorld/releases/latest) | Required. Load this mod **after** Harmony. |

No DLC is required.

## Installation

1. Install Harmony.
2. Copy this mod's folder to `RimWorld\Mods\CompactHydroponicBasin`.
   The folder must contain `About`, `Defs`, `Languages`, `Textures`, and
   `1.7\Assemblies`.
3. Enable **Harmony** and then **Compact Hydroponic Basin** in the mod menu,
   with Harmony above this mod in the load order.
4. Restart the game.

Building the DLL from source requires the .NET 10 SDK. Run
`dotnet build -c Release` in the repository root. The output goes to
`1.7\Assemblies`.

## How to Use

1. Research **Hydroponics**, then **Compact Hydroponic Basin** (300).
2. Build the basin from the *Production* architect menu. It needs a
   Construction skill of 4 and the following materials:

   | Material | Amount |
   | --- | --- |
   | Steel | 100 |
   | Component | 5 |
   | Advanced Component | 1 |

3. Pick the crop to grow, exactly like a vanilla hydroponics basin.
   Rice is the default.
4. Research **Built-in Sun Lamp** and press the sun lamp button when you want
   to grow indoors without a separate sun lamp.

### Initial state

Right after construction, the basin behaves like a standard hydroponics
basin, four times over:

- Only crops that can be grown in hydroponics can be planted.
- Fertility is the vanilla hydroponics value (shown as 100% in the overview).
- It uses 50 W of power.
- Blight can still hit the crops.
- It is a 2x2 object, so rotate it to fit your room.

## Research

All research uses the Industrial tech level.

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

| Research | Cost | Prerequisite | Effect |
| --- | --- | --- | --- |
| Compact Hydroponic Basin | 300 | Hydroponics | Unlocks the building. |
| Built-in Sun Lamp | 500 | Compact Hydroponic Basin | Unlocks the sun lamp toggle. |
| Advanced Cultivation | 800 | Built-in Sun Lamp | Allows every sowable plant, including soil crops, trees, and fungi. |
| Densify 1 | 1,000 | Compact Hydroponic Basin | Fertility x1.4, yield x2, sowing and harvest work x2. |
| Densify 2-5 | 1,000 each | Previous Densify tier | Same bonus again, multiplied on top of the earlier tiers. |

### Built-in Sun Lamp

| State | Power draw | Light for crops | Ambient glow |
| --- | --- | --- | --- |
| Off | 50 W | Normal (as in vanilla) | None |
| On | 2,950 W | Always 100% | Faint, 1-tile radius |

- Before the research is finished, the button is grayed out and disabled.
  Hover over it to see what unlocks it.
- If the power goes out while the lamp is on, the switch stays on. The
  crops lose the lamp's light and the glow stops immediately, and everything
  resumes when the power returns.
- The lamp draws a lot of power. Plan your generators accordingly.

### Densify tiers

The tiers multiply with each other.

| Densify tiers done | Fertility (relative to start) | Harvest yield | Sowing work | Harvest work |
| --- | --- | --- | --- | --- |
| 0 | 100.00% | 100% | 100% | 100% |
| 1 | 140.00% | 200% | 200% | 200% |
| 2 | 196.00% | 400% | 400% | 400% |
| 3 | 274.40% | 800% | 800% | 800% |
| 4 | 384.16% | 1,600% | 1,600% | 1,600% |
| 5 | 537.82% | 3,200% | 3,200% | 3,200% |

> [!TIP]
> The required work grows together with the yield, so each individual sowing
> or harvest job takes longer but produces proportionally more. Fertility also
> speeds up crop growth. A well-skilled gardener is worth the walk.

## Overview panel

Selecting the basin shows the following in addition to the vanilla details:

- **Planted:** the configured crop, or *None*.
- **Final fertility:** the current fertility relative to the initial state.
- **Expected harvest yield:** the amount you can expect from the current crops,
  or the projected amount for four fully grown crops when the basin is empty.
- **ETA until harvestable:** the time until every growing crop is fully mature.
  It shows *Ready to harvest*, *Growth paused*, or *No crops growing* when
  that applies.

## Compatibility and notes

- The mod patches game methods with Harmony (light, fertility, yield, plant
  work, sowing rules, power, and research events). Mods that rewrite the same
  methods may conflict.
- Only crops on this building are affected. Vanilla hydroponics basins and
  other growers keep their normal behavior.
- Adding the mod to an existing save is expected to work. Removing it from a
  save that already contains the basin will leave errors in the log, so
  deconstruct the basins first.
- Research progress can be reset or finished with the debug menu. The basin
  adapts immediately.

## Languages

- English (also used as the fallback for every other language)
- Japanese (日本語)
- Traditional Chinese (繁體中文)

## Contributing

To keep the maintenance cost manageable, this project **does not accept
Issues**. Only Pull Requests are accepted.

If you found a bug or have an improvement in mind, please open a Pull Request
with the fix or change on the
[GitHub repository](https://github.com/hiroaki-yamamoto/CompactHydroponicBasin).
A short description of the problem and your RimWorld version in the Pull
Request helps the review.

## License

Released under the [MIT License](./LICENSE.md).
Copyright 2026- Hiroaki Yamamoto.
