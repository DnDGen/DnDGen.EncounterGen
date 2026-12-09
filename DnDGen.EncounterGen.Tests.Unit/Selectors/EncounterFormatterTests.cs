using DnDGen.EncounterGen.Selectors;
using NUnit.Framework;

namespace DnDGen.EncounterGen.Tests.Unit.Selectors
{
    [TestFixture]
    public class EncounterFormatterTests
    {
        private IEncounterFormatter encounterFormatter;

        [SetUp]
        public void Setup()
        {
            encounterFormatter = new EncounterFormatter();
        }

        [Test]
        public void SelectCreatureAndAmount_FromEncounterCreatures()
        {
            var encounterCreatures = new[] { "creature/amount" };

            var creaturesAndAmounts = encounterFormatter.SelectCreaturesAndAmountsFrom(encounterCreatures);
            Assert.That(creaturesAndAmounts["creature"], Is.EqualTo("amount"));
            Assert.That(creaturesAndAmounts.Count, Is.EqualTo(1));
        }

        [Test]
        public void SelectCreaturesAndAmounts_FromEncounterCreatures()
        {
            var encounterCreatures = new[] { "creature/amount", "other creature/other amount" };

            var creaturesAndAmounts = encounterFormatter.SelectCreaturesAndAmountsFrom(encounterCreatures);
            Assert.That(creaturesAndAmounts["creature"], Is.EqualTo("amount"));
            Assert.That(creaturesAndAmounts["other creature"], Is.EqualTo("other amount"));
            Assert.That(creaturesAndAmounts.Count, Is.EqualTo(2));
        }
    }
}
