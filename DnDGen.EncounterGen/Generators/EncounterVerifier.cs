using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Generators
{
    internal class EncounterVerifier : IEncounterValidator
    {
        private readonly ICollectionSelector collectionSelector;
        private readonly IEncounterCollectionSelector encounterCollectionSelector;
        private readonly IEncounterLevelSelector amountSelector;

        public EncounterVerifier(ICollectionSelector collectionSelector, IEncounterCollectionSelector encounterCollectionSelector, IEncounterLevelSelector amountSelector)
        {
            this.collectionSelector = collectionSelector;
            this.encounterCollectionSelector = encounterCollectionSelector;
            this.amountSelector = amountSelector;
        }

        public bool ValidEncounterExists(EncounterSpecifications encounterSpecifications)
        {
            if (!encounterSpecifications.IsValid())
                return false;

            var possibleEncounters = encounterCollectionSelector.SelectPossibleEncountersFrom(
                encounterSpecifications.Environment,
                encounterSpecifications.Temperature,
                encounterSpecifications.TimeOfDay,
                encounterSpecifications.Level,
                encounterSpecifications.AllowAquatic,
                encounterSpecifications.AllowUnderground,
                encounterSpecifications.CreatureTypeFilters.ToArray());

            return possibleEncounters.Any();
        }

        public bool EncounterIsValid(Encounter encounter, IEnumerable<string> creatureTypeFilters)
        {
            var creatureNames = encounter.Creatures.Select(c => c.Creature.Key);
            var level = amountSelector.Select(encounter);

            return EncounterSpecifications.LevelIsValid(level) && EncounterIsValid(creatureNames, creatureTypeFilters);
        }

        public bool EncounterIsValid(IEnumerable<string> creatureNames, IEnumerable<string> creatureTypeFilters)
        {
            return creatureNames.Any(c => CreatureIsValid(c, creatureTypeFilters));
        }

        public bool CreatureIsValid(string creatureName, IEnumerable<string> creatureTypeFilters)
        {
            if (!creatureTypeFilters.Any())
                return true;

            var allowedCreatureNames = GetAllowedCreatureNames(creatureTypeFilters);

            return allowedCreatureNames.Contains(creatureName);
        }

        private IEnumerable<string> GetAllowedCreatureNames(IEnumerable<string> creatureTypeFilters)
        {
            var creatureNames = new List<string>();

            foreach (var filter in creatureTypeFilters)
            {
                var filterCreatures = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, filter);
                creatureNames.AddRange(filterCreatures);
            }

            return creatureNames.Distinct();
        }
    }
}
