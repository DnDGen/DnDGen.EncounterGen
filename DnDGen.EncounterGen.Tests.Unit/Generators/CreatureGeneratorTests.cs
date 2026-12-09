using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Models;
using DnDGen.Infrastructure.Selectors.Collections;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Unit.Generators
{
    [TestFixture]
    public class CreatureGeneratorTests
    {
        private ICreatureGenerator creatureGenerator;
        private Mock<ICollectionSelector> mockCollectionSelector;
        private Mock<ICollectionTypeAndAmountSelector> mockTypeAndAmountSelector;
        private List<TypeAndAmountDataSelection> encounterCreatures;
        private List<string> requiresSubcreature;
        private Mock<ICollectionDataSelector<CreatureDataSelection>> mockCreatureDataSelector;
        private Dictionary<string, List<string>> challengeRatings;
        private Dictionary<string, CreatureDataSelection> creatureData;

        [SetUp]
        public void Setup()
        {
            mockCollectionSelector = new Mock<ICollectionSelector>();
            mockTypeAndAmountSelector = new Mock<ICollectionTypeAndAmountSelector>();
            mockCreatureDataSelector = new Mock<ICollectionDataSelector<CreatureDataSelection>>();

            creatureGenerator = new CreatureGenerator(
                mockCollectionSelector.Object,
                mockTypeAndAmountSelector.Object,
                mockCreatureDataSelector.Object);

            encounterCreatures = [];
            requiresSubcreature = [];
            challengeRatings = [];
            creatureData = [];

            AddEncounterCreature("creature", 42);
            AddChallengeRating("creature", "challenge rating");

            mockTypeAndAmountSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, "my encounter"))
                .Returns(encounterCreatures);

            mockCollectionSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.AverageChallengeRatings, It.IsAny<string>()))
                .Returns((string a, string t, string g) => challengeRatings.ContainsKey(g) ? challengeRatings[g] : Enumerable.Empty<string>());
            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, GroupConstants.RequiresSubcreature)).Returns(requiresSubcreature);
            mockCollectionSelector.Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>())).Returns((IEnumerable<string> c) => c.Last());

            mockCreatureDataSelector
                .Setup(s => s.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, It.IsAny<string>()))
                .Returns((string a, string t, string c) => creatureData[c]);
        }

        private void AddChallengeRating(string creature, string cr)
        {
            challengeRatings[creature] = [cr];

            if (!challengeRatings.ContainsKey(cr))
                challengeRatings[cr] = [];

            challengeRatings[cr].Add(creature);

            if (!creatureData.ContainsKey(creature))
                creatureData[creature] = new CreatureDataSelection { Key = creature, Name = $"{creature} name", Description = $"{creature} description" };

            creatureData[creature].ChallengeRating = cr;
        }

        private void AddEncounterCreature(string creature, int quantity)
        {
            var selection = new TypeAndAmountDataSelection
            {
                Type = creature,
                Roll = $"{creature} roll",
                AmountAsDouble = quantity,
            };

            encounterCreatures.Add(selection);
        }

        private static int GetIndex(int count) => (count % 6) switch
        {
            0 or 2 or 3 => 0,
            1 or 4 or 5 => 1,
            _ => 0,
        };

        [Test]
        public void GenerateForEncounter_GenerateCreatures()
        {
            var creatures = creatureGenerator.GenerateFor("my encounter");
            Assert.That(creatures, Is.Not.Null);
            Assert.That(creatures, Is.Not.Empty);

            var creature = creatures.Single();
            Assert.That(creature.Creature.Key, Is.EqualTo("creature"));
            Assert.That(creature.Creature.Name, Is.EqualTo("creature name"));
            Assert.That(creature.Creature.Description, Is.EqualTo("creature description"));
            Assert.That(creature.SubCreature, Is.Null);
            Assert.That(creature.Quantity, Is.EqualTo(42));
            Assert.That(creature.Creature.ChallengeRating, Is.EqualTo("challenge rating"));
        }

        [TestCase(-1, false)]
        [TestCase(0, false)]
        [TestCase(1, true)]
        [TestCase(2, true)]
        [TestCase(42, true)]
        public void GenerateForEncounter_DropsCreaturesWithNoQuantity(int quantity, bool kept)
        {
            encounterCreatures[0].AmountAsDouble = quantity;
            AddEncounterCreature("other creature", 69);
            AddChallengeRating("other creature", "other challenge rating");

            var creatures = creatureGenerator.GenerateFor("my encounter");
            var keys = creatures.Select(c => c.Creature.Key);

            if (kept)
                Assert.That(keys, Is.EqualTo(new[] { "creature", "other creature" }));
            else
                Assert.That(keys, Is.EqualTo(new[] { "other creature" }));

            var creature = creatures.Last();
            Assert.That(creature.Creature.Name, Is.EqualTo("other creature name"));
            Assert.That(creature.Creature.Description, Is.EqualTo("other creature description"));
            Assert.That(creature.SubCreature, Is.Null);
            Assert.That(creature.Quantity, Is.EqualTo(69));
            Assert.That(creature.Creature.ChallengeRating, Is.EqualTo("other challenge rating"));
        }

        [Test]
        public void GenerateForEncounter_SetSubcreatureIsNotASubcreature()
        {
            var creatures = creatureGenerator.GenerateFor("my encounter");
            Assert.That(creatures, Is.Not.Null);
            Assert.That(creatures, Is.Not.Empty);

            var creature = creatures.Single();
            Assert.That(creature.Creature.Key, Is.EqualTo("creature"));
            Assert.That(creature.Creature.Name, Is.EqualTo("creature name"));
            Assert.That(creature.Creature.Description, Is.EqualTo("creature description"));
            Assert.That(creature.SubCreature, Is.Null);
            Assert.That(creature.Quantity, Is.EqualTo(42));
            Assert.That(creature.Creature.ChallengeRating, Is.EqualTo("challenge rating"));
        }

        [Test]
        public void GenerateForEncounter_CreatureWithRandomSubcreature_PicksFromItsGroupAtItsChallengeRating()
        {
            requiresSubcreature.Add("creature");

            var subcreatures = new[] { "wrong creature", "other creature" };
            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "creature name")).Returns(subcreatures);

            mockCollectionSelector.SetupSequence(s => s.SelectRandomFrom(subcreatures)).Returns(subcreatures.First()).Returns(subcreatures.Last());

            AddChallengeRating("other creature", "challenge rating");
            AddChallengeRating("wrong creature", "wrong challenge rating");
            AddChallengeRating("creature", "challenge rating");

            var creatures = creatureGenerator.GenerateFor("my encounter");
            Assert.That(creatures, Is.Not.Null);
            Assert.That(creatures, Is.Not.Empty);

            var creature = creatures.Single();
            Assert.That(creature.Creature.Key, Is.EqualTo("creature"));
            Assert.That(creature.Creature.Name, Is.EqualTo("creature name"));
            Assert.That(creature.SubCreature.Key, Is.EqualTo("other creature"));
            Assert.That(creature.SubCreature.Name, Is.EqualTo("other creature name"));
            Assert.That(creature.SubCreature.Description, Is.EqualTo("other creature description"));
            Assert.That(creature.Quantity, Is.EqualTo(42));
            Assert.That(creature.Creature.ChallengeRating, Is.EqualTo("challenge rating"));
        }

        [Test]
        public void GenerateForEncounter_CreatureWithRandomSubcreatureShouldPickNewSubtypeForEachInQuantity()
        {
            requiresSubcreature.Add("creature");

            var subcreatures = new[] { "other creature", "random creature" };
            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "creature name")).Returns(subcreatures);

            var count = 0;
            mockCollectionSelector.Setup(s => s.SelectRandomFrom(subcreatures)).Returns((IEnumerable<string> c) => c.ElementAt(GetIndex(count++)));

            AddChallengeRating("other creature", "challenge rating");
            AddChallengeRating("wrong creature", "wrong challenge rating");
            AddChallengeRating("random creature", "challenge rating");
            AddChallengeRating("creature", "challenge rating");

            var creatures = creatureGenerator.GenerateFor("my encounter");
            Assert.That(creatures, Is.Not.Null);
            Assert.That(creatures, Is.Not.Empty);
            Assert.That(creatures.Count, Is.EqualTo(2));

            var first = creatures.First();
            Assert.That(first.Creature.Key, Is.EqualTo("creature"));
            Assert.That(first.Creature.Name, Is.EqualTo("creature name"));
            Assert.That(first.SubCreature.Key, Is.EqualTo("other creature"));
            Assert.That(first.SubCreature.Name, Is.EqualTo("other creature name"));
            Assert.That(first.Quantity, Is.EqualTo(21));
            Assert.That(first.Creature.ChallengeRating, Is.EqualTo("challenge rating"));

            var last = creatures.Last();
            Assert.That(last.Creature.Key, Is.EqualTo("creature"));
            Assert.That(last.Creature.Name, Is.EqualTo("creature name"));
            Assert.That(last.SubCreature.Key, Is.EqualTo("random creature"));
            Assert.That(last.SubCreature.Name, Is.EqualTo("random creature name"));
            Assert.That(last.Quantity, Is.EqualTo(21));
            Assert.That(last.Creature.ChallengeRating, Is.EqualTo("challenge rating"));
        }

        [Test]
        public void GenerateForEncounter_GetMultipleCreatures()
        {
            AddEncounterCreature("other creature", 600);

            AddChallengeRating("other creature", "other challenge rating");

            var creatures = creatureGenerator.GenerateFor("my encounter");
            Assert.That(creatures, Is.Not.Null);
            Assert.That(creatures, Is.Not.Empty);

            var creature = creatures.Single(c => c.Creature.Key == "creature");
            var otherCreature = creatures.Single(c => c.Creature.Key == "other creature");
            Assert.That(creature.Quantity, Is.EqualTo(42));
            Assert.That(creature.Creature.ChallengeRating, Is.EqualTo("challenge rating"));
            Assert.That(otherCreature.Quantity, Is.EqualTo(600));
            Assert.That(otherCreature.Creature.ChallengeRating, Is.EqualTo("other challenge rating"));
        }

    }
}
