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

        private void SetupEncounter(int setupLevel)
        {
            mockEncounterCollectionSelector
                .Setup(s => s.EncounterExists(It.Is<EncounterSpecifications>(es => es.Level == setupLevel)))
                .Returns(true);
        }

        private void SetupEncounterWithFilters(int setupLevel)
        {
            mockEncounterCollectionSelector
                .Setup(s => s.EncounterExists(It.Is<EncounterSpecifications>(es => es.Level == setupLevel && es.CreatureTypeFilters.SequenceEqual(specifications.CreatureTypeFilters))))
                .Returns(true);
        }

        [Test]
        public void ValidEncounterExistsIfAnyCreaturesInEncounter()
        {
            SetupEncounter(Level);
            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void ValidEncounterExistsIfAnyCreaturesInEncounterWithFilter()
        {
            specifications.CreatureTypeFilters = [Filter];
            SetupEncounterWithFilters(Level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.True);
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-2)]
        [TestCase(30)]
        [TestCase(31)]
        [TestCase(32)]
        [TestCase(100)]
        public void ValidEncounterDoesNotExistAtLevelIfLevelInvalid(int level)
        {
            specifications.Level = level;
            SetupEncounter(level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(28)]
        [TestCase(29)]
        public void ValidEncounterExistsAtLevelIfLevelValid(int level)
        {
            specifications.Level = level;
            SetupEncounter(level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.True);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ValidEncounterDoesNotExistIfEnvironmentMissing(string environment)
        {
            specifications.Environment = environment;
            SetupEncounter(Level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ValidEncounterDoesNotExistIfTemperatureMissing(string temperature)
        {
            specifications.Temperature = temperature;
            SetupEncounter(Level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ValidEncounterDoesNotExistIfTimeOfDayMissing(string timeOfDay)
        {
            specifications.TimeOfDay = timeOfDay;
            SetupEncounter(Level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void ValidEncounterDoesNotExistIfCreatureTypeFiltersMissing()
        {
            specifications.CreatureTypeFilters = null;
            SetupEncounter(Level);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void ValidEncounterDoesNotExistAtLevelIfNoCreaturesAvailable()
        {
            specifications.CreatureTypeFilters = [Filter];
            SetupEncounter(Level - 1);

            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.False);
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void ValidEncounterExists_ReturnsTrue_WhenThereIsAnEncounter(bool aquatic, bool underground)
        {
            var specifications = Specifications(aquatic, underground);
            mockEncounterCollectionSelector
                .Setup(s => s.EncounterExists(specifications))
                .Returns(true);

            var exists = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(exists, Is.True);
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void ValidEncounterExists_ReturnsFalse_WhenThereIsNoEncounter(bool aquatic, bool underground)
        {
            var specifications = Specifications(aquatic, underground);
            mockEncounterCollectionSelector
                .Setup(s => s.EncounterExists(specifications))
                .Returns(false);

            var exists = encounterValidator.ValidEncounterExists(specifications);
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
