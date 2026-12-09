using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Generators
{
    internal class CreatureGenerator(
        ICollectionSelector collectionSelector,
        ICollectionTypeAndAmountSelector typeAndAmountSelector,
        ICollectionDataSelector<CreatureDataSelection> creatureDataSelector) : ICreatureGenerator
    {
        public IEnumerable<EncounterCreaturePrototype> GenerateFor(string encounter)
        {
            var creaturesAndAmounts = typeAndAmountSelector.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, encounter);
            var creatures = new List<EncounterCreaturePrototype>();

            foreach (var creatureAndAmount in creaturesAndAmounts)
            {
                var generatedCreatures = GenerateCreatures(creatureAndAmount.Type, creatureAndAmount.Amount);
                creatures.AddRange(generatedCreatures);
            }

            return creatures;
        }

        private IEnumerable<EncounterCreaturePrototype> GenerateCreatures(string creature, int quantity)
        {
            if (quantity <= 0)
                return [];

            var creatureData = creatureDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, creature);
            if (creatureData.IsGroup)
                return GenerateMembers(creatureData, quantity);

            var prototype = new EncounterCreaturePrototype
            {
                Key = creatureData.Key,
                Name = creatureData.Name,
                Description = creatureData.Description,
                ChallengeRating = creatureData.ChallengeRating,
                IsCharacter = creatureData.IsCharacter,
                CoinRate = creatureData.CoinRate,
                GoodsRate = creatureData.GoodsRate,
                ItemsRate = creatureData.ItemsRate,
                Quantity = quantity,
            };

            return [prototype];
        }

        //INFO: Each creature in a group's quantity is a random member, which may itself be a group.
        //The member keeps its own data, with the group in its description, and repeats merge.
        private List<EncounterCreaturePrototype> GenerateMembers(CreatureDataSelection group, int quantity)
        {
            var members = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, group.Key);
            var creatures = new List<EncounterCreaturePrototype>();

            while (quantity-- > 0)
            {
                var member = collectionSelector.SelectRandomFrom(members);
                var memberCreatures = GenerateCreatures(member, 1);

                foreach (var memberCreature in memberCreatures)
                {
                    memberCreature.Description = JoinDescriptions(memberCreature.Description, group.Description);
                    AddOrMerge(creatures, memberCreature);
                }
            }

            return creatures;
        }

        private static string JoinDescriptions(string memberDescription, string groupDescription)
        {
            if (string.IsNullOrEmpty(memberDescription))
                return groupDescription;

            if (string.IsNullOrEmpty(groupDescription))
                return memberDescription;

            return $"{memberDescription}, {groupDescription}";
        }

        private static void AddOrMerge(List<EncounterCreaturePrototype> creatures, EncounterCreaturePrototype creature)
        {
            foreach (var existing in creatures)
            {
                if (existing.Key == creature.Key && existing.Description == creature.Description)
                {
                    existing.Quantity += creature.Quantity;
                    return;
                }
            }

            creatures.Add(creature);
        }
    }
}
