using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.RollGen;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Creatures
{
    [TestFixture]
    public class EncounterDataTests : CollectionTests
    {
        protected override string tableName => TableNameConstants.EncounterData;

        private IEncounterLevelSelector encounterLevelSelector;
        private ICollectionDataSelector<CreatureDataSelection> creatureDataSelector;
        private ICollectionDataSelector<EncounterDataSelection> encounterDataSelector;
        private Dice dice;

        private static readonly string[] creatureTypes =
        [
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
        ];

        private static readonly string[] timesOfDay = [EnvironmentConstants.TimesOfDay.Day, EnvironmentConstants.TimesOfDay.Night];
        private static readonly string[] temperatures =
        [
            EnvironmentConstants.Temperatures.Cold,
            EnvironmentConstants.Temperatures.Temperate,
            EnvironmentConstants.Temperatures.Warm,
        ];
        private static readonly string[] landEnvironments =
        [
            EnvironmentConstants.Civilized,
            EnvironmentConstants.Desert,
            EnvironmentConstants.Forest,
            EnvironmentConstants.Hills,
            EnvironmentConstants.Marsh,
            EnvironmentConstants.Mountain,
            EnvironmentConstants.Plains,
        ];

        private static IEnumerable<string> AllEncounters => EncounterConstants.GetAll();

        [SetUp]
        public void Setup()
        {
            encounterLevelSelector = GetNewInstanceOf<IEncounterLevelSelector>();
            creatureDataSelector = GetNewInstanceOf<ICollectionDataSelector<CreatureDataSelection>>();
            encounterDataSelector = GetNewInstanceOf<ICollectionDataSelector<EncounterDataSelection>>();
            dice = GetNewInstanceOf<Dice>();
        }

        [Test]
        public override void EntriesAreComplete()
        {
            AssertNamesAreComplete(AllEncounters);
        }

        [Test]
        public void AverageLevelsMatchTheSpecificationLevels()
        {
            var data = encounterDataSelector.SelectAllFrom(Config.Name, TableNameConstants.EncounterData);
            var levels = new List<int>();

            foreach (var encounterData in data.Values)
            {
                var single = encounterData.Single();
                levels.Add(single.AverageLevel);
            }

            Assert.That(levels.Min(), Is.EqualTo(EncounterSpecifications.MinimumLevel), "Change EncounterSpecifications.MinimumLevel");
            Assert.That(levels.Max(), Is.EqualTo(EncounterSpecifications.MaximumLevel), "Change EncounterSpecifications.MaximumLevel");
        }

        [TestCaseSource(nameof(AllEncounters))]
        public void EncounterData(string encounter)
        {
            var data = encounterDataSelector.SelectOneFrom(Config.Name, TableNameConstants.EncounterData, encounter);

            Assert.That(data.Name, Is.EqualTo(encounter));
            Assert.That(data.AverageLevel, Is.EqualTo(ComputeAverageLevel(encounter)), "Average level");
            Assert.That(data.CreatureTypes, Is.EqualTo(GetGroupsContaining(encounter, creatureTypes)), "Creature types");
            Assert.That(data.TimesOfDay, Is.EqualTo(GetGroupsContaining(encounter, timesOfDay)), "Times of day");
            Assert.That(data.IsExtraplanar, Is.EqualTo(IsIn(encounter, GroupConstants.Extraplanar)), "Extraplanar");
            Assert.That(data.IsCharacter, Is.EqualTo(IsIn(encounter, GroupConstants.Character)), "Character");
            Assert.That(data.IsWilderness, Is.EqualTo(IsIn(encounter, GroupConstants.Wilderness)), "Wilderness");
            Assert.That(data.IsAquaticOnly, Is.EqualTo(IsAquaticOnly(encounter)), "Aquatic only");
            Assert.That(data.IsUndergroundOnly, Is.EqualTo(IsUndergroundOnly(encounter)), "Underground only");
        }

        private bool IsIn(string encounter, string group)
        {
            var encounters = collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, group);
            return encounters.Contains(encounter);
        }

        private bool IsInAny(string encounter, IEnumerable<string> groups)
        {
            var containing = GetGroupsContaining(encounter, groups);
            return containing.Length > 0;
        }

        private string[] GetGroupsContaining(string encounter, IEnumerable<string> groups)
        {
            var containing = new List<string>();

            foreach (var group in groups)
            {
                if (IsIn(encounter, group))
                    containing.Add(group);
            }

            return [.. containing];
        }

        //INFO: Found in water, and in no land environment of any temperature
        private bool IsAquaticOnly(string encounter)
        {
            var aquaticGroups = new List<string> { EnvironmentConstants.Aquatic, EnvironmentConstants.Underground + EnvironmentConstants.Aquatic };
            var landGroups = new List<string> { EnvironmentConstants.Any, EnvironmentConstants.Land, EnvironmentConstants.Civilized };

            foreach (var temperature in temperatures)
            {
                aquaticGroups.Add(temperature + EnvironmentConstants.Aquatic);

                foreach (var environment in landEnvironments)
                    landGroups.Add(temperature + environment);
            }

            return IsInAny(encounter, aquaticGroups) && !IsInAny(encounter, landGroups);
        }

        //INFO: Found underground, and not on land generally or anywhere
        private bool IsUndergroundOnly(string encounter)
        {
            string[] undergroundGroups = [EnvironmentConstants.Underground, EnvironmentConstants.Underground + EnvironmentConstants.Aquatic];
            string[] landGroups = [EnvironmentConstants.Any, EnvironmentConstants.Land];

            return IsInAny(encounter, undergroundGroups) && !IsInAny(encounter, landGroups);
        }

        private int ComputeAverageLevel(string encounter)
        {
            var creaturesAndAmounts = encounterCreatureSelector.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, encounter);
            var creatures = new List<EncounterCreaturePrototype>();

            foreach (var creatureAndAmount in creaturesAndAmounts)
            {
                var averageQuantity = dice.Roll(creatureAndAmount.Roll).AsPotentialAverage();
                var creatureData = creatureDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, creatureAndAmount.Type);

                //INFO: Not marking characters, so that characters are computed like other creatures
                var creature = new EncounterCreaturePrototype
                {
                    Key = creatureAndAmount.Type,
                    ChallengeRating = creatureData.ChallengeRating,
                };

                //INFO: Rounding away from zero, so that we over-estimate the CR of encounters
                //Otherwise, you have Adult White Dragon (Solitary) [1] and Adult White Dragons (Family) [1d2 + kids] have the same average CR,
                //which doesn't make sense
                creature.Quantity = Convert.ToInt32(Math.Round(averageQuantity, MidpointRounding.AwayFromZero));

                creatures.Add(creature);
            }

            return encounterLevelSelector.Select(creatures, []);
        }
    }
}
