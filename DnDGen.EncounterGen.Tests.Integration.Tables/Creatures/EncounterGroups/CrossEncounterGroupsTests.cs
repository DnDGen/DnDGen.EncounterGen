using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Tables;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Creatures.EncounterGroups
{
    [TestFixture]
    public class CrossEncounterGroupsTests : EncounterGroupsTableTests
    {
        private ICreatureTypeFilter creatureTypeFilter;
        private IEncounterCollectionSelector encounterCollectionSelector;

        [SetUp]
        public void Setup()
        {
            creatureTypeFilter = GetNewInstanceOf<ICreatureTypeFilter>();
            encounterCollectionSelector = GetNewInstanceOf<IEncounterCollectionSelector>();
        }

        [Test]
        public override void EntriesAreComplete()
        {
            AssertEncounterGroupNamesAreComplete();
        }

        [Test]
        public void AllEncountersAreInTimesOfDay()
        {
            var allEncounters = EncounterConstants.GetAll();
            var timesOfDay = new[] { EnvironmentConstants.TimesOfDay.Day, EnvironmentConstants.TimesOfDay.Night };
            var timesOfDayEncounters = timesOfDay.SelectMany(t => table[t]).Distinct();
            Assert.That(timesOfDayEncounters, Is.EquivalentTo(allEncounters));
        }

        [Test]
        public void AllEncountersAreInEnvironments()
        {
            var allEncounters = EncounterConstants.GetAll();
            var environments = new[]
            {
                EnvironmentConstants.Aquatic,
                EnvironmentConstants.Underground,
                EnvironmentConstants.Any,
                EnvironmentConstants.Land,
                EnvironmentConstants.Civilized,
                EnvironmentConstants.Underground + EnvironmentConstants.Aquatic,
                EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Aquatic,
                EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Civilized,
                EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Desert,
                EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Forest,
                EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Hills,
                EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Marsh,
                EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Mountain,
                EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Plains,
                EnvironmentConstants.Temperatures.Cold + EnvironmentConstants.Underground,
                EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Aquatic,
                EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Civilized,
                EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Desert,
                EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Forest,
                EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Hills,
                EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Marsh,
                EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Mountain,
                EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Plains,
                EnvironmentConstants.Temperatures.Temperate + EnvironmentConstants.Underground,
                EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Aquatic,
                EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Civilized,
                EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Desert,
                EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Forest,
                EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Hills,
                EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Marsh,
                EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Mountain,
                EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Plains,
                EnvironmentConstants.Temperatures.Warm + EnvironmentConstants.Underground,
                EnvironmentConstants.Plane_Air,
                EnvironmentConstants.Plane_Astral,
                EnvironmentConstants.Plane_Chaotic,
                EnvironmentConstants.Plane_ChaoticEvil,
                EnvironmentConstants.Plane_ChaoticGood,
                EnvironmentConstants.Plane_Earth,
                EnvironmentConstants.Plane_Ethereal,
                EnvironmentConstants.Plane_Evil,
                EnvironmentConstants.Plane_Fire,
                EnvironmentConstants.Plane_Good,
                EnvironmentConstants.Plane_Lawful,
                EnvironmentConstants.Plane_LawfulEvil,
                EnvironmentConstants.Plane_LawfulGood,
                EnvironmentConstants.Plane_Limbo,
                EnvironmentConstants.Plane_NeutralEvil,
                EnvironmentConstants.Plane_PositiveEnergy,
                EnvironmentConstants.Plane_Shadow,
                EnvironmentConstants.Plane_Water,
                GroupConstants.Extraplanar,
            };

            var environmentEncounters = environments.SelectMany(e => table[e]).Distinct();
            Assert.That(environmentEncounters, Is.EquivalentTo(allEncounters));
        }

        [Test]
        public void AllCreaturesFromEncountersHaveType()
        {
            var types = new[]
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

            var excludedCreatures = new[] {
                EncounterCreatureConstants.DominatedCreature,
                EncounterCreatureConstants.Mephit_CR3,
                EncounterCreatureConstants.DominatedCreature_CR1,
                EncounterCreatureConstants.DominatedCreature_CR10,
                EncounterCreatureConstants.DominatedCreature_CR11,
                EncounterCreatureConstants.DominatedCreature_CR12,
                EncounterCreatureConstants.DominatedCreature_CR13,
                EncounterCreatureConstants.DominatedCreature_CR14,
                EncounterCreatureConstants.DominatedCreature_CR15,
                EncounterCreatureConstants.DominatedCreature_CR16,
                EncounterCreatureConstants.DominatedCreature_CR2,
                EncounterCreatureConstants.DominatedCreature_CR3,
                EncounterCreatureConstants.DominatedCreature_CR4,
                EncounterCreatureConstants.DominatedCreature_CR5,
                EncounterCreatureConstants.DominatedCreature_CR6,
                EncounterCreatureConstants.DominatedCreature_CR7,
                EncounterCreatureConstants.DominatedCreature_CR8,
                EncounterCreatureConstants.DominatedCreature_CR9,
                EncounterCreatureConstants.Noncombatant,
            };

            var allCreatures = GetAllCreaturesFromEncounters();
            allCreatures = allCreatures.Except(excludedCreatures);

            var creaturesWithType = creatureTypeFilter.Filter(allCreatures, types);
            var creaturesWithoutType = allCreatures.Except(creaturesWithType);
            Assert.That(creaturesWithoutType, Is.Empty, "Creatures not in a type category");
        }
    }
}
