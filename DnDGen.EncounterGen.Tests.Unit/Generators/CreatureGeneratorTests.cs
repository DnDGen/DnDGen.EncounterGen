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
        private Mock<ICollectionDataSelector<CreatureDataSelection>> mockCreatureDataSelector;
        private Mock<ICreatureTypeFilter> mockCreatureTypeFilter;
        private List<TypeAndAmountDataSelection> encounterCreatures;
        private Dictionary<string, CreatureDataSelection> creatureData;

        [SetUp]
        public void Setup()
        {
            mockCollectionSelector = new Mock<ICollectionSelector>();
            mockTypeAndAmountSelector = new Mock<ICollectionTypeAndAmountSelector>();
            mockCreatureDataSelector = new Mock<ICollectionDataSelector<CreatureDataSelection>>();
            mockCreatureTypeFilter = new Mock<ICreatureTypeFilter>();

            creatureGenerator = new CreatureGenerator(
                mockCollectionSelector.Object,
                mockTypeAndAmountSelector.Object,
                mockCreatureDataSelector.Object,
                mockCreatureTypeFilter.Object);

            encounterCreatures = [];
            creatureData = [];

            AddEncounterCreature("creature", 42);
            AddCreatureData("creature");

            mockTypeAndAmountSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, "my encounter"))
                .Returns(encounterCreatures);
            mockCollectionSelector
                .Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>()))
                .Returns((IEnumerable<string> c) => c.Last());
            mockCreatureDataSelector
                .Setup(s => s.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, It.IsAny<string>()))
                .Returns((string a, string t, string c) => creatureData[c]);
            mockCreatureTypeFilter
                .Setup(f => f.Filter(It.IsAny<IEnumerable<string>>(), new[] { "type" }))
                .Returns((IEnumerable<string> cc, IEnumerable<string> tt) => cc.Where(c => c.Contains("typed")).ToArray());
        }

        private CreatureDataSelection AddCreatureData(string creature)
        {
            creatureData[creature] = new CreatureDataSelection
            {
                Key = creature,
                Name = $"{creature} name",
                Description = $"{creature} description",
                ChallengeRating = $"{creature} challenge rating",
                CoinRate = 1.2,
                GoodsRate = 3.4,
                ItemsRate = 5.6,
            };

            return creatureData[creature];
        }

        private void MakeGroup(string group, string description, params string[] members)
        {
            var data = creatureData[group];
            data.Description = description;
            data.IsGroup = true;
            data.CoinRate = 0;
            data.GoodsRate = 0;
            data.ItemsRate = 0;

            mockCollectionSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, group))
                .Returns(members);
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

        private void AssertPrototype(EncounterCreaturePrototype prototype, string key, string description, int quantity)
        {
            var data = creatureData[key];
            Assert.That(prototype.Key, Is.EqualTo(key));
            Assert.That(prototype.Name, Is.EqualTo(data.Name));
            Assert.That(prototype.Description, Is.EqualTo(description));
            Assert.That(prototype.ChallengeRating, Is.EqualTo(data.ChallengeRating));
            Assert.That(prototype.IsCharacter, Is.EqualTo(data.IsCharacter));
            Assert.That(prototype.CoinRate, Is.EqualTo(data.CoinRate));
            Assert.That(prototype.GoodsRate, Is.EqualTo(data.GoodsRate));
            Assert.That(prototype.ItemsRate, Is.EqualTo(data.ItemsRate));
            Assert.That(prototype.Quantity, Is.EqualTo(quantity));
        }

        [Test]
        public void GenerateFor_GeneratesCreature()
        {
            var creatures = creatureGenerator.GenerateFor("my encounter", []);
            Assert.That(creatures, Is.Not.Null);

            var creature = creatures.Single();
            AssertPrototype(creature, "creature", "creature description", 42);
        }

        [Test]
        public void GenerateFor_GeneratesCharacter()
        {
            creatureData["creature"].IsCharacter = true;

            var creatures = creatureGenerator.GenerateFor("my encounter", []);
            var creature = creatures.Single();
            AssertPrototype(creature, "creature", "creature description", 42);
            Assert.That(creature.IsCharacter, Is.True);
        }

        [TestCase(-1, false)]
        [TestCase(0, false)]
        [TestCase(1, true)]
        [TestCase(2, true)]
        [TestCase(42, true)]
        public void GenerateFor_DropsCreaturesWithNoQuantity(int quantity, bool kept)
        {
            encounterCreatures[0].AmountAsDouble = quantity;
            AddEncounterCreature("other creature", 69);
            AddCreatureData("other creature");

            var creatures = creatureGenerator.GenerateFor("my encounter", []);
            var keys = creatures.Select(c => c.Key);

            if (kept)
                Assert.That(keys, Is.EqualTo(new[] { "creature", "other creature" }));
            else
                Assert.That(keys, Is.EqualTo(new[] { "other creature" }));

            var creature = creatures.Last();
            AssertPrototype(creature, "other creature", "other creature description", 69);
        }

        [Test]
        public void GenerateFor_GeneratesMultipleCreatures()
        {
            AddEncounterCreature("other creature", 600);
            AddCreatureData("other creature");

            var creatures = creatureGenerator.GenerateFor("my encounter", []).ToArray();
            Assert.That(creatures, Has.Length.EqualTo(2));
            AssertPrototype(creatures[0], "creature", "creature description", 42);
            AssertPrototype(creatures[1], "other creature", "other creature description", 600);
        }

        [Test]
        public void GenerateFor_Group_GeneratesARandomMember()
        {
            encounterCreatures[0].AmountAsDouble = 1;
            AddCreatureData("member");
            AddCreatureData("other member");
            MakeGroup("creature", "group description", "member", "other member");

            mockCollectionSelector
                .Setup(s => s.SelectRandomFrom(new[] { "member", "other member" }))
                .Returns("member");

            var creatures = creatureGenerator.GenerateFor("my encounter", []);
            var creature = creatures.Single();
            AssertPrototype(creature, "member", "member description, group description", 1);
        }

        [Test]
        public void GenerateFor_Group_PicksAMemberForEachInQuantity_AndMergesRepeats()
        {
            encounterCreatures[0].AmountAsDouble = 5;
            AddCreatureData("member");
            AddCreatureData("other member");
            MakeGroup("creature", "group description", "member", "other member");

            mockCollectionSelector
                .SetupSequence(s => s.SelectRandomFrom(new[] { "member", "other member" }))
                .Returns("other member")
                .Returns("member")
                .Returns("other member")
                .Returns("other member")
                .Returns("member");

            var creatures = creatureGenerator.GenerateFor("my encounter", []).ToArray();
            Assert.That(creatures, Has.Length.EqualTo(2));
            AssertPrototype(creatures[0], "other member", "other member description, group description", 3);
            AssertPrototype(creatures[1], "member", "member description, group description", 2);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void GenerateFor_Group_WithNoQuantity_GeneratesNoMembers(int quantity)
        {
            encounterCreatures[0].AmountAsDouble = quantity;
            AddCreatureData("member");
            MakeGroup("creature", "group description", "member");

            var creatures = creatureGenerator.GenerateFor("my encounter", []);
            Assert.That(creatures, Is.Empty);
            mockCollectionSelector.Verify(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>()), Times.Never);
        }

        [Test]
        public void GenerateFor_Group_MemberIsACharacter()
        {
            encounterCreatures[0].AmountAsDouble = 2;
            var member = AddCreatureData("member");
            member.IsCharacter = true;
            MakeGroup("creature", "group description", "member");

            var creatures = creatureGenerator.GenerateFor("my encounter", []);
            var creature = creatures.Single();
            AssertPrototype(creature, "member", "member description, group description", 2);
            Assert.That(creature.IsCharacter, Is.True);
        }

        [Test]
        public void GenerateFor_Group_MemberIsAGroup()
        {
            encounterCreatures[0].AmountAsDouble = 3;
            AddCreatureData("inner group");
            AddCreatureData("member");
            MakeGroup("creature", "group description", "inner group");
            MakeGroup("inner group", "inner group description", "member");

            var creatures = creatureGenerator.GenerateFor("my encounter", []);
            var creature = creatures.Single();
            AssertPrototype(creature, "member", "member description, inner group description, group description", 3);
        }

        [Test]
        public void GenerateFor_Group_SameMemberOfDifferentInnerGroupsIsNotMerged()
        {
            encounterCreatures[0].AmountAsDouble = 3;
            AddCreatureData("inner group");
            AddCreatureData("other inner group");
            AddCreatureData("member");
            MakeGroup("creature", "group description", "inner group", "other inner group");
            MakeGroup("inner group", "inner group description", "member");
            MakeGroup("other inner group", "other inner group description", "member");

            mockCollectionSelector
                .SetupSequence(s => s.SelectRandomFrom(new[] { "inner group", "other inner group" }))
                .Returns("inner group")
                .Returns("other inner group")
                .Returns("inner group");

            var creatures = creatureGenerator.GenerateFor("my encounter", []).ToArray();
            Assert.That(creatures, Has.Length.EqualTo(2));
            AssertPrototype(creatures[0], "member", "member description, inner group description, group description", 2);
            AssertPrototype(creatures[1], "member", "member description, other inner group description, group description", 1);
        }

        [TestCase("", "", "")]
        [TestCase("member description", "", "member description")]
        [TestCase("", "group description", "group description")]
        [TestCase("member description", "group description", "member description, group description")]
        public void GenerateFor_Group_JoinsTheMemberDescriptionWithTheGroupDescription(string memberDescription, string groupDescription, string expected)
        {
            encounterCreatures[0].AmountAsDouble = 1;
            var member = AddCreatureData("member");
            member.Description = memberDescription;
            MakeGroup("creature", groupDescription, "member");

            var creatures = creatureGenerator.GenerateFor("my encounter", []);
            var creature = creatures.Single();
            AssertPrototype(creature, "member", expected, 1);
        }

        [Test]
        public void GenerateFor_Group_MemberIsNotMergedWithTheSameCreatureOutsideTheGroup()
        {
            AddEncounterCreature("group", 2);
            AddCreatureData("group");
            MakeGroup("group", "group description", "creature");

            var creatures = creatureGenerator.GenerateFor("my encounter", []).ToArray();
            Assert.That(creatures, Has.Length.EqualTo(2));
            AssertPrototype(creatures[0], "creature", "creature description", 42);
            AssertPrototype(creatures[1], "creature", "creature description, group description", 2);
        }

        [Test]
        public void GenerateFor_WithoutCreatureTypes_DoesNotFilter()
        {
            creatureGenerator.GenerateFor("my encounter", []);
            mockCreatureTypeFilter.Verify(f => f.Filter(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>()), Times.Never);
        }

        [Test]
        public void GenerateFor_WithCreatureTypes_KeepsTheRoll_WhenACreatureOfTheTypesRolled()
        {
            AddEncounterCreature("typed creature", 2);
            AddCreatureData("typed creature");
            AddEncounterCreature("other typed creature", 0);
            AddCreatureData("other typed creature");

            var creatures = creatureGenerator.GenerateFor("my encounter", ["type"]).ToArray();
            Assert.That(creatures, Has.Length.EqualTo(2));
            AssertPrototype(creatures[0], "creature", "creature description", 42);
            AssertPrototype(creatures[1], "typed creature", "typed creature description", 2);
        }

        [Test]
        public void GenerateFor_WithCreatureTypes_SetsOneCreatureOfTheTypesTo1_WhenNoneRolled()
        {
            AddEncounterCreature("typed creature", 0);
            AddCreatureData("typed creature");
            AddEncounterCreature("other typed creature", -1);
            AddCreatureData("other typed creature");

            var creatures = creatureGenerator.GenerateFor("my encounter", ["type"]).ToArray();
            Assert.That(creatures, Has.Length.EqualTo(2));
            AssertPrototype(creatures[0], "creature", "creature description", 42);
            AssertPrototype(creatures[1], "other typed creature", "other typed creature description", 1);
            mockCollectionSelector.Verify(s => s.SelectRandomFrom(It.Is<IEnumerable<string>>(c => c.SequenceEqual(new[] { "typed creature", "other typed creature" }))), Times.Once);
        }

        [Test]
        public void GenerateFor_WithCreatureTypes_SetGroupGeneratesOneMember()
        {
            AddEncounterCreature("typed group", 0);
            AddCreatureData("typed group");
            AddCreatureData("member");
            MakeGroup("typed group", "group description", "member");

            var creatures = creatureGenerator.GenerateFor("my encounter", ["type"]).ToArray();
            Assert.That(creatures, Has.Length.EqualTo(2));
            AssertPrototype(creatures[0], "creature", "creature description", 42);
            AssertPrototype(creatures[1], "member", "member description, group description", 1);
        }
    }
}
