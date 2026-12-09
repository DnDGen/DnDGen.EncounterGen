using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Selectors
{
    internal class CreatureTypeFilter(ICollectionSelector collectionSelector) : ICreatureTypeFilter
    {
        public IEnumerable<string> Filter(IEnumerable<string> creatures, IEnumerable<string> creatureTypes)
        {
            if (!creatureTypes.Any())
                return creatures;

            var creaturesOfTypes = new List<string>();

            foreach (var creatureType in creatureTypes)
            {
                var creaturesOfType = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, creatureType);
                creaturesOfTypes.AddRange(creaturesOfType);
            }

            return creatures.Intersect(creaturesOfTypes);
        }
    }
}
