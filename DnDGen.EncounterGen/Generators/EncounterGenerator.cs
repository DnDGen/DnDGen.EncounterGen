using DnDGen.EncounterGen.Generators.Exceptions;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Percentiles;
using System;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Generators
{
    internal class EncounterGenerator(
        IEncounterLevelSelector amountSelector,
        IPercentileSelector percentileSelector,
        IEncounterCharacterGenerator encounterCharacterGenerator,
        IEncounterTreasureGenerator encounterTreasureGenerator,
        IEncounterValidator encounterValidator,
        ICreatureGenerator creatureGenerator,
        IEncounterCollectionSelector encounterCollectionSelector) : IEncounterGenerator
    {
        //INFO: The lowest and highest average encounter levels any encounter has; the tables tests confirm them
        internal const int MinimumAverageLevel = 1;
        internal const int MaximumAverageLevel = 29;

        public Encounter Generate(EncounterSpecifications encounterSpecifications)
        {
            var validEncounterExists = encounterValidator.ValidEncounterExists(encounterSpecifications);
            if (!validEncounterExists)
                throw new ImpossibleEncounterException();

            var modifiedSpecifications = ModifySpecificationsWithEncounterLevel(encounterSpecifications);
            var description = encounterCollectionSelector.SelectRandomEncounterFrom(modifiedSpecifications);
            var creatures = creatureGenerator.GenerateFor(description, encounterSpecifications.CreatureTypeFilters);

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
                AverageEncounterLevel = modifiedSpecifications.Level,
                ActualEncounterLevel = actualLevel,
            };
        }

        private static IEnumerable<EncounterCreature> MapToEncounterCreatures(IEnumerable<EncounterCreaturePrototype> creatures)
        {
            var encounterCreatures = new List<EncounterCreature>();

            foreach (var creature in creatures)
            {
                var encounterCreature = MapToEncounterCreature(creature);
                encounterCreatures.Add(encounterCreature);
            }

            return encounterCreatures;
        }

        private static EncounterCreature MapToEncounterCreature(EncounterCreaturePrototype prototype)
        {
            return new EncounterCreature
            {
                Name = prototype.Name,
                Description = prototype.Description,
                Quantity = prototype.Quantity,
                ChallengeRating = prototype.ChallengeRating,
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
