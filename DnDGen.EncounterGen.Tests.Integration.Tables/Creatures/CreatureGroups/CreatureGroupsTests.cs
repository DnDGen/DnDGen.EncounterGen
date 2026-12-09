using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Creatures.CreatureGroups
{
    [TestFixture]
    public class CreatureGroupsTests : CreatureGroupsTableTests
    {
        private ICollectionDataSelector<CreatureDataSelection> creatureDataSelector;

        [SetUp]
        public void Setup()
        {
            creatureDataSelector = GetNewInstanceOf<ICollectionDataSelector<CreatureDataSelection>>();
        }

        [Test]
        public override void EntriesAreComplete()
        {
            AssertCreatureGroupEntriesAreComplete();
        }

        [TestCase("")]
        [TestCase(EncounterCreatureConstants.Mephit_CR3,
            EncounterCreatureConstants.Mephit_Air,
            EncounterCreatureConstants.Mephit_Dust,
            EncounterCreatureConstants.Mephit_Earth,
            EncounterCreatureConstants.Mephit_Fire,
            EncounterCreatureConstants.Mephit_Ice,
            EncounterCreatureConstants.Mephit_Magma,
            EncounterCreatureConstants.Mephit_Ooze,
            EncounterCreatureConstants.Mephit_Salt,
            EncounterCreatureConstants.Mephit_Steam,
            EncounterCreatureConstants.Mephit_Water)]
        public void CreatureGroup(string entry, params string[] items)
        {
            AssertDistinctCollection(entry, items);
        }

        [Test]
        public void CharacterGroup_HasEveryCharacter()
        {
            var creatureData = creatureDataSelector.SelectAllFrom(Config.Name, TableNameConstants.CreatureData);
            var characters = new List<string>();

            foreach (var kvp in creatureData)
            {
                var data = kvp.Value.Single();
                if (data.IsCharacter)
                    characters.Add(kvp.Key);
            }

            Assert.That(characters, Is.Not.Empty);
            AssertDistinctCollection(GroupConstants.Character, [.. characters]);
        }

        [Test]
        public void EveryGroupHasMembersOfItsChallengeRating()
        {
            var creatureData = creatureDataSelector.SelectAllFrom(Config.Name, TableNameConstants.CreatureData);
            var groups = new List<string>();

            foreach (var kvp in creatureData)
            {
                var group = kvp.Value.Single();
                if (!group.IsGroup)
                    continue;

                groups.Add(kvp.Key);

                var members = GetCollection(kvp.Key);
                Assert.That(members, Is.Not.Empty.And.Unique, kvp.Key);
                Assert.That(members, Does.Not.Contain(kvp.Key), kvp.Key);

                foreach (var member in members)
                {
                    Assert.That(creatureData.Keys, Contains.Item(member), kvp.Key);

                    var memberData = creatureData[member].Single();
                    Assert.That(memberData.ChallengeRating, Is.EqualTo(group.ChallengeRating), $"{kvp.Key}: {member}");
                }
            }

            Assert.That(groups, Has.Count.EqualTo(17));
        }

        [TestCase(EncounterCreatureConstants.DominatedCreature_CR1, ChallengeRatingConstants.One)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR2, ChallengeRatingConstants.Two)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR3, ChallengeRatingConstants.Three)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR4, ChallengeRatingConstants.Four)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR5, ChallengeRatingConstants.Five)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR6, ChallengeRatingConstants.Six)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR7, ChallengeRatingConstants.Seven)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR8, ChallengeRatingConstants.Eight)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR9, ChallengeRatingConstants.Nine)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR10, ChallengeRatingConstants.Ten)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR11, ChallengeRatingConstants.Eleven)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR12, ChallengeRatingConstants.Twelve)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR13, ChallengeRatingConstants.Thirteen)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR14, ChallengeRatingConstants.Fourteen)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR15, ChallengeRatingConstants.Fifteen)]
        [TestCase(EncounterCreatureConstants.DominatedCreature_CR16, ChallengeRatingConstants.Sixteen)]
        public void DominatedCreatureGroup_HasEveryDominatableCreatureOfItsChallengeRating(string group, string challengeRating)
        {
            //SRD 3.5 (Types and Subtypes): constructs, plants, and undead are immune to mind-affecting effects,
            //and oozes and vermin are mindless, so are too, whatever their Intelligence.
            //A swarm is immune to single-target spells, unless it has an Intelligence score and a hive mind.
            //Once EncounterGen reads creatures from CreatureGen, this should ask whether the creature is immune to mind-affecting effects.
            var immuneCreatures = new HashSet<string>();
            immuneCreatures.UnionWith(GetCollection(EncounterCreatureConstants.Types.Construct));
            immuneCreatures.UnionWith(GetCollection(EncounterCreatureConstants.Types.Ooze));
            immuneCreatures.UnionWith(GetCollection(EncounterCreatureConstants.Types.Plant));
            immuneCreatures.UnionWith(GetCollection(EncounterCreatureConstants.Types.Undead));
            immuneCreatures.UnionWith(GetCollection(EncounterCreatureConstants.Types.Vermin));

            var creatureData = creatureDataSelector.SelectAllFrom(Config.Name, TableNameConstants.CreatureData);
            Assert.That(creatureData.Keys, Contains.Item(EncounterCreatureConstants.Hellwasp_Swarm));

            var dominatableCreatures = new List<string>();

            foreach (var kvp in creatureData)
            {
                var creature = kvp.Value.Single();
                if (creature.IsGroup || creature.ChallengeRating != challengeRating || immuneCreatures.Contains(kvp.Key))
                    continue;

                var isSwarm = kvp.Key.Contains("swarm", StringComparison.OrdinalIgnoreCase);
                if (isSwarm && kvp.Key != EncounterCreatureConstants.Hellwasp_Swarm)
                    continue;

                dominatableCreatures.Add(kvp.Key);
            }

            AssertDistinctCollection(group, [.. dominatableCreatures]);
        }

        [Test]
        public void MephitMembers_HaveTheOldMephitTreasure()
        {
            //INFO: Before Phase 5, a mephit's treasure came from the Mephit CR 3 row: 1 coin, 1 goods, 1 items, and no set items
            var members = GetCollection(EncounterCreatureConstants.Mephit_CR3);

            foreach (var member in members)
            {
                var creature = creatureDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, member);
                Assert.That(creature.CoinRate, Is.EqualTo(1), member);
                Assert.That(creature.GoodsRate, Is.EqualTo(1), member);
                Assert.That(creature.ItemsRate, Is.EqualTo(1), member);

                var setItems = collectionSelector.SelectFrom(Config.Name, TableNameConstants.TreasureGroups, member);
                Assert.That(setItems, Is.Empty, member);
            }
        }
    }
}
