# Public API Changes (7.0.0)

Only these public changes are made. Everything else in `DnDGen.EncounterGen.dll` keeps its
signature and behaviour.

| Type | Change | Why |
|---|---|---|
| `Creature` | `SubCreature` removed. `AreEqual` compares `Name`, `Description`, and the internal table key. | Q1, research R7 |
| `IEncounterVerifier` | Renamed `IEncounterValidator`. Only `ValidEncounterExists(EncounterSpecifications)` remains. `EncounterIsValid` (both overloads) and `CreatureIsValid` are removed (internal now); the other `ValidEncounterExists` overload and the `GetValid…` methods are deleted. Nothing outside EncounterGen calls them; the stress tests, their only other user, draw specifications until `ValidEncounterExists` accepts one. | Phase 3a review, research R7 |
| `Creature` values | A variant is in `Description`, joined to any existing description with `, ` (`Elemental` / `Air, Elder`). A group member is the creature, with the group in its `Description` (`Ogre` / `Dominated`). | Q1, follow-up |
| `EncounterSpecifications` | `MaximumLevel` is 29, not 30. No encounter averages level 30, so a level-30 specification was valid but always threw `ImpossibleEncounterException`; it is now invalid. The range is the lowest and highest average levels in the tables, which a tables test checks. | Maintainer, Phase 6 |
| `EncounterSpecifications` | `Description` renamed `Summary`. DnDGen convention: a `Description` is set, a `Summary` is derived from the object's other properties, as this one is. | Maintainer, Phase 6 |
| `EncounterCreatureConstants` (was `CreatureDataConstants`) | Every value except `Types` becomes a plain name, its identifier in words (`Aboleth_Mage` = `Aboleth Mage`). Identifiers are unchanged. | Q3, research R3 |

The README documents `Creature` without `SubCreature`, and the `EncounterCreatureConstants` row
describes the new spelling. `<PackageReleaseNotes>` for 7.0.0 lists all six.
