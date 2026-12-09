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
            var groupNames = GetValidGroupNames(encounterSpecifications);
            var weightingGroupNames = GetWeightingGroupNames(encounterSpecifications);
            groupNames.AddRange(weightingGroupNames);

            var groups = ReadGroups(groupNames);
            var validEncounters = GetValidEncounters(encounterSpecifications, groups);

            if (validEncounters.Count == 0)
                throw new ArgumentException($"No valid encounters exist for {encounterSpecifications.Description}");

            var (common, uncommon, rare) = WeighEncounters(validEncounters, encounterSpecifications, groups);
            return collectionSelector.SelectRandomFrom(common, uncommon, rare);
        }

        public IEnumerable<string> SelectPossibleEncountersFrom(EncounterSpecifications encounterSpecifications)
        {
            var groupNames = GetValidGroupNames(encounterSpecifications);
            var groups = ReadGroups(groupNames);

            return GetValidEncounters(encounterSpecifications, groups);
        }

        //INFO: Each group is read once, then only combined from there
        private Dictionary<string, HashSet<string>> ReadGroups(IEnumerable<string> groupNames)
        {
            var groups = new Dictionary<string, HashSet<string>>();

            foreach (var groupName in groupNames.Distinct())
            {
                var encounters = collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, groupName);
                groups[groupName] = [.. encounters];
            }

            return groups;
        }

        private static List<string> GetValidGroupNames(EncounterSpecifications specifications)
        {
            var groupNames = GetSourceGroups(specifications);
            groupNames.AddRange(specifications.CreatureTypeFilters);

            if (specifications.Environment == EnvironmentConstants.Civilized)
                groupNames.Add(GroupConstants.Wilderness);

            var timeOfDay = GetTimeOfDay(specifications);
            groupNames.Add(timeOfDay);

            return groupNames;
        }

        private static IEnumerable<string> GetWeightingGroupNames(EncounterSpecifications specifications) =>
        [
            GroupConstants.Extraplanar,
            EnvironmentConstants.Aquatic,
            specifications.Temperature + EnvironmentConstants.Aquatic,
            EnvironmentConstants.Underground,
            EnvironmentConstants.Underground + EnvironmentConstants.Aquatic,
            EncounterCreatureConstants.Types.Undead,
            GroupConstants.Character,
            EnvironmentConstants.Any,
            EnvironmentConstants.Land,
        ];

        private HashSet<string> GetValidEncounters(EncounterSpecifications specifications, Dictionary<string, HashSet<string>> groups)
        {
            var sources = GetSourceGroups(specifications);
            var encounters = new HashSet<string>();

            foreach (var source in sources)
            {
                encounters.UnionWith(groups[source]);
            }

            var levelEncounters = collectionSelector.SelectFrom(Config.Name, TableNameConstants.AverageEncounterLevels, specifications.Level.ToString());
            encounters.IntersectWith(levelEncounters);

            if (specifications.CreatureTypeFilters.Any())
            {
                var filterEncounters = new HashSet<string>();

                foreach (var filter in specifications.CreatureTypeFilters)
                {
                    filterEncounters.UnionWith(groups[filter]);
                }

                encounters.IntersectWith(filterEncounters);
            }

            if (specifications.Environment == EnvironmentConstants.Civilized)
            {
                encounters.ExceptWith(groups[GroupConstants.Wilderness]);
            }

            var timeOfDay = GetTimeOfDay(specifications);
            encounters.IntersectWith(groups[timeOfDay]);

            return encounters;
        }

        //INFO: The encounter groups an environment draws from
        private static List<string> GetSourceGroups(EncounterSpecifications specifications)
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
            Dictionary<string, HashSet<string>> groups)
        {
            var extraplanar = groups[GroupConstants.Extraplanar];
            var aquatic = groups[EnvironmentConstants.Aquatic];
            var temperatureAquatic = groups[specifications.Temperature + EnvironmentConstants.Aquatic];
            var underground = groups[EnvironmentConstants.Underground];
            var undergroundAquatic = groups[EnvironmentConstants.Underground + EnvironmentConstants.Aquatic];
            var undead = groups[EncounterCreatureConstants.Types.Undead];
            var characters = groups[GroupConstants.Character];
            var anywhere = groups[EnvironmentConstants.Any];
            var land = groups[EnvironmentConstants.Land];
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

    }
}
