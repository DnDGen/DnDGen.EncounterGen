using System.Collections.Generic;

namespace DnDGen.EncounterGen.Selectors
{
    /// <summary>
    /// Whether a creature is one of the creature types a caller asked for.
    /// </summary>
    internal interface ICreatureTypeFilter
    {
        bool Matches(string creature, IEnumerable<string> creatureTypes);
    }
}
