using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Selectors
{
    internal class CreatureTypeFilter(ICollectionSelector collectionSelector) : ICreatureTypeFilter
    {
        public bool Matches(string creature, IEnumerable<string> creatureTypes)
        {
            if (!creatureTypes.Any())
                return true;

            return creatureTypes.Any(t => collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, t).Contains(creature));
        }
    }
}
