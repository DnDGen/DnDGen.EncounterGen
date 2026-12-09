using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Tables;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Creatures.CreatureGroups
{
    [TestFixture]
    public class CrossCreatureGroupsTests : CreatureGroupsTableTests
    {
        private ICreatureTypeFilter creatureTypeFilter;

        [SetUp]
        public void Setup()
        {
            creatureTypeFilter = GetNewInstanceOf<ICreatureTypeFilter>();
        }

        [Test]
        public override void EntriesAreComplete()
        {
            AssertCreatureGroupEntriesAreComplete();
        }

        [TestCase(EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Underground)]
        [TestCase(EnvironmentConstants.Land)]
        [TestCase(EnvironmentConstants.Any)]
        [TestCase(EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Forest)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Forest)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Forest)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Underground)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Underground)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Underground)]
        [TestCase(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic)]
        [TestCase(GroupConstants.Wilderness)]
        public void AllCreaturesArePresentInAtLeastOneTimeOfDay(string source)
        {
            var sourceCreatures = GetAllCreaturesFromEncounterGroup(source);
            var allTimesOfDayCreatures = GetTimesOfDayCreatures();
            AssertContainedCollection(sourceCreatures, allTimesOfDayCreatures);
        }

        [TestCase(EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Underground)]
        [TestCase(EnvironmentConstants.Land)]
        [TestCase(EnvironmentConstants.Any)]
        [TestCase(EnvironmentConstants.Civilized)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Aquatic)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Desert)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Forest)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Forest)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Forest)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Hills)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Marsh)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Mountain)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Plains)]
        [TestCase(EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Underground)]
        [TestCase(EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Underground)]
        [TestCase(EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Underground)]
        [TestCase(GroupConstants.Wilderness)]
        public void AllCreaturesHaveType(string source)
        {
            var sourceCreatures = GetAllCreaturesFromEncounterGroup(source);
            var allTypes = new[]
            {
                EncounterCreatureConstants.Types.Aberration,
                EncounterCreatureConstants.Types.Animal,
                EncounterCreatureConstants.Types.Construct,
                EncounterCreatureConstants.Types.Dragon,
                EncounterCreatureConstants.Types.Elemental,
                EncounterCreatureConstants.Types.Fey,
                EncounterCreatureConstants.Types.Giant,
                EncounterCreatureConstants.Types.Humanoid,
                EncounterCreatureConstants.Types.MagicalBeast,
                EncounterCreatureConstants.Types.MonstrousHumanoid,
                EncounterCreatureConstants.Types.Ooze,
                EncounterCreatureConstants.Types.Outsider,
                EncounterCreatureConstants.Types.Plant,
                EncounterCreatureConstants.Types.Undead,
                EncounterCreatureConstants.Types.Vermin,
            };

            var excludedCreatures = new[]
            {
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
                EncounterCreatureConstants.DominatedCreature_CR16,
            };

            var creatures = sourceCreatures.Except(excludedCreatures);

            var creaturesWithType = creatureTypeFilter.Filter(creatures, allTypes);
            var creaturesWithoutType = creatures.Except(creaturesWithType);
            Assert.That(creaturesWithoutType, Is.Empty, "Creatures not in a type category");
        }

        private IEnumerable<string> GetTimesOfDayCreatures()
        {
            var dayCreatures = GetAllCreaturesFromEncounterGroup(EnvironmentConstants.TimesOfDay.Day);
            var nightCreatures = GetAllCreaturesFromEncounterGroup(EnvironmentConstants.TimesOfDay.Night);

            return dayCreatures.Union(nightCreatures);
        }

        [Test]
        public void NoMissingCreaturesFromDominatedCreatureGroup()
        {
            var allCreatures = GetAllCreatures();
            var creatureTemplates = new[]
            {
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
                EncounterCreatureConstants.DominatedCreature_CR16,
                EncounterCreatureConstants.Mephit_CR3,
            };

            //SRD 3.5 (Types and Subtypes): constructs, plants, and undead are immune to mind-affecting effects,
            //and oozes and vermin are mindless, so are too, whatever their Intelligence.
            //A swarm is immune to single-target spells, unless it has an Intelligence score and a hive mind.
            //Once EncounterGen reads creatures from CreatureGen, this should ask whether the creature is immune to mind-affecting effects.
            var constructs = GetCollection(EncounterCreatureConstants.Types.Construct);
            var oozes = GetCollection(EncounterCreatureConstants.Types.Ooze);
            var plants = GetCollection(EncounterCreatureConstants.Types.Plant);
            var undead = GetCollection(EncounterCreatureConstants.Types.Undead);
            var vermin = GetCollection(EncounterCreatureConstants.Types.Vermin);

            var swarms = allCreatures.Where(c => c.Contains("swarm", StringComparison.OrdinalIgnoreCase));
            var swarmsWithHiveMinds = new[] { EncounterCreatureConstants.Hellwasp_Swarm };
            Assert.That(swarms, Is.SupersetOf(swarmsWithHiveMinds));
            var swarmsWithoutHiveMinds = swarms.Except(swarmsWithHiveMinds);

            var dominatableCreatures = allCreatures
                .Except(creatureTemplates)
                .Except(constructs)
                .Except(oozes)
                .Except(plants)
                .Except(undead)
                .Except(vermin)
                .Except(swarmsWithoutHiveMinds)
                .Distinct();

            AssertDistinctCollection(DominatedCreatureGroup, [.. dominatableCreatures]);
        }

        [TestCase(EncounterCreatureConstants.Types.Construct)]
        [TestCase(EncounterCreatureConstants.Types.Ooze)]
        [TestCase(EncounterCreatureConstants.Types.Plant)]
        [TestCase(EncounterCreatureConstants.Types.Undead)]
        public void CreatureTypeCannotBeDominated(string creatureType)
        {
            var creatures = GetCollection(creatureType);
            var dominatedCreatues = GetCollection(DominatedCreatureGroup);
            Assert.That(creatures.Intersect(dominatedCreatues), Is.Empty);
        }

        [Test]
        public void NoCircularSubgroups()
        {
            var table = collectionMapper.Map(Config.Name, tableName);

            foreach (var kvp in table)
            {
                AssertGroupDoesNotContain(kvp.Key, kvp.Key);
            }
        }

        private void AssertGroupDoesNotContain(string name, string forbiddenEntry)
        {
            var table = collectionMapper.Map(Config.Name, tableName);
            var group = table[name];

            if (name != forbiddenEntry)
                Assert.That(group, Does.Not.Contain(forbiddenEntry));

            var subgroupNames = group.Intersect(table.Keys);

            foreach (var subgroupName in subgroupNames)
            {
                //INFO: This is so groups can contain themselves (such as Ape containing Ape and Dire ape)
                if (subgroupName == name)
                    continue;

                AssertGroupDoesNotContain(subgroupName, forbiddenEntry);
                AssertGroupDoesNotContain(subgroupName, subgroupName);
            }
        }
    }
}
