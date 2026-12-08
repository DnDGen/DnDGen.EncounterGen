using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Selectors
{
    internal class CreatureTypeFilter(ICollectionSelector collectionSelector) : ICreatureTypeFilter
    {
        public IEnumerable<string> Matches(IEnumerable<string> creatures, IEnumerable<string> creatureTypes)
        {
            if (!creatureTypes.Any())
                return creatures;

            var creaturesOfTypes = new HashSet<string>();
            foreach (var creatureType in creatureTypes)
            {
                var creaturesOfType = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, creatureType);
                creaturesOfTypes.UnionWith(creaturesOfType);
            }

            var matchingCreatures = new List<string>();
            foreach (var creature in creatures)
            {
                if (creaturesOfTypes.Contains(creature))
                    matchingCreatures.Add(creature);
            }

            return matchingCreatures;
        }
    }
}
