using DnDGen.EncounterGen.Models;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Generators
{
    /// <summary>
    /// The verifier's internal checks. Nothing outside EncounterGen uses them, so they are not part of the public contract.
    /// </summary>
    internal interface IEncounterValidator : IEncounterVerifier
    {
        bool EncounterIsValid(IEnumerable<string> creatures, IEnumerable<string> creatureTypeFilters);
        bool EncounterIsValid(Encounter encounter, IEnumerable<string> creatureTypeFilters);
        bool CreatureIsValid(string creatureName, IEnumerable<string> creatureTypeFilters);
    }
}
