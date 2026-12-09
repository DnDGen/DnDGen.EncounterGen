using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Stress
{
    [TestFixture]
    public class EncounterGeneratorTests : StressTests
    {
        private IEncounterGenerator encounterGenerator;
        private HashSet<string> testedFilters;
        private Stopwatch stopwatch;
        private EncounterAsserter encounterAsserter;

        [SetUp]
        public void Setup()
        {
            testedFilters = [];
            encounterGenerator = GetNewInstanceOf<IEncounterGenerator>();
            stopwatch = new Stopwatch();
            encounterAsserter = GetNewInstanceOf<EncounterAsserter>();
        }

        [Test]
        public void StressEncounterGenerator()
        {
            stressor.Stress(() => AssertEncounterInRandomEnvironment());
        }

        [Test]
        public void StressEncounterGeneratorWithFilter()
        {
            stressor.Stress(() => AssertEncounterInRandomEnvironment(useFilter: true));

            Console.WriteLine($"Stressed the following filters: {string.Join(", ", testedFilters.OrderBy(f => f))}");

            var untestedFilters = allFilters.Except(testedFilters);
            Console.WriteLine($"Did not stress the following filters: {string.Join(", ", untestedFilters.OrderBy(f => f))}");
        }

        private void AssertEncounterInRandomEnvironment(string environment = "", string temperature = "", string timeOfDay = "", int level = 0, bool useFilter = false)
        {
            var encounter = MakeEncounterInRandomEnvironment(level, environment, temperature, timeOfDay, useFilter);
            AssertEncounter(encounter);
        }

        private Encounter MakeEncounterInRandomEnvironment(int level = 0, string environment = "", string temperature = "", string timeOfDay = "", bool useFilter = false)
        {
            var specifications = RandomizeSpecifications(level, environment, temperature, timeOfDay, useFilter);

            if (specifications.CreatureTypeFilters.Any())
                testedFilters.Add(specifications.CreatureTypeFilters.Single());

            stopwatch.Restart();
            var encounter = encounterGenerator.Generate(specifications);
            stopwatch.Stop();

            return encounter;
        }

        private void AssertEncounter(Encounter encounter)
        {
            encounterAsserter.AssertEncounter(encounter);

            var timeLimit = GetTimeLimitInSeconds(encounter);
            Assert.That(stopwatch.Elapsed.TotalSeconds, Is.LessThan(timeLimit), encounter.Description);
        }

        [Test]
        public void BUG_StressEncounterInProblematicEnvironment()
        {
            stressor.Stress(TestProblemEnvironments);
        }

        private void TestProblemEnvironments()
        {
            var problemEnvironments = new (string Env, string Temp, string Time, int Level)[]
            {
                (EnvironmentConstants.Civilized, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.TimesOfDay.Night, 7),
                (EnvironmentConstants.Civilized, EnvironmentConstants.Temperatures.Warm, EnvironmentConstants.TimesOfDay.Night, 1),
                (EnvironmentConstants.Desert, EnvironmentConstants.Temperatures.Warm, EnvironmentConstants.TimesOfDay.Day, 1),
            };

            var (environment, temperature, time, level) = collectionSelector.SelectRandomFrom(problemEnvironments);

            AssertEncounterInRandomEnvironment(environment, temperature, time, level);
        }

        [Test]
        public void BUG_StressHighLevelEncounter()
        {
            stressor.Stress(TestHighLevelEncounters);
        }

        //INFO: This tests encounter level 20 to 29. There are no encounters with average level 30, although actual encounter levels may get up there
        private void TestHighLevelEncounters()
        {
            var highLevels = Enumerable.Range(20, 10);
            Assert.That(highLevels.Min(), Is.EqualTo(20));
            Assert.That(highLevels.Max(), Is.EqualTo(29));
            var level = collectionSelector.SelectRandomFrom(highLevels);

            AssertEncounterInRandomEnvironment(level: level);
        }
    }
}
