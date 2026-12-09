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
        private (string[] Common, string[] Uncommon, string[] Rare) GetWeightedEncounters(EncounterSpecifications encounterSpecifications)
        {
            var validEncounters = GetValidEncounters(encounterSpecifications);
            if (validEncounters.Length == 0)
            {
                return ([], [], []);
            }

            var extraplanarEncounters = GetEncountersFromEncounterGroup(GroupConstants.Extraplanar);
            var aquaticEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Aquatic);
            var tempAquaticEncounters = GetEncountersFromEncounterGroup(encounterSpecifications.Temperature + EnvironmentConstants.Aquatic);
            var undergroundAquaticEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic);
            var undergroundEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Underground);
            var undeadEncounters = GetEncountersFromEncounterGroup(EncounterCreatureConstants.Types.Undead);
            var anyEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Any);
            var landEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Land);
            var characterEncounters = GetEncountersFromEncounterGroup(GroupConstants.Character);

            var commonEncounters = validEncounters.Except(extraplanarEncounters).ToArray();

            if (encounterSpecifications.Environment != EnvironmentConstants.Aquatic)
            {
                var toRemove = aquaticEncounters
                    .Union(tempAquaticEncounters).Union(undergroundAquaticEncounters)
                    .Except(anyEncounters).Except(landEncounters)
                    .ToArray();
                commonEncounters = commonEncounters.Except(toRemove).ToArray();
            }

            if (encounterSpecifications.Environment != EnvironmentConstants.Underground)
            {
                var toRemove = undergroundEncounters
                    .Union(undergroundAquaticEncounters)
                    .Except(anyEncounters).Except(landEncounters)
                    .ToArray();
                commonEncounters = commonEncounters.Except(toRemove).ToArray();
            }

            if (encounterSpecifications.Environment == EnvironmentConstants.Civilized)
                commonEncounters = commonEncounters.Except(undeadEncounters).ToArray();
            else
                commonEncounters = commonEncounters.Except(characterEncounters).ToArray();


            var potentialUncommonEncounters = aquaticEncounters
                .Union(undergroundEncounters).Union(tempAquaticEncounters).Union(undergroundAquaticEncounters)
                .Except(anyEncounters).Except(landEncounters)
                .ToArray();

            if (encounterSpecifications.Environment == EnvironmentConstants.Civilized)
            {
                potentialUncommonEncounters = potentialUncommonEncounters.Except(undeadEncounters).ToArray();
            }
            else
            {
                var validCharacterEncounters = validEncounters.Intersect(characterEncounters);
                potentialUncommonEncounters = potentialUncommonEncounters.Union(validCharacterEncounters).ToArray();
            }

            var uncommonEncounters = validEncounters.Except(commonEncounters).Intersect(potentialUncommonEncounters).ToArray();
            var rareEncounters = validEncounters.Intersect(extraplanarEncounters).ToArray();

            if (encounterSpecifications.Environment == EnvironmentConstants.Civilized)
            {
                var validUndeadEncounters = validEncounters.Intersect(undeadEncounters);
                rareEncounters = rareEncounters.Union(validUndeadEncounters).ToArray();
            }

            return (commonEncounters, uncommonEncounters, rareEncounters);
        }

        private string[] GetValidEncounters(EncounterSpecifications encounterSpecifications)
        {
            var extraplanarEncounters = GetEncountersFromEncounterGroup(GroupConstants.Extraplanar);
            var anyEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Any);
            var tempEnvironmentEncounters = GetEncountersFromEncounterGroup(encounterSpecifications.SpecificEnvironment);

            var allEncounters = tempEnvironmentEncounters.Union(anyEncounters).Union(extraplanarEncounters).ToArray();

            if (encounterSpecifications.Environment != EnvironmentConstants.Aquatic)
            {
                var landEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Land);
                allEncounters = allEncounters.Union(landEncounters).ToArray();
            }

            if (ShouldGetCivilized(encounterSpecifications))
            {
                var civilizedEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Civilized);
                allEncounters = allEncounters.Union(civilizedEncounters).ToArray();
            }

            if (ShouldGetAquatic(encounterSpecifications))
            {
                var aquaticEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Aquatic);
                allEncounters = allEncounters.Union(aquaticEncounters).ToArray();

                //INFO: If the environment is aquatic, we already have these encounters as the specific environment
                if (encounterSpecifications.Environment != EnvironmentConstants.Aquatic)
                {
                    var aquaticSpecifications = encounterSpecifications.Clone();
                    aquaticSpecifications.Environment = EnvironmentConstants.Aquatic;
                    var tempAquaticEncounters = GetEncountersFromEncounterGroup(aquaticSpecifications.SpecificEnvironment);

                    allEncounters = allEncounters.Union(tempAquaticEncounters).ToArray();
                }
            }

            if (ShouldGetUnderground(encounterSpecifications))
            {
                var undergroundEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Underground);
                allEncounters = allEncounters.Union(undergroundEncounters).ToArray();
            }

            if (ShouldGetUndergroundAquatic(encounterSpecifications))
            {
                var undergroundAquaticEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic);
                allEncounters = allEncounters.Union(undergroundAquaticEncounters).ToArray();
            }

            var timeOfDay = GetTimeOfDay(encounterSpecifications);
            var validEncounters = FilterOutInvalidEncounters(allEncounters, encounterSpecifications, timeOfDay);

            return validEncounters;
        }

        //INFO: It is always night underground
        private string GetTimeOfDay(EncounterSpecifications specifications)
        {
            if (ShouldGetUnderground(specifications))
                return EnvironmentConstants.TimesOfDay.Night;

            return specifications.TimeOfDay;
        }

        private bool ShouldGetUndergroundAquatic(EncounterSpecifications specifications) => ShouldGetUnderground(specifications) && ShouldGetAquatic(specifications);

        private bool ShouldGetCivilized(EncounterSpecifications specifications) => specifications.Environment == EnvironmentConstants.Civilized;

        private bool ShouldGetUnderground(EncounterSpecifications specifications) =>
            specifications.Environment == EnvironmentConstants.Underground || specifications.AllowUnderground;

        private bool ShouldGetAquatic(EncounterSpecifications specifications) =>
            specifications.Environment == EnvironmentConstants.Aquatic || specifications.AllowAquatic;

        private string[] GetEncountersFromEncounterGroup(string encounterGroup) =>
            collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, encounterGroup).ToArray();

        private string[] FilterOutInvalidEncounters(string[] source, EncounterSpecifications specifications, string timeOfDay)
        {
            var validEncounters = source;

            if (validEncounters.Length == 0)
                return [];

            var levelEncounters = collectionSelector.SelectFrom(Config.Name, TableNameConstants.AverageEncounterLevels, specifications.Level.ToString());
            validEncounters = validEncounters.Intersect(levelEncounters).ToArray();

            if (validEncounters.Length == 0)
                return [];

            if (specifications.CreatureTypeFilters.Any())
            {
                var filterEncounters = GetEncountersFromFilters(specifications.CreatureTypeFilters);
                validEncounters = validEncounters.Intersect(filterEncounters).ToArray();
            }

            if (validEncounters.Length == 0)
                return [];

            if (specifications.Environment == EnvironmentConstants.Civilized)
            {
                var wildlife = GetEncountersFromEncounterGroup(GroupConstants.Wilderness);
                validEncounters = validEncounters.Except(wildlife).ToArray();
            }

            if (validEncounters.Length == 0)
                return [];

            var timeOfDayEncounters = GetEncountersFromEncounterGroup(timeOfDay);
            validEncounters = validEncounters.Intersect(timeOfDayEncounters).ToArray();

            return validEncounters;
        }

        private string[] GetEncountersFromFilters(IEnumerable<string> creatureTypeFilters)
        {
            var encounters = new List<string>();

            foreach (var filter in creatureTypeFilters)
            {
                var filterCreatures = GetEncountersFromEncounterGroup(filter);
                encounters.AddRange(filterCreatures);
            }

            return encounters.Distinct().ToArray();
        }

        public string SelectRandomEncounterFrom(EncounterSpecifications encounterSpecifications)
        {
            var weightedEncounters = GetWeightedEncounters(encounterSpecifications);

            if (weightedEncounters.Common.Length == 0 && weightedEncounters.Uncommon.Length == 0 && weightedEncounters.Rare.Length == 0)
                throw new ArgumentException($"No valid encounters exist for {encounterSpecifications.Description}");

            return collectionSelector.SelectRandomFrom(weightedEncounters.Common, weightedEncounters.Uncommon, weightedEncounters.Rare);
        }

        public IEnumerable<string> SelectPossibleEncountersFrom(EncounterSpecifications encounterSpecifications)
        {
            return GetValidEncounters(encounterSpecifications);
        }
    }
}
