---

description: "Task list for moving EncounterGen to Infrastructure's data and type-and-amount selectors, with creature data in a table"
---

# Tasks: Infrastructure Selections and Creature Data Table

**Input**: [plan.md](plan.md), [spec.md](spec.md), [data-model.md](data-model.md),
[research.md](research.md), [quickstart.md](quickstart.md),
[contracts/public-api.md](contracts/public-api.md)

**Tests**: Required. The DnDGen constitution's II makes tests the spec: in each phase, change the
tests first, see them fail for the expected reason, then change tables and code.

**Organisation**: One phase per commit (plan, **Commits**; spec FR-007). Each phase ends with a
**Commit and stop** task: the maintainer reviews the commit before the next phase starts. Story
labels map to the spec:
- **US1**: consumers see no change beyond the agreed public-model changes.
- **US2**: every structured row is read one way (#81).
- **US3**: creature data lives in a table (#75).
- **US4**: each step lands green, with coverage held (II.2.c (EncounterGen)).

**Conventions for every phase**:
- Selections follow CharacterGen's `SkillDataSelection`
  (`DnDGen.CharacterGen/Selectors/Selections/SkillDataSelection.cs`): an internal class deriving
  from `DataSelection<T>`, a constructor defaulting strings to `""` and lists to `[]`, two
  `public static Map` overloads, `SectionCount`, and indices from
  `DnDGen.EncounterGen/Tables/DataIndexConstants.cs`.
- Selection tests follow CharacterGen's `SkillDataSelectionTests`: initialized defaults,
  `SectionCountIsN`, and `Map` both ways, including empty optional sections.
- Tables tests build expected entries with `DataHelper.Parse(new XDataSelection { ... })` and
  compare whole collections (II.3.a).
- Table rewrites are done by a throwaway script in the session scratchpad, never committed. The
  script reads the *old* tables, so each converted value comes from what the code read before.
  Indentation is preserved, and the tables tests are the proof (research R9).
- Doubles are written and parsed with `CultureInfo.InvariantCulture`.
- "Verify" means [quickstart.md](quickstart.md): build, all five test tiers (stress in the default
  short configuration), and merged coverage. Record each commit's line and branch rates in
  **Coverage log** at the bottom of this file. Neither may fall below the previous row's; if one
  does, find the uncovered lines and add cases before committing.

## Phase 1: Setup: coverage and stress baseline (commit 1)

- [X] T001 Run all five tiers with `--collect "Code Coverage" --settings CodeCoverage.runsettings`
  and confirm each report covers only `DnDGen.EncounterGen.dll` (`CodeCoverage.runsettings` is
  already committed in `d3f59fb`)
- [X] T002 Merge the five reports with `dotnet-coverage merge -f cobertura` and record the baseline
  line and branch rates as the first row of **Coverage log**
- [X] T003 Compare the per-tier reports: list, under **Random-only lines** below, every line and
  branch of `DnDGen.EncounterGen.dll` reached only by the integration or stress tiers. These make
  merged coverage vary between runs, as CharacterGen's Phase 2b found
- [X] T004 Run the stress tests ten times on the default (Debug) configuration, without coverage,
  with `--logger "console;verbosity=detailed"`, and record each test's median "Iterations Per
  Second" under **Stress log** as the "before" column (CharacterGen's T076 method)
- [X] T005 [US4] Commit and stop: "Record the coverage and stress baseline". Wait for the
  maintainer's review. If T003 found random-only lines, the maintainer decides whether a
  deterministic-coverage phase (unit cases for those lines) comes before Phase 3

## Phase 1b: Deterministic coverage of the specifications guard (commit 1b)

- [X] T005a [US4] In `DnDGen.EncounterGen.Tests.Unit/Generators/EncounterVerifierTests.cs`, make
  `ValidEncounterDoesNotExistAtLevelIfLevelInvalid` set `specifications.Level` (levels 0, -1, -2,
  31, 32, 100) and add cases for valid levels at the limits (1, 2, 29, 30), and for a null or empty
  environment, temperature, or time of day, and null creature-type filters. Mutation check:
  removing the guard fails all 13 invalid cases; restoring it passes all 72
- [X] T005b [US4] Verify: all tiers pass, no random-only lines remain, and the union coverage is
  unchanged (the guard was already covered by the random tiers)
- [X] T005c Commit and stop: "Cover the invalid-specifications guard deterministically"

## Phase 2: Foundational: removals (commit 2, only with the maintainer's agreement)

- [X] T006 Trace `DnDGen.EncounterGen/Tables/EncounterDifficulty.xml` through git history (start
  from research R10: `eba9caf`, `6146494`, and the old `EncounterGen.Domain` paths) and record why
  it can't be read, what it was for, and that no consumer can observe it, as a row of a new
  **Removals** table in [spec.md](spec.md)
- [X] T007 Trace the commented-out `SelectAllWeightedEncountersFrom` in
  `DnDGen.EncounterGen/Selectors/Collections/EncounterCollectionSelector.cs` the same way, and add
  its row
- [X] T008 Ask the maintainer to agree to each row. Record the date in the row's **Maintainer**
  column. Skip T009–T010 for any row not agreed
- [X] T009 Remove `EncounterDifficulty.xml` and its `<EmbeddedResource>` in
  `DnDGen.EncounterGen/DnDGen.EncounterGen.csproj`, and the commented-out method
- [X] T010 [US4] Verify. Coverage must be unchanged (nothing removed was compiled or read)
- [X] T011 Commit and stop: "Remove the unread difficulty table and commented-out code". Wait for
  the maintainer's review

## Phase 3a: User Stories 3 and 2: creature data (commit 3a)

**Goal**: Each creature's name, description, challenge rating, `IsCharacter`, and treasure rates
come from a `CreatureData` row (FR-003, FR-004; research R4, R6, R7). Keys are still today's
encoded strings: characters still parse theirs for base race, metarace, classes, and level (Phase
3b), and groups still pick a random sub-creature (Phase 5).

**Independent test**: `CreatureDataTests` asserts a row for every creature; the unit tests mock
`ICollectionDataSelector<CreatureDataSelection>`; `AverageChallengeRatings`' creature rows and
`TreasureRates` are gone.

- [X] T012 [US3] Write `DnDGen.EncounterGen.Tests.Unit/Selectors/Selections/CreatureDataSelectionTests.cs`:
  defaults, `SectionCountIs8`, and `Map` both ways, including an empty `Description`, fractional
  `ChallengeRating` (`1/2`), and fractional rates (`0.5`) parsed without a culture, as CreatureGen does (I.1)
- [X] T013 [US3] Add `DnDGen.EncounterGen/Tables/DataIndexConstants.cs` with the `CreatureData`
  positions from [data-model.md](data-model.md): `Name` 0, `Description` 1, `ChallengeRating` 2,
  `IsCharacter` 3, `IsGroup` 4, `CoinRate` 5, `GoodsRate` 6, `ItemsRate` 7; and add
  `DnDGen.EncounterGen/Selectors/Selections/CreatureDataSelection.cs` (8 sections; `IsCharacter`
  and `IsGroup` bool; rates double)
- [X] T014 [US2] Add an IoC case to `DnDGen.EncounterGen.Tests.Integration.IoC/Modules/SelectorModuleTests.cs`
  that `ICollectionDataSelector<CreatureDataSelection>` resolves; see it fail; bind it with
  `Kernel.BindDataSelection<CreatureDataSelection>()` in `DnDGen.EncounterGen/IoC/Modules/SelectorsModule.cs`
- [X] T015 [US3] Add `CreatureData` to `DnDGen.EncounterGen/Tables/TableNameConstants.cs` and its
  case in `DnDGen.EncounterGen.Tests.Unit/Tables/TableNameConstantsTests.cs`
- [X] T016 [US3] Write `DnDGen.EncounterGen.Tests.Integration.Tables/Creatures/CreatureDataTests.cs`:
  one case per creature constant (a `TestCaseSource` over `CreatureDataConstants`, excluding
  `Types`), asserting its whole `CreatureData` entry; plus cases that the table's keys equal the
  constants exactly and that no row has both `IsCharacter` and `IsGroup`. The expected `Name` and
  `Description` are what `CleanCreature` produces today with the sub-creature joined to the
  description by `, ` (research R4); expected CR and rates are the old `AverageChallengeRatings`
  and `TreasureRates` values. Group rows (`Mephit[3]`, `Dominated creature[N]`) have `IsGroup`
  `False` until Phase 5; see the tests fail
  - Done as one `[TestCase]` per table creature (1,721, named by their constants) rather than a
    `TestCaseSource`: 150 constants are parts of keys (`Aasimar`, `Character`), not creatures.
    `EntriesAreComplete` checks the keys equal the creatures in encounters plus the group members.
    The character CR, noncombatant, and treasure checks move here from the deleted tests.
    `Skeleton$Red dragon$Young adult$$` nests a sub-creature; it flattens to `Skeleton` /
    `Red dragon, Young adult`
  - Review: the 17 group rows have `IsGroup` `True` already (not `False` until Phase 5), so the
    table says what they are and `NoCreatureIsBothACharacterAndAGroup` checks something. Nothing
    reads `IsGroup` until Phase 5
- [X] T017 [US3] Generate `DnDGen.EncounterGen/Tables/Creatures/CreatureData.xml` with the script
  from the old tables, keyed by today's encoded strings, and add it as an `<EmbeddedResource>` in
  `DnDGen.EncounterGen/DnDGen.EncounterGen.csproj`
- [X] T018 [US3] Change the unit tests first: `CreatureGeneratorTests`, `EncounterTreasureGeneratorTests`,
  `EncounterLevelSelectorTests`, `EncounterCharacterGeneratorTests` (for `IsCharacter` only), and
  `ChallengeRatingSelectorTests` under `DnDGen.EncounterGen.Tests.Unit` mock
  `ICollectionDataSelector<CreatureDataSelection>` by key instead of `ITreasureRatesSelector`,
  `SelectAverageForCreature`, and the `Character` name check; see them fail
- [X] T019 [US3] `DnDGen.EncounterGen/Generators/CreatureGenerator.cs`: `GenerateFor` keeps
  `Creature.Name` as the key and sets `EncounterCreature.ChallengeRating` from `CreatureData`;
  `CleanCreatures` sets `Name` and `Description` from the key's row (research R7). `SubCreature` is
  still filled for group creatures only; a variant is now in `Description`
  - No group member is itself a group, and no group key has a set sub-creature, so the nested
    random sub-creature branch and the "set sub-creature wins" check go, with their unit tests
- [X] T020 [US3] `DnDGen.EncounterGen/Generators/EncounterTreasureGenerator.cs` reads the rates from
  `CreatureData` (copying them before the goods and items loops decrement them);
  `EncounterCharacterGenerator` and `DnDGen.EncounterGen/Selectors/EncounterLevelSelector.cs` read
  `IsCharacter` from `CreatureData` (still following `SubCreature` for groups until Phase 5);
  `DnDGen.EncounterGen/Selectors/ChallengeRatingSelector.cs` drops `SelectAverageForCreature`
  - `ChallengeRatingSelector` then has no use for its collection selector, so it goes.
    `AverageEncounterLevelsTests` stands a non-character creature in for each creature, as its GUID
    did, because the level selector now looks every name up
  - Review: Infrastructure parses a fresh selection on every read (only the table strings are
    cached), so the rates' copies guard nothing shared; the unit test for it was dropped
- [X] T021 [US3] Delete `TreasureRates.xml` and its `<EmbeddedResource>`, `ITreasureRatesSelector`,
  `TreasureRatesSelector`, `TreasureRatesSelection`, `Selectors/TreasureConstants.cs`, the
  `TreasureRates` table name, and their tests (`TreasureRatesTests`, `TreasureRatesSelectorTests`,
  `TreasureRatesSelectionTests`, `TreasureConstantsTests`). Delete the creature collections of
  `AverageChallengeRatings.xml` and their cases in `AverageChallengeRatingsTests`, keeping the 37
  challenge-rating collections the random sub-creature still reads until Phase 5. T016 already
  asserts every value removed
- [X] T022 [US1] Run the integration and stress tiers. They must pass, changed only where they read
  a variant's `SubCreature` (now `Description`)
  - All five tiers pass, Debug and Release; no integration or stress test read a variant's
    `SubCreature`, so none changed
- [X] T023 [US4] Verify, and record the coverage row
- [X] T024 [US3] Commit and stop: "Read creature data from a table". Wait for the maintainer's
  review

## Phase 3a review: internal creature key (commit 3a review)

**Goal**: `Creature.Name` stops doubling as the table key (research R7, revised), and the
verifier's key-reading checks leave the public contract.

- [X] T024a Add `BUG_Generate_ReturnsEncounterTheVerifierAccepts` to
  `DnDGen.EncounterGen.Tests.Integration/Generators/EncounterGeneratorTests.cs`; see it throw
  ("Character is not a valid collection in the table CreatureData")
- [X] T024b Add `internal string Key` to `Creature`, compared by `AreEqual`; unit tests first
- [X] T024c `CreatureGenerator` sets `Key`, `Name`, and `Description` when generating, for
  creatures and group members; `CleanCreatures` and its call in `EncounterGenerator` go. The
  character, treasure, and level readers and the verifier read `Key`; their unit tests set `Key`
  and leave `Name` empty, so a reader of `Name` fails
- [X] T024d Move `EncounterIsValid` (both overloads) and `CreatureIsValid` to the internal
  `IEncounterValidator : IEncounterVerifier`, bound in `GeneratorsModule`; a unit test pins the
  public interface's members
- [X] T024e Run all tiers, record coverage, commit
- [X] T024f Delete the `GetValid…` cascade and the parameter-list `ValidEncounterExists` overload,
  leaving `ValidEncounterExists(EncounterSpecifications)` the only public member. The stress tests
  (no `InternalsVisibleTo`) draw random specifications until it accepts one. The reflection test of
  the public members and `BUG_Generate_ReturnsEncounterTheVerifierAccepts` go: "consumer method" is
  subjective, and no caller can re-check a generated encounter now
- [X] T024g `NoMissingCreaturesFromDominatedCreatureGroup` computes the strict 3.5 dominate rule
  (research R12); the 33 vermin and the bat and rat swarms leave `Dominated creature`, and the
  stored-list test `DominatedCreatureSubgroup` goes
- [X] T024h The tables tests read collections directly; `ExplodeCollection(s)` goes (no collection
  holds another)
- [X] T024i Rename by intent (research R7, Naming): the public `IEncounterValidator` (was
  `IEncounterVerifier`) keeps `ValidEncounterExists(EncounterSpecifications)`; the internal
  `ICreatureTypeFilter.Matches` replaces `CreatureIsValid` and `EncounterIsValid(creatures)`; the
  generated-encounter check (valid level, a matching creature) moves into `EncounterGenerator`
- [X] T024j Delete the `IEncounterCollectionSelector.SelectPossible…` methods and the wildcard
  branches of `SelectPossibleEncountersFrom`, unreachable since T024f, with their unit tests
- [X] T024k No method call nested in another's arguments or hidden in a LINQ lambda (loops in
  `CreatureTypeFilter` and the generator's reroll condition); the encounter selector no longer sets
  the caller's `TimeOfDay` to night underground, and the night tests assert it is unchanged
- [X] T024l `ICreatureTypeFilter.Matches(creatures, creatureTypes)` returns the creatures of those
  types, so callers don't loop; the one-creature form had no caller left and goes. The no-change
  tests also assert the time of day is not night
- [X] T024m `ICreatureTypeFilter` has both forms again, one creature (`bool`) and a collection;
  callers use whichever they need
- [X] T024n The level modifier is drawn once, clamped to the generator's `MinimumAverageLevel` (1)
  and `MaximumAverageLevel` (29), which a tables test checks against the average encounter levels,
  and falls back to the target level when the modified level has no encounters (research R13);
  the redraw loop goes
- [X] T024o The collection form of the type filter is `Filter`, built on `Matches`; the clamp test
  covers every target level 1, 2, 5, 6, 10, 24, 25, 29 with every modifier −5, −1, 0, 1, 5, and the
  fallback test has its counterpart (the modified level is used when it has encounters)
- [X] T024p The stress tests draw a level from 1–29 with no redraw and pick among the type filters
  valid for the specification (research R13)

## Phase 3b: User Stories 3 and 2: character data and plain-name keys (commit 3b)

**Goal**: Each character's base race, metarace, classes, and level come from a `CharacterData`
row, and, with nothing parsing keys any more except the groups' challenge rating, every key
becomes its plain-name `CreatureDataConstants` value (research R3; Q3, Q4).

**Independent test**: `CharacterDataTests` asserts a row for every character; the constants tests
assert the new values; every re-keyed table's tests pass.

- [X] T025 [US3] Write `DnDGen.EncounterGen.Tests.Unit/Selectors/Selections/CharacterDataSelectionTests.cs`:
  defaults (`Classes` is `[]`), `SectionCountIs4`, and `Map` both ways with 0, 1, and 2 classes
  (`Druid|Ranger`), empty `BaseRace` and `Metarace`, and a rolled `Level` (`1d3+3`)
- [X] T026 [US3] Add the `CharacterData` positions to `DnDGen.EncounterGen/Tables/DataIndexConstants.cs`
  (`BaseRace` 0, `Metarace` 1, `Classes` 2, `Level` 3) and add
  `DnDGen.EncounterGen/Selectors/Selections/CharacterDataSelection.cs` (4 sections; `Classes`
  split and joined on `|`, empty section ↔ `[]`)
- [X] T027 [US2] Add the IoC case for `ICollectionDataSelector<CharacterDataSelection>`; see it fail;
  bind it in `SelectorsModule`. Add `CharacterData` to `TableNameConstants` and its test
- [X] T028 [US3] Write `DnDGen.EncounterGen.Tests.Integration.Tables/Creatures/CharacterDataTests.cs`:
  one case per character constant asserting its whole `CharacterData` entry (base race, metarace,
  `|`-joined classes, level roll, from today's `{}`, `##`, `@@`, and `[]`), plus cases that its
  keys are exactly the creatures with `IsCharacter`; see them fail
- [X] T029 [US3] Generate `DnDGen.EncounterGen/Tables/Creatures/CharacterData.xml` with the script,
  keyed by today's encoded strings, and add its `<EmbeddedResource>`
- [X] T030 [US3] Change `EncounterCharacterGeneratorTests` to mock `CharacterData` instead of
  `IEncounterFormatter`; see them fail. Then `DnDGen.EncounterGen/Generators/EncounterCharacterGenerator.cs`
  reads base race, metarace, classes, and level from `CharacterData`: a random class is picked from
  `Classes` when there is more than one, none is set when there are none, `AnyNPC` keeps its
  meaning, and `Level` is rolled with `Dice`
- [X] T031 [US3] Change the group sub-creature code in `CreatureGenerator` (and its tests first) to
  take the group's challenge rating from `CreatureData` instead of parsing `[CR]` from the key. Its
  member collection comes from the group's `CreatureData` name too (`Dominated creature`, `Mephit`),
  so nothing is parsed, and the "no set challenge rating" exception and its test go (every row has
  one, asserted by `CreatureDataTests`)
- [X] T032 [US3] Change `DnDGen.EncounterGen.Tests.Unit/Models/CreatureDataConstantsTests.cs` to
  expect each value to be its identifier in words (research R3: underscores and camel-case humps
  become spaces, digits split from letters), and add a case that every value outside `Types` is
  unique; see them fail. Rewrite every value outside `Types` in
  `DnDGen.EncounterGen/Models/CreatureDataConstants.cs` with the script, keeping a scratchpad map
  from each old encoded string to its new key
- [X] T033 [US3] Re-key `CreatureData.xml`, `CharacterData.xml`, `EncounterCreatures.xml`,
  `CreatureGroups.xml`, `AverageChallengeRatings.xml`'s CR collections, and
  `Treasures/TreasureGroups.xml` with the map. The tables tests (`EncounterCreaturesTests`, the
  `CreatureGroups` and `EncounterGroups` tests, `TreasureGroupsTests`, `CollectionTests`) use
  `CreatureDataConstants`, so most follow by recompiling; add a case to `EncounterCreaturesTests`
  that every creature is a `CreatureData` key
  - Done: 1,871 constants and every key in the six tables. The `Dominated creature` member list in
    `CreatureGroups` keeps its name, because `CreatureGenerator` looks it up by the group's
    `CreatureData` name (T031); its tests name it `DominatedCreatureGroup` until Phase 5 replaces
    the list. `CreatureDataTests` and `TreasureGroupsTests` find characters through
    `CharacterData` instead of parsing keys
- [X] T033a [US3] Add `Key` as the first `CreatureData` section (`DataIndexConstants` shift by one;
  `CreatureDataSelectionTests`' permutations include it); write it into every row with the script;
  `CreatureDataTests` asserts each row's `Key` is its own key (research R7)
- [X] T033b [US3] Carry selections through generation (research R7): `CreatureGenerator` returns
  internal records (selection, optional sub-creature selection, quantity); the character
  generator, treasure generator, level selector, and the generator's reroll condition read them;
  `EncounterGenerator` maps to the public models last; `Creature.Key` goes and `AreEqual` compares
  `Name` and `Description` again. Unit tests set `Key`, `Name`, and `Description` on every mocked
  selection and assert `Name` and `Description` on the public models. Done: the record is `RolledCreature`; a sub-creature is one
  level deep, so the tests of a sub-creature's own sub-creature (one in `CreatureGeneratorTests`,
  three in `EncounterTreasureGeneratorTests`) went, and the level selector takes the creatures
  and characters
- [X] T034 [US3] Remove `EncounterFormatter`'s creature-name parsing that no longer has a caller
  (`BuildCreature`, `SelectBaseRaceFrom`, `SelectCharacterClassesFrom`, `SelectMetaraceFrom`,
  `SelectChallengeRatingFrom`, `SelectDescriptionFrom`, `SelectNameFrom`, and any others now
  unused), with their tests. Done: `BuildEncounter` and the string overload of
  `SelectCreaturesAndAmountsFrom` went too; only the list overload stays, until Phase 4
- [X] T035 [US1] Run the integration and stress tiers. They must pass unchanged except where they
  name `CreatureDataConstants` values (which recompile)
- [X] T036 [US4] Verify, and record the coverage row
- [X] T037 [US3] Commit and stop: "Read character data from a table, and key creatures by plain
  names". Wait for the maintainer's review

## Phase 3b review (commit 3b review)

- [X] T037a Chain `dice.Roll(levelRoll).AsPotentialAverage()` in `CreatureDataTests`
- [X] T037b `CharacterData` lists the five NPC classes instead of `Any NPC`;
  `CharacterData_ForAnyNPC_HasAllNPCClassNamesFromCharacterGen` checks the 50 NPC characters against
  CharacterGen's `AnyNPC` randomizer; the generator's `AnyNPC` branch and its test go
- [X] T037c The character generator rolls the level without an empty check; each `CharacterData`
  case checks its level roll with RollGen's `IsValid` before checking the row; `NotSpecifyingLevelForCharacterThrowsException`
  and `GenerateWithNothingAfterEverything` (from 2017, when the set randomizers were shared fields) go
- [X] T037d Rename `CreatureDataConstants` to `EncounterCreatureConstants` (research R3)
- [X] T037e Run all tiers; commit
- [X] T037f The `CreatureGroups` `Character` collection held the 833 creatures named "Character",
  and nothing read it. It now holds every creature flagged `IsCharacter` (1,082), and its test
  derives it from `CreatureData`, so a new character missing from `CharacterData` fails
  `CharacterDataTests.EntriesAreComplete`. That test and `TreasureGroupsTests` read the group
  instead of parsing every `CharacterData` row; generation keeps reading the flag
- [X] T037g Run all tiers; commit

## Phase 4: User Story 2: encounter creatures as type and amount (commit 4)

**Goal**: `EncounterCreatures` is read through `ICollectionTypeAndAmountSelector` (FR-002). Keys are already the plain-name `CreatureData` keys from Phase 3b, which contain no `@` or `/`.

**Independent test**: `EncounterCreaturesTests` asserts every encounter's `Key@Roll` rows, and
`CreatureGeneratorTests` mocks `ICollectionTypeAndAmountSelector`.

- [X] T038 [P] [US2] Change `DnDGen.EncounterGen.Tests.Integration.Tables/Creatures/EncounterCreaturesTests.cs`
  to build each expected entry with `DataHelper.Parse(new TypeAndAmountDataSelection { Type = creature, Roll = roll })`
  and to read the table's raw entries (as CharacterGen's tables tests do); see them fail on the
  `/` entries
- [X] T039 [P] [US2] Change `DnDGen.EncounterGen.Tests.Unit/Generators/CreatureGeneratorTests.cs`
  to mock `ICollectionTypeAndAmountSelector.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, encounter)`
  returning selections with `Type`, `Roll`, and a rolled `AmountAsDouble`, and to drop the
  `IEncounterFormatter.SelectCreaturesAndAmountsFrom` and `Dice` quantity setups. Keep a case for a
  rolled quantity of 0 and of -1 (the creature is dropped), 1, and many (II.2.b.i)
- [X] T040 [US2] Rewrite `DnDGen.EncounterGen/Tables/Creatures/EncounterCreatures.xml`: each
  `creature/roll` entry becomes `creature@roll`, splitting on the *last* `/`. Before converting,
  confirm with the script that no creature string contains `/` or `@` other than the `@class@`
  markers, which are replaced in Phase 4; if any does, stop and ask the maintainer
- [X] T041 [US2] Change `DnDGen.EncounterGen/Generators/CreatureGenerator.cs`: inject
  `ICollectionTypeAndAmountSelector`, read `EncounterCreatures` with it, and use each selection's
  `Type` and `Amount` instead of `SelectCreaturesAndAmountsFrom` and `dice.Roll(amount)`. Keep
  `Dice` only if another caller in the class still needs it
- [X] T042 [US2] Remove both `SelectCreaturesAndAmountsFrom` overloads and `BuildEncounter` from
  `DnDGen.EncounterGen/Selectors/IEncounterFormatter.cs` and `EncounterFormatter.cs`, and their
  cases in `DnDGen.EncounterGen.Tests.Unit/Selectors/EncounterFormatterTests.cs`. Update any
  tables test that used them. Done: that was the formatter's last member, so T055 is done here
  too; the tables tests read `EncounterCreatures` through
  `ICollectionDataSelector<TypeAndAmountDataSelection>`, which parses rows without rolling
- [X] T043 [US4] Verify, and record the coverage row
- [X] T044 [US2] Commit and stop: "Read encounter creatures through the type and amount selector".
  Wait for the maintainer's review

## Phase 5: User Story 3: group creatures (commit 5)

**Goal**: `Creature.SubCreature` is removed, variants are descriptions, and the mephits and
dominated creatures are group creatures expanded to their members (spec Q1 and the follow-up;
research R5; [contracts/public-api.md](contracts/public-api.md)).

**Independent test**: Group tables tests prove the member lists and treasure; unit tests prove
expansion; integration tests see members with the group in their description.

- [X] T045 [P] [US3] Add tables cases to `CreatureDataTests`: each group row has `IsGroup` `True`,
  a `Description` of `Dominated` for the dominated creatures and empty for `Mephit CR 3`, and a CR
  equal to its name's; each group has a `CreatureGroups` collection named by its key whose members
  are exactly the old `CreatureGroups` group ∩ the old `AverageChallengeRatings` collection for its
  CR, none of them the group itself
  - The maintainer wants the members computed in the test, not compared with a stored list: the
    dominatable creatures (the strict 3.5 rule, research R12, as `NoMissingCreaturesFromDominatedCreatureGroup`
    computes it) filtered by `CreatureData`'s CR
- [X] T046 [P] [US1] Add a tables case that each `Mephit CR 3` member has the same coin, goods, and
  items rates as the old `Mephit[3]` row (`1`/`1`/`1`) and no set items in `TreasureGroups`
  (research R5). If one differs, stop and ask the maintainer: the mephits' treasure would change
- [X] T047 [P] [US1] Add a tables case that, for every encounter containing a group, each
  creature-type encounter group holding it also holds another creature of that type, or every
  member is of that type (research R5: filtering by members changes no result)
  - Done in `CreatureTypeEncounterGroupsTests`: a group counts for a type only when every member is
    of it, and the stored type encounter groups still match. `Mephit CR 3` has no set items, so
    its `TreasureGroups` entry went too; `GroupCreatures` in `CollectionTests` lists the 17 groups
- [X] T048 [US3] Change the model tests for `EncounterCreature` without `Creature` or `SubCreature`
  (T050a: `Name` and `Description` sit on `EncounterCreature`; `CreatureTests` goes with
  `Creature`), and the generator, verifier, level selector, and treasure generator unit tests for
  group expansion: a group of quantity 0, 1,
  and many; repeats merged into one `EncounterCreature`; a member that is a character; a member
  that is itself a group; the member's description joined with the group's; see them fail
- [X] T049 [US3] Set the group `Description` and `0` rates on the 17 group rows (`IsGroup` is `True` since Phase 3a)
  of `CreatureData.xml`; add the member collections to `CreatureGroups.xml`; delete the `Mephit`,
  `Dominated creature`, `Requires Sub-creature`, and `Use Sub-creature for Treasure` collections
  and the group keys from the creature-type groups (`Mephit CR 3` from `Outsider`). Delete what is
  left of `AverageChallengeRatings.xml` (the 37 challenge-rating collections), its
  `<EmbeddedResource>`, its table name, and `AverageChallengeRatingsTests`, after T045 asserts each
  group's members
- [X] T050 [US3] `DnDGen.EncounterGen/Generators/CreatureGenerator.cs`: expand groups by picking a
  random member from the group's `CreatureGroups` collection per creature generated, recursively;
  remove the sub-creature and set-CR code. Remove `SubCreature` from
  `DnDGen.EncounterGen/Models/Creature.cs`, and the `SubCreature` walks in
  `EncounterCharacterGenerator`, `EncounterLevelSelector`, and `EncounterTreasureGenerator`
- [X] T050a [US3] Fold `Creature` into `EncounterCreature` (maintainer, Phase 3b review): `Name` and
  `Description` move onto `EncounterCreature`, and `Creature` is deleted, so nothing clashes with
  CreatureGen's `Creature`. Public API change: DnDGen.Web reads `creature.creature.name`,
  `.description`, and `.subCreature` in `encounter.component.html`, so it changes once, here, with
  the `SubCreature` removal
- [X] T050b [US3] Delete the temporary `RolledCreature` (maintainer, Phase 3b review). Once each
  generated creature has one key, `CreatureGenerator` returns the keys and quantities, the
  `EncounterGenerator` keeps them in a local variable, and the character generator, level selector,
  and treasure generator each take keys and read the rows they need; `EncounterGenerator` builds
  the `EncounterCreature`s from the rows last
  - Done differently (maintainer, Phase 5): a group member's description joins the group's, so a
    key and quantity can't rebuild it, and a dominated goblin and a plain goblin share a key. An
    internal `EncounterCreaturePrototype` (as CharacterGen and CreatureGen use prototypes) carries
    the key, name, joined description, challenge rating, character flag, treasure rates, and
    quantity. `CreatureGenerator` builds them; the character, level, and treasure code read them;
    `EncounterGenerator` maps them to `EncounterCreature`s last
- [X] T051 [US3] Remove `GroupConstants.RequiresSubcreature` and `UseSubcreatureForTreasure` from
  `DnDGen.EncounterGen/Tables/GroupConstants.cs` and their cases in `GroupConstantsTests`. (The
  formatter members this task once listed went in Phase 4, with the formatter.)
- [X] T052 [US1] Update the integration and stress tests in `DnDGen.EncounterGen.Tests.Integration`
  and `DnDGen.EncounterGen.Tests.Integration.Stress` only where they read `SubCreature`; run them
- [X] T053 [US4] Verify, and record the coverage row
- [X] T054 [US3] Commit and stop: "Group creatures replace sub-creatures". Wait for the
  maintainer's review

## Phase 6: Polish: cleanup (commit 6)

- [X] T055 (Done in Phase 4, T042) If nothing calls `IEncounterFormatter` any more, delete it, `EncounterFormatter`, its
  binding in `SelectorsModule`, `EncounterFormatterTests`, and its IoC case
- [X] T055a Sweep for leftovers (maintainer, Phase 3b review), deleting each with its tests:
  - `EncounterCreatureConstants` no table or code uses, such as the old partial names
    (`Aasimar`, `Adept_Doctor`, `Bugbear`, and the like, commented out in the group tests)
  - temporary code (`RolledCreature` if T050b missed it, the "Dominated creature" collection name
    and `DominatedCreatureGroup`) and anything left of the sub-creature code
  - tables, table names, collections, and `GroupConstants` nothing reads any more
  - `INFO` comments and tests that describe code that is gone
  - Explore: search the code, tests, and tables for other cleanup, consolidation, or
    simplification (duplicated helpers, dead branches, tests that overlap, needless indirection).
    Report each finding with where it is and what the change would be, and do none of them until
    the maintainer picks which to do

  Done: picks 3, 4, 5, 7, 9, 10, and 11. Following from them, set items became `ItemDataSelection`,
  the creatures were renamed to their SRD names, and `EncounterCollectionSelector` reads a new
  `EncounterData` table instead of working out group membership with set operations (it replaces
  `AverageEncounterLevels`; see [data-model.md](data-model.md))
- [X] T056 [US2] Confirm SC-001: a search of `DnDGen.EncounterGen` for `EncounterFormatter`,
  `TreasureRatesSelector`, `AverageChallengeRatings`, `SubCreature`, `RequiresSubcreature`, and
  `/`-splitting finds nothing; record the result here. **Result** (`55c4285`): nothing found in the
  code, tables, or project file, and no `'/'` or `"/"` split anywhere
- [X] T056a Remove the last regeneration loop in `EncounterGenerator.Generate` (research R13,
  items 2–4; after Phases 3b and 5, because characters' real CRs and the groups change what an
  encounter can roll). Unit tests first; get the maintainer's agreement on R13 before starting:
  - A tables test asserts every encounter's highest possible actual level is at most 30, with
    characters' CRs from `CharacterData`, and `MeetsSpecifications` drops the level check
  - A tables test asserts every encounter always rolls at least one creature
  - With creature type filters, `CreatureGenerator` sets one creature of those types (picked at
    random from `ICreatureTypeFilter.Filter`) to 1 when none rolled any, so the filter check goes
  - With both checks gone, `MeetsSpecifications` and the `while` loop go: one modifier draw, one
    encounter pick, one creature roll

  Done (maintainer agreed, 2026-12-10). The tables test is `EncounterAlwaysHasACreature` in
  `EncounterCreaturesTests`. The actual-level check goes with no replacing test (maintainer, Phase 6):
  only the target and average levels must be 1 to 30, for choosing encounters; the actual level only
  sets the difficulty and the treasure level, and TreasureGen accepts levels above 30. The
  guarantee is in `CreatureGenerator.GenerateFor(encounter, creatureTypes)`, so `EncounterGenerator`
  no longer takes `ICreatureTypeFilter`. `BUG_NoEncountersHaveMultipleEntriesOfSameCreature` still
  split entries on `/`, so it compared whole entries; it now compares creature keys
- [X] T056b `IEncounterCollectionSelector.SelectPossibleEncountersFrom` returns `bool` (say
  `EncounterExists`) and stops at the first valid encounter (research R13), if the maintainer agrees.
  Done as `EncounterExists`
- [X] T056c Close the coverage gaps (maintainer, Phase 6), once the cleanup above is done: list every
  line and branch no tier covers, then for each either add a test that covers it or remove the
  code if nothing can reach it. The aim is 100% line and branch coverage across the tiers; any gap
  left gets a reason in the coverage log. Done: the last two gaps were `Generate` throwing
  `ImpossibleEncounterException` (now unit tested) and the `!f.IsInitOnly` half of
  `EncounterConstants.GetAll`'s filter (removed: a const is never read-only). None are left
- [X] T057 [US4] Verify, and record the coverage row
- [ ] T058 Commit and stop: "Remove the encounter formatter and the regeneration loop". Wait for the maintainer's review

## Phase 7: Polish: release (commit 7)

- [X] T059 Run the stress tests ten times as in T004 and record the "after" column of **Stress log**
- [X] T060 Update `README.md`: document `Creature` without `SubCreature`, and the
  `CreatureDataConstants` row's new spelling ([contracts/public-api.md](contracts/public-api.md)),
  as far as the README documents them today
- [X] T061 Replace `<PackageReleaseNotes>` in `DnDGen.EncounterGen/DnDGen.EncounterGen.csproj` with
  7.0.0 notes covering the .NET 10 work and the public changes in [contracts/public-api.md](contracts/public-api.md)
- [X] T062 [US4] Verify, and record the final coverage row
- [X] T063 Commit and stop: "7.0.0 release notes: creature data and Infrastructure selectors"
- [ ] T064 Write the PR #100 description from the diff against `main` (250 words or fewer):
  what changed, what was verified, what wasn't; closes #75 and #81. Show it to the maintainer
  before `gh pr edit 100`

## Dependencies

- Phase 1 before everything (the baseline). Phase 2 is independent of 3–5 but goes second so
  the baseline is compared against the smallest change.
- Phase 3a before Phase 3b: 3b re-keys `CreatureData`, which 3a adds.
- Phase 3b before Phase 4: until Phase 3b re-keys them, character keys contain `@` (`@Warrior@`),
  so `EncounterCreatures` can't become `Key@Roll` rows before then.
- Phase 3b before Phase 5: groups need `CreatureData` and the new keys. Phases 4 and 5 are
  independent of each other.
- Phase 6 after Phase 5; Phase 7 last.
- Within a phase, tests before code (II); `[P]` tasks touch different files.

## Parallel opportunities

- Phases 3a and 3b: none; each step builds on the one before.
- Phase 4: T038 and T039.
- Phase 5: T045, T046, and T047.

## Implementation strategy

Each phase is one reviewable, green commit, and the maintainer reviews each before the next. The
smallest useful stop is after Phase 3a (creature data in a table, the core of #75). #81 is done
after Phase 4, and #75 after Phase 5.

## Random-only lines

Measured on `c515c83` (T003), comparing the deterministic tiers (unit, IoC, tables) with all five
(scratchpad `gaps.py`):

- **Random-only**: `EncounterVerifier.cs:26-27`, the `!encounterSpecifications.IsValid()` guard in
  `ValidEncounterExists(EncounterSpecifications)`. `ValidEncounterDoesNotExistAtLevelIfLevelInvalid`
  set up its encounter at the invalid level but never set `specifications.Level`, so it passed
  without reaching the guard. Fixed in Phase 1b (T005b); none remain.
- **Uncovered by every tier** (the 10 lines missing from the baseline):
  `EncounterCharacterGenerator.cs:134`, `EncounterGenerator.cs:41`,
  `EncounterCollectionSelector.cs:206`, `:414`, `:451`, `EncounterFormatter.cs:42-43`, `:75-76`,
  and one of the two branches of `EncounterConstants.cs:2851`. `EncounterFormatter`'s go with Phase 3b.
  The rest are missing cases or code that can't run, for the maintainer to decide on.

## Coverage log

| Commit | Line | Branch | Notes |
|---|---|---|---|
| `c515c83` (baseline) | 98.82% (840/850) | 99.37% (314/316) merged; 97.56% (320/328) union | Release, five tiers merged with `dotnet-coverage merge` |
| Guard cases (Phase 1b) | 98.82% (840/850) | 99.29% (278/280) merged; 97.56% (320/328) union | Same uncovered lines and branches. The merged branch total is a merge artefact: see below |
| Removals (Phase 2) | 98.82% (840/850) | 99.37% (314/316) merged; 97.56% (320/328) union | Nothing removed was compiled or read |
| Creature data (Phase 3a) | 98.80% (825/835) | 99.33% (296/298) merged; 97.44% (304/312) union | Same 10 uncovered lines and 8 uncovered branches as Phase 2 (shifted 3 lines in `EncounterCharacterGenerator`); the rates dip only because covered code was deleted (15 lines, 16 branches) |
| Internal creature key (Phase 3a review) | 98.81% (830/840) | 99.32% (292/294) merged; 97.40% (300/308) union | Same 10 uncovered lines and 8 uncovered branches as Phase 3a; `CleanCreatures` and its branches are gone |
| Validator, type filter, and selector cleanup (Phase 3a review) | 98.76% (636/644) | 99.17% (238/240) merged; 97.58% (242/248) union | The same gaps as before less the two in the deleted wildcard branches of `SelectPossibleEncountersFrom`; 8 lines and 6 branches uncovered |
| No nested calls; no input mutation (Phase 3a review) | 98.78% (647/655) | 99.19% (246/248) merged; 97.66% (250/256) union | Same gaps (one shifted 5 lines in `EncounterCollectionSelector`); the loops add covered lines and branches |
| Type filter over creatures (Phase 3a review) | 98.78% (649/657) | 98.79% (245/248) merged; 97.66% (250/256) union | Same gaps; the merged branch total moves between runs, the union does not |
| Level clamp and fallback (Phase 3a review) | 98.80% (661/669) | 98.66% (221/224) merged; 97.71% (256/262) union | Same gaps (two shifted 5 lines in `EncounterGenerator`); the clamp, the fallback, and the one-creature filter add covered lines and branches |
| Filter built on Matches; stress picks valid filters (Phase 3a review) | 98.79% (655/663) | 99.11% (222/224) merged; 97.67% (252/258) union | Same gaps; `Filter` no longer builds its own set |
| Character data and plain-name keys (Phase 3b) | 99.69% (645/647) | 100.00% (240/240) merged; 98.79% (245/248) union | The formatter's parsing gaps and the character generator's template fallback are gone; 5 lines and 3 branches remain uncovered in a single tier, all from before |
| Encounter creatures as type and amount (Phase 4) | 99.69% (634/636) | 100.00% (202/202) merged; 98.74% (235/238) union | Same 5 uncovered lines and 3 branches as Phase 3b; the formatter is gone, so the totals drop |
| Group creatures replace sub-creatures (Phase 5) | 99.67% (608/610) | 100.00% (218/218) merged; 98.66% (221/224) union | Same uncovered lines and branches as Phase 4, at new line numbers |
| Cleanup, encounter data, and no regeneration (Phase 6) | 100.00% (616/616) | 100.00% (226/226) merged; 100.00% (226/226) union | No gaps, and nothing only the random tiers reach. Measured with SDK 11.0.101, after an installer replaced 10.0.401 |
| Release (Phase 7) | 100.00% (616/616) | 100.00% (226/226) merged; 100.00% (226/226) union | Same as Phase 6: Phase 7 changed only the README, the release notes, and the specs |

*The merged branch rate isn't stable. `dotnet-coverage merge` drops the branch data of some lines
whose tiers report different hit counts, and which lines it drops changes from run to run: 6 lines
(12 branches) at the baseline, 21 lines (48 branches) after the guard cases, though the per-tier
reports are identical except for the verifier. The union (each line's best branch coverage across
the five per-tier reports, scratchpad `branches.py`) is stable, so a drop is judged on the union,
and the merged figure is recorded because it is what CI compares.*

## Stress log

*Iterations per second, median of ten short runs (the fifth and sixth sorted results averaged),
default Debug configuration, no coverage, on the local machine. Every run passed all 6 tests. The
spread is wide (min to max shown), so differences within about ±10% mean nothing (I.2.b).*

| Stress test | Before (`c515c83`) | Before min–max | After (`111e2a1`) | After min–max |
|---|---|---|---|---|
| `BUG_StressEncounterInProblematicEnvironment` | 107.35 | 70.79–122.00 | 156.88 | 119.87–180.75 |
| `BUG_StressHighLevelEncounter` | 13.05 | 10.08–19.18 | 16.15 | 10.76–22.99 |
| `StressEncounterGenerator` | 20.62 | 10.02–25.90 | 22.32 | 17.99–38.74 |
| `StressEncounterGeneratorWithFilter` | 15.69 | 10.70–28.13 | 19.11 | 14.28–22.67 |
| `StressEncounterVerification` | 211.98 | 121.85–257.95 | 16,351.05 | 15,262.36–17,729.38 |
| `StressEncounterVerificationWithFilter` | 183.58 | 122.54–191.22 | 1,650.44 | 1,488.92–1,789.47 |

*After: every run passed all 6 tests. Validation is about 77 times faster unfiltered and 9 times
faster filtered: `EncounterExists` reads one `EncounterData` entry per candidate and stops at the
first valid one, instead of building every possible encounter with set operations. Generation is
8–24% faster, within overlapping ranges, and 46% faster in the problematic environment; generating
characters and treasure dominates it, and nothing is rerolled any more. Measured with SDK 11.0.101 (the tests still target .NET 10), after an
installer replaced 10.0.401.*
