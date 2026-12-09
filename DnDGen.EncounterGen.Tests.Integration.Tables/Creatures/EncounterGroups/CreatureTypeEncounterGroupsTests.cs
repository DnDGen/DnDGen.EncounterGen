using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Creatures.EncounterGroups
{
    [TestFixture]
    public class CreatureTypeEncounterGroupsTests : EncounterGroupsTableTests
    {
        [Test]
        public override void EntriesAreComplete()
        {
            AssertEncounterGroupNamesAreComplete();
        }

        [TestCase(EncounterCreatureConstants.Types.Aberration)]
        [TestCase(EncounterCreatureConstants.Types.Animal)]
        [TestCase(EncounterCreatureConstants.Types.Construct)]
        [TestCase(EncounterCreatureConstants.Types.Dragon)]
        [TestCase(EncounterCreatureConstants.Types.Elemental)]
        [TestCase(EncounterCreatureConstants.Types.Fey)]
        [TestCase(EncounterCreatureConstants.Types.Giant)]
        [TestCase(EncounterCreatureConstants.Types.Humanoid)]
        [TestCase(EncounterCreatureConstants.Types.MagicalBeast)]
        [TestCase(EncounterCreatureConstants.Types.MonstrousHumanoid)]
        [TestCase(EncounterCreatureConstants.Types.Ooze)]
        [TestCase(EncounterCreatureConstants.Types.Outsider)]
        [TestCase(EncounterCreatureConstants.Types.Plant)]
        [TestCase(EncounterCreatureConstants.Types.Undead)]
        [TestCase(EncounterCreatureConstants.Types.Vermin)]
        public void CreatureTypeEncounterGroup(string creatureType)
        {
            var encounters = EncounterConstants.GetAll();
            var encountersOfType = new List<string>();

            foreach (var encounter in encounters)
            {
                var creaturesOfType = GetCreaturesOfTypeInEncounter(creatureType, encounter);
                if (creaturesOfType.Any())
                    encountersOfType.Add(encounter);
            }

            AssertDistinctCollection(creatureType, [.. encountersOfType]);
        }

        private IEnumerable<string> GetCreaturesOfTypeInEncounter(string creatureType, string encounter)
        {
            var creaturesOfType = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, creatureType);
            var encounterCreatures = collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, encounter);
            var creatures = encounterFormatter.SelectCreaturesAndAmountsFrom(encounterCreatures).Keys;

            return creatures.Intersect(creaturesOfType);
        }
    }
}
