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
                CreatureDataConstants.Types.Aberration,
                CreatureDataConstants.Types.Animal,
                CreatureDataConstants.Types.Construct,
                CreatureDataConstants.Types.Dragon,
                CreatureDataConstants.Types.Elemental,
                CreatureDataConstants.Types.Fey,
                CreatureDataConstants.Types.Giant,
                CreatureDataConstants.Types.Humanoid,
                CreatureDataConstants.Types.MagicalBeast,
                CreatureDataConstants.Types.MonstrousHumanoid,
                CreatureDataConstants.Types.Ooze,
                CreatureDataConstants.Types.Outsider,
                CreatureDataConstants.Types.Plant,
                CreatureDataConstants.Types.Undead,
                CreatureDataConstants.Types.Vermin,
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

        //EncounterGen tells consumers only whether a valid encounter exists for some specifications,
        //so draw specifications until one does
        protected EncounterSpecifications RandomizeSpecifications(int level = 0, string environment = "", string temperature = "", string timeOfDay = "", bool useFilter = false)
        {
            const int maxAttempts = 1_000;

            for (var attempt = 0; attempt < maxAttempts; attempt++)
            {
                var specifications = DrawSpecifications(level, environment, temperature, timeOfDay, useFilter);
                if (encounterValidator.ValidEncounterExists(specifications))
                    return specifications;
            }

            Assert.Fail($"No valid encounter in {maxAttempts} attempts for: {environment}, {temperature}, {timeOfDay}, {level}, filter {useFilter}");
            return null;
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
