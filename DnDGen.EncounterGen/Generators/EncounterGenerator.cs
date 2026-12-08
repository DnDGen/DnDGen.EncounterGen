using DnDGen.EncounterGen.Generators.Exceptions;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Percentiles;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Generators
{
    internal class EncounterGenerator : IEncounterGenerator
    {
        //INFO: The lowest and highest average encounter levels any encounter has; the tables tests confirm them
        internal const int MinimumAverageLevel = 1;
        internal const int MaximumAverageLevel = 29;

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

            var creatures = encounter.Creatures.Select(c => c.Creature.Key);
            var matchingCreatures = creatureTypeFilter.Matches(creatures, creatureTypes);

            return matchingCreatures.Any();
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
            var encounterLevelModifier = percentileSelector.SelectFrom<int>(Config.Name, TableNameConstants.EncounterLevelModifiers);
            var modifiedLevel = source.Level + encounterLevelModifier;
            modifiedLevel = Math.Max(modifiedLevel, MinimumAverageLevel);
            modifiedLevel = Math.Min(modifiedLevel, MaximumAverageLevel);

            var modifiedSpecifications = source.Clone();
            modifiedSpecifications.Level = modifiedLevel;

            //INFO: Generate has already checked the target level, so it is the fallback when the modified level has no encounters
            if (!encounterValidator.ValidEncounterExists(modifiedSpecifications))
                modifiedSpecifications.Level = source.Level;

            return modifiedSpecifications;
        }
    }
}
