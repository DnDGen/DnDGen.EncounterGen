using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using Moq;
using NUnit.Framework;
using System;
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

        private IEncounterCollectionSelector encounterCollectionSelector;
        private Mock<ICollectionSelector> mockCollectionSelector;
        private List<string> levelEncounters;
        private List<string> timeOfDayEncounters;
        private List<string> specificEnvironmentEncounters;
        private List<string> landEncounters;
        private List<string> extraplanarEncounters;
        private List<string> anyEncounters;
        private List<string> civilizedEncounters;
        private List<string> undeadEncounters;
        private Dictionary<string, List<string>> filters;
        private List<string> wildernessEncounters;
        private List<string> characterEncounters;
        private EncounterSpecifications specifications;
        private Dictionary<string, IEnumerable<string>> encounterGroups;
        private Dictionary<string, IEnumerable<string>> encounterLevels;
        private Dictionary<char, IEnumerable<string>> weightedEncounters;

        [SetUp]
        public void Setup()
        {
            mockCollectionSelector = new Mock<ICollectionSelector>();
            encounterCollectionSelector = new EncounterCollectionSelector(mockCollectionSelector.Object);

            levelEncounters = [];
            timeOfDayEncounters = [];
            extraplanarEncounters = ["extraplanar encounter", "other extraplanar encounter"];
            anyEncounters = ["any encounter", "other any encounter"];
            civilizedEncounters = ["civilized encounter", "other civilized encounter"];
            undeadEncounters = ["undead encounter", "other undead encounter"];
            specificEnvironmentEncounters =
            [
                "specific environment encounter",
                "other specific environment encounter"
            ];
            landEncounters = ["land encounter", "other land encounter"];
            filters = [];
            wildernessEncounters = [];
            characterEncounters = [];
            specifications = new EncounterSpecifications();
            encounterGroups = [];
            encounterLevels = [];
            weightedEncounters = [];

            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);
            SetupEncounterLevel("level encounter", 9266);

            timeOfDayEncounters.Add(specificEnvironmentEncounters[0]);
            timeOfDayEncounters.Add("time of day encounter");

            SetupEncounterFilter("filter");
            SetupEncounterFilter("other filter");

            specifications.Environment = environment;
            specifications.Level = 9266;
            specifications.Temperature = temperature;
            specifications.TimeOfDay = timeOfDay;

            SetUpEncounterGroup(timeOfDay, timeOfDayEncounters);
            SetUpEncounterGroup(GroupConstants.Extraplanar, extraplanarEncounters);
            SetUpEncounterGroup(string.Empty, []);
            SetUpEncounterGroup(specifications.SpecificEnvironment, specificEnvironmentEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Land, landEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Any, anyEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Civilized, civilizedEncounters);
            SetUpEncounterGroup(EncounterCreatureConstants.Types.Undead, undeadEncounters);
            SetUpEncounterGroup(GroupConstants.Wilderness, wildernessEncounters);
            SetUpEncounterGroup(GroupConstants.Character, characterEncounters);

            mockCollectionSelector.Setup(s => s.SelectAllFrom(Config.Name, TableNameConstants.EncounterGroups)).Returns(encounterGroups);
            mockCollectionSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, It.IsAny<string>()))
                .Returns((string a, string t, string n) => encounterGroups.ContainsKey(n) ? encounterGroups[n] : []);
            mockCollectionSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, GroupConstants.All))
                .Returns(() => encounterGroups.Values.SelectMany(e => e).Distinct());
            mockCollectionSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.AverageEncounterLevels, It.IsAny<string>()))
                .Returns((string a, string t, string l) => GetEncounterLevel(l));
            mockCollectionSelector
                .Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), null))
                .Callback((IEnumerable<string> c, IEnumerable<string> u, IEnumerable<string> r, IEnumerable<string> v) =>
                {
                    weightedEncounters['c'] = c;
                    weightedEncounters['u'] = u;
                    weightedEncounters['r'] = r;
                })
                .Returns("my random encounter");
        }

        private IEnumerable<string> GetEncounterLevel(string level)
        {
            if (!encounterLevels.ContainsKey(level))
                return [];

            return encounterLevels[level].Where(levelEncounters.Contains);
        }

        private void SetupEncounterFilter(string filter, params string[] filterValues)
        {
            filters[filter] = new List<string>(filterValues);
            SetUpEncounterGroup(filter, filters[filter]);
        }

        private void SetupEncounterLevel(string encounter, int level)
        {
            levelEncounters.Add(encounter);

            if (!encounterLevels.ContainsKey(level.ToString()))
                encounterLevels[level.ToString()] = [];

            encounterLevels[level.ToString()] = encounterLevels[level.ToString()].Concat([encounter]);
        }

        private void SetUpEncounterGroup(string name, IEnumerable<string> encounters)
        {
            encounterGroups[name] = encounters;
        }

        private void AssertEncounterWeight(IEnumerable<string> common, IEnumerable<string> uncommon, IEnumerable<string> rare)
        {
            Assert.That(weightedEncounters, Has.Count.EqualTo(3)
                .And.ContainKey('c')
                .And.ContainKey('u')
                .And.ContainKey('r'));
            Assert.That(weightedEncounters['c'], Is.EquivalentTo(common));
            Assert.That(weightedEncounters['u'], Is.EquivalentTo(uncommon));
            Assert.That(weightedEncounters['r'], Is.EquivalentTo(rare));

            mockCollectionSelector.Verify(
                s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), null),
                Times.Once);
        }

        [TestCase(EnvironmentConstants.Civilized, false, false)]
        [TestCase(EnvironmentConstants.Aquatic, false, true)]
        [TestCase(EnvironmentConstants.Underground, true, false)]
        [TestCase(environment, true, true)]
        public void SelectRandomEncounterFrom_ReadsEachGroupOnce(string environmentToTest, bool allowAquatic, bool allowUnderground)
        {
            specifications.Environment = environmentToTest;
            specifications.AllowAquatic = allowAquatic;
            specifications.AllowUnderground = allowUnderground;
            specifications.CreatureTypeFilters = ["filter", "other filter"];

            SetUpEncounterGroup(specifications.SpecificEnvironment, specificEnvironmentEncounters);
            SetupEncounterFilter("filter", specificEnvironmentEncounters[0]);
            SetupEncounterFilter("other filter", specificEnvironmentEncounters[0]);
            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, [specificEnvironmentEncounters[0]]);

            encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            var reads = mockCollectionSelector.Invocations
                .Where(i => i.Method.Name == nameof(ICollectionSelector.SelectFrom))
                .Select(i => $"{i.Arguments[1]}: {i.Arguments[2]}");
            Assert.That(reads, Is.Unique);
        }

        [TestCase(EnvironmentConstants.Civilized, false, false)]
        [TestCase(environment, true, true)]
        public void SelectPossibleEncountersFrom_ReadsEachGroupOnce(string environmentToTest, bool allowAquatic, bool allowUnderground)
        {
            specifications.Environment = environmentToTest;
            specifications.AllowAquatic = allowAquatic;
            specifications.AllowUnderground = allowUnderground;
            SetUpEncounterGroup(specifications.SpecificEnvironment, specificEnvironmentEncounters);

            encounterCollectionSelector.SelectPossibleEncountersFrom(specifications);

            var reads = mockCollectionSelector.Invocations
                .Where(i => i.Method.Name == nameof(ICollectionSelector.SelectFrom))
                .Select(i => $"{i.Arguments[1]}: {i.Arguments[2]}");
            Assert.That(reads, Is.Unique);
        }

        [Test]
        public void SelectRandomEncounterFrom_SelectingRandomGetsEncounterFromSelector()
        {
            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_ThrowsException_WhenNoneMatchLevel()
        {
            levelEncounters.Clear();

            Assert.That(() => encounterCollectionSelector.SelectRandomEncounterFrom(specifications),
                Throws.ArgumentException.With.Message.EqualTo($"No valid encounters exist for {specifications.Description}"));
        }

        [Test]
        public void SelectRandomEncounterFrom_ThrowsException_WhenNoneMatchFilter()
        {
            specifications.CreatureTypeFilters = ["filter"];

            Assert.That(() => encounterCollectionSelector.SelectRandomEncounterFrom(specifications),
                Throws.ArgumentException.With.Message.EqualTo($"No valid encounters exist for {specifications.Description}"));
        }

        [Test]
        public void SelectRandomEncounterFrom_ThrowsException_WhenCivilizedAndAllAreWilderness()
        {
            var specificCivilizedEncounters = new[] { "specific civilized encounter", "other specific civilized encounter" };
            SetUpEncounterGroup(temperature + EnvironmentConstants.Civilized, specificCivilizedEncounters);

            SetupEncounterLevel(specificCivilizedEncounters[0], 9266);
            timeOfDayEncounters.Add(specificCivilizedEncounters[0]);
            wildernessEncounters.AddRange(levelEncounters);

            specifications.Environment = EnvironmentConstants.Civilized;

            Assert.That(() => encounterCollectionSelector.SelectRandomEncounterFrom(specifications),
                Throws.ArgumentException.With.Message.EqualTo($"No valid encounters exist for {specifications.Description}"));
        }

        [Test]
        public void SelectRandomEncounterFrom_ThrowsException_WhenNoneMatchTimeOfDay()
        {
            timeOfDayEncounters.Clear();

            Assert.That(() => encounterCollectionSelector.SelectRandomEncounterFrom(specifications),
                Throws.ArgumentException.With.Message.EqualTo($"No valid encounters exist for {specifications.Description}"));
        }

        [Test]
        public void SelectRandomEncounterFrom_FilterOutEncountersThatDoNotMatchLevel()
        {
            timeOfDayEncounters.Add(extraplanarEncounters[0]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_FilterOutEncountersThatDoNotMatchTimeOfDay()
        {
            SetupEncounterLevel(extraplanarEncounters[0], 9266);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_FilterOutEncountersThatDoNotMatchFilter()
        {
            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            timeOfDayEncounters.Add(extraplanarEncounters[0]);

            filters["filter"].Add("specific environment encounter");
            filters["other filter"].Add("extraplanar encounter");

            specifications.CreatureTypeFilters = ["filter"];

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_DoNotFilterOutEncountersThatMatchFilter()
        {
            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            timeOfDayEncounters.Add(extraplanarEncounters[0]);

            filters["filter"].Add("specific environment encounter");
            filters["filter"].Add("extraplanar encounter");

            specifications.CreatureTypeFilters = ["filter"];

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], [], ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightExtraplanarEncounters()
        {
            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            timeOfDayEncounters.Add(extraplanarEncounters[0]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], [], ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllExtraplanarEncounters()
        {
            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], [], ["extraplanar encounter", "other extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightCharacterEncounters_WhenNotCivilized()
        {
            characterEncounters.Add("character encounter");
            landEncounters.Add("character encounter");

            SetupEncounterLevel("character encounter", 9266);
            timeOfDayEncounters.Add("character encounter");

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], ["character encounter"], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllCharacterEncounters_WhenNotCivilized()
        {
            characterEncounters.Add("character encounter");
            characterEncounters.Add("other character encounter");
            landEncounters.Add("character encounter");
            landEncounters.Add("other character encounter");

            SetupEncounterLevel("character encounter", 9266);
            SetupEncounterLevel("other character encounter", 9266);
            timeOfDayEncounters.Add("character encounter");
            timeOfDayEncounters.Add("other character encounter");

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], ["character encounter", "other character encounter"], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightCharacterEncounters_WhenCivilized()
        {
            var specificCivilizedEncounters = new[] { "specific civilized encounter", "other specific civilized encounter" };
            SetUpEncounterGroup(temperature + EnvironmentConstants.Civilized, specificCivilizedEncounters);

            characterEncounters.Add("character encounter");
            landEncounters.Add("character encounter");

            SetupEncounterLevel("character encounter", 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificCivilizedEncounters[0], 9266);
            timeOfDayEncounters.Add("character encounter");
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificCivilizedEncounters[0]);

            specifications.Environment = EnvironmentConstants.Civilized;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific civilized encounter", "civilized encounter", "character encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllCharacterEncounters_WhenCivilized()
        {
            var specificCivilizedEncounters = new[] { "specific civilized encounter", "other specific civilized encounter" };
            SetUpEncounterGroup(temperature + EnvironmentConstants.Civilized, specificCivilizedEncounters);

            characterEncounters.Add("character encounter");
            characterEncounters.Add("other character encounter");
            landEncounters.Add("character encounter");
            landEncounters.Add("other character encounter");

            SetupEncounterLevel("character encounter", 9266);
            SetupEncounterLevel("other character encounter", 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificCivilizedEncounters[0], 9266);
            timeOfDayEncounters.Add("character encounter");
            timeOfDayEncounters.Add("other character encounter");
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificCivilizedEncounters[0]);

            specifications.Environment = EnvironmentConstants.Civilized;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific civilized encounter", "character encounter", "other character encounter", "civilized encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAdditionalAquaticEncounters()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(aquaticEncounters[0], 9266);
            timeOfDayEncounters.Add(aquaticEncounters[0]);

            specifications.AllowAquatic = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], ["aquatic encounter"], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_DoNotWeightCommonEncountersIfNone()
        {
            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            timeOfDayEncounters.Add(extraplanarEncounters[0]);

            specificEnvironmentEncounters.Clear();

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight([], [], ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_DoNotWeightSpecificEncountersIfNone()
        {
            var undergroundAquaticEncounters = new[] { "underground aquatic encounter", "other underground aquatic encounter" };
            var nightEncounters = new List<string>();

            SetUpEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic, undergroundAquaticEncounters);
            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(undergroundAquaticEncounters[0], 9266);
            nightEncounters.Add(extraplanarEncounters[0]);
            nightEncounters.Add(anyEncounters[0]);
            nightEncounters.Add(landEncounters[0]);
            nightEncounters.Add(undergroundAquaticEncounters[0]);

            specificEnvironmentEncounters.Clear();

            specifications.AllowAquatic = true;
            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["land encounter", "any encounter"], ["underground aquatic encounter"], ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_DoNotWeightUndergroundAquaticEncountersIfNone()
        {
            var undergroundAquaticEncounters = new[] { "underground aquatic encounter", "other underground aquatic encounter" };
            var nightEncounters = new List<string>();

            SetUpEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic, undergroundAquaticEncounters);
            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            nightEncounters.Add(extraplanarEncounters[0]);
            nightEncounters.Add(anyEncounters[0]);
            nightEncounters.Add(landEncounters[0]);
            nightEncounters.Add(undergroundAquaticEncounters[0]);
            nightEncounters.Add(specificEnvironmentEncounters[0]);

            specifications.AllowAquatic = true;
            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter", "land encounter", "any encounter"], [], ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAdditionalUndergroundEncounters()
        {
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);

            SetupEncounterLevel(undergroundEncounters[0], 9266);

            var nightEncounters = new List<string>();
            nightEncounters.Add(undergroundEncounters[0]);
            nightEncounters.AddRange(timeOfDayEncounters);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], ["underground encounter"], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightLandEncounters()
        {
            SetupEncounterLevel(landEncounters[0], 9266);
            timeOfDayEncounters.Add(landEncounters[0]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter", "land encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllLandEncounters()
        {
            SetupEncounterLevel(specificEnvironmentEncounters[1], 9266);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[1]);
            SetupEncounterLevel(landEncounters[0], 9266);
            timeOfDayEncounters.Add(landEncounters[0]);
            SetupEncounterLevel(landEncounters[1], 9266);
            timeOfDayEncounters.Add(landEncounters[1]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter", "other specific environment encounter", "land encounter", "other land encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAnyEncounters()
        {
            SetupEncounterLevel(anyEncounters[0], 9266);
            timeOfDayEncounters.Add(anyEncounters[0]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter", "any encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllAnyEncounters()
        {
            SetupEncounterLevel(specificEnvironmentEncounters[1], 9266);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[1]);
            SetupEncounterLevel(anyEncounters[0], 9266);
            timeOfDayEncounters.Add(anyEncounters[0]);
            SetupEncounterLevel(anyEncounters[1], 9266);
            timeOfDayEncounters.Add(anyEncounters[1]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter", "other specific environment encounter", "any encounter", "other any encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightNativeAquaticEncounters()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(aquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            timeOfDayEncounters.Add(aquaticEncounters[0]);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);

            specifications.Environment = EnvironmentConstants.Aquatic;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific aquatic encounter", "aquatic encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllNativeAquaticEncounters()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(specificEnvironmentEncounters[1], 9266);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[1]);
            SetupEncounterLevel(aquaticEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[1], 9266);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[1], 9266);
            timeOfDayEncounters.Add(aquaticEncounters[0]);
            timeOfDayEncounters.Add(aquaticEncounters[1]);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);
            timeOfDayEncounters.Add(specificAquaticEncounters[1]);

            specifications.Environment = EnvironmentConstants.Aquatic;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific aquatic encounter", "other specific aquatic encounter", "aquatic encounter", "other aquatic encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightNativeUndergroundEncounters()
        {
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var specificUndergroundEncounters = new[] { "specific underground encounter", "other specific underground encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Underground, specificUndergroundEncounters);

            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(specificUndergroundEncounters[0], 9266);

            var nightEncounters = new List<string>(timeOfDayEncounters);
            nightEncounters.Add(undergroundEncounters[0]);
            nightEncounters.Add(specificUndergroundEncounters[0]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.Environment = EnvironmentConstants.Underground;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific underground encounter", "underground encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllNativeUndergroundEncounters()
        {
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var specificUndergroundEncounters = new[] { "specific underground encounter", "other specific underground encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Underground, specificUndergroundEncounters);

            SetupEncounterLevel(specificEnvironmentEncounters[1], 9266);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[1]);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[1], 9266);
            SetupEncounterLevel(specificUndergroundEncounters[0], 9266);
            SetupEncounterLevel(specificUndergroundEncounters[1], 9266);

            var nightEncounters = new List<string>(timeOfDayEncounters);
            nightEncounters.Add(undergroundEncounters[0]);
            nightEncounters.Add(undergroundEncounters[1]);
            nightEncounters.Add(specificUndergroundEncounters[0]);
            nightEncounters.Add(specificUndergroundEncounters[1]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.Environment = EnvironmentConstants.Underground;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific underground encounter", "other specific underground encounter", "underground encounter", "other underground encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAdditionalSpecificAquaticEncounters()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);

            specifications.AllowAquatic = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], ["specific aquatic encounter"], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllAdditionalSpecificAquaticEncounters()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(specificEnvironmentEncounters[1], 9266);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[1]);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[1], 9266);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);
            timeOfDayEncounters.Add(specificAquaticEncounters[1]);

            specifications.AllowAquatic = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific environment encounter", "other specific environment encounter"],
                ["specific aquatic encounter", "other specific aquatic encounter"],
                []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAdditionalUndergroundAquaticEncounters()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var undergroundAquaticEncounters = new[] { "underground aquatic encounter", "other underground aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic, undergroundAquaticEncounters);

            SetupEncounterLevel(undergroundAquaticEncounters[0], 9266);

            var nightEncounters = new List<string>
            {
                specificEnvironmentEncounters[0],
                undergroundAquaticEncounters[0]
            };

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.AllowAquatic = true;
            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], ["underground aquatic encounter"], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllAdditionalUndergroundAquaticEncounters()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var undergroundAquaticEncounters = new[] { "underground aquatic encounter", "other underground aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic, undergroundAquaticEncounters);

            SetupEncounterLevel(specificEnvironmentEncounters[1], 9266);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[1]);
            SetupEncounterLevel(undergroundAquaticEncounters[0], 9266);
            SetupEncounterLevel(undergroundAquaticEncounters[1], 9266);

            var nightEncounters = new List<string>();
            nightEncounters.Add(specificEnvironmentEncounters[0]);
            nightEncounters.Add(specificEnvironmentEncounters[1]);
            nightEncounters.Add(undergroundAquaticEncounters[0]);
            nightEncounters.Add(undergroundAquaticEncounters[1]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.AllowAquatic = true;
            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific environment encounter", "other specific environment encounter"],
                ["underground aquatic encounter", "other underground aquatic encounter"],
                []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightSpecificEncounters()
        {
            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllSpecificEncounters()
        {
            SetupEncounterLevel(specificEnvironmentEncounters[1], 9266);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[1]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter", "other specific environment encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightNativeSpecificAquaticEncounters()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);

            specifications.Environment = EnvironmentConstants.Aquatic;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific aquatic encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_WeightAllNativeSpecificAquaticEncounters()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[1], 9266);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);
            timeOfDayEncounters.Add(specificAquaticEncounters[1]);

            specifications.Environment = EnvironmentConstants.Aquatic;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific aquatic encounter", "other specific aquatic encounter"], [], []);
        }

        [TestCase(EnvironmentConstants.Aquatic, false, true)]
        [TestCase(EnvironmentConstants.Aquatic, true, true)]
        [TestCase(EnvironmentConstants.Underground, true, false)]
        [TestCase(EnvironmentConstants.Underground, true, true)]
        public void SelectRandomEncounterFrom_WeightNativeUndergroundAquaticEncounters(string environment, bool allowAquatic, bool allowUnderground)
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var undergroundAquaticEncounters = new[] { "underground aquatic encounter", "other underground aquatic encounter" };
            var specificUndergroundEncounters = new[] { "specific underground encounter", "other specific underground encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Underground, specificUndergroundEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic, undergroundAquaticEncounters);

            levelEncounters.Clear();
            SetupEncounterLevel(undergroundAquaticEncounters[0], 9266);

            var nightEncounters = new List<string>
            {
                undergroundAquaticEncounters[0]
            };

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.Environment = environment;
            specifications.AllowAquatic = allowAquatic;
            specifications.AllowUnderground = allowUnderground;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight([], ["underground aquatic encounter"], []);
        }

        [TestCase(EnvironmentConstants.Aquatic, false, true)]
        [TestCase(EnvironmentConstants.Aquatic, true, true)]
        [TestCase(EnvironmentConstants.Underground, true, false)]
        [TestCase(EnvironmentConstants.Underground, true, true)]
        public void SelectRandomEncounterFrom_WeightAllNativeUndergroundAquaticEncounters(string environment, bool allowAquatic, bool allowUnderground)
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var undergroundAquaticEncounters = new[] { "underground aquatic encounter", "other underground aquatic encounter" };
            var specificUndergroundEncounters = new[] { "specific underground encounter", "other specific underground encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Underground, specificUndergroundEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic, undergroundAquaticEncounters);

            levelEncounters.Clear();
            SetupEncounterLevel(undergroundAquaticEncounters[0], 9266);
            SetupEncounterLevel(undergroundAquaticEncounters[1], 9266);

            var nightEncounters = new List<string>();
            nightEncounters.Add(undergroundAquaticEncounters[0]);
            nightEncounters.Add(undergroundAquaticEncounters[1]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.Environment = environment;
            specifications.AllowAquatic = allowAquatic;
            specifications.AllowUnderground = allowUnderground;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight([], ["underground aquatic encounter", "other underground aquatic encounter"], []);
        }

        [TestCase("environment", false, false, false)]
        [TestCase("environment", true, false, false)]
        [TestCase("environment", false, true, false)]
        [TestCase("environment", true, true, true)]
        [TestCase(EnvironmentConstants.Aquatic, false, false, false)]
        [TestCase(EnvironmentConstants.Aquatic, true, false, false)]
        [TestCase(EnvironmentConstants.Aquatic, false, true, true)]
        [TestCase(EnvironmentConstants.Aquatic, true, true, true)]
        [TestCase(EnvironmentConstants.Underground, false, false, false)]
        [TestCase(EnvironmentConstants.Underground, true, false, true)]
        [TestCase(EnvironmentConstants.Underground, false, true, false)]
        [TestCase(EnvironmentConstants.Underground, true, true, true)]
        public void SelectRandomEncounterFrom_ShouldAddUndergroundAquaticEncounters(
            string environment,
            bool allowAquatic,
            bool allowUnderground,
            bool hasUndergroundAquatic)
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var undergroundAquaticEncounters = new[] { "underground aquatic encounter", "other underground aquatic encounter" };
            var specificUndergroundEncounters = new[] { "specific underground encounter", "other specific underground encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic, undergroundAquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Underground, specificUndergroundEncounters);

            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(undergroundAquaticEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            SetupEncounterLevel(specificUndergroundEncounters[0], 9266);
            timeOfDayEncounters.Add(undergroundEncounters[0]);
            timeOfDayEncounters.Add(undergroundAquaticEncounters[0]);
            timeOfDayEncounters.Add(aquaticEncounters[0]);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);
            timeOfDayEncounters.Add(specificUndergroundEncounters[0]);

            var nightEncounters = new List<string>();
            nightEncounters.Add(specificEnvironmentEncounters[0]);
            nightEncounters.Add(undergroundEncounters[0]);
            nightEncounters.Add(undergroundAquaticEncounters[0]);
            nightEncounters.Add(aquaticEncounters[0]);
            nightEncounters.Add(specificAquaticEncounters[0]);
            nightEncounters.Add(specificUndergroundEncounters[0]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.Environment = environment;
            specifications.AllowAquatic = allowAquatic;
            specifications.AllowUnderground = allowUnderground;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            Assert.That(weightedEncounters, Is.Not.Empty);
            Assert.That(weightedEncounters.Values.Any(e => e.Contains("underground aquatic encounter")), Is.EqualTo(hasUndergroundAquatic));
        }

        [Test]
        public void SelectRandomEncounterFrom_IfCivilized_DoNotGetWildlife()
        {
            var specificCivilizedEncounters = new[] { "specific civilized encounter", "other specific civilized encounter" };
            SetUpEncounterGroup(temperature + EnvironmentConstants.Civilized, specificCivilizedEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificCivilizedEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificCivilizedEncounters[0]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);

            specifications.Environment = EnvironmentConstants.Civilized;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific civilized encounter", "civilized encounter", "other land encounter", "other any encounter"], [], ["other extraplanar encounter"]);
        }

        [Test]
        public void BUG_SelectRandomEncounterFrom_IfCivilized_UndeadFromAnyAreRare()
        {
            var specificCivilizedEncounters = new[] { "specific civilized encounter", "other specific civilized encounter" };
            SetUpEncounterGroup(temperature + EnvironmentConstants.Civilized, specificCivilizedEncounters);

            anyEncounters.AddRange(undeadEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undeadEncounters[0], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificCivilizedEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(undeadEncounters[0]);
            timeOfDayEncounters.Add(undeadEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificCivilizedEncounters[0]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);

            specifications.Environment = EnvironmentConstants.Civilized;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific civilized encounter", "civilized encounter", "other land encounter", "other any encounter"],
                [],
                ["other extraplanar encounter", "undead encounter"]);
        }

        [Test]
        public void BUG_SelectRandomEncounterFrom_IfNotCivilized_UndeadFromAnyAreCommon()
        {
            anyEncounters.AddRange(undeadEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undeadEncounters[0], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(undeadEncounters[0]);
            timeOfDayEncounters.Add(undeadEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[0]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific environment encounter", "undead encounter", "land encounter", "other land encounter", "any encounter", "other any encounter"],
                [],
                ["extraplanar encounter", "other extraplanar encounter"]);

        }

        [Test]
        public void BUG_SelectRandomEncounterFrom_IfCivilized_UndeadFromLandAreRare()
        {
            var specificCivilizedEncounters = new[] { "specific civilized encounter", "other specific civilized encounter" };
            SetUpEncounterGroup(temperature + EnvironmentConstants.Civilized, specificCivilizedEncounters);

            landEncounters.AddRange(undeadEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undeadEncounters[0], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificCivilizedEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(undeadEncounters[0]);
            timeOfDayEncounters.Add(undeadEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificCivilizedEncounters[0]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);

            specifications.Environment = EnvironmentConstants.Civilized;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific civilized encounter", "civilized encounter", "other land encounter", "other any encounter"],
                [],
                ["other extraplanar encounter", "undead encounter"]);
        }

        [Test]
        public void BUG_SelectRandomEncounterFrom_IfNotCivilized_UndeadFromLandAreCommon()
        {
            landEncounters.AddRange(undeadEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undeadEncounters[0], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(undeadEncounters[0]);
            timeOfDayEncounters.Add(undeadEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[0]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific environment encounter", "undead encounter", "land encounter", "other land encounter", "any encounter", "other any encounter"],
                [],
                ["extraplanar encounter", "other extraplanar encounter"]);
        }

        [Test]
        public void BUG_SelectRandomEncounterFrom_IfCivilized_UndergroundUndeadAreRare()
        {
            var specificCivilizedEncounters = new[] { "specific civilized encounter", "other specific civilized encounter" };
            SetUpEncounterGroup(temperature + EnvironmentConstants.Civilized, specificCivilizedEncounters);

            var undergroundEncounters = new List<string> { "underground encounter", "other underground encounter" };
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);

            anyEncounters.AddRange(undeadEncounters);
            undergroundEncounters.AddRange(undeadEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undeadEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[1], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificCivilizedEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(undeadEncounters[0]);
            timeOfDayEncounters.Add(undeadEncounters[1]);
            timeOfDayEncounters.Add(undergroundEncounters[0]);
            timeOfDayEncounters.Add(undergroundEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificCivilizedEncounters[0]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);
            wildernessEncounters.Add(undergroundEncounters[0]);

            var nightEncounters = new List<string>(timeOfDayEncounters);
            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.Environment = EnvironmentConstants.Civilized;
            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific civilized encounter", "civilized encounter", "other land encounter", "other any encounter"],
                ["other underground encounter"],
                ["other extraplanar encounter", "undead encounter"]);
        }

        [Test]
        public void BUG_SelectRandomEncounterFrom_IfNotCivilized_UndergroundUndeadFromAnyAreCommon()
        {
            var undergroundEncounters = new List<string> { "underground encounter", "other underground encounter" };
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);

            anyEncounters.AddRange(undeadEncounters);
            undergroundEncounters.AddRange(undeadEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undeadEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[1], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(undeadEncounters[0]);
            timeOfDayEncounters.Add(undeadEncounters[1]);
            timeOfDayEncounters.Add(undergroundEncounters[0]);
            timeOfDayEncounters.Add(undergroundEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[0]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);
            wildernessEncounters.Add(undergroundEncounters[0]);

            var nightEncounters = new List<string>(timeOfDayEncounters);
            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific environment encounter", "undead encounter", "land encounter", "other land encounter", "any encounter", "other any encounter"],
                ["other underground encounter", "underground encounter"],
                ["extraplanar encounter", "other extraplanar encounter"]);
        }

        [Test]
        public void BUG_SelectRandomEncounterFrom_IfNotCivilized_UndergroundUndeadFromLandAreCommon()
        {
            var undergroundEncounters = new List<string> { "underground encounter", "other underground encounter" };
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);

            landEncounters.AddRange(undeadEncounters);
            undergroundEncounters.AddRange(undeadEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undeadEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[1], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(undeadEncounters[0]);
            timeOfDayEncounters.Add(undeadEncounters[1]);
            timeOfDayEncounters.Add(undergroundEncounters[0]);
            timeOfDayEncounters.Add(undergroundEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[0]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);
            wildernessEncounters.Add(undergroundEncounters[0]);

            var nightEncounters = new List<string>(timeOfDayEncounters);
            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific environment encounter", "undead encounter", "land encounter", "other land encounter", "any encounter", "other any encounter"],
                ["other underground encounter", "underground encounter"],
                ["extraplanar encounter", "other extraplanar encounter"]);
        }

        [Test]
        public void BUG_SelectRandomEncounterFrom_IfNotCivilized_UndergroundUndeadAreUncommon()
        {
            var undergroundEncounters = new List<string> { "underground encounter", "other underground encounter" };
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);

            undergroundEncounters.AddRange(undeadEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undeadEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[1], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(undeadEncounters[0]);
            timeOfDayEncounters.Add(undeadEncounters[1]);
            timeOfDayEncounters.Add(undergroundEncounters[0]);
            timeOfDayEncounters.Add(undergroundEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[0]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);
            wildernessEncounters.Add(undergroundEncounters[0]);

            var nightEncounters = new List<string>(timeOfDayEncounters);
            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific environment encounter", "land encounter", "other land encounter", "any encounter", "other any encounter"],
                ["undead encounter", "other underground encounter", "underground encounter"],
                ["extraplanar encounter", "other extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_IfUndergroundEnvironment_UsesNightEncounters()
        {
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var specificUndergroundEncounters = new[] { "specific underground encounter", "other specific underground encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Underground, specificUndergroundEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(specificUndergroundEncounters[0], 9266);

            var nightEncounters = new List<string>();
            nightEncounters.Add(extraplanarEncounters[0]);
            nightEncounters.Add(anyEncounters[0]);
            nightEncounters.Add(landEncounters[0]);
            nightEncounters.Add(undergroundEncounters[0]);
            nightEncounters.Add(specificUndergroundEncounters[0]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.Environment = EnvironmentConstants.Underground;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific underground encounter", "land encounter", "any encounter", "underground encounter"], [], ["extraplanar encounter"]);
            Assert.That(specifications.TimeOfDay, Is.EqualTo(timeOfDay).And.Not.EqualTo(EnvironmentConstants.TimesOfDay.Night), "Specifications changed");
        }

        [Test]
        public void SelectRandomEncounterFrom_IfAllowingUnderground_UsesNightEncounters()
        {
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);

            var nightEncounters = new List<string>();
            nightEncounters.Add(extraplanarEncounters[0]);
            nightEncounters.Add(anyEncounters[0]);
            nightEncounters.Add(landEncounters[0]);
            nightEncounters.Add(undergroundEncounters[0]);
            nightEncounters.Add(specificEnvironmentEncounters[0]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter", "land encounter", "any encounter"], ["underground encounter"], ["extraplanar encounter"]);
            Assert.That(specifications.TimeOfDay, Is.EqualTo(timeOfDay).And.Not.EqualTo(EnvironmentConstants.TimesOfDay.Night), "Specifications changed");
        }

        [Test]
        public void SelectRandomEncounterFrom_GetAllPossibleWeightedEncounters_WithoutAquaticOrUnderground()
        {
            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[0]);

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter", "land encounter", "any encounter"], [], ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_GetAllPossibleWeightedCivilizedEncounters()
        {
            var specificCivilizedEncounters = new[] { "specific civilized encounter", "other specific civilized encounter" };
            SetUpEncounterGroup(temperature + EnvironmentConstants.Civilized, specificCivilizedEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificCivilizedEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(specificCivilizedEncounters[0]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);

            specifications.Environment = EnvironmentConstants.Civilized;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific civilized encounter", "civilized encounter", "other land encounter", "other any encounter"], [], ["other extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_ApplyFiltersToRandomEncounter()
        {
            specificEnvironmentEncounters.Add("wrong encounter");
            SetupEncounterLevel("wrong encounter", 9266);
            timeOfDayEncounters.Add("wrong encounter");

            filters["filter"].Add("specific environment encounter");

            specifications.CreatureTypeFilters = ["filter"];

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_EncounterMatchesIfAnyCreatureMatchesFilter()
        {
            mockCollectionSelector
                .Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<Dictionary<string, string>>>()))
                .Returns((IEnumerable<Dictionary<string, string>> collection) => collection.ElementAt(1));

            specificEnvironmentEncounters.Add("wrong encounter");
            specificEnvironmentEncounters.Add("other encounter");
            SetupEncounterLevel("wrong encounter", 9266);
            SetupEncounterLevel("other encounter", 9266);
            timeOfDayEncounters.Add("wrong encounter");
            timeOfDayEncounters.Add("other encounter");

            filters["filter"].Add("encounter");
            filters["filter"].Add("other encounter");

            specifications.CreatureTypeFilters = ["filter"];

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["other encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_EncounterMatchesIfCreatureMatchesAnyFilter()
        {
            mockCollectionSelector
                .Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>()))
                .Returns((IEnumerable<string> collection) => collection.ElementAt(1));

            specificEnvironmentEncounters.Add("wrong encounter");
            specificEnvironmentEncounters.Add("other encounter");
            SetupEncounterLevel("wrong encounter", 9266);
            SetupEncounterLevel("other encounter", 9266);
            timeOfDayEncounters.Add("wrong encounter");
            timeOfDayEncounters.Add("other encounter");

            filters["filter"].Add("encounter");
            filters["other filter"].Add("other encounter");

            specifications.CreatureTypeFilters = ["filter", "other filter"];

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);
            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["other encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_ApplyFiltersToAllWeightedEncounters()
        {
            specificEnvironmentEncounters.Add("wrong encounter");
            SetupEncounterLevel("wrong encounter", 9266);
            timeOfDayEncounters.Add("wrong encounter");

            filters["filter"].Add("specific environment encounter");

            specifications.CreatureTypeFilters = ["filter"];

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter"], [], []);
        }

        [Test]
        public void SelectRandomEncounterFrom_AquaticEnvironmentDoesNotHaveNonAquaticEncounters()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(aquaticEncounters[0]);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);

            specifications.Environment = EnvironmentConstants.Aquatic;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific aquatic encounter", "aquatic encounter", "any encounter"], [], ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_CanAddAquaticToAnEnvironment()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(specificEnvironmentEncounters[0]);
            timeOfDayEncounters.Add(aquaticEncounters[0]);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);

            specifications.AllowAquatic = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific environment encounter", "any encounter", "land encounter"],
                ["aquatic encounter", "specific aquatic encounter"],
                ["extraplanar encounter"]);

        }

        [Test]
        public void SelectRandomEncounterFrom_AddingAquaticToAquatic()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(aquaticEncounters[0]);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);

            specifications.Environment = EnvironmentConstants.Aquatic;
            specifications.AllowAquatic = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific aquatic encounter", "aquatic encounter", "any encounter"], [], ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_AddAquaticToUnderground()
        {
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var specificUndergroundEncounters = new[] { "specific underground encounter", "other specific underground encounter" };
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };
            var undergroundAquaticEncounters = new[] { "underground aquatic encounter", "other underground aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Underground, specificUndergroundEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic, undergroundAquaticEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(specificUndergroundEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[1], 9266);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[1], 9266);
            SetupEncounterLevel(undergroundAquaticEncounters[0], 9266);
            SetupEncounterLevel(undergroundAquaticEncounters[1], 9266);

            var nightEncounters = new List<string>();
            nightEncounters.Add(extraplanarEncounters[0]);
            nightEncounters.Add(anyEncounters[0]);
            nightEncounters.Add(landEncounters[0]);
            nightEncounters.Add(undergroundEncounters[0]);
            nightEncounters.Add(specificUndergroundEncounters[0]);
            nightEncounters.Add(aquaticEncounters[0]);
            nightEncounters.Add(specificAquaticEncounters[0]);
            nightEncounters.Add(undergroundAquaticEncounters[0]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.Environment = EnvironmentConstants.Underground;
            specifications.AllowAquatic = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific underground encounter", "any encounter", "land encounter", "underground encounter"],
                ["aquatic encounter", "specific aquatic encounter", "underground aquatic encounter"],
                ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_AddAquaticToCivilized()
        {
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[1], 9266);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[1], 9266);

            timeOfDayEncounters.Add(extraplanarEncounters[0]);
            timeOfDayEncounters.Add(extraplanarEncounters[1]);
            timeOfDayEncounters.Add(landEncounters[0]);
            timeOfDayEncounters.Add(landEncounters[1]);
            timeOfDayEncounters.Add(anyEncounters[0]);
            timeOfDayEncounters.Add(anyEncounters[1]);
            timeOfDayEncounters.Add(civilizedEncounters[0]);
            timeOfDayEncounters.Add(aquaticEncounters[0]);
            timeOfDayEncounters.Add(aquaticEncounters[1]);
            timeOfDayEncounters.Add(specificAquaticEncounters[0]);
            timeOfDayEncounters.Add(specificAquaticEncounters[1]);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);
            wildernessEncounters.Add(aquaticEncounters[0]);
            wildernessEncounters.Add(specificAquaticEncounters[0]);

            specifications.Environment = EnvironmentConstants.Civilized;
            specifications.AllowAquatic = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["civilized encounter", "other any encounter", "other land encounter"],
                ["other specific aquatic encounter", "other aquatic encounter"],
                ["other extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_CanAddUndergroundToAnEnvironment()
        {
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);

            var nightEncounters = new List<string>();
            nightEncounters.Add(extraplanarEncounters[0]);
            nightEncounters.Add(extraplanarEncounters[1]);
            nightEncounters.Add(anyEncounters[0]);
            nightEncounters.Add(anyEncounters[1]);
            nightEncounters.Add(landEncounters[0]);
            nightEncounters.Add(landEncounters[1]);
            nightEncounters.Add(undergroundEncounters[0]);
            nightEncounters.Add(undergroundEncounters[1]);
            nightEncounters.Add(specificEnvironmentEncounters[0]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific environment encounter", "any encounter", "land encounter"], ["underground encounter"], ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_AddingUndergroundToUnderground()
        {
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var specificUndergroundEncounters = new[] { "specific underground encounter", "other specific underground encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Underground, specificUndergroundEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(specificUndergroundEncounters[0], 9266);

            var nightEncounters = new List<string>();
            nightEncounters.Add(extraplanarEncounters[0]);
            nightEncounters.Add(anyEncounters[0]);
            nightEncounters.Add(landEncounters[0]);
            nightEncounters.Add(undergroundEncounters[0]);
            nightEncounters.Add(specificUndergroundEncounters[0]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.Environment = EnvironmentConstants.Underground;
            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(["specific underground encounter", "any encounter", "land encounter", "underground encounter"], [], ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_GetAllPossibleWeightedEncounters_AddUndergroundAndAquatic()
        {
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var undergroundAquaticEncounters = new[] { "underground aquatic encounter", "other underground aquatic encounter" };
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic, undergroundAquaticEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[1], 9266);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[1], 9266);
            SetupEncounterLevel(specificEnvironmentEncounters[0], 9266);
            SetupEncounterLevel(undergroundAquaticEncounters[0], 9266);

            var nightEncounters = new List<string>();
            nightEncounters.Add(extraplanarEncounters[0]);
            nightEncounters.Add(anyEncounters[0]);
            nightEncounters.Add(landEncounters[0]);
            nightEncounters.Add(specificEnvironmentEncounters[0]);
            nightEncounters.Add(undergroundEncounters[0]);
            nightEncounters.Add(aquaticEncounters[0]);
            nightEncounters.Add(specificAquaticEncounters[0]);
            nightEncounters.Add(undergroundAquaticEncounters[0]);

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            specifications.AllowAquatic = true;
            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific environment encounter", "any encounter", "land encounter"],
                ["aquatic encounter", "specific aquatic encounter", "underground encounter", "underground aquatic encounter"],
                ["extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_AddUndergroundToCivilized()
        {
            var specificCivilizedEncounters = new[] { "specific civilized encounter", "other specific civilized encounter" };
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };

            SetUpEncounterGroup(temperature + EnvironmentConstants.Civilized, specificCivilizedEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificCivilizedEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[1], 9266);

            var nightEncounters = new List<string>
            {
                extraplanarEncounters[0],
                extraplanarEncounters[1],
                anyEncounters[0],
                anyEncounters[1],
                landEncounters[0],
                landEncounters[1],
                civilizedEncounters[0],
                specificCivilizedEncounters[0],
                undergroundEncounters[0],
                undergroundEncounters[1]
            };

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(undergroundEncounters[0]);

            specifications.Environment = EnvironmentConstants.Civilized;
            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific civilized encounter", "civilized encounter", "other any encounter", "other land encounter"],
                ["other underground encounter"],
                ["other extraplanar encounter"]);
        }

        [Test]
        public void SelectRandomEncounterFrom_AddUndergroundAndAquaticToCivilized()
        {
            var specificCivilizedEncounters = new[] { "specific civilized encounter", "other specific civilized encounter" };
            var undergroundEncounters = new[] { "underground encounter", "other underground encounter" };
            var undergroundAquaticEncounters = new[] { "underground aquatic encounter", "other underground aquatic encounter" };
            var aquaticEncounters = new[] { "aquatic encounter", "other aquatic encounter" };
            var specificAquaticEncounters = new[] { "specific aquatic encounter", "other specific aquatic encounter" };

            SetUpEncounterGroup(temperature + EnvironmentConstants.Civilized, specificCivilizedEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground, undergroundEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic, undergroundAquaticEncounters);
            SetUpEncounterGroup(EnvironmentConstants.Aquatic, aquaticEncounters);
            SetUpEncounterGroup(temperature + EnvironmentConstants.Aquatic, specificAquaticEncounters);

            SetupEncounterLevel(extraplanarEncounters[0], 9266);
            SetupEncounterLevel(extraplanarEncounters[1], 9266);
            SetupEncounterLevel(anyEncounters[0], 9266);
            SetupEncounterLevel(anyEncounters[1], 9266);
            SetupEncounterLevel(landEncounters[0], 9266);
            SetupEncounterLevel(landEncounters[1], 9266);
            SetupEncounterLevel(civilizedEncounters[0], 9266);
            SetupEncounterLevel(specificCivilizedEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[0], 9266);
            SetupEncounterLevel(undergroundEncounters[1], 9266);
            SetupEncounterLevel(undergroundAquaticEncounters[0], 9266);
            SetupEncounterLevel(undergroundAquaticEncounters[1], 9266);
            SetupEncounterLevel(aquaticEncounters[0], 9266);
            SetupEncounterLevel(aquaticEncounters[1], 9266);
            SetupEncounterLevel(specificAquaticEncounters[0], 9266);
            SetupEncounterLevel(specificAquaticEncounters[1], 9266);

            var nightEncounters = new List<string>
            {
                extraplanarEncounters[0],
                extraplanarEncounters[1],
                anyEncounters[0],
                anyEncounters[1],
                landEncounters[0],
                landEncounters[1],
                civilizedEncounters[0],
                specificCivilizedEncounters[0],
                undergroundEncounters[0],
                undergroundEncounters[1],
                undergroundAquaticEncounters[0],
                undergroundAquaticEncounters[1],
                aquaticEncounters[0],
                aquaticEncounters[1],
                specificAquaticEncounters[0],
                specificAquaticEncounters[1]
            };

            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, nightEncounters);

            wildernessEncounters.Add(extraplanarEncounters[0]);
            wildernessEncounters.Add(anyEncounters[0]);
            wildernessEncounters.Add(landEncounters[0]);
            wildernessEncounters.Add(undergroundEncounters[0]);
            wildernessEncounters.Add(undergroundAquaticEncounters[0]);
            wildernessEncounters.Add(aquaticEncounters[0]);
            wildernessEncounters.Add(specificAquaticEncounters[0]);

            specifications.Environment = EnvironmentConstants.Civilized;
            specifications.AllowAquatic = true;
            specifications.AllowUnderground = true;

            var encounter = encounterCollectionSelector.SelectRandomEncounterFrom(specifications);

            Assert.That(encounter, Is.EqualTo("my random encounter"));
            AssertEncounterWeight(
                ["specific civilized encounter", "civilized encounter", "other any encounter", "other land encounter"],
                ["other aquatic encounter", "other specific aquatic encounter", "other underground encounter", "other underground aquatic encounter"],
                ["other extraplanar encounter"]);
        }

        [Test]
        public void SelectPossibleEncountersFrom_ReturnsPossibleEncounters_Some()
        {
            SetUpEncounterGroup("temperatureenvironment", new[] { "my encounter", "my wrong encounter" });
            SetUpEncounterGroup("time of day", new[]
            {
                "my encounter",
                "my temperate encounter",
                "my wrong encounter",
                "my any encounter",
                "my extraplanar encounter",
                "my warm aquatic encounter",
                "my cold aquatic encounter",
                "my warm civilized encounter",
                "my cold civilized encounter",
                "my day encounter" });
            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, new[]
            {
                "my night encounter",
                "my cold encounter",
                "my wrong encounter",
                "my land encounter",
                "my aquatic encounter",
                "my temperate aquatic encounter",
                "my civilized encounter",
                "my temperate civilized encounter",
                "my underground encounter",
                "my underground aquatic encounter",
                "my other encounter" });

            SetupEncounterLevel("my encounter", 783);
            SetupEncounterLevel("my temperate encounter", 26);
            SetupEncounterLevel("my cold encounter", 6);
            SetupEncounterLevel("my other encounter", 9);

            landEncounters.Add("my land encounter");
            anyEncounters.Add("my any encounter");
            extraplanarEncounters.Add("my extraplanar encounter");
            SetupEncounterLevel("my land encounter", 2);
            SetupEncounterLevel("my any encounter", 10);
            SetupEncounterLevel("my extraplanar encounter", 4);

            SetupEncounterFilter("filter 1", "my encounter", "my other encounter");
            SetupEncounterFilter("filter 2", "my other land encounter", "my other any encounter");

            var allSetSpecifications = AllSetSpecifications();
            var possibleEncounters = encounterCollectionSelector.SelectPossibleEncountersFrom(allSetSpecifications);

            //INFO: Since this method is only used in the EncounterValidator, and immediately followed with .Any(), we will not assert contents
            Assert.That(possibleEncounters, Is.Not.Empty);
        }

        [Test]
        public void SelectPossibleEncountersFrom_ReturnsPossibleEncounters_None()
        {
            SetUpEncounterGroup("temperatureenvironment", new[] { "my encounter", "my wrong encounter" });
            SetUpEncounterGroup("time of day", new[]
            {
                "my encounter",
                "my temperate encounter",
                "my wrong encounter",
                "my any encounter",
                "my extraplanar encounter",
                "my warm aquatic encounter",
                "my cold aquatic encounter",
                "my warm civilized encounter",
                "my cold civilized encounter",
                "my day encounter" });
            SetUpEncounterGroup(EnvironmentConstants.TimesOfDay.Night, new[]
            {
                "my night encounter",
                "my cold encounter",
                "my wrong encounter",
                "my land encounter",
                "my aquatic encounter",
                "my temperate aquatic encounter",
                "my civilized encounter",
                "my temperate civilized encounter",
                "my underground encounter",
                "my underground aquatic encounter",
                "my other encounter" });

            SetupEncounterLevel("my encounter", 9);
            SetupEncounterLevel("my temperate encounter", 26);
            SetupEncounterLevel("my cold encounter", 6);
            SetupEncounterLevel("my other encounter", 9);

            landEncounters.Add("my land encounter");
            anyEncounters.Add("my any encounter");
            extraplanarEncounters.Add("my extraplanar encounter");
            SetupEncounterLevel("my land encounter", 2);
            SetupEncounterLevel("my any encounter", 10);
            SetupEncounterLevel("my extraplanar encounter", 4);

            SetupEncounterFilter("filter 1", "my wrong encounter", "my other encounter");
            SetupEncounterFilter("filter 2", "my other wrong encounter", "my other aquatic encounter");

            var allSetSpecifications = AllSetSpecifications();
            var possibleEncounters = encounterCollectionSelector.SelectPossibleEncountersFrom(allSetSpecifications);

            //INFO: Since this method is only used in the EncounterValidator, and immediately followed with .Any(), we will not assert contents
            Assert.That(possibleEncounters, Is.Empty);
        }

        [Test]
        public void SelectPossibleEncountersFrom_DoesNotChangeSpecifications()
        {
            var specifications = AllSetSpecifications();
            specifications.AllowUnderground = true;

            encounterCollectionSelector.SelectPossibleEncountersFrom(specifications);
            Assert.That(specifications.TimeOfDay, Is.EqualTo("time of day").And.Not.EqualTo(EnvironmentConstants.TimesOfDay.Night));
        }

        private static EncounterSpecifications AllSetSpecifications() => new()
        {
            Environment = "environment",
            Temperature = "temperature",
            TimeOfDay = "time of day",
            Level = 783,
            AllowAquatic = false,
            AllowUnderground = false,
            CreatureTypeFilters = ["filter 1", "filter 2"],
        };
    }
}
