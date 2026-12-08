using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Selectors.Collections;
using Moq;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Unit.Generators
{
    [TestFixture]
    public class EncounterValidatorTests
    {
        private const int Level = 10;
        private const string Environment = "environment";
        private const string Temperature = "temperature";
        private const string TimeOfDay = "time of day";
        private const string Filter = "filter";

        private IEncounterValidator encounterValidator;
        private Mock<IEncounterCollectionSelector> mockEncounterCollectionSelector;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockEncounterCollectionSelector = new Mock<IEncounterCollectionSelector>();
            encounterValidator = new EncounterValidator(mockEncounterCollectionSelector.Object);

            specifications = new EncounterSpecifications
            {
                Environment = Environment,
                Level = Level,
                Temperature = Temperature,
                TimeOfDay = TimeOfDay
            };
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
            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void ValidEncounterExistsIfAnyCreaturesInEncounterWithFilter()
        {
            specifications.CreatureTypeFilters = [Filter];
            SetupEncounterWithFilters("my encounter", Level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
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

            var isValid = encounterValidator.ValidEncounterExists(specifications);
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

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.True);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ValidEncounterDoesNotExistIfEnvironmentMissing(string environment)
        {
            specifications.Environment = environment;
            SetupEncounter("my encounter", Level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ValidEncounterDoesNotExistIfTemperatureMissing(string temperature)
        {
            specifications.Temperature = temperature;
            SetupEncounter("my encounter", Level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ValidEncounterDoesNotExistIfTimeOfDayMissing(string timeOfDay)
        {
            specifications.TimeOfDay = timeOfDay;
            SetupEncounter("my encounter", Level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void ValidEncounterDoesNotExistIfCreatureTypeFiltersMissing()
        {
            specifications.CreatureTypeFilters = null;
            SetupEncounter("my encounter", Level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void ValidEncounterDoesNotExistAtLevelIfNoCreaturesAvailable()
        {
            specifications.CreatureTypeFilters = [Filter];
            SetupEncounter("my encounter", Level - 1);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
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

            var exists = encounterValidator.ValidEncounterExists(Specifications(aquatic, underground));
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

            var exists = encounterValidator.ValidEncounterExists(Specifications(aquatic, underground));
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
