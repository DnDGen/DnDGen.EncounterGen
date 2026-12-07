using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using NUnit.Framework;

namespace DnDGen.EncounterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class CreatureDataSelectionTests
    {
        private CreatureDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new CreatureDataSelection();
        }

        [Test]
        public void CreatureDataSelectionIsInitialized()
        {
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
        public void SectionCountIs8()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(8));
        }

        [TestCase("my description", "9", false, false, 2, 1, 0.5)]
        [TestCase("", "9", false, false, 2, 1, 0.5)]
        [TestCase("my description", "1/2", false, false, 2, 1, 0.5)]
        [TestCase("my description", "0", false, false, 0, 0, 0)]
        [TestCase("my description", "9", true, false, 2, 1, 0.5)]
        [TestCase("my description", "9", false, true, 0, 0, 0)]
        public void Map_FromString_ReturnsSelection(string description, string challengeRating, bool isCharacter, bool isGroup, double coin, double goods, double items)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.CreatureData.Name] = "my creature";
            data[DataIndexConstants.CreatureData.Description] = description;
            data[DataIndexConstants.CreatureData.ChallengeRating] = challengeRating;
            data[DataIndexConstants.CreatureData.IsCharacter] = isCharacter.ToString();
            data[DataIndexConstants.CreatureData.IsGroup] = isGroup.ToString();
            data[DataIndexConstants.CreatureData.CoinRate] = coin.ToString();
            data[DataIndexConstants.CreatureData.GoodsRate] = goods.ToString();
            data[DataIndexConstants.CreatureData.ItemsRate] = items.ToString();

            var newSelection = CreatureDataSelection.Map(data);
            Assert.That(newSelection.Name, Is.EqualTo("my creature"));
            Assert.That(newSelection.Description, Is.EqualTo(description));
            Assert.That(newSelection.ChallengeRating, Is.EqualTo(challengeRating));
            Assert.That(newSelection.IsCharacter, Is.EqualTo(isCharacter));
            Assert.That(newSelection.IsGroup, Is.EqualTo(isGroup));
            Assert.That(newSelection.CoinRate, Is.EqualTo(coin));
            Assert.That(newSelection.GoodsRate, Is.EqualTo(goods));
            Assert.That(newSelection.ItemsRate, Is.EqualTo(items));
        }

        [TestCase("my description", "9", false, false, 2, 1, 0.5)]
        [TestCase("", "9", false, false, 2, 1, 0.5)]
        [TestCase("my description", "1/2", false, false, 2, 1, 0.5)]
        [TestCase("my description", "0", false, false, 0, 0, 0)]
        [TestCase("my description", "9", true, false, 2, 1, 0.5)]
        [TestCase("my description", "9", false, true, 0, 0, 0)]
        public void Map_FromSelection_ReturnsString(string description, string challengeRating, bool isCharacter, bool isGroup, double coin, double goods, double items)
        {
            var newSelection = new CreatureDataSelection
            {
                Name = "my creature",
                Description = description,
                ChallengeRating = challengeRating,
                IsCharacter = isCharacter,
                IsGroup = isGroup,
                CoinRate = coin,
                GoodsRate = goods,
                ItemsRate = items,
            };

            var data = CreatureDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(new[]
            {
                "my creature",
                description,
                challengeRating,
                isCharacter.ToString(),
                isGroup.ToString(),
                coin.ToString(),
                goods.ToString(),
                items.ToString(),
            }));
        }

        [Test]
        public void MapTo_ReturnsSelection()
        {
            var data = new[] { "my creature", "my description", "1/2", "True", "False", "2", "1", "0.5" };

            var newSelection = selection.MapTo(data);
            Assert.That(newSelection.Name, Is.EqualTo("my creature"));
            Assert.That(newSelection.Description, Is.EqualTo("my description"));
            Assert.That(newSelection.ChallengeRating, Is.EqualTo("1/2"));
            Assert.That(newSelection.IsCharacter, Is.True);
            Assert.That(newSelection.IsGroup, Is.False);
            Assert.That(newSelection.CoinRate, Is.EqualTo(2));
            Assert.That(newSelection.GoodsRate, Is.EqualTo(1));
            Assert.That(newSelection.ItemsRate, Is.EqualTo(0.5));
        }

        [Test]
        public void MapFrom_ReturnsString()
        {
            var newSelection = new CreatureDataSelection
            {
                Name = "my creature",
                Description = "my description",
                ChallengeRating = "1/2",
                IsCharacter = true,
                IsGroup = false,
                CoinRate = 2,
                GoodsRate = 1,
                ItemsRate = 0.5,
            };

            var data = selection.MapFrom(newSelection);
            Assert.That(data, Is.EqualTo(new[] { "my creature", "my description", "1/2", "True", "False", "2", "1", "0.5" }));
        }
    }
}
