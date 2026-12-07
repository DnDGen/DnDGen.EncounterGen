using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Unit.Generators
{
    [TestFixture]
    public class EncounterVerifierTests
    {
        private const int Level = 10;
        private const string Environment = "environment";
        private const string Temperature = "temperature";
        private const string TimeOfDay = "time of day";
        private const string Filter = "filter";

        private IEncounterValidator encounterVerifier;
        private Mock<ICollectionSelector> mockCollectionSelector;
        private Mock<IEncounterCollectionSelector> mockEncounterCollectionSelector;
        private Mock<IEncounterLevelSelector> mockAmountSelector;
        private List<string> filterGroup;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockCollectionSelector = new Mock<ICollectionSelector>();
            mockEncounterCollectionSelector = new Mock<IEncounterCollectionSelector>();
            mockAmountSelector = new Mock<IEncounterLevelSelector>();
            encounterVerifier = new EncounterVerifier(mockCollectionSelector.Object, mockEncounterCollectionSelector.Object, mockAmountSelector.Object);

            specifications = new EncounterSpecifications
            {
                Environment = Environment,
                Level = Level,
                Temperature = Temperature,
                TimeOfDay = TimeOfDay
            };

            filterGroup = ["creature", "other creature"];

            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, Filter)).Returns(filterGroup);
        }

        private void SetupEncounter(string encounter, int setupLevel)
        {
            mockEncounterCollectionSelector
                .Setup(s => s.SelectPossibleEncountersFrom(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    setupLevel,
                    It.IsAny<bool>(),
                    It.IsAny<bool>(),
                    It.IsAny<string[]>()))
                .Returns([encounter]);
        }

        private void SetupEncounterWithFilters(string encounter, int setupLevel)
        {
            mockEncounterCollectionSelector
                .Setup(s => s.SelectPossibleEncountersFrom(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    setupLevel,
                    It.IsAny<bool>(),
                    It.IsAny<bool>(),
                    specifications.CreatureTypeFilters.ToArray()))
                .Returns([encounter]);
        }

        [Test]
        public void ValidEncounterExistsIfAnyCreaturesInEncounter()
        {
            SetupEncounter("my encounter", Level);
            var isValid = encounterVerifier.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void ValidEncounterExistsIfAnyCreaturesInEncounterWithFilter()
        {
            specifications.CreatureTypeFilters = [Filter];
            SetupEncounterWithFilters("my encounter", Level);

            var isValid = encounterVerifier.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.True);
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-2)]
        [TestCase(31)]
        [TestCase(32)]
        [TestCase(100)]
        public void ValidEncounterDoesNotExistAtLevelIfLevelInvalid(int level)
        {
            specifications.Level = level;
            SetupEncounter("my encounter", level);

            var isValid = encounterVerifier.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(29)]
        [TestCase(30)]
        public void ValidEncounterExistsAtLevelIfLevelValid(int level)
        {
            specifications.Level = level;
            SetupEncounter("my encounter", level);

            var isValid = encounterVerifier.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.True);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ValidEncounterDoesNotExistIfEnvironmentMissing(string environment)
        {
            specifications.Environment = environment;
            SetupEncounter("my encounter", Level);

            var isValid = encounterVerifier.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ValidEncounterDoesNotExistIfTemperatureMissing(string temperature)
        {
            specifications.Temperature = temperature;
            SetupEncounter("my encounter", Level);

            var isValid = encounterVerifier.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ValidEncounterDoesNotExistIfTimeOfDayMissing(string timeOfDay)
        {
            specifications.TimeOfDay = timeOfDay;
            SetupEncounter("my encounter", Level);

            var isValid = encounterVerifier.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void ValidEncounterDoesNotExistIfCreatureTypeFiltersMissing()
        {
            specifications.CreatureTypeFilters = null;
            SetupEncounter("my encounter", Level);

            var isValid = encounterVerifier.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void ValidEncounterDoesNotExistAtLevelIfNoCreaturesAvailable()
        {
            specifications.CreatureTypeFilters = [Filter];
            SetupEncounter("my encounter", Level - 1);

            var isValid = encounterVerifier.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void EncounterIsValidIfNoFiltersAreProvided()
        {
            var creatures = new[] { "creature" };

            var isValid = encounterVerifier.EncounterIsValid(creatures, specifications.CreatureTypeFilters);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void EncounterIsNotValidIfCreatureDoesNotMatchFilter()
        {
            var creatures = new[] { "bogus creature" };
            var isValid = encounterVerifier.EncounterIsValid(creatures, [Filter]);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void EncounterIsNotValidIfCreatureMatchesAnyFilter()
        {
            var creatures = new[] { "bogus creature" };
            var isValid = encounterVerifier.EncounterIsValid(creatures, [Filter, "other filter"]);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void EncounterIsValidIfCreatureMatchesAnyFilter()
        {
            filterGroup.Remove("creature");

            var additionalFilterGroup = new List<string>
            {
                "creature",
                "other creature"
            };

            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "other filter")).Returns(additionalFilterGroup);

            var creatures = new[] { "creature" };

            var isValid = encounterVerifier.EncounterIsValid(creatures, [Filter, "other filter"]);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void EncounterIsValidIfAnyCreatureMatchesFilter()
        {
            filterGroup.Remove("creature");
            filterGroup.Add("other creature");

            var creatures = new[] { "creature", "other creature" };
            var isValid = encounterVerifier.EncounterIsValid(creatures, [Filter]);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void EncounterIsValidIfCreatureWithDescriptionMatches()
        {
            var creatures = new[] { "creature (description)" };

            filterGroup.Remove("creature");
            filterGroup.Add("creature (description)");

            var isValid = encounterVerifier.EncounterIsValid(creatures, [Filter]);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void EncounterFromCreaturesIsValidIfNoFiltersAreProvided()
        {
            var encounter = new Encounter
            {
                Creatures =
                [
                    new EncounterCreature { Creature = new Creature { Key = "creature" }, Quantity = 9266 },
                    new EncounterCreature { Creature = new Creature { Key = "other creature" }, Quantity = 90210 },
                ]
            };

            mockAmountSelector.Setup(s => s.Select(encounter)).Returns(15);

            var isValid = encounterVerifier.EncounterIsValid(encounter, specifications.CreatureTypeFilters);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void EncounterFromCreaturesIsNotValidIfCreatureDoesNotMatchFilter()
        {
            var encounter = new Encounter
            {
                Creatures =
                [
                    new EncounterCreature { Creature = new Creature { Key = "bogus creature" }, Quantity = 9266 },
                ]
            };

            mockAmountSelector.Setup(s => s.Select(encounter)).Returns(15);

            var isValid = encounterVerifier.EncounterIsValid(encounter, [Filter]);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void EncounterFromCreaturesIsValidIfCreatureMatchesAnyFilter()
        {
            var encounter = new Encounter
            {
                Creatures =
                [
                    new EncounterCreature { Creature = new Creature { Key = "creature" }, Quantity = 9266 },
                ]
            };

            mockAmountSelector.Setup(s => s.Select(encounter)).Returns(15);

            filterGroup.Remove("creature");

            var additionalFilterGroup = new List<string>
            {
                "creature",
                "other creature"
            };

            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "other filter")).Returns(additionalFilterGroup);

            var isValid = encounterVerifier.EncounterIsValid(encounter, [Filter, "other filter"]);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void EncounterFromCreaturesIsValidIfAnyCreatureMatchesFilter()
        {
            filterGroup.Remove("creature");
            filterGroup.Add("other creature");

            var encounter = new Encounter
            {
                Creatures =
                [
                    new EncounterCreature { Creature = new Creature { Key = "creature" }, Quantity = 9266 },
                    new EncounterCreature { Creature = new Creature { Key = "other creature" }, Quantity = 90210 },
                ]
            };

            mockAmountSelector.Setup(s => s.Select(encounter)).Returns(15);

            var isValid = encounterVerifier.EncounterIsValid(encounter, [Filter, "other filter"]);
            Assert.That(isValid, Is.True);
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-2)]
        [TestCase(31)]
        public void EncounterFromCreaturesIsNotValidIfLevelInvalid(int level)
        {
            var encounter = new Encounter
            {
                Creatures =
                [
                    new EncounterCreature { Creature = new Creature { Key = "creature" }, Quantity = 9266 },
                    new EncounterCreature { Creature = new Creature { Key = "other creature" }, Quantity = 90210 },
                ]
            };

            mockAmountSelector.Setup(s => s.Select(encounter)).Returns(level);

            var isValid = encounterVerifier.EncounterIsValid(encounter, specifications.CreatureTypeFilters);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void EncounterFromCreaturesIsNotValidIfNoCreatures()
        {
            var encounter = new Encounter();
            var isValid = encounterVerifier.EncounterIsValid(encounter, specifications.CreatureTypeFilters);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void CreatureIsValidIfNoFiltersAreProvided()
        {
            var isValid = encounterVerifier.CreatureIsValid("bogus creature", specifications.CreatureTypeFilters);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void CreatureIsValidIfWithinFilterGroup()
        {
            var isValid = encounterVerifier.CreatureIsValid("creature", [Filter]);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void CreatureIsNotValidIfOutsideFilterGroup()
        {
            var isValid = encounterVerifier.CreatureIsValid("wrong creature", [Filter]);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void CreatureIsValidIfAnyFilterMatches()
        {
            filterGroup.Remove("creature");

            var additionalFilterGroup = new List<string>
            {
                "creature",
                "other creature"
            };

            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "additional filter")).Returns(additionalFilterGroup);

            var isValid = encounterVerifier.CreatureIsValid("creature", [Filter, "additional filter"]);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void CreatureIsNotValidIfNoFilterMatches()
        {
            filterGroup.Remove("creature");

            var additionalFilterGroup = new List<string>
            {
                "creature",
                "other creature"
            };

            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, "additional filter")).Returns(additionalFilterGroup);

            var isValid = encounterVerifier.CreatureIsValid("wrong creature", [Filter, "additional filter"]);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void CreatureIsValidIfCreatureWithDescriptionMatches()
        {
            filterGroup.Remove("creature");
            filterGroup.Add("creature (description)");

            var isValid = encounterVerifier.CreatureIsValid("creature (description)", [Filter]);
            Assert.That(isValid, Is.True);
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void ValidEncounterExists_ReturnsTrue_WhenThereIsAnEncounter(bool aquatic, bool underground)
        {
            mockEncounterCollectionSelector
                .Setup(s => s.SelectPossibleEncountersFrom("environment", "temperature", "time of day", 29, aquatic, underground, "filter 1", "filter 2"))
                .Returns(["my encounter"]);

            var exists = encounterVerifier.ValidEncounterExists(Specifications(aquatic, underground));
            Assert.That(exists, Is.True);
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void ValidEncounterExists_ReturnsFalse_WhenThereIsNoEncounter(bool aquatic, bool underground)
        {
            mockEncounterCollectionSelector
                .Setup(s => s.SelectPossibleEncountersFrom("environment", "temperature", "time of day", 29, aquatic, underground, "filter 1", "filter 2"))
                .Returns([]);

            var exists = encounterVerifier.ValidEncounterExists(Specifications(aquatic, underground));
            Assert.That(exists, Is.False);
        }

        private static EncounterSpecifications Specifications(bool aquatic, bool underground) => new()
        {
            Environment = "environment",
            Temperature = "temperature",
            TimeOfDay = "time of day",
            Level = 29,
            AllowAquatic = aquatic,
            AllowUnderground = underground,
            CreatureTypeFilters = ["filter 1", "filter 2"],
        };
    }
}
