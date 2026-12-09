using DnDGen.CharacterGen.Characters;
using DnDGen.EncounterGen.Generators;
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
        private Mock<ICreatureTypeFilter> mockCreatureTypeFilter;
        private Mock<IEncounterCollectionSelector> mockEncounterCollectionSelector;
        private Treasure treasure;
        private int levelModifier;
        private int actualEncounterLevel;
        private EncounterSpecifications specifications;
        private List<RolledCreature> creatures;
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
            mockCreatureTypeFilter = new Mock<ICreatureTypeFilter>();
            mockCreatureGenerator = new Mock<ICreatureGenerator>();
            mockEncounterCollectionSelector = new Mock<IEncounterCollectionSelector>();

            encounterGenerator = new EncounterGenerator(
                mockAmountSelector.Object,
                mockPercentileSelector.Object,
                mockEncounterCharacterGenerator.Object,
                mockEncounterTreasureGenerator.Object,
                mockEncounterValidator.Object,
                mockCreatureTypeFilter.Object,
                mockCreatureGenerator.Object,
                mockEncounterCollectionSelector.Object);

            specifications = new EncounterSpecifications();
            treasure = new Treasure();
            creatures = new List<RolledCreature>();
            treasures = new List<Treasure>();

            levelModifier = 1;
            specifications.Level = 10;
            specifications.Environment = "environment";
            specifications.Temperature = "temperature";
            specifications.TimeOfDay = "time of day";
            treasure.Coin.Quantity = 8765;
            actualEncounterLevel = 12;

            treasures.Add(treasure);

            var creature = new RolledCreature();
            creature.Creature.Key = "creature";
            creature.Creature.Name = "creature name";
            creature.Creature.Description = "creature description";
            creature.Creature.ChallengeRating = "challenge rating";
            creature.Quantity = 42;
            creatures.Add(creature);

            mockPercentileSelector.Setup(s => s.SelectFrom<int>(Config.Name, TableNameConstants.EncounterLevelModifiers)).Returns(() => levelModifier);
            mockEncounterCollectionSelector
                .Setup(g => g.SelectRandomEncounterFrom(It.Is<EncounterSpecifications>(es => es.Level == EncounterLevel)))
                .Returns("my encounter");
            mockCreatureGenerator.Setup(g => g.GenerateFor("my encounter")).Returns(creatures);
            mockAmountSelector.Setup(d => d.Select(It.IsAny<IEnumerable<RolledCreature>>(), It.IsAny<IEnumerable<Character>>())).Returns(actualEncounterLevel);

            mockEncounterValidator.Setup(v => v.ValidEncounterExists(specifications)).Returns(true);
            mockEncounterValidator.Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(es => es.Level == EncounterLevel))).Returns(true);
            mockCreatureTypeFilter
                .Setup(f => f.Filter(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>()))
                .Returns((IEnumerable<string> cc, IEnumerable<string> tt) => cc.Where(c => !c.Contains("wrong")));

            mockEncounterTreasureGenerator.Setup(g => g.GenerateFor(It.IsAny<IEnumerable<RolledCreature>>(), It.IsAny<int>())).Returns(Enumerable.Empty<Treasure>());
            mockEncounterTreasureGenerator.Setup(g => g.GenerateFor(creatures, actualEncounterLevel)).Returns(treasures);
        }

        private static void AssertCreatures(IEnumerable<EncounterCreature> actual, IEnumerable<RolledCreature> expected)
        {
            var actualCreatures = actual.ToArray();
            var expectedCreatures = expected.ToArray();
            Assert.That(actualCreatures, Has.Length.EqualTo(expectedCreatures.Length));

            for (var i = 0; i < expectedCreatures.Length; i++)
            {
                Assert.That(actualCreatures[i].Creature.Name, Is.EqualTo(expectedCreatures[i].Creature.Name));
                Assert.That(actualCreatures[i].Creature.Description, Is.EqualTo(expectedCreatures[i].Creature.Description));
                Assert.That(actualCreatures[i].Creature.SubCreature?.Name, Is.EqualTo(expectedCreatures[i].SubCreature?.Name));
                Assert.That(actualCreatures[i].Creature.SubCreature?.Description, Is.EqualTo(expectedCreatures[i].SubCreature?.Description));
                Assert.That(actualCreatures[i].Quantity, Is.EqualTo(expectedCreatures[i].Quantity));
                Assert.That(actualCreatures[i].ChallengeRating, Is.EqualTo(expectedCreatures[i].Creature.ChallengeRating));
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
            Assert.That(creature.Creature.Name, Is.EqualTo("creature name"));
            Assert.That(creature.Creature.Description, Is.EqualTo("creature description"));
            Assert.That(creature.Creature.SubCreature, Is.Null);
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
            mockCreatureGenerator.Setup(g => g.GenerateFor("my target level encounter")).Returns(creatures);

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
            mockCreatureGenerator.Setup(g => g.GenerateFor("my target level encounter")).Returns(creatures);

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
            Assert.That(creature.Creature.Name, Is.EqualTo("creature name"));
            Assert.That(creature.Creature.Description, Is.EqualTo("creature description"));
            Assert.That(creature.Creature.SubCreature, Is.Null);
            Assert.That(creature.Quantity, Is.EqualTo(42));
            Assert.That(creature.ChallengeRating, Is.EqualTo("challenge rating"));

            Assert.That(encounter.Characters, Is.EquivalentTo(characters));
            Assert.That(encounter.ActualEncounterLevel, Is.EqualTo(13));
        }

        [Test]
        public void GenerateEncounterWithSubcreature()
        {
            creatures[0].SubCreature = new CreatureDataSelection
            {
                Key = "subcreature",
                Name = "subcreature name",
                Description = "subcreature description",
                ChallengeRating = "subcreature challenge rating",
            };

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter, Is.Not.Null);

            var creature = encounter.Creatures.Single();
            Assert.That(creature.Creature.Name, Is.EqualTo("creature name"));
            Assert.That(creature.Creature.Description, Is.EqualTo("creature description"));
            Assert.That(creature.Creature.SubCreature.Name, Is.EqualTo("subcreature name"));
            Assert.That(creature.Creature.SubCreature.Description, Is.EqualTo("subcreature description"));
            Assert.That(creature.Creature.SubCreature.SubCreature, Is.Null);
            Assert.That(creature.Quantity, Is.EqualTo(42));
            Assert.That(creature.ChallengeRating, Is.EqualTo("challenge rating"));
        }

        //INFO: This may occur if an encounter has a chance of a creature occurring that matches a filter
        //Example: % chance of having a dragon in the encounter, so enocunter matches filter, but when actually generating, no dragon.
        //Therefore, regenerate the entire encounter
        [Test]
        public void RerollEncounter_IfEncounterCreaturesDoNotMatchFilters_SameEncounter()
        {
            mockCreatureGenerator
                .SetupSequence(g => g.GenerateFor("my encounter"))
                .Returns(new[] { new RolledCreature { Creature = new CreatureDataSelection { Key = "wrong creature", Name = "wrong creature name" }, Quantity = 666 } })
                .Returns(creatures);

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.EqualTo("my encounter"));

            var creature = encounter.Creatures.Single();
            Assert.That(creature.Creature.Name, Is.EqualTo("creature name"));
            Assert.That(creature.Quantity, Is.EqualTo(42));
            Assert.That(creature.ChallengeRating, Is.EqualTo("challenge rating"));
            Assert.That(encounter.Characters, Is.Empty);

            mockCreatureGenerator.Verify(g => g.GenerateFor("my encounter"), Times.Exactly(2));
        }

        [Test]
        public void RerollEncounter_IfEncounterCreaturesDoNotMatchFilters_DifferentEncounter()
        {
            mockEncounterCollectionSelector
                .SetupSequence(g => g.SelectRandomEncounterFrom(It.Is<EncounterSpecifications>(es => es.Level == EncounterLevel)))
                .Returns("my encounter")
                .Returns("my other encounter");

            var wrongCreatures = new[]
            {
                new RolledCreature(),
                new RolledCreature(),
            };

            wrongCreatures[0].Creature.Key = "wrong creature";
            wrongCreatures[0].Creature.Name = "wrong creature name";
            wrongCreatures[0].Quantity = 42;
            wrongCreatures[1].Creature.Key = "other wrong creature";
            wrongCreatures[1].Creature.Name = "other wrong creature name";
            wrongCreatures[1].Quantity = 666;

            var otherCreatures = new[]
            {
                new RolledCreature(),
            };

            otherCreatures[0].Creature.Key = "other creature";
            otherCreatures[0].Creature.Name = "other creature name";
            otherCreatures[0].Quantity = 600;

            mockCreatureGenerator
                .Setup(s => s.GenerateFor("my encounter"))
                .Returns(wrongCreatures);

            mockCreatureGenerator
                .Setup(s => s.GenerateFor("my other encounter"))
                .Returns(otherCreatures);

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.EqualTo("my other encounter"));
            AssertCreatures(encounter.Creatures, otherCreatures);

            var creature = encounter.Creatures.Single();
            Assert.That(creature.Creature.Name, Is.EqualTo("other creature name"));
            Assert.That(creature.Quantity, Is.EqualTo(600));
            Assert.That(encounter.Characters, Is.Empty);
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
            var otherCreature = new RolledCreature();
            otherCreature.Creature.Key = "other creature";
            otherCreature.Creature.Name = "other creature name";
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
        public void RedrawLevelModifier_WhenEncounterIsRegeneratedForFilter()
        {
            specifications.CreatureTypeFilters = new[] { "filter" };

            var wrongCreatures = new[]
            {
                new RolledCreature(),
                new RolledCreature(),
            };

            wrongCreatures[0].Creature.Key = "wrong creature";
            wrongCreatures[0].Creature.Name = "wrong creature name";
            wrongCreatures[0].Quantity = 42;
            wrongCreatures[1].Creature.Key = "other wrong creature";
            wrongCreatures[1].Creature.Name = "other wrong creature name";
            wrongCreatures[1].Quantity = 666;

            var otherCreatures = new[]
            {
                new RolledCreature(),
            };

            otherCreatures[0].Creature.Key = "other creature";
            otherCreatures[0].Creature.Name = "other creature name";
            otherCreatures[0].Quantity = 600;

            mockPercentileSelector
                .SetupSequence(s => s.SelectFrom<int>(Config.Name, TableNameConstants.EncounterLevelModifiers))
                .Returns(-4)
                .Returns(4);

            mockEncounterCollectionSelector
                .Setup(g => g.SelectRandomEncounterFrom(It.Is<EncounterSpecifications>(es => es.Level == 14)))
                .Returns("my other encounter");
            mockEncounterCollectionSelector
                .Setup(g => g.SelectRandomEncounterFrom(It.Is<EncounterSpecifications>(es => es.Level == 6)))
                .Returns("my wrong encounter");

            mockCreatureGenerator.Setup(s => s.GenerateFor("my other encounter")).Returns(otherCreatures);
            mockCreatureGenerator.Setup(s => s.GenerateFor("my wrong encounter")).Returns(wrongCreatures);

            mockEncounterValidator.Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(es => es.Level == specifications.Level + 4))).Returns(true);
            mockEncounterValidator.Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(es => es.Level == specifications.Level - 4))).Returns(true);

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.EqualTo("my other encounter"));
            Assert.That(encounter.AverageEncounterLevel, Is.EqualTo(14));
            AssertCreatures(encounter.Creatures, otherCreatures);
            mockCreatureGenerator.Verify(s => s.GenerateFor("my wrong encounter"), Times.Once);
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(31)]
        public void RegenerateEncounterIfEncounterActualCreaturesAndAmountsAreInvalid(int invalidLevel)
        {
            var invalidCreatures = new[]
            {
                new RolledCreature(),
                new RolledCreature(),
            };

            invalidCreatures[0].Creature.Key = "creature";
            invalidCreatures[0].Creature.Name = "creature name";
            invalidCreatures[0].Quantity = 42;
            invalidCreatures[1].Creature.Key = "other creature";
            invalidCreatures[1].Creature.Name = "other creature name";
            invalidCreatures[1].Quantity = 666;

            var otherCreatures = new[]
            {
                new RolledCreature(),
            };

            otherCreatures[0].Creature.Key = "other creature";
            otherCreatures[0].Creature.Name = "other creature name";
            otherCreatures[0].Quantity = 600;

            mockCreatureGenerator
                .SetupSequence(s => s.GenerateFor("my encounter"))
                .Returns(invalidCreatures)
                .Returns(otherCreatures)
                .Returns(creatures);

            mockAmountSelector.Setup(d => d.Select(invalidCreatures, It.IsAny<IEnumerable<Character>>())).Returns(invalidLevel);

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter, Is.Not.Null);
            Assert.That(encounter.Description, Is.EqualTo("my encounter"));
            AssertCreatures(encounter.Creatures, otherCreatures);
        }

        [Test]
        public void RegenerateEncounterIfNoCreatures()
        {
            mockCreatureGenerator
                .SetupSequence(s => s.GenerateFor("my encounter"))
                .Returns([])
                .Returns(creatures);

            var encounter = encounterGenerator.Generate(specifications);
            Assert.That(encounter, Is.Not.Null);
            AssertCreatures(encounter.Creatures, creatures);
        }

        [Test]
        public void EncounterMustMatchTheRequestedCreatureTypes()
        {
            specifications.CreatureTypeFilters = ["type"];
            mockCreatureTypeFilter
                .Setup(f => f.Filter(It.Is<IEnumerable<string>>(cc => cc.SequenceEqual(new[] { "creature" })), specifications.CreatureTypeFilters))
                .Returns(["creature"])
                .Verifiable();

            var encounter = encounterGenerator.Generate(specifications);
            AssertCreatures(encounter.Creatures, creatures);
            mockCreatureTypeFilter.Verify();
        }
    }
}
