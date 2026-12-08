using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using Moq;
using NUnit.Framework;

namespace DnDGen.EncounterGen.Tests.Unit.Selectors
{
    [TestFixture]
    public class CreatureTypeFilterTests
    {
        private ICreatureTypeFilter creatureTypeFilter;
        private Mock<ICollectionSelector> mockCollectionSelector;

        [SetUp]
        public void Setup()
        {
            mockCollectionSelector = new Mock<ICollectionSelector>(MockBehavior.Strict);
            creatureTypeFilter = new CreatureTypeFilter(mockCollectionSelector.Object);

            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "type")).Returns(["creature", "other creature"]);
            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "other type")).Returns(["other creature", "another creature"]);
        }

        [Test]
        public void Matches_AnyCreature_WhenNoTypes()
        {
            var matches = creatureTypeFilter.Matches("wrong creature", []);
            Assert.That(matches, Is.True);
        }

        [TestCase("creature", true)]
        [TestCase("other creature", true)]
        [TestCase("another creature", false)]
        [TestCase("wrong creature", false)]
        public void Matches_CreatureOfType(string creature, bool expected)
        {
            var matches = creatureTypeFilter.Matches(creature, ["type"]);
            Assert.That(matches, Is.EqualTo(expected));
        }

        [TestCase("creature", true)]
        [TestCase("other creature", true)]
        [TestCase("another creature", true)]
        [TestCase("wrong creature", false)]
        public void Matches_CreatureOfAnyType(string creature, bool expected)
        {
            var matches = creatureTypeFilter.Matches(creature, ["type", "other type"]);
            Assert.That(matches, Is.EqualTo(expected));
        }
    }
}
