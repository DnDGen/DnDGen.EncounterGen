using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class CreatureDataSelectionTests
    {
        private CreatureDataSelection selection;

        private static readonly string[] descriptions = ["my description", ""];
        private static readonly string[] challengeRatings = ["0", "1/2", "9"];
        private static readonly bool[] booleans = [true, false];
        //INFO: The partial rates are the ones the SRD's treasure entries use:
        //1/10 coins (Gelatinous Cube), 1/4 goods (Giant Bee, honey only), and 50% (Lizardfolk)
        private static readonly double[] rates = [0, 0.1, 0.25, 0.5, 1, 2];

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                foreach (var description in descriptions)
                    foreach (var challengeRating in challengeRatings)
                        foreach (var isCharacter in booleans)
                            foreach (var isGroup in booleans)
                                foreach (var coin in rates)
                                    foreach (var goods in rates)
                                        foreach (var items in rates)
                                            yield return new TestCaseData(description, challengeRating, isCharacter, isGroup, coin, goods, items);
            }
        }

        [SetUp]
        public void Setup()
        {
            selection = new CreatureDataSelection();
        }

        [Test]
        public void CreatureDataSelectionIsInitialized()
        {
            Assert.That(selection.Key, Is.Empty);
            Assert.That(selection.Name, Is.Empty);
            Assert.That(selection.Description, Is.Empty);
            Assert.That(selection.ChallengeRating, Is.Empty);
            Assert.That(selection.IsCharacter, Is.False);
            Assert.That(selection.IsGroup, Is.False);
            Assert.That(selection.CoinRate, Is.Zero);
            Assert.That(selection.GoodsRate, Is.Zero);
            Assert.That(selection.ItemsRate, Is.Zero);
        }

        [Test]
        public void SectionCountIs9()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(9));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string description, string challengeRating, bool isCharacter, bool isGroup, double coin, double goods, double items)
        {
            var data = BuildData(description, challengeRating, isCharacter, isGroup, coin, goods, items);

            var newSelection = CreatureDataSelection.Map(data);
            AssertSelection(newSelection, description, challengeRating, isCharacter, isGroup, coin, goods, items);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string description, string challengeRating, bool isCharacter, bool isGroup, double coin, double goods, double items)
        {
            var newSelection = BuildSelection(description, challengeRating, isCharacter, isGroup, coin, goods, items);

            var data = CreatureDataSelection.Map(newSelection);
            var expected = BuildData(description, challengeRating, isCharacter, isGroup, coin, goods, items);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_ReturnsSelection(string description, string challengeRating, bool isCharacter, bool isGroup, double coin, double goods, double items)
        {
            var data = BuildData(description, challengeRating, isCharacter, isGroup, coin, goods, items);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, description, challengeRating, isCharacter, isGroup, coin, goods, items);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_ReturnsString(string description, string challengeRating, bool isCharacter, bool isGroup, double coin, double goods, double items)
        {
            var newSelection = BuildSelection(description, challengeRating, isCharacter, isGroup, coin, goods, items);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(description, challengeRating, isCharacter, isGroup, coin, goods, items);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string description, string challengeRating, bool isCharacter, bool isGroup, double coin, double goods, double items)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.CreatureData.Key] = "my creature key";
            data[DataIndexConstants.CreatureData.Name] = "my creature";
            data[DataIndexConstants.CreatureData.Description] = description;
            data[DataIndexConstants.CreatureData.ChallengeRating] = challengeRating;
            data[DataIndexConstants.CreatureData.IsCharacter] = isCharacter.ToString();
            data[DataIndexConstants.CreatureData.IsGroup] = isGroup.ToString();
            data[DataIndexConstants.CreatureData.CoinRate] = coin.ToString();
            data[DataIndexConstants.CreatureData.GoodsRate] = goods.ToString();
            data[DataIndexConstants.CreatureData.ItemsRate] = items.ToString();

            return data;
        }

        private static CreatureDataSelection BuildSelection(string description, string challengeRating, bool isCharacter, bool isGroup, double coin, double goods, double items)
        {
            return new CreatureDataSelection
            {
                Key = "my creature key",
                Name = "my creature",
                Description = description,
                ChallengeRating = challengeRating,
                IsCharacter = isCharacter,
                IsGroup = isGroup,
                CoinRate = coin,
                GoodsRate = goods,
                ItemsRate = items,
            };
        }

        private static void AssertSelection(CreatureDataSelection actual, string description, string challengeRating, bool isCharacter, bool isGroup, double coin, double goods, double items)
        {
            Assert.That(actual.Key, Is.EqualTo("my creature key"));
            Assert.That(actual.Name, Is.EqualTo("my creature"));
            Assert.That(actual.Description, Is.EqualTo(description));
            Assert.That(actual.ChallengeRating, Is.EqualTo(challengeRating));
            Assert.That(actual.IsCharacter, Is.EqualTo(isCharacter));
            Assert.That(actual.IsGroup, Is.EqualTo(isGroup));
            Assert.That(actual.CoinRate, Is.EqualTo(coin));
            Assert.That(actual.GoodsRate, Is.EqualTo(goods));
            Assert.That(actual.ItemsRate, Is.EqualTo(items));
        }
    }
}
