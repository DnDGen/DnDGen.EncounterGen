# Data Model: Infrastructure Selections and Creature Data Table

All selection types are `internal`, in `DnDGen.EncounterGen/Selectors/Selections`, with section
positions in `DnDGen.EncounterGen/Tables/DataIndexConstants.cs`. Each is bound in
`SelectorsModule` with `Kernel.BindDataSelection<T>()`. Sections are separated by `@`; items
within a section by `|`.

## `CreatureDataSelection` — table `CreatureData`

One collection per creature, named by its `EncounterCreatureConstants` value (research R3), with one
entry.

| # | Section | Type | Example (`Aboleth Mage`) | Notes |
|---|---|---|---|---|
| 0 | `Key` | string | `Aboleth Mage` | The row's own key, so a selection is self-contained (R7) |
| 1 | `Name` | string | `Aboleth` | The public `Creature.Name` (R4) |
| 2 | `Description` | string | `Mage` | The public `Creature.Description`; may be empty |
| 3 | `ChallengeRating` | string | `17` | Fractions stay strings (`1/2`) |
| 4 | `IsCharacter` | bool | `False` | `True` → a `CharacterData` row exists |
| 5 | `IsGroup` | bool | `False` | `True` → a `CreatureGroups` member collection exists |
| 6 | `CoinRate` | double | `2` | `Convert.ToDouble`, no culture, as CreatureGen (I.1) |
| 7 | `GoodsRate` | double | `2` | |
| 8 | `ItemsRate` | double | `2` | |

Entry: `Aboleth Mage@Aboleth@Mage@17@False@False@2@2@2`.

Validation (tables tests): exactly 9 sections; `Key` is the row's key; `IsCharacter` and `IsGroup` are never both true;
a group's rates are `0`.

## `CharacterDataSelection` — table `CharacterData`

One collection per character creature, named by the same key, with one entry.

| # | Section | Type | Example (`Gnoll Leader 4th To 6th`) | Notes |
|---|---|---|---|---|
| 0 | `BaseRace` | string | `Gnoll` | Empty → any base race |
| 1 | `Metarace` | string | *(empty)* | Empty → the default metarace randomizer |
| 2 | `Classes` | string list | *(empty)* | `\|`-joined (`Druid\|Ranger`); empty → any class (Q4). `AnyNPC` keeps its meaning |
| 3 | `Level` | roll | `1d3+3` | Rolled with `Dice` per character |

Entry: `Gnoll@@@1d3+3`.

## `EncounterDataSelection` — table `EncounterData`

One collection per encounter, named by its `EncounterConstants` value, with one entry. It holds what
is always true of an encounter, so `EncounterCollectionSelector` reads one entry per candidate
instead of working out group membership with set operations.

| # | Section | Type | Example (`Hags (Covey with Hill Giants)`) | Notes |
|---|---|---|---|---|
| 0 | `Name` | string | `Hags (Covey with Hill Giants)` | The row's own key |
| 1 | `AverageLevel` | int | `11` | Replaces the `AverageEncounterLevels` table |
| 2 | `CreatureTypes` | string list | `Giant\|Monstrous Humanoid` | The creature-type `EncounterGroups` it is in |
| 3 | `TimesOfDay` | string list | `Day\|Night` | The `Day` and `Night` groups it is in |
| 4 | `IsExtraplanar` | bool | `False` | In `Extraplanar` |
| 5 | `IsCharacter` | bool | `False` | In `Character` |
| 6 | `IsWilderness` | bool | `True` | In `Wilderness` |
| 7 | `IsAquaticOnly` | bool | `False` | In an aquatic group and in no land environment of any temperature |
| 8 | `IsUndergroundOnly` | bool | `False` | In `Underground` or `UndergroundAquatic`, not `Any` or `Land` |

Validation (tables tests): each entry is built again from the `EncounterGroups` and the computed
average level, so the groups stay the source and the data is checked against them.

## `TypeAndAmountDataSelection` — table `EncounterCreatures`

Unchanged collection names (the `EncounterConstants` values). Each entry changes from
`creature/roll` to `CreatureKey@Roll`: `Aboleth@1d3+1`. Read through
`ICollectionTypeAndAmountSelector`, which rolls `Amount`.

## Collections that stay plain, re-keyed

- `CreatureGroups`: the creature-type groups (`Aberration`, …), `Character`, and one member
  collection per group creature (`Dominated Creature CR 3`, `Mephit CR 3`), all
  listing `CreatureData` keys. `Mephit` and `Dominated creature` (the unfiltered member lists),
  `Requires Sub-creature`, and `Use Sub-creature for Treasure` are deleted (R5).
- `TreasureGroups`: set item templates, re-keyed by `CreatureData` key. The item template format
  is unchanged.
- `EncounterGroups`, `EncounterLevelModifiers`: unchanged.

## Tables deleted

`AverageChallengeRatings`, `TreasureRates` (folded into `CreatureData`). `AverageEncounterLevels`
(folded into `EncounterData`). `EncounterDifficulty`
if the maintainer agrees (research R10).

## Public model

`Creature` loses `SubCreature`; `AreEqual` compares `Name` and `Description`. See
[contracts/public-api.md](contracts/public-api.md).
