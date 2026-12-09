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
            var validEncounters = GetValidEncounters(encounterSpecifications);
            if (validEncounters.Length == 0)
                throw new ArgumentException($"No valid encounters exist for {encounterSpecifications.Description}");

            var common = GetCommonEncounters(validEncounters, encounterSpecifications);
            var uncommon = GetUncommonEncounters(validEncounters, common, encounterSpecifications);
            var rare = GetRareEncounters(validEncounters, encounterSpecifications);

            return collectionSelector.SelectRandomFrom(common, uncommon, rare);
        }

        public IEnumerable<string> SelectPossibleEncountersFrom(EncounterSpecifications encounterSpecifications)
        {
            return GetValidEncounters(encounterSpecifications);
        }

        //INFO: Step 1, valid encounters: everything the environment allows, then narrowed by the specifications
        private string[] GetValidEncounters(EncounterSpecifications specifications)
        {
            var encounters = GetEnvironmentEncounters(specifications);
            encounters = FilterByLevel(encounters, specifications.Level);
            encounters = FilterByCreatureTypes(encounters, specifications.CreatureTypeFilters);

            if (specifications.Environment == EnvironmentConstants.Civilized)
                encounters = ExceptEncountersFrom(encounters, GroupConstants.Wilderness);

            var timeOfDay = GetTimeOfDay(specifications);
            encounters = IntersectEncountersFrom(encounters, timeOfDay);

            return encounters;
        }

        private string[] GetEnvironmentEncounters(EncounterSpecifications specifications)
        {
            var encounters = GetEncountersFromEncounterGroup(specifications.SpecificEnvironment);
            encounters = UnionEncountersFrom(encounters, EnvironmentConstants.Any);
            encounters = UnionEncountersFrom(encounters, GroupConstants.Extraplanar);

            if (specifications.Environment != EnvironmentConstants.Aquatic)
                encounters = UnionEncountersFrom(encounters, EnvironmentConstants.Land);

            if (specifications.Environment == EnvironmentConstants.Civilized)
                encounters = UnionEncountersFrom(encounters, EnvironmentConstants.Civilized);

            //INFO: When the environment is aquatic, its specific environment already is the temperature's aquatic group
            if (ShouldGetAquatic(specifications))
            {
                encounters = UnionEncountersFrom(encounters, EnvironmentConstants.Aquatic);
                encounters = UnionEncountersFrom(encounters, specifications.Temperature + EnvironmentConstants.Aquatic);
            }

            if (ShouldGetUnderground(specifications))
                encounters = UnionEncountersFrom(encounters, EnvironmentConstants.Underground);

            if (ShouldGetUnderground(specifications) && ShouldGetAquatic(specifications))
                encounters = UnionEncountersFrom(encounters, EnvironmentConstants.Underground + EnvironmentConstants.Aquatic);

            return encounters;
        }

        private string[] FilterByLevel(string[] encounters, int level)
        {
            var levelEncounters = collectionSelector.SelectFrom(Config.Name, TableNameConstants.AverageEncounterLevels, level.ToString());
            return encounters.Intersect(levelEncounters).ToArray();
        }

        private string[] FilterByCreatureTypes(string[] encounters, IEnumerable<string> creatureTypeFilters)
        {
            if (!creatureTypeFilters.Any())
                return encounters;

            var filterEncounters = new List<string>();

            foreach (var filter in creatureTypeFilters)
            {
                var encountersOfFilter = GetEncountersFromEncounterGroup(filter);
                filterEncounters.AddRange(encountersOfFilter);
            }

            return encounters.Intersect(filterEncounters).ToArray();
        }

        //INFO: It is always night underground
        private static string GetTimeOfDay(EncounterSpecifications specifications)
        {
            if (ShouldGetUnderground(specifications))
                return EnvironmentConstants.TimesOfDay.Night;

            return specifications.TimeOfDay;
        }

        //INFO: Step 2, weighting. Common: the environment's own encounters.
        //Not common: extraplanar encounters, encounters found only in water or only underground (unless that is the environment),
        //and, outside civilization, characters; in civilization, undead.
        private string[] GetCommonEncounters(string[] validEncounters, EncounterSpecifications specifications)
        {
            var common = ExceptEncountersFrom(validEncounters, GroupConstants.Extraplanar);

            if (specifications.Environment != EnvironmentConstants.Aquatic)
            {
                var onlyAquatic = GetOnlyAquaticEncounters(specifications);
                common = common.Except(onlyAquatic).ToArray();
            }

            if (specifications.Environment != EnvironmentConstants.Underground)
            {
                var onlyUnderground = GetOnlyUndergroundEncounters();
                common = common.Except(onlyUnderground).ToArray();
            }

            if (specifications.Environment == EnvironmentConstants.Civilized)
                return ExceptEncountersFrom(common, EncounterCreatureConstants.Types.Undead);

            return ExceptEncountersFrom(common, GroupConstants.Character);
        }

        //INFO: Uncommon: valid encounters that are not common and are found only in water or only underground,
        //plus, outside civilization, characters. In civilization, undead are rare instead.
        private string[] GetUncommonEncounters(string[] validEncounters, string[] commonEncounters, EncounterSpecifications specifications)
        {
            var onlyAquatic = GetOnlyAquaticEncounters(specifications);
            var onlyUnderground = GetOnlyUndergroundEncounters();
            var potentialUncommon = onlyAquatic.Union(onlyUnderground).ToArray();

            if (specifications.Environment == EnvironmentConstants.Civilized)
                potentialUncommon = ExceptEncountersFrom(potentialUncommon, EncounterCreatureConstants.Types.Undead);
            else
                potentialUncommon = UnionEncountersFrom(potentialUncommon, GroupConstants.Character);

            return validEncounters
                .Except(commonEncounters)
                .Intersect(potentialUncommon)
                .ToArray();
        }

        //INFO: Rare: extraplanar encounters, plus undead in civilization
        private string[] GetRareEncounters(string[] validEncounters, EncounterSpecifications specifications)
        {
            var rare = IntersectEncountersFrom(validEncounters, GroupConstants.Extraplanar);

            if (specifications.Environment == EnvironmentConstants.Civilized)
            {
                var undead = IntersectEncountersFrom(validEncounters, EncounterCreatureConstants.Types.Undead);
                rare = rare.Union(undead).ToArray();
            }

            return rare;
        }

        //INFO: Aquatic encounters that are not also found on land or anywhere
        private string[] GetOnlyAquaticEncounters(EncounterSpecifications specifications)
        {
            var aquatic = GetEncountersFromEncounterGroup(EnvironmentConstants.Aquatic);
            aquatic = UnionEncountersFrom(aquatic, specifications.Temperature + EnvironmentConstants.Aquatic);
            aquatic = UnionEncountersFrom(aquatic, EnvironmentConstants.Underground + EnvironmentConstants.Aquatic);

            return ExceptLandAndAnyEncounters(aquatic);
        }

        //INFO: Underground encounters that are not also found on land or anywhere
        private string[] GetOnlyUndergroundEncounters()
        {
            var underground = GetEncountersFromEncounterGroup(EnvironmentConstants.Underground);
            underground = UnionEncountersFrom(underground, EnvironmentConstants.Underground + EnvironmentConstants.Aquatic);

            return ExceptLandAndAnyEncounters(underground);
        }

        private string[] ExceptLandAndAnyEncounters(string[] encounters)
        {
            encounters = ExceptEncountersFrom(encounters, EnvironmentConstants.Any);
            return ExceptEncountersFrom(encounters, EnvironmentConstants.Land);
        }

        private static bool ShouldGetUnderground(EncounterSpecifications specifications) =>
            specifications.Environment == EnvironmentConstants.Underground || specifications.AllowUnderground;

        private static bool ShouldGetAquatic(EncounterSpecifications specifications) =>
            specifications.Environment == EnvironmentConstants.Aquatic || specifications.AllowAquatic;

        private string[] GetEncountersFromEncounterGroup(string encounterGroup) =>
            collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, encounterGroup).ToArray();

        private string[] UnionEncountersFrom(string[] encounters, string encounterGroup)
        {
            var groupEncounters = GetEncountersFromEncounterGroup(encounterGroup);
            return encounters.Union(groupEncounters).ToArray();
        }

        private string[] IntersectEncountersFrom(string[] encounters, string encounterGroup)
        {
            var groupEncounters = GetEncountersFromEncounterGroup(encounterGroup);
            return encounters.Intersect(groupEncounters).ToArray();
        }

        private string[] ExceptEncountersFrom(string[] encounters, string encounterGroup)
        {
            var groupEncounters = GetEncountersFromEncounterGroup(encounterGroup);
            return encounters.Except(groupEncounters).ToArray();
        }
    }
}
