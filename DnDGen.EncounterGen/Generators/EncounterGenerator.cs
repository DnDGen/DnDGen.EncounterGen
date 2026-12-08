using DnDGen.EncounterGen.Generators.Exceptions;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Percentiles;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Generators
{
    internal class EncounterGenerator : IEncounterGenerator
    {
        private readonly IEncounterLevelSelector amountSelector;
        private readonly IPercentileSelector percentileSelector;
        private readonly IEncounterCharacterGenerator encounterCharacterGenerator;
        private readonly IEncounterTreasureGenerator encounterTreasureGenerator;
        private readonly IEncounterValidator encounterValidator;
        private readonly ICreatureTypeFilter creatureTypeFilter;
        private readonly ICreatureGenerator creatureGenerator;
        private readonly IEncounterCollectionSelector encounterCollectionSelector;

        public EncounterGenerator(IEncounterLevelSelector amountSelector,
            IPercentileSelector percentileSelector,
            IEncounterCharacterGenerator encounterCharacterGenerator,
            IEncounterTreasureGenerator encounterTreasureGenerator,
            IEncounterValidator encounterValidator,
            ICreatureTypeFilter creatureTypeFilter,
            ICreatureGenerator creatureGenerator,
            IEncounterCollectionSelector encounterCollectionSelector)
        {
            this.amountSelector = amountSelector;
            this.percentileSelector = percentileSelector;
            this.encounterTreasureGenerator = encounterTreasureGenerator;
            this.encounterCharacterGenerator = encounterCharacterGenerator;
            this.encounterValidator = encounterValidator;
            this.creatureTypeFilter = creatureTypeFilter;
            this.creatureGenerator = creatureGenerator;
            this.encounterCollectionSelector = encounterCollectionSelector;
        }

        public Encounter Generate(EncounterSpecifications encounterSpecifications)
        {
            var validEncounterExists = encounterValidator.ValidEncounterExists(encounterSpecifications);
            if (!validEncounterExists)
                throw new ImpossibleEncounterException();

            var encounter = GenerateEncounter(encounterSpecifications);
            while (!MeetsSpecifications(encounter, encounterSpecifications.CreatureTypeFilters))
                encounter = GenerateEncounter(encounterSpecifications);

            encounter.Characters = encounterCharacterGenerator.GenerateFrom(encounter.Creatures);
            encounter.ActualEncounterLevel = amountSelector.Select(encounter);
            encounter.Treasures = encounterTreasureGenerator.GenerateFor(encounter.Creatures, encounter.ActualEncounterLevel);

            return encounter;
        }

        //INFO: An encounter may have a chance of a creature that matches a filter (such as a % chance of a dragon),
        //and its rolled amounts may put it out of the valid levels, so the generated encounter is checked too
        private bool MeetsSpecifications(Encounter encounter, IEnumerable<string> creatureTypes)
        {
            var level = amountSelector.Select(encounter);
            if (!EncounterSpecifications.LevelIsValid(level))
                return false;

            foreach (var creature in encounter.Creatures)
            {
                if (creatureTypeFilter.Matches(creature.Creature.Key, creatureTypes))
                    return true;
            }

            return false;
        }

        private Encounter GenerateEncounter(EncounterSpecifications encounterSpecifications)
        {
            var modifiedSpecifications = ModifySpecificationsWithEncounterLevel(encounterSpecifications);
            var encounter = new Encounter();

            encounter.Description = encounterCollectionSelector.SelectRandomEncounterFrom(modifiedSpecifications);
            encounter.Creatures = creatureGenerator.GenerateFor(encounter.Description);

            encounter.TargetEncounterLevel = encounterSpecifications.Level;
            encounter.AverageEncounterLevel = modifiedSpecifications.Level;

            return encounter;
        }

        private EncounterSpecifications ModifySpecificationsWithEncounterLevel(EncounterSpecifications source)
        {
            var modifiedSpecifications = source.Clone();

            do
            {
                var encounterLevelModifier = percentileSelector.SelectFrom<int>(Config.Name, TableNameConstants.EncounterLevelModifiers);
                modifiedSpecifications.Level = source.Level + encounterLevelModifier;
            }
            while (!encounterValidator.ValidEncounterExists(modifiedSpecifications));

            return modifiedSpecifications;
        }
    }
}
