using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Selectors.Collections
{
    internal class EncounterCollectionSelector(ICollectionSelector collectionSelector) : IEncounterCollectionSelector
    {
        public string SelectRandomEncounterFrom(EncounterSpecifications encounterSpecifications)
        {
            var groups = new EncounterGroupReader(collectionSelector);
            var validEncounters = GetValidEncounters(encounterSpecifications, groups);

            if (validEncounters.Count == 0)
                throw new ArgumentException($"No valid encounters exist for {encounterSpecifications.Description}");

            var (common, uncommon, rare) = WeighEncounters(validEncounters, encounterSpecifications, groups);
            return collectionSelector.SelectRandomFrom(common, uncommon, rare);
        }

        public IEnumerable<string> SelectPossibleEncountersFrom(EncounterSpecifications encounterSpecifications)
        {
            var groups = new EncounterGroupReader(collectionSelector);
            return GetValidEncounters(encounterSpecifications, groups);
        }

        private static HashSet<string> GetValidEncounters(EncounterSpecifications specifications, EncounterGroupReader groups)
        {
            var sources = GetSourceGroups(specifications);
            var encounters = new HashSet<string>();

            foreach (var source in sources)
            {
                var sourceEncounters = groups.Read(source);
                encounters.UnionWith(sourceEncounters);
            }

            var levelEncounters = groups.ReadLevel(specifications.Level);
            encounters.IntersectWith(levelEncounters);

            if (specifications.CreatureTypeFilters.Any())
            {
                var filterEncounters = new HashSet<string>();

                foreach (var filter in specifications.CreatureTypeFilters)
                {
                    var encountersOfFilter = groups.Read(filter);
                    filterEncounters.UnionWith(encountersOfFilter);
                }

                encounters.IntersectWith(filterEncounters);
            }

            if (specifications.Environment == EnvironmentConstants.Civilized)
            {
                var wilderness = groups.Read(GroupConstants.Wilderness);
                encounters.ExceptWith(wilderness);
            }

            var timeOfDay = GetTimeOfDay(specifications);
            var timeOfDayEncounters = groups.Read(timeOfDay);
            encounters.IntersectWith(timeOfDayEncounters);

            return encounters;
        }

        //INFO: The encounter groups an environment draws from
        private static IEnumerable<string> GetSourceGroups(EncounterSpecifications specifications)
        {
            var sources = new List<string>
            {
                specifications.SpecificEnvironment,
                EnvironmentConstants.Any,
                GroupConstants.Extraplanar,
            };

            if (specifications.Environment != EnvironmentConstants.Aquatic)
                sources.Add(EnvironmentConstants.Land);

            if (specifications.Environment == EnvironmentConstants.Civilized)
                sources.Add(EnvironmentConstants.Civilized);

            if (ShouldGetAquatic(specifications))
            {
                sources.Add(EnvironmentConstants.Aquatic);
                sources.Add(specifications.Temperature + EnvironmentConstants.Aquatic);
            }

            if (ShouldGetUnderground(specifications))
                sources.Add(EnvironmentConstants.Underground);

            if (ShouldGetUnderground(specifications) && ShouldGetAquatic(specifications))
                sources.Add(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic);

            return sources;
        }

        //INFO: Encounters from other environments (such as aquatic encounters allowed on land) are uncommon,
        //and extraplanar encounters are rare. In civilized areas, undead are rare and characters are common.
        private static (HashSet<string> Common, HashSet<string> Uncommon, HashSet<string> Rare) WeighEncounters(
            HashSet<string> validEncounters,
            EncounterSpecifications specifications,
            EncounterGroupReader groups)
        {
            var extraplanar = groups.Read(GroupConstants.Extraplanar);
            var aquatic = groups.Read(EnvironmentConstants.Aquatic);
            var temperatureAquatic = groups.Read(specifications.Temperature + EnvironmentConstants.Aquatic);
            var underground = groups.Read(EnvironmentConstants.Underground);
            var undergroundAquatic = groups.Read(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic);
            var undead = groups.Read(EncounterCreatureConstants.Types.Undead);
            var characters = groups.Read(GroupConstants.Character);
            var anywhere = groups.Read(EnvironmentConstants.Any);
            var land = groups.Read(EnvironmentConstants.Land);
            var isCivilized = specifications.Environment == EnvironmentConstants.Civilized;

            var onlyAquatic = new HashSet<string>(aquatic);
            onlyAquatic.UnionWith(temperatureAquatic);
            onlyAquatic.UnionWith(undergroundAquatic);
            onlyAquatic.ExceptWith(anywhere);
            onlyAquatic.ExceptWith(land);

            var onlyUnderground = new HashSet<string>(underground);
            onlyUnderground.UnionWith(undergroundAquatic);
            onlyUnderground.ExceptWith(anywhere);
            onlyUnderground.ExceptWith(land);

            var common = new HashSet<string>(validEncounters);
            common.ExceptWith(extraplanar);

            if (specifications.Environment != EnvironmentConstants.Aquatic)
                common.ExceptWith(onlyAquatic);

            if (specifications.Environment != EnvironmentConstants.Underground)
                common.ExceptWith(onlyUnderground);

            if (isCivilized)
                common.ExceptWith(undead);
            else
                common.ExceptWith(characters);

            var potentialUncommon = new HashSet<string>(onlyAquatic);
            potentialUncommon.UnionWith(onlyUnderground);

            if (isCivilized)
                potentialUncommon.ExceptWith(undead);
            else
                potentialUncommon.UnionWith(characters);

            var uncommon = new HashSet<string>(validEncounters);
            uncommon.ExceptWith(common);
            uncommon.IntersectWith(potentialUncommon);

            var rare = new HashSet<string>(extraplanar);

            if (isCivilized)
                rare.UnionWith(undead);

            rare.IntersectWith(validEncounters);

            return (common, uncommon, rare);
        }

        //INFO: It is always night underground
        private static string GetTimeOfDay(EncounterSpecifications specifications)
        {
            if (ShouldGetUnderground(specifications))
                return EnvironmentConstants.TimesOfDay.Night;

            return specifications.TimeOfDay;
        }

        private static bool ShouldGetUnderground(EncounterSpecifications specifications) =>
            specifications.Environment == EnvironmentConstants.Underground || specifications.AllowUnderground;

        private static bool ShouldGetAquatic(EncounterSpecifications specifications) =>
            specifications.Environment == EnvironmentConstants.Aquatic || specifications.AllowAquatic;

        //INFO: Reads each group once per selection
        private class EncounterGroupReader(ICollectionSelector collectionSelector)
        {
            private readonly Dictionary<string, HashSet<string>> encounterGroups = [];
            private readonly Dictionary<int, HashSet<string>> levelGroups = [];

            public HashSet<string> Read(string encounterGroup)
            {
                if (!encounterGroups.TryGetValue(encounterGroup, out var encounters))
                {
                    var selected = collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, encounterGroup);
                    encounters = [.. selected];
                    encounterGroups[encounterGroup] = encounters;
                }

                return encounters;
            }

            public HashSet<string> ReadLevel(int level)
            {
                if (!levelGroups.TryGetValue(level, out var encounters))
                {
                    var selected = collectionSelector.SelectFrom(Config.Name, TableNameConstants.AverageEncounterLevels, level.ToString());
                    encounters = [.. selected];
                    levelGroups[level] = encounters;
                }

                return encounters;
            }
        }
    }
}
