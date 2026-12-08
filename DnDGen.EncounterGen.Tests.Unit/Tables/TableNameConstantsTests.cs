using DnDGen.EncounterGen.Tables;
using NUnit.Framework;

namespace DnDGen.EncounterGen.Tests.Unit.Tables
{
    [TestFixture]
    public class TableNameConstantsTests
    {
        [TestCase(TableNameConstants.AverageChallengeRatings, "AverageChallengeRatings")]
        [TestCase(TableNameConstants.AverageEncounterLevels, "AverageEncounterLevels")]
        [TestCase(TableNameConstants.CharacterData, "CharacterData")]
        [TestCase(TableNameConstants.CreatureData, "CreatureData")]
        [TestCase(TableNameConstants.CreatureGroups, "CreatureGroups")]
        [TestCase(TableNameConstants.EncounterCreatures, "EncounterCreatures")]
        [TestCase(TableNameConstants.EncounterGroups, "EncounterGroups")]
        [TestCase(TableNameConstants.EncounterLevelModifiers, "EncounterLevelModifiers")]
        [TestCase(TableNameConstants.TreasureGroups, "TreasureGroups")]
        public void Constant(string constant, string value)
        {
            Assert.That(constant, Is.EqualTo(value));
        }
    }
}
