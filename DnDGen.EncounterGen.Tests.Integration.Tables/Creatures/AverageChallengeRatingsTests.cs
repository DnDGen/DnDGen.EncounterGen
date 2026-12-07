using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Creatures
{
    [TestFixture]
    public class AverageChallengeRatingsTests : CollectionTests
    {
        protected override string tableName => TableNameConstants.AverageChallengeRatings;

        private ICollectionDataSelector<CreatureDataSelection> creatureDataSelector;

        [SetUp]
        public void Setup()
        {
            creatureDataSelector = GetNewInstanceOf<ICollectionDataSelector<CreatureDataSelection>>();
        }

        [Test]
        public override void EntriesAreComplete()
        {
            var levels = Enumerable.Range(EncounterSpecifications.MinimumLevel, EncounterSpecifications.MaximumLevel)
                .Select(l => l.ToString())
                .Union(
                [
                    ChallengeRatingConstants.Zero,
                    ChallengeRatingConstants.OneTenth,
                    ChallengeRatingConstants.OneEighth,
                    ChallengeRatingConstants.OneSixth,
                    ChallengeRatingConstants.OneFourth,
                    ChallengeRatingConstants.OneThird,
                    ChallengeRatingConstants.OneHalf,
                ]);

            AssertNamesAreComplete(levels);
        }

        [TestCase(ChallengeRatingConstants.Zero)]
        [TestCase(ChallengeRatingConstants.OneTenth)]
        [TestCase(ChallengeRatingConstants.OneEighth)]
        [TestCase(ChallengeRatingConstants.OneSixth)]
        [TestCase(ChallengeRatingConstants.OneFourth)]
        [TestCase(ChallengeRatingConstants.OneThird)]
        [TestCase(ChallengeRatingConstants.OneHalf)]
        [TestCase(ChallengeRatingConstants.One)]
        [TestCase(ChallengeRatingConstants.Two)]
        [TestCase(ChallengeRatingConstants.Three)]
        [TestCase(ChallengeRatingConstants.Four)]
        [TestCase(ChallengeRatingConstants.Five)]
        [TestCase(ChallengeRatingConstants.Six)]
        [TestCase(ChallengeRatingConstants.Seven)]
        [TestCase(ChallengeRatingConstants.Eight)]
        [TestCase(ChallengeRatingConstants.Nine)]
        [TestCase(ChallengeRatingConstants.Ten)]
        [TestCase(ChallengeRatingConstants.Eleven)]
        [TestCase(ChallengeRatingConstants.Twelve)]
        [TestCase(ChallengeRatingConstants.Thirteen)]
        [TestCase(ChallengeRatingConstants.Fourteen)]
        [TestCase(ChallengeRatingConstants.Fifteen)]
        [TestCase(ChallengeRatingConstants.Sixteen)]
        [TestCase(ChallengeRatingConstants.Seventeen)]
        [TestCase(ChallengeRatingConstants.Eighteen)]
        [TestCase(ChallengeRatingConstants.Nineteen)]
        [TestCase(ChallengeRatingConstants.Twenty)]
        [TestCase(ChallengeRatingConstants.TwentyOne)]
        [TestCase(ChallengeRatingConstants.TwentyTwo)]
        [TestCase(ChallengeRatingConstants.TwentyThree)]
        [TestCase(ChallengeRatingConstants.TwentyFour)]
        [TestCase(ChallengeRatingConstants.TwentyFive)]
        [TestCase(ChallengeRatingConstants.TwentySix)]
        [TestCase(ChallengeRatingConstants.TwentySeven)]
        [TestCase(ChallengeRatingConstants.TwentyEight)]
        [TestCase(ChallengeRatingConstants.TwentyNine)]
        [TestCase(ChallengeRatingConstants.Thirty)]
        public void AverageChallengeRatingGroup(string cr)
        {
            Assert.That(table, Contains.Key(cr));

            var creatureData = creatureDataSelector.SelectAllFrom(Config.Name, TableNameConstants.CreatureData);
            var creaturesOfCR = creatureData
                .Where(kvp => kvp.Value.Single().ChallengeRating == cr)
                .Select(kvp => kvp.Key);
            Assert.That(table[cr], Is.Unique.And.EquivalentTo(creaturesOfCR));
        }
    }
}
