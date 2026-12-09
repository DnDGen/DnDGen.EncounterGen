using DnDGen.EncounterGen.Generators.Exceptions;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Selectors.Selections;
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

            var (description, creatures, averageLevel) = GenerateEncounter(encounterSpecifications);
            while (!MeetsSpecifications(creatures, encounterSpecifications.CreatureTypeFilters))
                (description, creatures, averageLevel) = GenerateEncounter(encounterSpecifications);

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            var actualLevel = amountSelector.Select(creatures, characters);
            var treasures = encounterTreasureGenerator.GenerateFor(creatures, actualLevel);
            var encounterCreatures = MapToEncounterCreatures(creatures);

            return new Encounter
            {
                Description = description,
                Creatures = encounterCreatures,
                Characters = characters,
                Treasures = treasures,
                TargetEncounterLevel = encounterSpecifications.Level,
                AverageEncounterLevel = averageLevel,
                ActualEncounterLevel = actualLevel,
            };
        }

        //INFO: An encounter may have a chance of a creature that matches a filter (such as a % chance of a dragon),
        //and its rolled amounts may put it out of the valid levels, so the generated encounter is checked too
        private bool MeetsSpecifications(IEnumerable<RolledCreature> creatures, IEnumerable<string> creatureTypes)
        {
            var level = amountSelector.Select(creatures, []);
            if (!EncounterSpecifications.LevelIsValid(level))
                return false;

            var creatureKeys = creatures.Select(c => c.Creature.Key);
            var matchingCreatures = creatureTypeFilter.Filter(creatureKeys, creatureTypes);

            return matchingCreatures.Any();
        }

        private (string Description, IEnumerable<RolledCreature> Creatures, int AverageLevel) GenerateEncounter(EncounterSpecifications encounterSpecifications)
        {
            var modifiedSpecifications = ModifySpecificationsWithEncounterLevel(encounterSpecifications);
            var description = encounterCollectionSelector.SelectRandomEncounterFrom(modifiedSpecifications);
            var creatures = creatureGenerator.GenerateFor(description);

            return (description, creatures, modifiedSpecifications.Level);
        }

        private static IEnumerable<EncounterCreature> MapToEncounterCreatures(IEnumerable<RolledCreature> creatures)
        {
            var encounterCreatures = new List<EncounterCreature>();

            foreach (var creature in creatures)
            {
                var encounterCreature = MapToEncounterCreature(creature);
                encounterCreatures.Add(encounterCreature);
            }

            return encounterCreatures;
        }

        private static EncounterCreature MapToEncounterCreature(RolledCreature rolledCreature)
        {
            var creature = MapToCreature(rolledCreature.Creature);

            if (rolledCreature.SubCreature != null)
                creature.SubCreature = MapToCreature(rolledCreature.SubCreature);

            return new EncounterCreature
            {
                Creature = creature,
                Quantity = rolledCreature.Quantity,
                ChallengeRating = rolledCreature.Creature.ChallengeRating,
            };
        }

        private static Creature MapToCreature(CreatureDataSelection creatureData)
        {
            return new Creature
            {
                Name = creatureData.Name,
                Description = creatureData.Description,
            };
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
