using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.RollGen;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Generators
{
    internal class CreatureGenerator(
        Dice dice,
        ICollectionSelector collectionSelector,
        IEncounterFormatter encounterFormatter,
        ICollectionDataSelector<CreatureDataSelection> creatureDataSelector) : ICreatureGenerator
    {
        private Creature GetCreature(string key, CreatureDataSelection creatureData)
        {
            return new Creature
            {
                Key = key,
                Name = creatureData.Name,
                Description = creatureData.Description,
            };
        }

        private IEnumerable<EncounterCreature> GetCreatures(string fullCreature, string amountRoll)
        {
            var quantity = dice.Roll(amountRoll).AsSum();
            if (quantity <= 0)
                return [];

            var creatureData = creatureDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, fullCreature);
            var creature = new EncounterCreature
            {
                Quantity = quantity,
                Creature = GetCreature(fullCreature, creatureData),
                ChallengeRating = creatureData.ChallengeRating
            };

            var creaturesRequiringSubcreatures = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, GroupConstants.RequiresSubcreature);

            if (creaturesRequiringSubcreatures.Contains(fullCreature))
                return GetCreaturesWithRandomSubcreature(creature, creatureData);

            return [creature];
        }

        private IEnumerable<EncounterCreature> GetCreaturesWithRandomSubcreature(EncounterCreature sourceCreature, CreatureDataSelection groupData)
        {
            var creatures = new List<EncounterCreature>();

            while (creatures.Sum(c => c.Quantity) < sourceCreature.Quantity)
            {
                var subcreature = GetRandomSubcreature(groupData);
                var creature = creatures.FirstOrDefault(c => Creature.AreEqual(c.Creature.SubCreature, subcreature));

                if (creature == null)
                {
                    creature = new EncounterCreature
                    {
                        ChallengeRating = sourceCreature.ChallengeRating
                    };
                    creature.Creature = new Creature
                    {
                        Key = sourceCreature.Creature.Key,
                        Name = sourceCreature.Creature.Name,
                        Description = sourceCreature.Creature.Description,
                        SubCreature = subcreature,
                    };
                    creature.Quantity = 0;

                    creatures.Add(creature);
                }

                creature.Quantity++;
            }

            return creatures;
        }

        //INFO: A group's name is the creature group of its members, and its challenge rating is theirs
        private Creature GetRandomSubcreature(CreatureDataSelection groupData)
        {
            var subcreatureNames = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, groupData.Name);
            var challengeRatingCreatures = collectionSelector.SelectFrom(Config.Name, TableNameConstants.AverageChallengeRatings, groupData.ChallengeRating);
            var validSubcreatureNames = subcreatureNames.Intersect(challengeRatingCreatures);

            var fullSubcreature = collectionSelector.SelectRandomFrom(validSubcreatureNames);

            var subcreatureData = creatureDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, fullSubcreature);
            return GetCreature(fullSubcreature, subcreatureData);
        }

        public IEnumerable<EncounterCreature> GenerateFor(string encounter)
        {
            var creatureData = collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, encounter);
            var creaturesAndAmounts = encounterFormatter.SelectCreaturesAndAmountsFrom(creatureData);
            var creatures = new List<EncounterCreature>();

            foreach (var kvp in creaturesAndAmounts)
            {
                var creatureName = kvp.Key;
                var amount = kvp.Value;

                var subCreatures = GetCreatures(creatureName, amount);
                creatures.AddRange(subCreatures);
            }

            return creatures;
        }
    }
}
