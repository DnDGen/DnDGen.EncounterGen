# Feature Specification: Read Tables Through Infrastructure's Data and Type-and-Amount Selectors, With Creature Data in a Table

**Feature Branch**: `dotnet-10` (released with the .NET 10 work as 7.0.0, PR
[DnDGen/DnDGen.EncounterGen#100](https://github.com/DnDGen/DnDGen.EncounterGen/pull/100))

**Created**: 2026-12-07

**Status**: Draft, clarified 2026-12-07

**Input**: "Update Infrastructure: use the new TypeAndAmount selectors and Data selectors"
([#81](https://github.com/DnDGen/DnDGen.EncounterGen/issues/81)), and "Have Creature Data in table,
not constants" ([#75](https://github.com/DnDGen/DnDGen.EncounterGen/issues/75)).

DnDGen.Infrastructure 8 reads structured table rows for its consumers. A `DataSelection<T>`
subclass maps one `@`-separated entry to a typed object, and `ICollectionDataSelector<T>` returns
those objects. `TypeAndAmountDataSelection` (`Type@Roll`, with the amount rolled into
`Amount`/`AmountAsDouble` on every read) is returned by `ICollectionTypeAndAmountSelector`.
TreasureGen, CreatureGen, and CharacterGen (17.0.0, spec 001) have all moved to them and deleted
their hand-rolled selectors and `*Selection` classes. EncounterGen already references
Infrastructure 8.0.1 on `dotnet-10`, but still parses rows by hand. Doing the same as the other
three is I.1 (emulate what exists across DnDGen) and III.1.b (replace outdated patterns with the
agreed ones).

EncounterGen also encodes each creature's data in its *name*. A creature is a string such as
`Character(Doctor)[3]@Adept@` or `Aboleth$Mage$`, and `EncounterFormatter` takes it apart by
delimiter: `(description)`, `$sub-creature$`, `[challenge rating or level roll]`, `{base race}`,
`#metarace#`, `@class&class@`. That string is the key of every creature table (challenge ratings,
treasure rates, treasure groups, creature groups), and the public `CreatureDataConstants` holds
1,800 of them. #75 moves that data into a table, as was already done for encounter descriptions
(`EncounterConstants`), and drops the sub-creature encoding.

## Clarifications

### Session 2026-12-07

- Q1: Sub-creatures? → A: `Creature.SubCreature` is removed. Variants become the creature's
  `Description`. `Mephit[3]` and `Dominated creature[1]`–`[16]` become the first group creatures
  (`IsGroup`), added now rather than later. Breaking, and already within 7.0.0.
- Q2: What the creature data row holds? → A: The challenge rating and treasure rates (coin, goods,
  items) fold into the `CreatureData` row, as CharacterGen folded feat requirements into its feat
  rows. `AverageChallengeRatings` (creature → CR) and `TreasureRates` are deleted. A group's
  random pick at a challenge rating must still be possible.
- Q3: `CreatureDataConstants`? → A: Kept, with plain-name values (renamed `EncounterCreatureConstants` in the Phase 3b review: its values are no longer the data) that are the `CreatureData` keys,
  as `EncounterConstants` keys `EncounterCreatures`. `CreatureDataConstants.Types` is unchanged.
- Q4: Character classes? → A: One `|`-joined section (`Druid|Ranger`), empty for any class.
- Q: How does a group creature show in the public model? → A: The member is the creature, with
  the group in its `Description` (`Ogre` / `Dominated`). A mephit is `Mephit` / `Air`, like any
  other variant. No new public member.

### Background to the questions

- **Sub-creatures (Q1)**: Of the 1,706 creatures in `EncounterCreatures`, 332 use
  `$sub-creature$`. Almost all are a variant (`Black dragon$Adult$`, `Animated object$Large$`,
  `Aboleth$Mage$`). The exceptions are the `Requires Sub-creature` group (`Mephit[3]` and
  `Dominated creature[1]`–`[16]`), which picks a random creature at a set challenge rating, and
  `Use Sub-creature for Treasure`, which takes the dominated creature's treasure.
- **Creature data (Q2)**: #75 lists the name and `IsCharacter`, with a separate character data
  table (base race, metarace, class, level). The creature string also carries the description and
  the challenge rating, and is the key of the treasure rates and set treasure.
- **Constants (Q3)**: `CreatureDataConstants` is public, with about 1,800 encoded strings.
- **Classes (Q4)**: `@Druid&Ranger@` picks one class at random. Some characters have no class
  (`Character(Adventurer)[1]`) and get any class.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Consumers generate the same encounters (Priority: P1)

As a consumer, I expect encounters to be generated as before: the same encounters for the same
specifications, with the same creatures, quantities, challenge ratings, encounter levels,
characters, and treasure. The only differences are those agreed in Clarifications: `Creature`
loses `SubCreature` (variants are in `Description`, group creatures are their random members), and
`CreatureDataConstants` values are plain names. 7.0.0 already allows both as a MAJOR version.

**Why this priority**: Apart from the agreed model changes, the change is internal. Any other
difference a consumer can see is a defect.

**Independent Test**: The integration and stress tests pass, changed only where an agreed model
change requires it. Every value the code read before the change is still asserted by a tables
test, read through the new selection types.

**Acceptance Scenarios**:

1. **Given** any valid encounter specifications, **When** an encounter is generated, **Then** it
   satisfies every assertion the integration and stress tests make today.
2. **Given** any table this change rewrites, **When** its tables test runs, **Then** every name
   still maps to the same values (creatures and quantities, challenge ratings, treasure rates,
   character base race, metarace, class, and level).

---

### User Story 2 - A maintainer reads every structured row one way (Priority: P1)

As the maintainer, I expect EncounterGen to read structured rows the way TreasureGen, CreatureGen,
and CharacterGen do. Each row shape is an internal `XDataSelection` in `Selectors/Selections`,
read through `ICollectionDataSelector<T>`. A name-to-roll row is a `TypeAndAmountDataSelection`,
read through `ICollectionTypeAndAmountSelector`.

**Why this priority**: This is what #81 asks for, and it lets a change to one DnDGen library be
repeated in the others.

**Independent Test**: No hand-rolled selection, index lookup into raw entries, `/`-split string, or
delimiter-parsed creature name remains. Each new selection type has unit tests for its defaults,
section count, and `Map` in both directions.

**Acceptance Scenarios**:

1. **Given** the source, **When** it is searched, **Then** `ITreasureRatesSelector`,
   `TreasureRatesSelector`, `TreasureRatesSelection`, `TreasureConstants`' indices, and
   `EncounterFormatter`'s creature parsing are gone.
2. **Given** a new `XDataSelection`, **When** the kernel is loaded, **Then**
   `ICollectionDataSelector<XDataSelection>` resolves, bound with `Kernel.BindDataSelection<X>()`.

---

### User Story 3 - Creature data lives in a table (Priority: P1)

As the maintainer, I expect each creature's data to be a row in a `CreatureData` table, and each
character's in a `CharacterData` table, rather than encoded in its name (#75). This prepares for
group creatures (`IsGroup`) and CreatureGen base creatures and templates, which are not part of
this change.

**Independent Test**: Every creature in `EncounterCreatures` has a `CreatureData` row, every
creature with `IsCharacter` has a `CharacterData` row, and the tables tests assert each row.

---

### User Story 4 - Each step lands green (Priority: P2)

As the maintainer, I expect the work split by model, so each part can be reviewed and reverted on
its own. Coverage must not drop at any step (II.2.c (EncounterGen)).

**Independent Test**: After each model's commit, the full test suite passes and merged coverage is
at least the baseline.

---

### Edge Cases

- **Rolled quantities**: `EncounterCreatures` amounts are rolls (`1d3+1`) and fixed numbers (`1`).
  As `Creature@Roll`, `ICollectionTypeAndAmountSelector` rolls them on every read, which matches
  today's `dice.Roll(amount)` per generation. A quantity of 0 or less still drops the creature
  (`1d2-1`).
- **Level rolls**: A character's `[level]` is a roll today (`Character(Leader)[1d3+3]{Gnoll}` is
  rolled in `GetCharacterLevel`). The level section stays a roll and is rolled with
  `Dice`.
- **Fractional challenge ratings**: `1/2`, `1/3`, and so on stay strings, converted by
  `ChallengeRatingSelector` as today.
- **The reverse challenge-rating lookup**: `AverageChallengeRatings` is read both by creature
  (creature → CR) and by CR (CR → creatures, 37 collections) for random sub-creatures. Whatever Q1
  and Q2 decide, the random-creature-at-a-CR lookup must still be possible.
- **A description and a variant together**: Elementals carry both (`Elemental(Air)$Elder$`). With
  `SubCreature` gone, `Creature` has one `Description` for both, so the plan must say how they
  combine (for example, a name of `Air elemental` with a description of `Elder`).
- **Empty sections**: Rows with no description, no metarace, or no class have empty sections, and
  still have exactly `SectionCount` sections, or `DataHelper` throws.
- **Separators**: No table contains `@` as data today except inside the creature-name encoding,
  which this change removes. Nested lists use `|`, as in CharacterGen.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Each multi-field row MUST be read through an internal `DataSelection<T>` subclass in
  `DnDGen.EncounterGen/Selectors/Selections`, with a defaulting constructor, static `Map`
  overloads, and section positions in `DataIndexConstants`, as in CharacterGen, TreasureGen, and
  CreatureGen.
- **FR-002**: `EncounterCreatures` MUST be read through `ICollectionTypeAndAmountSelector`, and
  `EncounterFormatter`'s `/` creature-and-amount parsing MUST be removed.
- **FR-003**: Treasure rates MUST be read through `ICollectionDataSelector<T>`, and
  `ITreasureRatesSelector`, `TreasureRatesSelector`, and `TreasureRatesSelection` MUST be removed.
- **FR-004**: Creature data MUST be read from a `CreatureData` table, and character data from a
  `CharacterData` table (#75). `EncounterFormatter`'s creature-name parsing MUST be removed.
- **FR-005**: Every rewritten table MUST hold the same values as before, as its tables test
  asserts. Tables tests MUST build expected entries with `DataHelper.Parse(new XDataSelection{...})`.
- **FR-006**: Each new selection type MUST be bound in `SelectorsModule` with `BindDataSelection`,
  and the IoC tests MUST assert that it resolves.
- **FR-007**: The change MUST be part of PR #100, with one commit per model, and work MUST pause
  after each commit for the maintainer's review.
- **FR-008**: The change MUST be released in 7.0.0, and `<PackageReleaseNotes>` MUST cover it.
  The README MUST document any public type or member this change adds, changes, or removes.

### Key Entities: the hand-rolled models and their blast radius

Counts are from `DnDGen.EncounterGen.csproj` and the test projects on `dotnet-10`.

| # | Model today | Replacement | Tables | Source touched | Tests touched |
|---|---|---|---|---|---|
| 1 | `TreasureRatesSelection` (3 indexed `<entry>`s, `TreasureConstants` indices) via `ITreasureRatesSelector` | folded into `CreatureDataSelection` (Q2) | `TreasureRates` | `EncounterTreasureGenerator`, `SelectorsModule`, `TreasureConstants` | `TreasureRatesTests`, `TreasureConstantsTests`, `TreasureRatesSelectorTests`, `EncounterTreasureGeneratorTests` |
| 2 | `creature/amount` strings, split by `EncounterFormatter.SelectCreaturesAndAmountsFrom` | `TypeAndAmountDataSelection` (`Creature@Roll`) via `ICollectionTypeAndAmountSelector` | `EncounterCreatures` | `CreatureGenerator`, `EncounterFormatter` | `EncounterCreaturesTests`, `EncounterFormatterTests`, `CreatureGeneratorTests` |
| 3 | Creature names parsed by delimiter (`EncounterFormatter`), keys of every creature table; public `CreatureDataConstants` | `CreatureDataSelection` and `CharacterDataSelection` via `ICollectionDataSelector<T>` (#75) | new `CreatureData`, `CharacterData`; `AverageChallengeRatings` and `TreasureRates` deleted (Q2); re-keyed `TreasureGroups`, `CreatureGroups`, `EncounterCreatures` | `CreatureGenerator`, `EncounterCharacterGenerator`, `EncounterTreasureGenerator`, `EncounterLevelSelector`, `ChallengeRatingSelector`, `EncounterFormatter`, `Creature` (`SubCreature` removed, Q1), `CreatureDataConstants` (plain-name values, Q3) | nearly every tables test, the generator and selector unit tests, integration and stress tests where they read creature names |

Not in scope: plain collections (`EncounterGroups`, `AverageEncounterLevels`, the type and
environment groups of `CreatureGroups`), the `EncounterLevelModifiers` percentile table,
`ItemSelector`'s set-item templates in `TreasureGroups` (their own format, not delimiter-parsed
creature data), and `IsGroup` and CreatureGen templates, which #75 names as future work.

### Removals (II.2.c)

II.2.c lets something that can never run be removed only after showing why it can't run, what it
was originally there for, and that removing it changes nothing a consumer can observe, with the
maintainer's agreement. Traced through git history on 2026-12-08. Both are internal: the tables are
undocumented embedded resources, and `IEncounterCollectionSelector` is `internal`, so neither
removal is visible to a consumer.

| Removed | Why it can't run | Originally for | Maintainer |
|---|---|---|---|
| `Tables/EncounterDifficulty.xml` and its `<EmbeddedResource>` | No `TableNameConstants` value names it, and no production code has ever read it: it was added in `bb97c32` (2016-09-29, "Feature #21 - Remove amount modifiers") alongside `EncounterGenerator.GetDifficulty`, which computed the difficulty bands in code from the start (today `Encounter.GetDifficulty`). | Its only reader was `EmbeddedResourceStreamLoaderTests`, which used it as a fixture for loading an embedded table. That test went with the stream loader in `6146494` (2017-09-20, "Efficiency"), when loading moved to the shared Core package. The table also covers only differences of -7 to 6, where the code covers every difference. | Agreed 2026-12-08 |
| `EncounterCollectionSelector`'s commented-out `SelectAllWeightedEncountersFrom`, and its commented-out declaration in `IEncounterCollectionSelector` | Commented out in `06fe9da` (2024-07-06, "Bug/explicit assembly (#74)"). It also can't compile any more: it calls `ICollectionSelector.CreateWeighted`, which Infrastructure no longer has. | Returning the whole weighted encounter list. Before #74 its only callers were tests; `SelectRandomEncounterFrom` built the weighted list itself. #74 switched that to Infrastructure's `SelectRandomFrom(common, uncommon, rare)`, which weights internally, so the method had no use left. | Agreed 2026-12-08 |

## Success Criteria *(mandatory)*

- **SC-001**: No hand-rolled row parsing remains: no index into raw entries, no `/`-split
  creature-and-amount string, and no delimiter-parsed creature name.
- **SC-002**: Every integration and stress test passes, changed only where an agreed public-model
  change requires it (User Story 1).
- **SC-003**: Every value the code read before the change is still asserted by a tables test
  afterwards. The only values dropped are those listed under Removals once agreed.
- **SC-004**: Merged line and branch coverage of `DnDGen.EncounterGen.dll` is at least its value
  before the change (II.2.c (EncounterGen)).

## Assumptions

- Infrastructure 8.0.1 (on `dotnet-10`) has everything this change needs.
- This builds on the `dotnet-10` work already on the branch (`6f283ad`, `d3f59fb`): net10.0,
  GitHub Actions, the icon, and `CodeCoverage.runsettings`.
- The SC-004 baseline is measured with `CodeCoverage.runsettings`, before the first model's commit.
- 7.0.0 is already MAJOR (`EncounterGenModuleLoader.LoadModules` is now static), so public-model
  changes agreed in Q1 and Q3 cost no further version.
