using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Creatures.CreatureGroups
{
    [TestFixture]
    public class CreatureGroupsTests : CreatureGroupsTableTests
    {
        [Test]
        public override void EntriesAreComplete()
        {
            AssertCreatureGroupEntriesAreComplete();
        }

        [TestCase("")]
        [TestCase(GroupConstants.RequiresSubcreature,
            EncounterCreatureConstants.Mephit_CR3,
            EncounterCreatureConstants.DominatedCreature_CR1,
            EncounterCreatureConstants.DominatedCreature_CR2,
            EncounterCreatureConstants.DominatedCreature_CR3,
            EncounterCreatureConstants.DominatedCreature_CR4,
            EncounterCreatureConstants.DominatedCreature_CR5,
            EncounterCreatureConstants.DominatedCreature_CR6,
            EncounterCreatureConstants.DominatedCreature_CR7,
            EncounterCreatureConstants.DominatedCreature_CR8,
            EncounterCreatureConstants.DominatedCreature_CR9,
            EncounterCreatureConstants.DominatedCreature_CR10,
            EncounterCreatureConstants.DominatedCreature_CR11,
            EncounterCreatureConstants.DominatedCreature_CR12,
            EncounterCreatureConstants.DominatedCreature_CR13,
            EncounterCreatureConstants.DominatedCreature_CR14,
            EncounterCreatureConstants.DominatedCreature_CR15,
            EncounterCreatureConstants.DominatedCreature_CR16)]
        [TestCase(GroupConstants.UseSubcreatureForTreasure,
            EncounterCreatureConstants.DominatedCreature_CR1,
            EncounterCreatureConstants.DominatedCreature_CR2,
            EncounterCreatureConstants.DominatedCreature_CR3,
            EncounterCreatureConstants.DominatedCreature_CR4,
            EncounterCreatureConstants.DominatedCreature_CR5,
            EncounterCreatureConstants.DominatedCreature_CR6,
            EncounterCreatureConstants.DominatedCreature_CR7,
            EncounterCreatureConstants.DominatedCreature_CR8,
            EncounterCreatureConstants.DominatedCreature_CR9,
            EncounterCreatureConstants.DominatedCreature_CR10,
            EncounterCreatureConstants.DominatedCreature_CR11,
            EncounterCreatureConstants.DominatedCreature_CR12,
            EncounterCreatureConstants.DominatedCreature_CR13,
            EncounterCreatureConstants.DominatedCreature_CR14,
            EncounterCreatureConstants.DominatedCreature_CR15,
            EncounterCreatureConstants.DominatedCreature_CR16)]
        [TestCase(EncounterCreatureConstants.Mephit,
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
            var creatureDataSelector = GetNewInstanceOf<ICollectionDataSelector<CreatureDataSelection>>();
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
    }
}
