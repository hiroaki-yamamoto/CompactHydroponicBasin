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
- The Overview displayed when the building is selected shall include the
  following information:
  - What is currently planted
  - Final fertility with the initial state as 100% (rounded to 2 decimal
    places)
  - Expected harvest yield
  - ETA until harvestable
- In its initial state, the building consumes 50W of power.
- In the initial state, the work required for cultivation is the same as that
  of standard hydroponics.
- Using this mod requires the research described below.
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
- When Built-in Sun Lamp is turned ON from the command palette, crops can
  grow indoors without needing a "Sun Lamp", and the Light provided to crops
  growing on the building is constantly 100%.
  - As a visual and secondary effect, it emits a faint light source effect to
    the surrounding 1-tile radius.
  - When this switch is ON, the building's power consumption increases by
    2,900W.
- The building shall be uninstallable and reinstallable (minifiable).
- When multiple buildings are selected and a change is made from the command
  palette, it shall be applied to all selected buildings.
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
- Unlocks: Enables cultivation of non-hydroponic plants on the building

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
