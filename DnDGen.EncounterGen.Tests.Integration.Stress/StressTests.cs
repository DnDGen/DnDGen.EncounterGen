using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.RollGen;
using DnDGen.Stress;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace DnDGen.EncounterGen.Tests.Integration.Stress
{
    [TestFixture]
    [Stress]
    public abstract class StressTests : IntegrationTests
    {
        protected Dice dice;
        protected ICollectionSelector collectionSelector;
        protected IEncounterValidator encounterValidator;

        protected Stressor stressor;

        protected readonly IEnumerable<string> allEnvironments;
        protected readonly IEnumerable<string> allTemperatures;
        protected readonly IEnumerable<string> allTimesOfDay;
        protected readonly IEnumerable<string> allFilters;

        public StressTests()
        {
            allEnvironments = new[]
            {
                EnvironmentConstants.Aquatic,
                EnvironmentConstants.Civilized,
                EnvironmentConstants.Desert,
                EnvironmentConstants.Forest,
                EnvironmentConstants.Hills,
                EnvironmentConstants.Marsh,
                EnvironmentConstants.Mountain,
                EnvironmentConstants.Plains,
                EnvironmentConstants.Underground,
            };

            allTemperatures = new[]
            {
                EnvironmentConstants.Temperatures.Cold,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Temperatures.Warm,
            };

            allTimesOfDay = new[]
            {
                EnvironmentConstants.TimesOfDay.Day,
                EnvironmentConstants.TimesOfDay.Night,
            };

            allFilters = new[]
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
        }

        [OneTimeSetUp]
        public void OneTimeStressSetup()
        {
            var options = new StressorOptions();
            options.RunningAssembly = Assembly.GetExecutingAssembly();
            options.TimeLimitPercentage = .90;

#if STRESS
            options.IsFullStress = true;
#else
            options.IsFullStress = false;
#endif

            stressor = new Stressor(options);
        }

        [SetUp]
        public void StressSetup()
        {
            dice = GetNewInstanceOf<Dice>();
            collectionSelector = GetNewInstanceOf<ICollectionSelector>();
            encounterValidator = GetNewInstanceOf<IEncounterValidator>();
        }

        //INFO: No encounter averages level 30, and without a filter every other level has encounters
        //in every environment, temperature, and time of day
        private const int MaximumAverageLevel = EncounterSpecifications.MaximumLevel - 1;

        protected EncounterSpecifications RandomizeSpecifications(int level = 0, string environment = "", string temperature = "", string timeOfDay = "", bool useFilter = false)
        {
            if (level == 0)
            {
                var levels = Enumerable.Range(EncounterSpecifications.MinimumLevel, MaximumAverageLevel);
                level = collectionSelector.SelectRandomFrom(levels);
            }

            var specifications = DrawSpecifications(level, environment, temperature, timeOfDay);
            var validEncounterExists = encounterValidator.ValidEncounterExists(specifications);
            Assert.That(validEncounterExists, Is.True, specifications.Description);

            if (!useFilter)
                return specifications;

            var validFilters = GetValidFilters(specifications);
            var filter = GetRandomFrom(validFilters);
            specifications.CreatureTypeFilters = [filter];

            return specifications;
        }

        private IEnumerable<string> GetValidFilters(EncounterSpecifications specifications)
        {
            var validFilters = new List<string>();
            foreach (var filter in allFilters)
            {
                var filteredSpecifications = specifications.Clone();
                filteredSpecifications.CreatureTypeFilters = [filter];

                if (encounterValidator.ValidEncounterExists(filteredSpecifications))
                    validFilters.Add(filter);
            }

            Assert.That(validFilters, Is.Not.Empty, specifications.Description);
            return validFilters;
        }

        protected EncounterSpecifications DrawSpecifications(int level = 0, string environment = "", string temperature = "", string timeOfDay = "", bool useFilter = false)
        {
            var levels = Enumerable.Range(EncounterSpecifications.MinimumLevel, EncounterSpecifications.MaximumLevel);

            var specifications = new EncounterSpecifications
            {
                Environment = string.IsNullOrEmpty(environment) ? GetRandomFrom(allEnvironments) : environment,
                Temperature = string.IsNullOrEmpty(temperature) ? GetRandomFrom(allTemperatures) : temperature,
                TimeOfDay = string.IsNullOrEmpty(timeOfDay) ? GetRandomFrom(allTimesOfDay) : timeOfDay,
                Level = level > 0 ? level : collectionSelector.SelectRandomFrom(levels),
                AllowAquatic = collectionSelector.SelectRandomFrom([true, false]),
                AllowUnderground = collectionSelector.SelectRandomFrom([true, false]),
            };

            if (useFilter)
            {
                var filter = GetRandomFrom(allFilters);
                specifications.CreatureTypeFilters = [filter];
            }

            return specifications;
        }

        private string GetRandomFrom(IEnumerable<string> collection)
        {
            return collectionSelector.SelectRandomFrom(collection);
        }
    }
}
