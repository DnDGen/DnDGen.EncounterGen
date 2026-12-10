using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class EncounterDataSelectionTests
    {
        private EncounterDataSelection selection;

        private static readonly int[] levels = [1, 30];
        private static readonly string[][] lists = [[], ["first"], ["first", "second"]];
        private static readonly bool[] booleans = [true, false];

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                foreach (var level in levels)
                    foreach (var types in lists)
                        foreach (var times in lists)
                            foreach (var extraplanar in booleans)
                                foreach (var character in booleans)
                                    foreach (var wilderness in booleans)
                                        foreach (var aquaticOnly in booleans)
                                            foreach (var undergroundOnly in booleans)
                                                yield return new TestCaseData(level, types, times, extraplanar, character, wilderness, aquaticOnly, undergroundOnly);
            }
        }

        [SetUp]
        public void Setup()
        {
            selection = new EncounterDataSelection();
        }

        [Test]
        public void EncounterDataSelectionIsInitialized()
        {
            Assert.That(selection.Name, Is.Empty);
            Assert.That(selection.AverageLevel, Is.Zero);
            Assert.That(selection.CreatureTypes, Is.Empty);
            Assert.That(selection.TimesOfDay, Is.Empty);
            Assert.That(selection.IsExtraplanar, Is.False);
            Assert.That(selection.IsCharacter, Is.False);
            Assert.That(selection.IsWilderness, Is.False);
            Assert.That(selection.IsAquaticOnly, Is.False);
            Assert.That(selection.IsUndergroundOnly, Is.False);
        }

        [Test]
        public void SectionCountIs9()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(9));
        }

        [Test]
        public void DelimiterDoesNotCollideWithSeparator()
        {
            Assert.That(EncounterDataSelection.Delimiter, Is.EqualTo('|'));
            Assert.That(EncounterDataSelection.Delimiter, Is.Not.EqualTo(selection.Separator));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(int level, string[] types, string[] times, bool extraplanar, bool character, bool wilderness, bool aquaticOnly, bool undergroundOnly)
        {
            var data = BuildData(level, types, times, extraplanar, character, wilderness, aquaticOnly, undergroundOnly);

            var newSelection = EncounterDataSelection.Map(data);
            AssertSelection(newSelection, level, types, times, extraplanar, character, wilderness, aquaticOnly, undergroundOnly);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(int level, string[] types, string[] times, bool extraplanar, bool character, bool wilderness, bool aquaticOnly, bool undergroundOnly)
        {
            var newSelection = BuildSelection(level, types, times, extraplanar, character, wilderness, aquaticOnly, undergroundOnly);

            var data = EncounterDataSelection.Map(newSelection);
            var expected = BuildData(level, types, times, extraplanar, character, wilderness, aquaticOnly, undergroundOnly);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_ReturnsSelection(int level, string[] types, string[] times, bool extraplanar, bool character, bool wilderness, bool aquaticOnly, bool undergroundOnly)
        {
            var data = BuildData(level, types, times, extraplanar, character, wilderness, aquaticOnly, undergroundOnly);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, level, types, times, extraplanar, character, wilderness, aquaticOnly, undergroundOnly);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_ReturnsString(int level, string[] types, string[] times, bool extraplanar, bool character, bool wilderness, bool aquaticOnly, bool undergroundOnly)
        {
            var newSelection = BuildSelection(level, types, times, extraplanar, character, wilderness, aquaticOnly, undergroundOnly);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(level, types, times, extraplanar, character, wilderness, aquaticOnly, undergroundOnly);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(int level, string[] types, string[] times, bool extraplanar, bool character, bool wilderness, bool aquaticOnly, bool undergroundOnly)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.EncounterData.Name] = "my encounter";
            data[DataIndexConstants.EncounterData.AverageLevel] = level.ToString();
            data[DataIndexConstants.EncounterData.CreatureTypes] = string.Join('|', types);
            data[DataIndexConstants.EncounterData.TimesOfDay] = string.Join('|', times);
            data[DataIndexConstants.EncounterData.IsExtraplanar] = extraplanar.ToString();
            data[DataIndexConstants.EncounterData.IsCharacter] = character.ToString();
            data[DataIndexConstants.EncounterData.IsWilderness] = wilderness.ToString();
            data[DataIndexConstants.EncounterData.IsAquaticOnly] = aquaticOnly.ToString();
            data[DataIndexConstants.EncounterData.IsUndergroundOnly] = undergroundOnly.ToString();

            return data;
        }

        private static EncounterDataSelection BuildSelection(int level, string[] types, string[] times, bool extraplanar, bool character, bool wilderness, bool aquaticOnly, bool undergroundOnly)
        {
            return new EncounterDataSelection
            {
                Name = "my encounter",
                AverageLevel = level,
                CreatureTypes = types,
                TimesOfDay = times,
                IsExtraplanar = extraplanar,
                IsCharacter = character,
                IsWilderness = wilderness,
                IsAquaticOnly = aquaticOnly,
                IsUndergroundOnly = undergroundOnly,
            };
        }

        private static void AssertSelection(EncounterDataSelection actual, int level, string[] types, string[] times, bool extraplanar, bool character, bool wilderness, bool aquaticOnly, bool undergroundOnly)
        {
            Assert.That(actual.Name, Is.EqualTo("my encounter"));
            Assert.That(actual.AverageLevel, Is.EqualTo(level));
            Assert.That(actual.CreatureTypes, Is.EqualTo(types));
            Assert.That(actual.TimesOfDay, Is.EqualTo(times));
            Assert.That(actual.IsExtraplanar, Is.EqualTo(extraplanar));
            Assert.That(actual.IsCharacter, Is.EqualTo(character));
            Assert.That(actual.IsWilderness, Is.EqualTo(wilderness));
            Assert.That(actual.IsAquaticOnly, Is.EqualTo(aquaticOnly));
            Assert.That(actual.IsUndergroundOnly, Is.EqualTo(undergroundOnly));
        }
    }
}
