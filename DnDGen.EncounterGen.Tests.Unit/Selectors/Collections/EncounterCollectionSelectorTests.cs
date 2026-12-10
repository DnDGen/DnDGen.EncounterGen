using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Unit.Selectors.Collections
{
    [TestFixture]
    public class EncounterCollectionSelectorTests
    {
        private const string environment = "environment";
        private const string temperature = "temperature";
        private const string timeOfDay = "time of day";
        private const int level = 9266;
        private const string specificEnvironment = temperature + environment;
        private const string temperatureAquatic = temperature + EnvironmentConstants.Aquatic;
        private const string undergroundAquatic = EnvironmentConstants.Underground + EnvironmentConstants.Aquatic;

        private IEncounterCollectionSelector encounterCollectionSelector;
        private Mock<ICollectionSelector> mockCollectionSelector;
        private Mock<ICollectionDataSelector<EncounterDataSelection>> mockEncounterDataSelector;
        private EncounterSpecifications specifications;
        private Dictionary<string, List<string>> encounterGroups;
        private Dictionary<string, EncounterDataSelection> encounterData;
        private IEnumerable<string> common;
        private IEnumerable<string> uncommon;
        private IEnumerable<string> rare;

        [SetUp]
        public void Setup()
        {
            mockCollectionSelector = new Mock<ICollectionSelector>();
            mockEncounterDataSelector = new Mock<ICollectionDataSelector<EncounterDataSelection>>();
            encounterCollectionSelector = new EncounterCollectionSelector(mockCollectionSelector.Object, mockEncounterDataSelector.Object);

            encounterGroups = [];
            encounterData = [];
            common = null;
            uncommon = null;
            rare = null;

            specifications = new EncounterSpecifications
            {
                Environment = environment,
                Temperature = temperature,
                TimeOfDay = timeOfDay,
                Level = level,
            };

            mockCollectionSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, It.IsAny<string>()))
                .Returns((string a, string t, string group) => encounterGroups.ContainsKey(group) ? encounterGroups[group] : []);
            mockEncounterDataSelector
                .Setup(s => s.SelectOneFrom(Config.Name, TableNameConstants.EncounterData, It.IsAny<string>()))
                .Returns((string a, string t, string encounter) => encounterData[encounter]);
            mockCollectionSelector
                .Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), null))
                .Callback((IEnumerable<string> c, IEnumerable<string> u, IEnumerable<string> r, IEnumerable<string> v) =>
                {
                    common = c;
                    uncommon = u;
                    rare = r;
                })
                .Returns("my random encounter");
        }

        //INFO: A valid encounter for the default specifications, in the given groups
        private EncounterDataSelection AddEncounter(string encounter, params string[] groups)
        {
            foreach (var group in groups)
            {
                if (!encounterGroups.ContainsKey(group))
                    encounterGroups[group] = [];

                encounterGroups[group].Add(encounter);
            }

            encounterData[encounter] = new EncounterDataSelection
            {
                Name = encounter,
                AverageLevel = level,
                TimesOfDay = [timeOfDay, EnvironmentConstants.TimesOfDay.Night],
            };

            return encounterData[encounter];
        }

        //INFO: Encounters with no rarity flags are all common, so the common tier is every valid encounter
        private IEnumerable<string> SelectValidEncounters()
        {
            encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(uncommon, Is.Empty);
            Assert.That(rare, Is.Empty);

            return common;
        }

        private void AssertWeights(string[] expectedCommon, string[] expectedUncommon, string[] expectedRare)
        {
            Assert.That(common, Is.EquivalentTo(expectedCommon), "Common");
            Assert.That(uncommon, Is.EquivalentTo(expectedUncommon), "Uncommon");
            Assert.That(rare, Is.EquivalentTo(expectedRare), "Rare");
        }

        [Test]
        public void SelectRandomEncounterFrom_ReturnsEncounterFromSelector()
        {
            AddEncounter("my encounter", specificEnvironment);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertWeights(["my encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_Throws_WhenNoEncountersAreValid()
        {
            var data = AddEncounter("my encounter", specificEnvironment);
            data.AverageLevel = 90210;

            Assert.That(() => encounterCollectionSelector.SelectRandomEncounterFrom(specifications),
                Throws.ArgumentException.With.Message.EqualTo($"No valid encounters exist for {specifications.Summary}"));
        }

        [TestCase(environment, false, false,
            specificEnvironment, EnvironmentConstants.Any, GroupConstants.Extraplanar, EnvironmentConstants.Land)]
        [TestCase(environment, true, false,
            specificEnvironment, EnvironmentConstants.Any, GroupConstants.Extraplanar, EnvironmentConstants.Land,
            EnvironmentConstants.Aquatic, temperatureAquatic)]
        [TestCase(environment, false, true,
            specificEnvironment, EnvironmentConstants.Any, GroupConstants.Extraplanar, EnvironmentConstants.Land,
            EnvironmentConstants.Underground)]
        [TestCase(environment, true, true,
            specificEnvironment, EnvironmentConstants.Any, GroupConstants.Extraplanar, EnvironmentConstants.Land,
            EnvironmentConstants.Aquatic, temperatureAquatic, EnvironmentConstants.Underground, undergroundAquatic)]
        [TestCase(EnvironmentConstants.Civilized, false, false,
            temperature + EnvironmentConstants.Civilized, EnvironmentConstants.Any, GroupConstants.Extraplanar, EnvironmentConstants.Land,
            EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Aquatic, false, false,
            temperatureAquatic, EnvironmentConstants.Any, GroupConstants.Extraplanar, EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Aquatic, false, true,
            temperatureAquatic, EnvironmentConstants.Any, GroupConstants.Extraplanar, EnvironmentConstants.Aquatic,
            EnvironmentConstants.Underground, undergroundAquatic)]
        [TestCase(EnvironmentConstants.Underground, false, false,
            temperature + EnvironmentConstants.Underground, EnvironmentConstants.Any, GroupConstants.Extraplanar, EnvironmentConstants.Land,
            EnvironmentConstants.Underground)]
        [TestCase(EnvironmentConstants.Underground, true, false,
            temperature + EnvironmentConstants.Underground, EnvironmentConstants.Any, GroupConstants.Extraplanar, EnvironmentConstants.Land,
            EnvironmentConstants.Aquatic, temperatureAquatic, EnvironmentConstants.Underground, undergroundAquatic)]
        public void SelectRandomEncounterFrom_GathersTheEnvironmentsGroups(string environment, bool allowAquatic, bool allowUnderground, params string[] expectedGroups)
        {
            specifications.Environment = environment;
            specifications.AllowAquatic = allowAquatic;
            specifications.AllowUnderground = allowUnderground;

            string[] allGroups =
            [
                specifications.SpecificEnvironment,
                EnvironmentConstants.Any,
                GroupConstants.Extraplanar,
                EnvironmentConstants.Land,
                EnvironmentConstants.Civilized,
                EnvironmentConstants.Aquatic,
                temperatureAquatic,
                EnvironmentConstants.Underground,
                undergroundAquatic,
            ];

            foreach (var group in allGroups)
                AddEncounter($"{group} encounter", group);

            var expected = new List<string>();
            foreach (var group in expectedGroups)
                expected.Add($"{group} encounter");

            var encounters = SelectValidEncounters();
            Assert.That(encounters, Is.EquivalentTo(expected));
        }

        [Test]
        public void SelectRandomEncounterFrom_ReturnsAnEncounterInSeveralGroupsOnce()
        {
            AddEncounter("my encounter", specificEnvironment, EnvironmentConstants.Any, EnvironmentConstants.Land);

            var encounters = SelectValidEncounters();
            Assert.That(encounters, Is.EqualTo(new[] { "my encounter" }));
        }

        [Test]
        public void SelectRandomEncounterFrom_LeavesOutOtherLevels()
        {
            AddEncounter("my encounter", specificEnvironment);
            var otherLevel = AddEncounter("other level", specificEnvironment);
            otherLevel.AverageLevel = 90210;

            var encounters = SelectValidEncounters();
            Assert.That(encounters, Is.EqualTo(new[] { "my encounter" }));
        }

        [Test]
        public void SelectRandomEncounterFrom_LeavesOutOtherTimesOfDay()
        {
            AddEncounter("my encounter", specificEnvironment);
            var otherTime = AddEncounter("other time", specificEnvironment);
            otherTime.TimesOfDay = ["other time of day"];

            var encounters = SelectValidEncounters();
            Assert.That(encounters, Is.EqualTo(new[] { "my encounter" }));
        }

        [TestCase(EnvironmentConstants.Underground, false)]
        [TestCase(environment, true)]
        public void SelectRandomEncounterFrom_IsAlwaysNightUnderground(string environment, bool allowUnderground)
        {
            specifications.Environment = environment;
            specifications.AllowUnderground = allowUnderground;

            var night = AddEncounter("night encounter", EnvironmentConstants.Any);
            night.TimesOfDay = [EnvironmentConstants.TimesOfDay.Night];
            var day = AddEncounter("day encounter", EnvironmentConstants.Any);
            day.TimesOfDay = [timeOfDay];

            var encounters = SelectValidEncounters();
            Assert.That(encounters, Is.EqualTo(new[] { "night encounter" }));
            Assert.That(specifications.TimeOfDay, Is.EqualTo(timeOfDay));
        }

        [TestCase(EnvironmentConstants.Civilized, false)]
        [TestCase(environment, true)]
        public void SelectRandomEncounterFrom_LeavesOutWildernessOnlyWhenCivilized(string environment, bool keepsWilderness)
        {
            specifications.Environment = environment;

            AddEncounter("my encounter", EnvironmentConstants.Any);
            var wild = AddEncounter("wild encounter", EnvironmentConstants.Any);
            wild.IsWilderness = true;

            var encounters = SelectValidEncounters();
            Assert.That(encounters, Does.Contain("my encounter"));
            Assert.That(encounters.Contains("wild encounter"), Is.EqualTo(keepsWilderness));
        }

        [Test]
        public void SelectRandomEncounterFrom_KeepsEveryCreatureType_WhenNoFilters()
        {
            var typed = AddEncounter("typed encounter", specificEnvironment);
            typed.CreatureTypes = ["type"];
            AddEncounter("untyped encounter", specificEnvironment);

            var encounters = SelectValidEncounters();
            Assert.That(encounters, Is.EquivalentTo(new[] { "typed encounter", "untyped encounter" }));
        }

        [Test]
        public void SelectRandomEncounterFrom_KeepsEncountersWithAnyFilteredType()
        {
            specifications.CreatureTypeFilters = ["filter", "other filter"];

            var first = AddEncounter("first filter", specificEnvironment);
            first.CreatureTypes = ["filter"];
            var second = AddEncounter("other filter", specificEnvironment);
            second.CreatureTypes = ["type", "other filter"];
            var neither = AddEncounter("neither filter", specificEnvironment);
            neither.CreatureTypes = ["type"];
            AddEncounter("no types", specificEnvironment);

            var encounters = SelectValidEncounters();
            Assert.That(encounters, Is.EquivalentTo(new[] { "first filter", "other filter" }));
        }

        [Test]
        public void SelectRandomEncounterFrom_WeighsOnlyValidEncounters()
        {
            specifications.CreatureTypeFilters = ["filter"];

            var valid = AddEncounter("valid", specificEnvironment);
            valid.CreatureTypes = ["filter"];
            var invalid = AddEncounter("invalid", specificEnvironment);
            invalid.CreatureTypes = ["type"];
            invalid.IsExtraplanar = true;

            encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            AssertWeights(["valid"], [], []);
        }

        [TestCase(environment)]
        [TestCase(EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Underground)]
        public void SelectRandomEncounterFrom_ExtraplanarIsRare(string environment)
        {
            specifications.Environment = environment;

            AddEncounter("my encounter", EnvironmentConstants.Any);
            var extraplanar = AddEncounter("extraplanar", EnvironmentConstants.Any);
            extraplanar.IsExtraplanar = true;
            extraplanar.IsCharacter = true;
            extraplanar.IsAquaticOnly = true;
            extraplanar.IsUndergroundOnly = true;

            encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            AssertWeights(["my encounter"], [], ["extraplanar"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_UndeadAreRareWhenCivilized()
        {
            specifications.Environment = EnvironmentConstants.Civilized;

            AddEncounter("my encounter", EnvironmentConstants.Any);
            var undead = AddEncounter("undead", EnvironmentConstants.Any);
            undead.CreatureTypes = ["type", EncounterCreatureConstants.Types.Undead];
            undead.IsAquaticOnly = true;

            encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            AssertWeights(["my encounter"], [], ["undead"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_UndeadAreCommonWhenNotCivilized()
        {
            var undead = AddEncounter("undead", EnvironmentConstants.Any);
            undead.CreatureTypes = [EncounterCreatureConstants.Types.Undead];

            encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            AssertWeights(["undead"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_CharactersAreUncommonWhenNotCivilized()
        {
            AddEncounter("my encounter", EnvironmentConstants.Any);
            var character = AddEncounter("character", EnvironmentConstants.Any);
            character.IsCharacter = true;

            encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            AssertWeights(["my encounter"], ["character"], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_CharactersAreCommonWhenCivilized()
        {
            specifications.Environment = EnvironmentConstants.Civilized;

            var character = AddEncounter("character", EnvironmentConstants.Any);
            character.IsCharacter = true;

            encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            AssertWeights(["character"], [], []);
        }

        [TestCase(environment, false)]
        [TestCase(EnvironmentConstants.Civilized, false)]
        [TestCase(EnvironmentConstants.Underground, false)]
        [TestCase(EnvironmentConstants.Aquatic, true)]
        public void SelectRandomEncounterFrom_AquaticOnlyIsUncommonOutOfWater(string environment, bool isCommon)
        {
            specifications.Environment = environment;

            var aquatic = AddEncounter("aquatic", EnvironmentConstants.Any);
            aquatic.IsAquaticOnly = true;

            encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            if (isCommon)
                AssertWeights(["aquatic"], [], []);
            else
                AssertWeights([], ["aquatic"], []);
        }

        [TestCase(environment, false)]
        [TestCase(EnvironmentConstants.Civilized, false)]
        [TestCase(EnvironmentConstants.Aquatic, false)]
        [TestCase(EnvironmentConstants.Underground, true)]
        public void SelectRandomEncounterFrom_UndergroundOnlyIsUncommonAboveGround(string environment, bool isCommon)
        {
            specifications.Environment = environment;

            var underground = AddEncounter("underground", EnvironmentConstants.Any);
            underground.IsUndergroundOnly = true;

            encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            if (isCommon)
                AssertWeights(["underground"], [], []);
            else
                AssertWeights([], ["underground"], []);
        }

        [Test]
        public void EncounterExists_ReturnsTrue_WhenAnEncounterIsValid()
        {
            var invalid = AddEncounter("invalid", specificEnvironment);
            invalid.AverageLevel = 90210;
            AddEncounter("valid", specificEnvironment);

            var exists = encounterCollectionSelector.EncounterExists(specifications);
            Assert.That(exists, Is.True);
        }

        [Test]
        public void EncounterExists_ReturnsFalse_WhenNoneAreValid()
        {
            var data = AddEncounter("my encounter", specificEnvironment);
            data.AverageLevel = 90210;

            var exists = encounterCollectionSelector.EncounterExists(specifications);
            Assert.That(exists, Is.False);
        }

        [Test]
        public void EncounterExists_StopsAtTheFirstValidEncounter()
        {
            AddEncounter("first", specificEnvironment);
            AddEncounter("second", specificEnvironment);

            var exists = encounterCollectionSelector.EncounterExists(specifications);
            Assert.That(exists, Is.True);
            mockEncounterDataSelector.Verify(s => s.SelectOneFrom(Config.Name, TableNameConstants.EncounterData, "first"), Times.Once);
            mockEncounterDataSelector.Verify(s => s.SelectOneFrom(Config.Name, TableNameConstants.EncounterData, "second"), Times.Never);
        }

        [Test]
        public void EncounterExists_DoesNotChangeSpecifications()
        {
            specifications.AllowUnderground = true;
            AddEncounter("my encounter", EnvironmentConstants.Any);

            encounterCollectionSelector.EncounterExists(specifications);
            Assert.That(specifications.TimeOfDay, Is.EqualTo(timeOfDay));
        }
    }
}
