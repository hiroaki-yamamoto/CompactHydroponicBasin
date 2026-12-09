---
id: requirements
title: Requirements Definitions Document
---

# Overview
This repository aims to create a RimWorld mod that provides hydroponic
cultivation equipment with better performance than the vanilla game's
hydroponics basin.

# Required Resources
- Implementation library
- Textures
- Def files
- Language definition files

# Non-Functional Requirements
- The building in this mod (hereinafter referred to as "the building") shall
  be named "Compact Hydroponic Basin".
  - An appropriate description may be provided.
- The UI language presented to the user shall be English, Japanese, or
  Traditional Chinese.
  - If the language definition file requested by the game is not available,
    English shall be provided as a fallback.
- Building textures are already placed in the
  `Textures\Things\Building\CHBasin` directory.
  - In-game, it shall be presented as a (WxH) = (2x2) tile object.
- Cultivated plants shall be displayed as four objects across the 2x2 area.
  - Texture changes indicating growth stages shall also be displayed in the
    same manner as in the vanilla game.
- Icon textures for the command palette:
  - Texture for the Built-in Sun Lamp toggle switch.
- Subtle light bleed when Built-in Sun Lamp is enabled from the command
  palette.

# Functional Requirements
- In its initial state, the building functions as a standard hydroponics
  basin.
  - That is, in the initial state, plants other than those normally growable
    in hydroponics cannot be planted, and the harvest yield is the same as
    the standard one.
- Crops cultivated on the building are susceptible to Blight, just like those
  grown in a standard hydroponics basin.
- The work amount required to construct the building is 120.
- The Construction skill required to build the building is 4.
- The material cost required to construct the building is 100 Steel,
  5 Components (`ComponentIndustrial`), and 1 Advanced Component
  (`ComponentSpacer`).
- The building requires Light terrain affordance and does not transmit power
  to adjacent conduits or buildings.
- The Overview displayed when the building is selected shall include the
  following information:
  - Configured crop to plant (or "None" if unset)
  - Final fertility with the initial state as 100% (rounded to 2 decimal
    places)
  - Expected harvest yield (sum of current scaled yields for harvestable crops
    and projected full-maturity yields for immature crops, or projected
    4-cell full-maturity yield when empty)
  - ETA until harvestable (maximum remaining time until all growing crops
    reach 100% maturity, or ready/paused/none status)
- In its initial state, the building consumes 50W of power.
- In the initial state, the work required for cultivation is the same as that
  of standard hydroponics.
- Using this mod requires the research described below, organized under a
  dedicated "Compact Hydroponic Basin" research tab.
- The functionality of this mod is expanded through the research described
  below.
  - Work amounts, effects, and other details are described in their
    respective sections.
- A Built-in Sun Lamp button shall be placed on the command palette.
  - Until the "Built-in Sun Lamp" research (described below) is completed,
    the button shall be OFF, grayed out, and disabled, and hovering over it
    shall display a tooltip with its description and unlock requirements.
  - Once the research is completed, the button shall be displayed in color
    and allow toggling ON/OFF.
    - Hovering over the button shall display only the description.
  - While the research is locked (for example, during load ordering or after
    a debug research reset), the effective Built-in Sun Lamp state shall
    remain OFF without discarding the persisted per-building toggle state.
- When Built-in Sun Lamp is turned ON from the command palette, crops can
  grow indoors without needing a "Sun Lamp", and the Light provided to crops
  growing on the building is constantly 100%.
  - As a visual and secondary effect, it emits a faint light source effect to
    the surrounding 1-tile radius.
  - When this switch is ON, the building's power consumption increases by
    2,900W (total 2,950W).
  - If power is lost while ON, the toggle remains ON so the lamp resumes
    automatically when power returns, while 100% crop light and ambient
    bleed stop immediately until power is restored.
- The building shall be uninstallable and reinstallable (minifiable) with an
  uninstall work amount of 120.
- When multiple buildings are selected and a change is made from the command
  palette, it shall be applied uniformly to all selected buildings (toggling
  to the inverse of the primary selected building's current state).
- The Densify research grants buffs to the building in a multiplicative
  stacking manner. As a result of this research, the building will
  ultimately have the following specs:
  - Fertility: 537.82%
  - Harvest Yield: 3,200%
  - Required Cultivation Work: 3,200%
  - Required Harvest Work: 3,200%

# Research

## Compact Hydroponic Basin
- Prerequisite: Hydroponics
- Tech Level: Industrial
- Cost: 300
- Unlocks: The building

## Built-in Sun Lamp
- Prerequisite: Compact Hydroponic Basin
- Tech Level: Industrial
- Cost: 500
- Unlocks: Built-in Sun Lamp command palette button

## Advanced Cultivation
- Prerequisite: Built-in Sun Lamp
- Tech Level: Industrial
- Cost: 800
- Unlocks: Enables cultivation of all sowable non-hydroponic plants on the
  building (including soil crops, trees, and fungi)

## Densify 1
- Prerequisite: Compact Hydroponic Basin
- Tech Level: Industrial
- Cost: 1,000
- Effects applied to the building:
  - Fertility x140%
  - Harvest Yield x200%
  - Required Cultivation Work x200%
  - Required Harvest Work x200%

## Densify 2
- Prerequisite: Densify 1
- Tech Level: Industrial
- Cost: 1,000
- Effects applied to the building:
  - Fertility x140%
  - Harvest Yield x200%
  - Required Cultivation Work x200%
  - Required Harvest Work x200%

## Densify 3
- Prerequisite: Densify 2
- Tech Level: Industrial
- Cost: 1,000
- Effects applied to the building:
  - Fertility x140%
  - Harvest Yield x200%
  - Required Cultivation Work x200%
  - Required Harvest Work x200%

## Densify 4
- Prerequisite: Densify 3
- Tech Level: Industrial
- Cost: 1,000
- Effects applied to the building:
  - Fertility x140%
  - Harvest Yield x200%
  - Required Cultivation Work x200%
  - Required Harvest Work x200%

## Densify 5
- Prerequisite: Densify 4
- Tech Level: Industrial
- Cost: 1,000
- Effects applied to the building:
  - Fertility x140%
  - Harvest Yield x200%
  - Required Cultivation Work x200%
  - Required Harvest Work x200%
