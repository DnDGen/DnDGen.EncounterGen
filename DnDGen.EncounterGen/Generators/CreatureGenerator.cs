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
        public IEnumerable<RolledCreature> GenerateFor(string encounter)
        {
            var creatureData = collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, encounter);
            var creaturesAndAmounts = encounterFormatter.SelectCreaturesAndAmountsFrom(creatureData);
            var creatures = new List<RolledCreature>();

            foreach (var kvp in creaturesAndAmounts)
            {
                var rolledCreatures = GetCreatures(kvp.Key, kvp.Value);
                creatures.AddRange(rolledCreatures);
            }

            return creatures;
        }

        private IEnumerable<RolledCreature> GetCreatures(string creature, string amountRoll)
        {
            var quantity = dice.Roll(amountRoll).AsSum();
            if (quantity <= 0)
                return [];

            var creatureData = creatureDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, creature);
            var creaturesRequiringSubcreatures = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, GroupConstants.RequiresSubcreature);

            if (creaturesRequiringSubcreatures.Contains(creature))
                return GetCreaturesWithRandomSubcreature(creatureData, quantity);

            var rolledCreature = new RolledCreature
            {
                Creature = creatureData,
                Quantity = quantity,
            };

            return [rolledCreature];
        }

        private IEnumerable<RolledCreature> GetCreaturesWithRandomSubcreature(CreatureDataSelection groupData, int quantity)
        {
            var creatures = new List<RolledCreature>();

            while (quantity-- > 0)
            {
                var subcreature = GetRandomSubcreature(groupData);
                var creature = FindCreatureWithSubcreature(creatures, subcreature);

                if (creature == null)
                {
                    creature = new RolledCreature
                    {
                        Creature = groupData,
                        SubCreature = subcreature,
                    };

                    creatures.Add(creature);
                }

                creature.Quantity++;
            }

            return creatures;
        }

        private static RolledCreature FindCreatureWithSubcreature(IEnumerable<RolledCreature> creatures, CreatureDataSelection subcreature)
        {
            foreach (var creature in creatures)
            {
                if (creature.SubCreature.Key == subcreature.Key)
                    return creature;
            }

            return null;
        }

        //INFO: A group's name is the creature group of its members, and its challenge rating is theirs
        private CreatureDataSelection GetRandomSubcreature(CreatureDataSelection groupData)
        {
            var subcreatures = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, groupData.Name);
            var challengeRatingCreatures = collectionSelector.SelectFrom(Config.Name, TableNameConstants.AverageChallengeRatings, groupData.ChallengeRating);
            var validSubcreatures = subcreatures.Intersect(challengeRatingCreatures);

            var subcreature = collectionSelector.SelectRandomFrom(validSubcreatures);
            return creatureDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, subcreature);
        }
    }
}
