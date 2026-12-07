# Public API Changes (7.0.0)

Only these public changes are made. Everything else in `DnDGen.EncounterGen.dll` keeps its
signature and behaviour.

| Type | Change | Why |
|---|---|---|
| `Creature` | `SubCreature` removed. `AreEqual` compares `Name`, `Description`, and the internal table key. | Q1, research R7 |
| `IEncounterVerifier` | Only `ValidEncounterExists(EncounterSpecifications)` remains. `EncounterIsValid` (both overloads), `CreatureIsValid`, the other `ValidEncounterExists` overload, and the `GetValid…` methods are removed: nothing outside EncounterGen calls them. | Phase 3a review, research R7 |
| `Creature` values | A variant is in `Description`, joined to any existing description with `, ` (`Elemental` / `Air, Elder`). A group member is the creature, with the group in its `Description` (`Ogre` / `Dominated`). | Q1, follow-up |
| `CreatureDataConstants` | Every value except `Types` becomes a plain name, its identifier in words (`Aboleth_Mage` = `Aboleth Mage`). Identifiers are unchanged. | Q3, research R3 |

The README documents `Creature` without `SubCreature`, and the `CreatureDataConstants` row
describes the new spelling. `<PackageReleaseNotes>` for 7.0.0 lists all four.
