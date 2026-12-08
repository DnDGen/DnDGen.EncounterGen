using System.Collections.Generic;

namespace DnDGen.EncounterGen.Selectors
{
    /// <summary>
    /// Which creatures are of the creature types a caller asked for.
    /// </summary>
    internal interface ICreatureTypeFilter
    {
        bool Matches(string creature, IEnumerable<string> creatureTypes);
        IEnumerable<string> Filter(IEnumerable<string> creatures, IEnumerable<string> creatureTypes);
    }
}
