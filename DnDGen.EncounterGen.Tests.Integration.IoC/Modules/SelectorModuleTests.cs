using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.Infrastructure.Selectors.Collections;
using NUnit.Framework;

namespace DnDGen.EncounterGen.Tests.Integration.IoC.Modules
{
    [TestFixture]
    public class SelectorModuleTests : IoCTests
    {
        [Test]
        public void EncounterLevelSelectorIsNotASingleton()
        {
            AssertNotSingleton<IEncounterLevelSelector>();
        }

        [Test]
        public void EncounterCollectionSelectorIsNotASingleton()
        {
            AssertNotSingleton<IEncounterCollectionSelector>();
        }

        [Test]
        public void ItemDataSelectorIsNotASingleton()
        {
            AssertNotSingleton<ICollectionDataSelector<ItemDataSelection>>();
        }

        [Test]
        public void EncounterDataSelectorIsNotASingleton()
        {
            AssertNotSingleton<ICollectionDataSelector<EncounterDataSelection>>();
        }

        [Test]
        public void CreatureDataSelectorIsNotASingleton()
        {
            AssertNotSingleton<ICollectionDataSelector<CreatureDataSelection>>();
        }

        [Test]
        public void CharacterDataSelectorIsNotASingleton()
        {
            AssertNotSingleton<ICollectionDataSelector<CharacterDataSelection>>();
        }

        [Test]
        public void ChallengeRatingSelectorIsNotASingleton()
        {
            AssertNotSingleton<IChallengeRatingSelector>();
        }

        [Test]
        public void CreatureTypeFilterIsNotASingleton()
        {
            AssertNotSingleton<ICreatureTypeFilter>();
        }
    }
}
