using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Creatures.EncounterGroups
{
    [TestFixture]
    public class CreatureTypeEncounterGroupsTests : EncounterGroupsTableTests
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
            var encounterCreatures = encounterCreatureSelector.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, encounter);
            var matches = new List<string>();

            foreach (var encounterCreature in encounterCreatures)
            {
                var creature = creatureDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, encounterCreature.Type);
                if (!creature.IsGroup)
                {
                    if (creaturesOfType.Contains(encounterCreature.Type))
                        matches.Add(encounterCreature.Type);

                    continue;
                }

                //INFO: A group becomes random members, so a type filter is only sure to be met when every member is of that type
                var members = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, encounterCreature.Type);
                var membersOfOtherTypes = members.Except(creaturesOfType);
                if (!membersOfOtherTypes.Any())
                    matches.Add(encounterCreature.Type);
            }

            return matches;
        }
    }
}
