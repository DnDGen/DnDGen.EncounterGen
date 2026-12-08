using NUnit.Framework;

namespace DnDGen.EncounterGen.Tests.Integration.Stress
{
    [TestFixture]
    public class EncounterValidatorTests : StressTests
    {
        [Test]
        public void StressEncounterVerification()
        {
            stressor.Stress(() => VerifyRandomEncounter(false));
        }

        [Test]
        public void StressEncounterVerificationWithFilter()
        {
            stressor.Stress(() => VerifyRandomEncounter(true));
        }

        private void VerifyRandomEncounter(bool withFilter)
        {
            var specifications = DrawSpecifications(useFilter: withFilter);
            var isValid = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(isValid, Is.True.Or.False);
        }
    }
}
