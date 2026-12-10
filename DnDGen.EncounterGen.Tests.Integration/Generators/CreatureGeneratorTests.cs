using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Generators
{
    [TestFixture]
    internal class CreatureGeneratorTests : IntegrationTests
    {
        private ICreatureGenerator creatureGenerator;
        private ICollectionSelector collectionSelector;
        private ICreatureTypeFilter creatureTypeFilter;

        [SetUp]
        public void Setup()
        {
            creatureGenerator = GetNewInstanceOf<ICreatureGenerator>();
            collectionSelector = GetNewInstanceOf<ICollectionSelector>();
            creatureTypeFilter = GetNewInstanceOf<ICreatureTypeFilter>();
        }

        [Test]
        [Repeat(100)]
        public void GenerateFor_MephitMob_GeneratesMephits()
        {
            var mephits = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, EncounterCreatureConstants.Mephit_CR3);
            var creatures = creatureGenerator.GenerateFor(EncounterConstants.Mephit_Mob, []);
            var total = 0;

            foreach (var creature in creatures)
            {
                Assert.That(mephits, Contains.Item(creature.Key));
                Assert.That(creature.Name, Is.EqualTo("Mephit"), creature.Key);
                Assert.That(creature.Description, Is.Not.Empty, creature.Key);
                Assert.That(creature.ChallengeRating, Is.EqualTo(ChallengeRatingConstants.Three), creature.Key);
                Assert.That(creature.Quantity, Is.Positive, creature.Key);

                total += creature.Quantity;
            }

            Assert.That(total, Is.InRange(5, 12));
        }

        [Test]
        [Repeat(100)]
        public void GenerateFor_FormianConscriptionTeam_GeneratesDominatedMembers()
        {
            var members = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, EncounterCreatureConstants.DominatedCreature_CR4);
            var creatures = creatureGenerator.GenerateFor(EncounterConstants.FormianTaskmaster_ConscriptionTeam, []);
            var dominated = new List<EncounterCreaturePrototype>();
            var dominatedTotal = 0;

            foreach (var creature in creatures)
            {
                if (!creature.Description.EndsWith("Dominated"))
                {
                    Assert.That(creature.Key, Is.EqualTo(EncounterCreatureConstants.FormianTaskmaster));
                    continue;
                }

                dominated.Add(creature);
                dominatedTotal += creature.Quantity;

                Assert.That(members, Contains.Item(creature.Key));
                Assert.That(creature.ChallengeRating, Is.EqualTo(ChallengeRatingConstants.Four), creature.Key);
                Assert.That(creature.Quantity, Is.Positive, creature.Key);
            }

            Assert.That(dominated, Is.Not.Empty);
            Assert.That(dominatedTotal, Is.InRange(2, 4));
        }

        //INFO: The only encounters whose creatures of a type can all roll none
        [TestCase(EncounterConstants.Ravid_WithAnimatedObjects, EncounterCreatureConstants.Types.Construct)]
        [TestCase(EncounterConstants.Hag_Covey_WithCloudGiants, EncounterCreatureConstants.Types.Giant)]
        [TestCase(EncounterConstants.Hag_Covey_WithFireGiants, EncounterCreatureConstants.Types.Giant)]
        [TestCase(EncounterConstants.Hag_Covey_WithFrostGiants, EncounterCreatureConstants.Types.Giant)]
        [TestCase(EncounterConstants.Hag_Covey_WithHillGiants, EncounterCreatureConstants.Types.Giant)]
        [Repeat(100)]
        public void GenerateFor_WithCreatureType_AlwaysHasACreatureOfTheType(string encounter, string creatureType)
        {
            var creatures = creatureGenerator.GenerateFor(encounter, [creatureType]);
            var keys = new List<string>();

            foreach (var creature in creatures)
            {
                Assert.That(creature.Quantity, Is.Positive, creature.Key);
                keys.Add(creature.Key);
            }

            var ofType = creatureTypeFilter.Filter(keys, [creatureType]);
            Assert.That(ofType, Is.Not.Empty);
        }
    }
}
