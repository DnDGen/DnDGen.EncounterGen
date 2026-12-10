using DnDGen.CharacterGen.Characters;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Generators.Exceptions;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.TreasureGen;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Unit.Generators
{
    [TestFixture]
    public class EncounterGeneratorTests
    {
        private IEncounterGenerator encounterGenerator;
        private Mock<IEncounterLevelSelector> mockAmountSelector;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private Mock<IEncounterCharacterGenerator> mockEncounterCharacterGenerator;
        private Mock<IEncounterTreasureGenerator> mockEncounterTreasureGenerator;
        private Mock<ICreatureGenerator> mockCreatureGenerator;
        private Mock<IEncounterValidator> mockEncounterValidator;
        private Mock<IEncounterCollectionSelector> mockEncounterCollectionSelector;
        private Treasure treasure;
        private int levelModifier;
        private int actualEncounterLevel;
        private EncounterSpecifications specifications;
        private List<EncounterCreaturePrototype> creatures;
        private List<Treasure> treasures;

        private int EncounterLevel => specifications.Level + levelModifier;

        [SetUp]
        public void Setup()
        {
            mockAmountSelector = new Mock<IEncounterLevelSelector>();
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockEncounterCharacterGenerator = new Mock<IEncounterCharacterGenerator>();
            mockEncounterTreasureGenerator = new Mock<IEncounterTreasureGenerator>();
            mockEncounterValidator = new Mock<IEncounterValidator>();
            mockCreatureGenerator = new Mock<ICreatureGenerator>();
            mockEncounterCollectionSelector = new Mock<IEncounterCollectionSelector>();

            encounterGenerator = new EncounterGenerator(
                mockAmountSelector.Object,
                mockPercentileSelector.Object,
                mockEncounterCharacterGenerator.Object,
                mockEncounterTreasureGenerator.Object,
                mockEncounterValidator.Object,
                mockCreatureGenerator.Object,
                mockEncounterCollectionSelector.Object);

            specifications = new EncounterSpecifications();
            treasure = new Treasure();
            creatures = new List<EncounterCreaturePrototype>();
            treasures = new List<Treasure>();

            levelModifier = 1;
            specifications.Level = 10;
            specifications.Environment = "environment";
            specifications.Temperature = "temperature";
            specifications.TimeOfDay = "time of day";
            treasure.Coin.Quantity = 8765;
            actualEncounterLevel = 12;

            treasures.Add(treasure);

            var creature = new EncounterCreaturePrototype();
            creature.Key = "creature";
            creature.Name = "creature name";
            creature.Description = "creature description";
            creature.ChallengeRating = "challenge rating";
            creature.Quantity = 42;
            creatures.Add(creature);

            mockPercentileSelector.Setup(s => s.SelectFrom<int>(Config.Name, TableNameConstants.EncounterLevelModifiers)).Returns(() => levelModifier);
            mockEncounterCollectionSelector
                .Setup(g => g.SelectRandomEncounterFrom(It.Is<EncounterSpecifications>(es => es.Level == EncounterLevel)))
                .Returns("my encounter");
            mockCreatureGenerator.Setup(g => g.GenerateFor("my encounter", It.IsAny<IEnumerable<string>>())).Returns(creatures);
            mockAmountSelector.Setup(d => d.Select(It.IsAny<IEnumerable<EncounterCreaturePrototype>>(), It.IsAny<IEnumerable<Character>>())).Returns(actualEncounterLevel);

            mockEncounterValidator.Setup(v => v.ValidEncounterExists(specifications)).Returns(true);
            mockEncounterValidator.Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(es => es.Level == EncounterLevel))).Returns(true);

            mockEncounterTreasureGenerator.Setup(g => g.GenerateFor(It.IsAny<IEnumerable<EncounterCreaturePrototype>>(), It.IsAny<int>())).Returns(Enumerable.Empty<Treasure>());
            mockEncounterTreasureGenerator.Setup(g => g.GenerateFor(creatures, actualEncounterLevel)).Returns(treasures);
        }

        private static void AssertCreatures(IEnumerable<EncounterCreature> actual, IEnumerable<EncounterCreaturePrototype> expected)
        {
            var actualCreatures = actual.ToArray();
            var expectedCreatures = expected.ToArray();
            Assert.That(actualCreatures, Has.Length.EqualTo(expectedCreatures.Length));

            for (var i = 0; i < expectedCreatures.Length; i++)
            {
                Assert.That(actualCreatures[i].Name, Is.EqualTo(expectedCreatures[i].Name));
                Assert.That(actualCreatures[i].Description, Is.EqualTo(expectedCreatures[i].Description));
                Assert.That(actualCreatures[i].Quantity, Is.EqualTo(expectedCreatures[i].Quantity));
                Assert.That(actualCreatures[i].ChallengeRating, Is.EqualTo(expectedCreatures[i].ChallengeRating));
            }
        }

        [Test]
        public void GenerateEncounter()
        {
            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.EqualTo("my encounter"));
            Assert.That(encounter.Characters, Is.Empty);
            Assert.That(encounter.AverageDifficulty, Is.EqualTo(DifficultyConstants.VeryDifficult));
            Assert.That(encounter.AverageEncounterLevel, Is.EqualTo(11));
            Assert.That(encounter.ActualDifficulty, Is.EqualTo(DifficultyConstants.VeryDifficult));
            Assert.That(encounter.ActualEncounterLevel, Is.EqualTo(12));
            AssertCreatures(encounter.Creatures, creatures);
            Assert.That(encounter.Treasures, Is.EqualTo(treasures));

            var creature = encounter.Creatures.Single();
            Assert.That(creature.Name, Is.EqualTo("creature name"));
            Assert.That(creature.Description, Is.EqualTo("creature description"));
            Assert.That(creature.Quantity, Is.EqualTo(42));
            Assert.That(creature.ChallengeRating, Is.EqualTo("challenge rating"));
        }

        [TestCase(1, -5, 1)]
        [TestCase(1, -1, 1)]
        [TestCase(1, 0, 1)]
        [TestCase(1, 1, 2)]
        [TestCase(1, 5, 6)]
        [TestCase(2, -5, 1)]
        [TestCase(2, -1, 1)]
        [TestCase(2, 0, 2)]
        [TestCase(2, 1, 3)]
        [TestCase(2, 5, 7)]
        [TestCase(5, -5, 1)]
        [TestCase(5, -1, 4)]
        [TestCase(5, 0, 5)]
        [TestCase(5, 1, 6)]
        [TestCase(5, 5, 10)]
        [TestCase(6, -5, 1)]
        [TestCase(6, -1, 5)]
        [TestCase(6, 0, 6)]
        [TestCase(6, 1, 7)]
        [TestCase(6, 5, 11)]
        [TestCase(10, -5, 5)]
        [TestCase(10, -1, 9)]
        [TestCase(10, 0, 10)]
        [TestCase(10, 1, 11)]
        [TestCase(10, 5, 15)]
        [TestCase(24, -5, 19)]
        [TestCase(24, -1, 23)]
        [TestCase(24, 0, 24)]
        [TestCase(24, 1, 25)]
        [TestCase(24, 5, 29)]
        [TestCase(25, -5, 20)]
        [TestCase(25, -1, 24)]
        [TestCase(25, 0, 25)]
        [TestCase(25, 1, 26)]
        [TestCase(25, 5, 29)]
        [TestCase(29, -5, 24)]
        [TestCase(29, -1, 28)]
        [TestCase(29, 0, 29)]
        [TestCase(29, 1, 29)]
        [TestCase(29, 5, 29)]
        public void ModifiedLevelStaysWithinTheAverageLevels(int target, int modifier, int expected)
        {
            specifications.Level = target;
            levelModifier = modifier;

            mockEncounterValidator.Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(es => es.Level == expected))).Returns(true);
            mockEncounterCollectionSelector
                .Setup(g => g.SelectRandomEncounterFrom(It.Is<EncounterSpecifications>(es => es.Level == expected)))
                .Returns("my encounter");

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter.Description, Is.EqualTo("my encounter"));
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(target));
            Assert.That(encounter.AverageEncounterLevel, Is.EqualTo(expected));
        }

        [Test]
        public void ModifiedLevelIsUsed_WhenItHasEncounters()
        {
            levelModifier = 2;

            mockEncounterValidator.Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(es => es.Level == 12))).Returns(true);
            mockEncounterCollectionSelector
                .Setup(g => g.SelectRandomEncounterFrom(It.Is<EncounterSpecifications>(es => es.Level == 10)))
                .Returns("my target level encounter");
            mockCreatureGenerator.Setup(g => g.GenerateFor("my target level encounter", It.IsAny<IEnumerable<string>>())).Returns(creatures);

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter.Description, Is.EqualTo("my encounter"));
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(10));
            Assert.That(encounter.AverageEncounterLevel, Is.EqualTo(12));
            AssertCreatures(encounter.Creatures, creatures);
            mockPercentileSelector.Verify(s => s.SelectFrom<int>(Config.Name, TableNameConstants.EncounterLevelModifiers), Times.Once);
        }

        [Test]
        public void ModifiedLevelFallsBackToTargetLevel_WhenItHasNoEncounters()
        {
            levelModifier = 2;

            mockEncounterValidator.Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(es => es.Level == 12))).Returns(false);
            mockEncounterCollectionSelector
                .Setup(g => g.SelectRandomEncounterFrom(It.Is<EncounterSpecifications>(es => es.Level == 10)))
                .Returns("my target level encounter");
            mockCreatureGenerator.Setup(g => g.GenerateFor("my target level encounter", It.IsAny<IEnumerable<string>>())).Returns(creatures);

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter.Description, Is.EqualTo("my target level encounter"));
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(10));
            Assert.That(encounter.AverageEncounterLevel, Is.EqualTo(10));
            AssertCreatures(encounter.Creatures, creatures);
            mockPercentileSelector.Verify(s => s.SelectFrom<int>(Config.Name, TableNameConstants.EncounterLevelModifiers), Times.Once);
        }

        [Test]
        public void GenerateEncounterWithCharacters()
        {
            var characters = new[] { new Character(), new Character() };
            mockEncounterCharacterGenerator.Setup(g => g.GenerateFrom(creatures)).Returns(characters);
            mockAmountSelector.Setup(d => d.Select(creatures, characters)).Returns(13);

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.EqualTo("my encounter"));

            var creature = encounter.Creatures.Single();
            Assert.That(creature.Name, Is.EqualTo("creature name"));
            Assert.That(creature.Description, Is.EqualTo("creature description"));
            Assert.That(creature.Quantity, Is.EqualTo(42));
            Assert.That(creature.ChallengeRating, Is.EqualTo("challenge rating"));

            Assert.That(encounter.Characters, Is.EquivalentTo(characters));
            Assert.That(encounter.ActualEncounterLevel, Is.EqualTo(13));
        }

        [Test]
        public void GetTreasure()
        {
            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.EqualTo("my encounter"));
            Assert.That(encounter.Treasures.Single, Is.EqualTo(treasure));
        }

        [Test]
        public void GetTreasureForAllCreatures()
        {
            var otherCreature = new EncounterCreaturePrototype();
            otherCreature.Key = "other creature";
            otherCreature.Name = "other creature name";
            otherCreature.Quantity = 600;
            creatures.Add(otherCreature);

            var otherTreasure = new Treasure();
            otherTreasure.Coin.Quantity = 1337;
            treasures.Add(otherTreasure);

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.EqualTo("my encounter"));
            AssertCreatures(encounter.Creatures, creatures);
            Assert.That(encounter.Creatures.Count, Is.EqualTo(2));
            Assert.That(encounter.Treasures, Is.EqualTo(treasures));
            Assert.That(encounter.Treasures, Contains.Item(treasure));
            Assert.That(encounter.Treasures, Contains.Item(otherTreasure));
            Assert.That(encounter.Treasures.Count, Is.EqualTo(2));
        }


        [Test]
        public void PassesTheCreatureTypesToTheCreatureGenerator()
        {
            specifications.CreatureTypeFilters = ["type", "other type"];

            encounterGenerator.Generate(specifications);
            mockCreatureGenerator.Verify(g => g.GenerateFor("my encounter", specifications.CreatureTypeFilters), Times.Once);
        }

        //INFO: The tables tests make sure every encounter has a creature, and the creature generator makes sure of the creature types.
        //The actual level is not checked: only the target and average levels must be in the specifications' range, and TreasureGen accepts any level
        [Test]
        public void GeneratesTheEncounterOnce()
        {
            specifications.CreatureTypeFilters = ["type"];
            mockAmountSelector.Setup(d => d.Select(It.IsAny<IEnumerable<EncounterCreaturePrototype>>(), It.IsAny<IEnumerable<Character>>())).Returns(31);

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter.Description, Is.EqualTo("my encounter"));
            Assert.That(encounter.ActualEncounterLevel, Is.EqualTo(31));
            AssertCreatures(encounter.Creatures, creatures);
            mockPercentileSelector.Verify(s => s.SelectFrom<int>(Config.Name, TableNameConstants.EncounterLevelModifiers), Times.Once);
            mockEncounterCollectionSelector.Verify(s => s.SelectRandomEncounterFrom(It.IsAny<EncounterSpecifications>()), Times.Once);
            mockCreatureGenerator.Verify(g => g.GenerateFor(It.IsAny<string>(), It.IsAny<IEnumerable<string>>()), Times.Once);
        }

        [Test]
        public void Generate_Throws_WhenNoEncounterIsValid()
        {
            mockEncounterValidator.Setup(v => v.ValidEncounterExists(specifications)).Returns(false);

            Assert.That(() => encounterGenerator.Generate(specifications), Throws.InstanceOf<ImpossibleEncounterException>());
            mockEncounterCollectionSelector.Verify(s => s.SelectRandomEncounterFrom(It.IsAny<EncounterSpecifications>()), Times.Never);
            mockCreatureGenerator.Verify(g => g.GenerateFor(It.IsAny<string>(), It.IsAny<IEnumerable<string>>()), Times.Never);
        }
    }
}
