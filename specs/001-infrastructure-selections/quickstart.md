# Quickstart: Validating Spec 001

Run from the repository root.

## Each commit

```powershell
dotnet build DnDGen.EncounterGen.sln -c Release
dotnet test DnDGen.EncounterGen.Tests.Unit -c Release
dotnet test DnDGen.EncounterGen.Tests.Integration.IoC -c Release
dotnet test DnDGen.EncounterGen.Tests.Integration.Tables -c Release
dotnet test DnDGen.EncounterGen.Tests.Integration -c Release
dotnet test DnDGen.EncounterGen.Tests.Integration.Stress -c Release
```

Locally the stress tests run in the default configuration (the short run). The hour-long `Stress`
configuration is left to CI.

## Coverage (SC-004)

Collect each tier with `--collect "Code Coverage" --settings CodeCoverage.runsettings`, merge the
five reports with `dotnet-coverage merge -f cobertura`, and compare the merged line and branch
rates for `DnDGen.EncounterGen.dll` with the baseline recorded in `tasks.md`. Neither may drop.

## Expected outcomes

- All tiers pass. Integration and stress tests change only where the public model changes
  (`SubCreature`, `EncounterCreatureConstants` values).
- The tables tests assert every `CreatureData`, `CharacterData`, group member, and
  `EncounterCreatures` row (research R9).
- A search of `DnDGen.EncounterGen` for `EncounterFormatter`, `TreasureRatesSelector`,
  `AverageChallengeRatings`, and `SubCreature` finds nothing (SC-001).
