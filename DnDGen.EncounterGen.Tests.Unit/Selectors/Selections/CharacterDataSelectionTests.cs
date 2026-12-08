using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class CharacterDataSelectionTests
    {
        private CharacterDataSelection selection;

        private static readonly string[] baseRaces = ["my base race", ""];
        private static readonly string[] metaraces = ["my metarace", ""];
        private static readonly string[][] classLists = [[], ["my class"], ["my class", "my other class"]];
        private static readonly string[] levels = ["9", "1d3+3"];

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                foreach (var baseRace in baseRaces)
                    foreach (var metarace in metaraces)
                        foreach (var classes in classLists)
                            foreach (var level in levels)
                                yield return new TestCaseData(baseRace, metarace, classes, level);
            }
        }

        [SetUp]
        public void Setup()
        {
            selection = new CharacterDataSelection();
        }

        [Test]
        public void CharacterDataSelectionIsInitialized()
        {
            Assert.That(selection.BaseRace, Is.Empty);
            Assert.That(selection.Metarace, Is.Empty);
            Assert.That(selection.Classes, Is.Empty);
            Assert.That(selection.Level, Is.Empty);
        }

        [Test]
        public void SectionCountIs4()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(4));
        }

        [Test]
        public void ClassDelimiter()
        {
            Assert.That(CharacterDataSelection.Delimiter, Is.EqualTo('|'));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string baseRace, string metarace, string[] classes, string level)
        {
            var data = BuildData(baseRace, metarace, classes, level);

            var newSelection = CharacterDataSelection.Map(data);
            AssertSelection(newSelection, baseRace, metarace, classes, level);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string baseRace, string metarace, string[] classes, string level)
        {
            var newSelection = BuildSelection(baseRace, metarace, classes, level);

            var data = CharacterDataSelection.Map(newSelection);
            var expected = BuildData(baseRace, metarace, classes, level);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_ReturnsSelection(string baseRace, string metarace, string[] classes, string level)
        {
            var data = BuildData(baseRace, metarace, classes, level);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, baseRace, metarace, classes, level);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_ReturnsString(string baseRace, string metarace, string[] classes, string level)
        {
            var newSelection = BuildSelection(baseRace, metarace, classes, level);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(baseRace, metarace, classes, level);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string baseRace, string metarace, string[] classes, string level)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.CharacterData.BaseRace] = baseRace;
            data[DataIndexConstants.CharacterData.Metarace] = metarace;
            data[DataIndexConstants.CharacterData.Classes] = string.Join('|', classes);
            data[DataIndexConstants.CharacterData.Level] = level;

            return data;
        }

        private static CharacterDataSelection BuildSelection(string baseRace, string metarace, string[] classes, string level)
        {
            return new CharacterDataSelection
            {
                BaseRace = baseRace,
                Metarace = metarace,
                Classes = classes,
                Level = level,
            };
        }

        private static void AssertSelection(CharacterDataSelection actual, string baseRace, string metarace, string[] classes, string level)
        {
            Assert.That(actual.BaseRace, Is.EqualTo(baseRace));
            Assert.That(actual.Metarace, Is.EqualTo(metarace));
            Assert.That(actual.Classes, Is.EqualTo(classes));
            Assert.That(actual.Level, Is.EqualTo(level));
        }
    }
}
