# Public API Changes (7.0.0)

Only these public changes are made. Everything else in `DnDGen.EncounterGen.dll` keeps its
signature and behaviour.

| Type | Change | Why |
|---|---|---|
| `Creature` | Deleted, with its `SubCreature` and `AreEqual`. `EncounterCreature` has the creature's `Name` and `Description` itself, in place of its `Creature` property. | Q1, research R7 |
| `IEncounterVerifier` | Renamed `IEncounterValidator`. Only `ValidEncounterExists(EncounterSpecifications)` remains. `EncounterIsValid` (both overloads) and `CreatureIsValid` are removed (internal now); the other `ValidEncounterExists` overload and the `GetValid…` methods are deleted. Nothing outside EncounterGen calls them; the stress tests, their only other user, draw specifications until `ValidEncounterExists` accepts one. | Phase 3a review, research R7 |
| `EncounterCreature` values | A variant is in `Description`, joined to any existing description with `, ` (`Elemental` / `Air, Elder`). A group member is the creature, with the group in its `Description` (`Ogre` / `Dominated`). | Q1, follow-up |
| `EncounterSpecifications` | `MaximumLevel` is 29, not 30. No encounter averages level 30, so a level-30 specification was valid but always threw `ImpossibleEncounterException`; it is now invalid. The range is the lowest and highest average levels in the tables, which a tables test checks. | Maintainer, Phase 6 |
| `EncounterSpecifications` | `Description` renamed `Summary`. DnDGen convention: a `Description` is set, a `Summary` is derived from the object's other properties, as this one is. | Maintainer, Phase 6 |
| `EncounterCreatureConstants` (was `CreatureDataConstants`) | Every value except `Types` is a plain creature name, the creature's SRD name where it has one (`Aboleth Mage`, `Doctor (Adept Level 1)`); see [creature-renames.md](../creature-renames.md). `EncounterConstants` is unchanged. | Q3, research R3, Phase 6 renames |

The README documents none of these types, so only its usage example changes (it showed a
`GenerateWith` method that no longer exists). `<PackageReleaseNotes>` for 7.0.0 lists all six,
with the .NET 10 work and the static `EncounterGenModuleLoader.LoadModules`.
