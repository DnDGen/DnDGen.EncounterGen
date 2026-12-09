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
        private string[] creatures;

        [SetUp]
        public void Setup()
        {
            mockCollectionSelector = new Mock<ICollectionSelector>(MockBehavior.Strict);
            creatureTypeFilter = new CreatureTypeFilter(mockCollectionSelector.Object);

            creatures = ["creature", "other creature", "another creature", "wrong creature"];

            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "type")).Returns(["creature", "other creature"]);
            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "other type")).Returns(["other creature", "another creature"]);
        }

        [Test]
        public void Filter_KeepsAllCreatures_WhenNoTypes()
        {
            var matches = creatureTypeFilter.Filter(creatures, []);
            Assert.That(matches, Is.EqualTo(creatures));
        }

        [Test]
        public void Filter_KeepsCreaturesOfType()
        {
            var matches = creatureTypeFilter.Filter(creatures, ["type"]);
            Assert.That(matches, Is.EqualTo(new[] { "creature", "other creature" }));
        }

        [Test]
        public void Filter_KeepsCreaturesOfAnyType()
        {
            var matches = creatureTypeFilter.Filter(creatures, ["type", "other type"]);
            Assert.That(matches, Is.EqualTo(new[] { "creature", "other creature", "another creature" }));
        }

        [Test]
        public void Filter_KeepsNoCreatures_WhenNoneAreOfType()
        {
            var matches = creatureTypeFilter.Filter(["wrong creature", "other wrong creature"], ["type", "other type"]);
            Assert.That(matches, Is.Empty);
        }

        [Test]
        public void Filter_KeepsRepeatedCreaturesOnce()
        {
            var matches = creatureTypeFilter.Filter(["creature", "wrong creature", "creature"], ["type"]);
            Assert.That(matches, Is.EqualTo(new[] { "creature" }));
        }

        [Test]
        public void Filter_ReadsEachTypeOnce()
        {
            var matches = creatureTypeFilter.Filter(creatures, ["type", "other type"]);
            Assert.That(matches, Is.EqualTo(new[] { "creature", "other creature", "another creature" }));

            mockCollectionSelector.Verify(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "type"), Times.Once);
            mockCollectionSelector.Verify(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "other type"), Times.Once);
        }
    }
}
