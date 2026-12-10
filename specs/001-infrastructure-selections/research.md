# Research: Infrastructure Selections and Creature Data Table

Every finding below was checked against `dotnet-10` on 2026-12-07. The tables are under
`DnDGen.EncounterGen/Tables`.

## R1. Infrastructure 8.0.1's selectors cover every row shape

- **Decision**: Use `ICollectionDataSelector<T>` for creature and character rows, and
  `ICollectionTypeAndAmountSelector` for encounter creatures. No Infrastructure change is needed.
- **Rationale**: `DataSelection<T>` (`MapTo`, `MapFrom`, `SectionCount`, `Separator` `@`) covers
  every multi-field row. `CollectionTypeAndAmountSelector.SelectFrom` rolls each row's `Roll` into
  `AmountAsDouble` on every call, as `CreatureGenerator` rolls `dice.Roll(amount)` today, so the
  rolled quantity stays fresh per generation. `Kernel.BindDataSelection<T>()` binds each new type.
- **Alternatives considered**: Rolling in `CreatureGenerator` from a `DataSelection` that keeps
  the roll unrolled. Rejected: `TypeAndAmountDataSelection` is the agreed shape for name-to-roll
  rows in TreasureGen, CreatureGen, and CharacterGen (I.1).

## R2. The creature string and what consumers see today

A creature string is `Name(description)$sub-creature$[CR or level roll]{base race}#metarace#@class&class@`.
`CreatureGenerator.CleanCreature` turns it into the public `Creature` at the end of generation:

- `Name` is the base race if there is one, else the metarace, else the text before the first
  delimiter (`Character` for a character with neither).
- `Description` is the `(description)`.
- `SubCreature` is the `$sub-creature$`, cleaned the same way.

Counts: 1,885 `CreatureDataConstants` values (one value, `Elemental`, is also a type; no other
duplicates). Every one of the 1,706 creatures in `EncounterCreatures` is a constant value. 332 use
`$sub-creature$`. Elementals carry both a description and a sub-creature
(`Elemental(Air)$Elder$`). Character levels are fixed numbers or rolls (`[1d3+3]`). Metaraces
appear alone (`Character[1]#Ghost#`) and with a description and class
(`Character(Werewolf Lord)[10]#Dire Werewolf#@Fighter@`).

## R3. Keys: `CreatureDataConstants` values become plain names derived from their identifiers

- **Rename** (maintainer, 2026-12-09, Phase 3b review): the class is now `EncounterCreatureConstants`. Its
  name said the constants held the creature data, which now lives in the `CreatureData` table.
  `CreatureConstants` would clash with CreatureGen's.

- **Decision**: Each constant's new value is its identifier in words: underscores and camel-case
  humps become spaces, and digits are split from letters. For example, `Aboleth_Mage` →
  `Aboleth Mage`, `Elemental_Air_Elder` → `Elemental Air Elder`, `Adept_Doctor_Level3` →
  `Adept Doctor Level 3`, `Gnoll_Leader_4thTo6th` → `Gnoll Leader 4th To 6th`,
  `DominatedCreature_CR3` → `Dominated Creature CR 3`. The identifiers don't change.
- **Rationale**: Identifiers are already unique and already describe the creature, so the values
  are unique and readable with no hand-naming of 1,885 rows. The conversion is mechanical and
  checkable: a tables test asserts that every value is unique and is a `CreatureData` key (Q3).
- **Alternatives considered**: Hand-written names in the style of `EncounterConstants`
  (`Doctor [Level 3 Adept]`). Rejected for this change: 1,885 hand-written names are a large
  review for no behaviour gain. They can be renamed later one table at a time.

## R4. Variants become `Description`, and what consumers see is otherwise unchanged

- **Decision**: `CreatureData` holds each creature's public `Name` and `Description` directly.
  They are what `CleanCreature` produces today, except that the sub-creature is appended to the
  description, joined with `, `: `Aboleth$Mage$` → `Aboleth` / `Mage`; `Elemental(Air)$Elder$` →
  `Elemental` / `Air, Elder`; `Character(Doctor)[3]@Adept@` → `Character` / `Doctor`. The one
  nested sub-creature flattens: `Skeleton$Red dragon$Young adult$$` → `Skeleton` /
  `Red dragon, Young adult`.
- **Rationale**: Q1 removes `SubCreature` and makes variants descriptions. Writing the cleaned
  name and description into the table means nothing is parsed at run time, and every other
  consumer-visible value stays the same.
- **Alternatives considered**: Folding the description into the name (`Air elemental` / `Elder`).
  Rejected: it changes `Name` for the 24 elementals beyond what Q1 asked for.

## R5. Group creatures replace `Requires Sub-creature`

Today `Mephit[3]` and `Dominated creature[1]`–`[16]` are in `Requires Sub-creature`. For each one
generated, `CreatureGenerator` picks a random member: the intersection of the `CreatureGroups`
collection named by the creature (`Mephit`, 10 members; `Dominated creature`, 1,588 members, of
which 1,031 are characters) with the `AverageChallengeRatings` collection named by its `[CR]`. A
quantity of N picks N members, merging repeats into one `EncounterCreature` each. `Use Sub-creature
for Treasure` (the 16 dominated creatures) takes the member's treasure. A member that is a
character is generated as a character.

- **Decision**: `CreatureData` has an `IsGroup` section. A group's members are the `CreatureGroups`
  collection named by the group's key, holding exactly the members at its challenge rating
  (computed once, when the table is converted). Each member generated becomes its own
  `EncounterCreature`, with the member's `Name`, its `Description` joined with the group's
  `Description` (`Dominated` for the dominated creatures, empty for the mephits), the member's
  challenge rating (equal to the group's, by construction), and the member's treasure and
  character data. A member that is itself a group is expanded the same way.
- **Rationale**: Q1 and the follow-up answer: the member is the creature, and the group is in its
  description. Precomputed member lists remove the run-time CR intersection, which is what lets
  Q2 fold the challenge rating into `CreatureData` and delete `AverageChallengeRatings`.
- **Consequences**:
  - Treasure: the dominated creatures already use the member's treasure. `Mephit[3]` uses its own
    rates today (`1`/`1`/`1`, no set items). Its ten members must have the same rates and no set
    items, or the mephits' treasure changes; a tables test asserts this before the old row goes.
  - Creature-type filters: `EncounterVerifier.EncounterIsValid` needs *any* creature to be of a
    filtered type. Only 16 encounters contain a group. In every creature-type encounter group that
    holds one (Humanoid: the Famous Researcher encounters; Outsider: the Formian and Mephit
    encounters), another creature is already of that type, or (Mephit) every member is. So
    checking members rather than the group changes no result. Group keys leave the type groups.
  - Encounter level: character members are excluded from the creature sum and counted by their
    generated level, as `EncounterLevelSelector` does today through `SubCreature`.
- **Alternatives considered**: Keeping the run-time CR intersection with a reverse CR collection.
  Rejected: it keeps a second copy of every challenge rating that a tables test would have to keep
  in step with `CreatureData`.

## R6. Challenge rating and treasure rates fold into `CreatureData`

- **Decision**: `CreatureData` holds the average challenge rating and the coin, goods, and items
  rates (Q2). `AverageChallengeRatings`, `TreasureRates`, `ITreasureRatesSelector`,
  `TreasureRatesSelector`, `TreasureRatesSelection`, and `TreasureConstants` are deleted.
  `TreasureGroups` (set items) stays as its own table, re-keyed, because its rows are lists of item
  templates in `ItemSelector`'s own format.
- **Rationale**: Every creature has exactly one challenge rating and one set of rates, so they are
  fields of the creature, as CharacterGen folded feat requirements into its feat rows.
- **Notes**: Rates are doubles (`0.5`), written with the invariant culture. The group rows'
  treasure rates are never read (members' are), and are written as `0`.

## R7. The table key stays inside EncounterGen

- **Decision** (maintainer, 2026-12-08, second Phase 3a review): the key leaves `Creature`.
  `CreatureDataSelection` carries its own `Key` (the first section of each row, so a selection is
  self-contained, as in CharacterGen), and generation passes the selections along: `CreatureGenerator`
  returns internal records of a selection, an optional sub-creature selection, and a quantity; the
  character generator, treasure generator, and level selector read `IsCharacter`, the rates, and
  the CR straight from them, without reading `CreatureData` again; `EncounterGenerator` maps them to
  the public `Encounter` last. Keys with `@` (all 933 character keys) cannot be a section until
  Phase 3b re-keys them, so this lands right after T033 (T033a, T033b).
- **Interim** (in place until then): `Creature` has an `internal` `Key`,
  its table key. `CreatureGenerator` sets `Key`, `Name`, and `Description` when it generates a
  creature, so there is no clean-up step. The verifier, level selector, character generator, and
  treasure generator read by `Key`; `AreEqual` compares it too.
- **Rationale**: `Name` was doing two jobs, the table key during generation and the display name
  after `CleanCreatures`. That broke the public `IEncounterVerifier.EncounterIsValid(Encounter, …)`:
  a caller passing back a generated encounter passed display names, and since Phase 3a the level
  selector threw on any that is not a key (`BUG_Generate_ReturnsEncounterTheVerifierAccepts`).
  `Key` survives the hand-off, being on the same object, though not a JSON round trip.
- **Alternatives considered**: Keeping `Name` as the key until a final clean-up (the original
  decision). Rejected for the reason above. An internal model mapped to the public one at the end:
  more code for the same result.
- **Naming** (maintainer, 2026-12-08): "verifier" and "validator" were arbitrary; the names now say
  what each is for. The public `IEncounterValidator` has one member,
  `ValidEncounterExists(EncounterSpecifications)`: can EncounterGen make an encounter for these
  specifications? The internal `ICreatureTypeFilter.Matches(creature, creatureTypes)` says whether
  a creature is one of the requested types. The check that a generated encounter has a valid level
  and a matching creature is `EncounterGenerator`'s own reroll condition.
- **Public contract**: nothing outside EncounterGen calls `EncounterIsValid` (either overload) or
  `CreatureIsValid` (DnDGen.Web calls only `ValidEncounterExists(EncounterSpecifications)`; a
  GitHub code search of the org finds no other caller). They became internal, then (see Naming)
  `ICreatureTypeFilter` and the generator's reroll condition. The `GetValid…` cascade and the other
  `ValidEncounterExists` overload have no outside caller either (maintainer, 2026-12-08: no use by
  DungeonGen or DnDGen.Web means no valid use; they can be made public again if one appears).
  Their only other user was the stress tests, which do not see internals, so they are deleted and
  the stress tests draw random specifications until `ValidEncounterExists` accepts one.

## R8. `EncounterFormatter`

`BuildCreature`, `SelectBaseRaceFrom`, `SelectChallengeRatingFrom`, `SelectCharacterClassesFrom`,
`SelectDescriptionFrom`, `SelectMetaraceFrom`, `SelectNameFrom`, `SelectSubCreatureFrom`, and both
`SelectCreaturesAndAmountsFrom` overloads parse the encoding this change removes.
`BuildEncounter` builds `/`-joined strings that only tests read.

- **Decision**: Delete `IEncounterFormatter` and `EncounterFormatter` once nothing calls them, with
  their tests. Each method goes in the commit that removes its last caller.

## R9. Tables tests

The tables tests build expected rows from `CreatureDataConstants` strings today. Afterwards they
build them with `DataHelper.Parse(new CreatureDataSelection { ... })`, as CharacterGen's do, and
assert, for every creature: it has a `CreatureData` row; a character has a `CharacterData` row and
a non-character doesn't; a group has a non-empty member collection, every member has its CR, and
no member is the group itself; and every `EncounterCreatures` row names a `CreatureData` key. The
values come from the old tables, converted once by a script in the commit that converts each
table. The script is not kept.

## R10. Removal candidates (II.2.c), traced so far

- `Tables/EncounterDifficulty.xml`: embedded since the first commit of this repository's layout
  (`eba9caf`, 2024-04-10, moved from `EncounterGen.Domain`). No `TableNameConstants` value names it
  and no code reads it. Its last reader found so far is a test of embedded-resource loading,
  removed in `6146494` (2017-09-20, "Efficiency"). `Encounter.GetDifficulty` computes the same
  bands in code. Full tracing is task work, and removal waits for the maintainer.
- `EncounterCollectionSelector`'s commented-out `SelectAllWeightedEncountersFrom`: to be traced.
- `GroupConstants.RequiresSubcreature` and `UseSubcreatureForTreasure`, and those two groups: not
  dead today. They are replaced by `IsGroup` (R5) and go with that commit.

## R11. Performance

Each creature lookup changes from several collection reads plus string parsing to one
`ICollectionDataSelector<T>` read, and random group members no longer need a CR intersection over
1,588 members. Generation is expected to be no slower. The stress tests' run time is recorded
before and after, as in CharacterGen; it isn't a success criterion (I.2.b).

## R12. Which creatures can be dominated

The maintainer wants Phase 5's tables test to compute each dominated group's members rather than
compare against a stored list, so the rule behind the 1,588-creature `Dominated creature`
collection has to be known.

- **Today's rule**: `CrossCreatureGroupsTests.NoMissingCreaturesFromDominatedCreatureGroup` already
  computes it: every creature except the 17 groups and the Construct, Ooze, Plant, and Undead
  types. Each table creature has exactly one type, and the stored list matches this rule exactly.
- **The 3.5 rules** (SRD): *dominate monster* is a single-target, mind-affecting compulsion "not
  restricted by creature type". Constructs, plants, and undead are immune to mind-affecting
  effects; oozes and vermin are mindless, which also makes them immune. A swarm is immune to
  single-target spells unless it has an Intelligence score and a hive mind. Sources: the spell
  (https://www.d20srd.org/srd/spells/dominateMonster.htm) says only that it is not restricted by
  type; the immunities are type and subtype traits
  (https://www.d20srd.org/srd/typesSubtypes.htm), so they hold for intelligent members too
  (treant, inevitables, bodak). Bat and rat swarms are animals, but the swarm trait decides.
- **Where they differ**: today's list includes the 33 vermin (all untemplated; fiendish and
  celestial vermin are magical beasts with Intelligence 3, and stay) and the bat and rat swarms
  (no hive mind). The hellwasp swarm has a hive mind and stays. The stricter rule leaves 1,553
  creatures; every CR from 1 to 16 keeps at least 51 members (CR 15; the Phase 5 table has the exact counts) (CR 1: 76 → 70; CR 2: 107 → 100).
- **Data for the stricter rule**: the types are in `CreatureGroups`; the swarm exception is not
  modelled anywhere, so it would be two named exclusions in the test or a new collection.
- **Decision** (maintainer, 2026-12-08): the strict 3.5 rule. `NoMissingCreaturesFromDominatedCreatureGroup`
  computes it: all creatures, less the groups, the Construct, Ooze, Plant, Undead, and Vermin types,
  and every swarm (a key containing "swarm") except the hellwasp swarm, the one with a hive mind.
  The `Dominated creature` collection lost the 35 others and has 1,553 members; the stored-list test
  `DominatedCreatureSubgroup` went, as the computed test covers it. Phase 5 (T045) filters these by
  `CreatureData`'s CR. Once EncounterGen reads creatures from CreatureGen, the rule becomes "not
  immune to mind-affecting effects", read from the creature.

## R13. Filter to what is valid instead of rerolling (level modifier decided; the rest open)

The maintainer wants EncounterGen, like the lower libraries, to narrow choices to what is valid
before generating, not generate and retry. Three loops retry today: `EncounterGenerator` rerolls the
level modifier until encounters exist at the modified level, and rerolls the whole encounter until
its actual level is valid and a creature matches the type filter; the stress tests draw
specifications until one is valid.

- **What the tables say** (a scratchpad script over today's tables, 2,837 encounters, and a
  throwaway test through the validator, 2026-12-08):
  - Unfiltered, every environment, temperature, time of day, and aquatic and underground choice
    has encounters at levels 1–29; only level 30 has none (no encounter averages level 30). That is
    all 216 invalid unfiltered specifications of 6,480.
  - Every valid unfiltered specification has at least one valid type filter (Undead is valid in all
    of them); the other types are invalid in 1,100 (Humanoid) to 6,088 (Fey) of the 6,264.
  - The level modifier (−5 to +5) lands on an invalid level in 4.5% of draws unfiltered (3.9% fall
    outside 1–30 near the ends of the range, 0.6% land on 30) and 11.3% filtered (4.0% outside
    1–30, 7.2% on a level with no encounter of the type).
  - No encounter can roll zero creatures (69 have a creature that can roll 0, never all of them).
  - Five encounters are in a creature type's encounter group but can roll none of that type:
    *Ravid (with Animated Objects)* for Construct (every animated object roll can be 0), and the
    four *Hags (Covey with … Giants)* for Giant (the ogres' `1d10-2` and the giants' `2d3-2` can
    both be 0). Every other filtered encounter always has a creature of the type.
  - With every roll at its maximum, the highest actual level of any encounter is 29 (counting a
    character's level as its CR; metarace adjustments are not counted), so a valid level 1–30 is
    not at risk today, with one level of headroom.
  - The validator costs about 0.12 ms a call.
- **Proposal, generator**:
  1. Level modifier: check the 11 modifiers for encounters at `Level + m` (about 1.3 ms), keep the
     valid ones, and pick by the table's weights. Drawing until valid picks from exactly that
     conditional distribution, so the odds don't change. The percentile selector can't pick among a
     subset, so `EncounterLevelModifiers` becomes a collection with each modifier repeated by its
     percentile width (2, 6, 7, 8, 9, 50, 4, 4, 4, 3, 3), filtered and passed to
     `ICollectionSelector.SelectRandomFrom`. (Alternative: a filtered percentile pick in
     DnDGen.Infrastructure.)
  2. Type filters, the maintainer's suggestion: when the caller asks for creature types,
     `CreatureGenerator` rolls the encounter as usual, and only if no creature of those types rolled
     any does it set one of them (picked at random) to 1. `ICreatureTypeFilter.Matches(creatures,
     types)` gives the candidates. Today this can only touch the five encounters above, and only on
     the rolls that would have been rerolled. (Rejected: every creature of the type rolls at least
     1, which would also change encounters that already have one; dropping the five from the type
     groups, which loses them under a filter.)
  3. Actual level: a tables test asserts every encounter's highest possible actual level is at most
     30 (with characters' real CRs from `CharacterData` after Phase 3b), and the check goes.
  4. "No creatures": a tables test asserts every encounter always rolls at least one creature.
  With those, `Generate` is straight-line: one modifier pick, one encounter pick, one creature roll.
- **Proposal, stress tests**: no enumeration. A tables test asserts every unfiltered specification
  at levels 1–29 is valid, so the stress tests draw environment, temperature, time of day, aquatic,
  underground, and a level 1–29 freely, with no check. With a filter, they check the 15 types for
  that specification (about 2 ms) and pick among the valid ones, which always include Undead.
- **The selector's return**: nothing uses the list `SelectPossibleEncountersFrom` returns; the
  validator only asks `.Any()`. It should return `bool` (say `EncounterExists`), which also lets it
  stop at the first valid encounter. The modifier pick (1) asks the same question per level, and
  `SelectRandomEncounterFrom` keeps its own list.
- **Decision, level modifier** (maintainer, 2026-12-08): neither the filtered pick (1) nor
  rerolling. The modifier is drawn once and the modified level is clamped to
  `EncounterGenerator.MinimumAverageLevel` (1) and `MaximumAverageLevel` (29), the lowest and
  highest levels any encounter averages; a tables test fails if the tables change either end (a
  level-0 encounter, or epic levels). If the clamped level still has no encounters (only with type
  filters), the encounter uses the target level, as if the modifier were 0: `Generate` has already
  checked the target level, so the fallback always works and the loop goes. The distribution
  changes slightly: draws that used to be redrawn now land on the nearest end or the target level.
  `ICreatureTypeFilter` keeps both forms, `Matches` for one creature (`bool`) and `Filter` for a
  collection (the creatures that match), for callers to use whichever they need. `Filter` reuses
  `Matches` rather than building its own set: the generator filters a handful of creatures, and the
  tables tests that filter every creature take no measurably longer. It returns a list, not a
  `yield` sequence: its callers enumerate it once, so laziness would save little and would repeat
  the lookups for any caller that enumerated it twice.
- **Decision, stress tests** (maintainer, 2026-12-08): the stress tests draw a level from 1–29 and
  assert the unfiltered specification is valid (no redraw). With a filter, they check the 15 types
  for that specification and pick among the valid ones.
- **Decision, the rest** (2–4, the selector's return): open; tasks T056a and T056b in Phase 6.
  Until 2 and 3 land, `Generate` still regenerates the whole encounter when its rolled level is
  outside 1–30 or no creature matches the filter.
