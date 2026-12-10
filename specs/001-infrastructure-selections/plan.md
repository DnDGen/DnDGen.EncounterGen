# Implementation Plan: Infrastructure Selections and Creature Data Table

**Branch**: `dotnet-10` (feature directory `specs/001-infrastructure-selections`) | **Date**:
2026-12-07 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-infrastructure-selections/spec.md`

## Summary

Read every structured row through DnDGen.Infrastructure 8's `ICollectionDataSelector<T>` and
`ICollectionTypeAndAmountSelector` (#81), and move each creature's data out of its encoded name
into a `CreatureData` table, with characters in a `CharacterData` table (#75). The challenge
rating and treasure rates fold into `CreatureData`, `Creature.SubCreature` goes, variants become
descriptions, and the dominated creatures and mephits become group creatures whose members are the
creatures generated. `CreatureDataConstants` keeps its identifiers, with plain-name values, and is renamed `EncounterCreatureConstants`.
Released in 7.0.0 with the .NET 10 work, in PR #100.

## Technical Context

**Language/Version**: C# on .NET 10 (`net10.0`)

**Primary Dependencies**: DnDGen.Infrastructure 8.0.1, DnDGen.RollGen 18.0.3,
DnDGen.CharacterGen 17.0.2, DnDGen.TreasureGen 13.0.2, Ninject

**Storage**: XML tables embedded in `DnDGen.EncounterGen.dll`

**Testing**: NUnit and Moq; unit, IoC, tables, integration, and stress (DnDGen.Stress) projects;
coverage with `CodeCoverage.runsettings`

**Target Platform**: NuGet library, consumed by DnDGen.Web and others

**Project Type**: Library

**Performance Goals**: No slower than `dotnet-10` before the change (research R11)

**Constraints**: Coverage never drops (II.2.c (EncounterGen)); consumer-visible behaviour changes
only as agreed in the spec's Clarifications

**Scale/Scope**: 9 tables (about 2.3 MB of XML), 1,885 creature constants, 1,706 creatures in
encounters, 16 encounters with group creatures

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Label | Check | Status |
|---|---|---|
| I.1 | Emulates CharacterGen 17.0.0, TreasureGen, and CreatureGen: `XDataSelection` in `Selectors/Selections`, `DataIndexConstants`, `BindDataSelection`, tables tests with `DataHelper.Parse`. Keeps today's name-as-key-then-clean pattern (R7). | Pass |
| I.2 | No new pattern: every pattern used exists in at least two DnDGen libraries. | Pass |
| I.3 | No new comments; existing `//INFO:` comments kept where their code stays. | Pass |
| II (tests first) | Each commit changes its tests first and sees them fail for the expected reason. | Planned in tasks |
| II.2.a | Tables tests assert every row of every rewritten table (all 1,885 creatures). | Pass |
| II.3.a | Selections compared whole (`DataHelper.Parse` strings), not field by field. | Pass |
| II.2.c (EncounterGen) | Baseline measured first; each model's commit re-measures. Removals need the three points and the maintainer (R10). | Planned in tasks |
| III.1.b | Replaces hand-rolled parsing with the agreed selectors. | Pass |
| III.2 | Each model, the removals, and the release notes are their own commits. | Pass |
| III.3 | No behaviour change beyond the agreed public-model changes. Any defect found is filed as an issue. | Pass |
| Release | 7.0.0 is already MAJOR; `<PackageReleaseNotes>` and the README cover the public changes ([contracts/public-api.md](contracts/public-api.md)). | Planned in tasks |

Post-design re-check: the design adds no violation. The one consumer-visible behaviour question
beyond the agreed changes, creature-type filtering of group encounters, is shown to change no
result (R5).

## Commits

One commit per model (eight in all, 3a and 3b separate), each pausing for the maintainer's review, in this order:

1. **Baseline**: record merged coverage and stress run time on `dotnet-10` before any change.
2. **Removals** (only with the maintainer's agreement): `EncounterDifficulty.xml` and the
   commented-out `SelectAllWeightedEncountersFrom`, each with its II.2.c evidence in the spec.
3a. **Creature data**: add `CreatureData`, keyed by today's encoded strings, with name,
   description, `IsCharacter`, and the folded challenge ratings and treasure rates; delete
   `TreasureRates`, the treasure rates selector, and the creature rows of
   `AverageChallengeRatings` (its challenge-rating collections stay until commit 5).
3b. **Character data and keys**: add `CharacterData`, then re-key every creature table to the
   plain-name `EncounterCreatureConstants` values, and remove the creature-name parsing from
   `EncounterFormatter`.
4. **Encounter creatures**: `EncounterCreatures` entries to `Key@Roll`, read through
   `ICollectionTypeAndAmountSelector`. This comes after commit 3b because today's character keys
   contain `@` (`@Warrior@`).
5. **Groups**: `IsGroup`, precomputed member collections, `SubCreature` removed from `Creature`,
   `Requires Sub-creature` and `Use Sub-creature for Treasure` deleted.
6. **Cleanup**: delete `IEncounterFormatter`/`EncounterFormatter` if anything is left, and confirm
   SC-001.
7. **Release**: README (`Creature`, `EncounterCreatureConstants`), `<PackageReleaseNotes>` for 7.0.0,
   stress run time after, and the PR #100 description.

## Project Structure

### Documentation (this feature)

```text
specs/001-infrastructure-selections/
├── spec.md
├── plan.md              # This file
├── research.md          # Phase 0
├── data-model.md        # Phase 1
├── quickstart.md        # Phase 1
├── contracts/
│   └── public-api.md    # Phase 1
└── tasks.md             # /speckit-tasks
```

### Source Code (repository root)

```text
DnDGen.EncounterGen/
├── Generators/          # CreatureGenerator, EncounterCharacterGenerator,
│                        # EncounterTreasureGenerator, EncounterValidator
├── IoC/Modules/         # SelectorsModule: BindDataSelection<T>
├── Models/              # Creature (SubCreature removed), EncounterCreatureConstants (values; was CreatureDataConstants)
├── Selectors/
│   ├── Selections/      # CreatureDataSelection, CharacterDataSelection (new);
│   │                    # TreasureRatesSelection (deleted)
│   ├── Collections/     # TreasureRatesSelector (deleted)
│   ├── EncounterFormatter.cs   # deleted
│   ├── ChallengeRatingSelector.cs, EncounterLevelSelector.cs
└── Tables/
    ├── DataIndexConstants.cs   # new
    ├── TableNameConstants.cs, GroupConstants.cs
    ├── Creatures/       # CreatureData.xml, CharacterData.xml (new);
    │                    # AverageChallengeRatings.xml (deleted)
    └── Treasures/       # TreasureRates.xml (deleted)

DnDGen.EncounterGen.Tests.Unit/                 # selection, generator, and selector tests
DnDGen.EncounterGen.Tests.Integration.IoC/      # BindDataSelection resolution
DnDGen.EncounterGen.Tests.Integration.Tables/   # CreatureData, CharacterData, groups, re-keyed tables
DnDGen.EncounterGen.Tests.Integration/          # unchanged except SubCreature
DnDGen.EncounterGen.Tests.Integration.Stress/   # unchanged except SubCreature
```

**Structure Decision**: The existing five-project layout, with new selections and tables placed
as in CharacterGen.

## Complexity Tracking

No violations to justify.
