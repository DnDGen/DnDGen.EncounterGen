using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Selectors.Collections
{
    internal class EncounterCollectionSelector : IEncounterCollectionSelector
    {
        private readonly ICollectionSelector collectionSelector;

        public EncounterCollectionSelector(ICollectionSelector collectionSelector)
        {
            this.collectionSelector = collectionSelector;
        }

        private (IEnumerable<string> Common, IEnumerable<string> Uncommon, IEnumerable<string> Rare) GetWeightedEncounters(EncounterSpecifications encounterSpecifications)
        {
            var validEncounters = GetValidEncounters(encounterSpecifications);
            if (!validEncounters.Any())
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

            var commonEncounters = validEncounters.Except(extraplanarEncounters);

            if (encounterSpecifications.Environment != EnvironmentConstants.Aquatic)
            {
                var toRemove = aquaticEncounters
                    .Union(tempAquaticEncounters).Union(undergroundAquaticEncounters)
                    .Except(anyEncounters).Except(landEncounters);
                commonEncounters = commonEncounters.Except(toRemove);
            }

            if (encounterSpecifications.Environment != EnvironmentConstants.Underground)
            {
                var toRemove = undergroundEncounters
                    .Union(undergroundAquaticEncounters)
                    .Except(anyEncounters).Except(landEncounters);
                commonEncounters = commonEncounters.Except(toRemove);
            }

            if (encounterSpecifications.Environment == EnvironmentConstants.Civilized)
                commonEncounters = commonEncounters.Except(undeadEncounters);
            else
                commonEncounters = commonEncounters.Except(characterEncounters);


            var potentialUncommonEncounters = aquaticEncounters
                .Union(undergroundEncounters).Union(tempAquaticEncounters).Union(undergroundAquaticEncounters)
                .Except(anyEncounters).Except(landEncounters);

            if (encounterSpecifications.Environment == EnvironmentConstants.Civilized)
                potentialUncommonEncounters = potentialUncommonEncounters.Except(undeadEncounters);
            else
                potentialUncommonEncounters = potentialUncommonEncounters.Union(validEncounters.Intersect(characterEncounters));

            var uncommonEncounters = validEncounters.Except(commonEncounters).Intersect(potentialUncommonEncounters);
            var rareEncounters = validEncounters.Intersect(extraplanarEncounters);

            if (encounterSpecifications.Environment == EnvironmentConstants.Civilized)
                rareEncounters = rareEncounters.Union(validEncounters.Intersect(undeadEncounters));

            return (commonEncounters, uncommonEncounters, rareEncounters);
        }

        private IEnumerable<string> GetValidEncounters(EncounterSpecifications encounterSpecifications)
        {
            var extraplanarEncounters = GetEncountersFromEncounterGroup(GroupConstants.Extraplanar);
            var anyEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Any);
            var tempEnvironmentEncounters = GetEncountersFromEncounterGroup(encounterSpecifications.SpecificEnvironment);

            var allEncounters = tempEnvironmentEncounters.Union(anyEncounters).Union(extraplanarEncounters);

            if (encounterSpecifications.Environment != EnvironmentConstants.Aquatic)
            {
                var landEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Land);
                allEncounters = allEncounters.Union(landEncounters);
            }

            if (ShouldGetCivilized(encounterSpecifications))
            {
                var civilizedEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Civilized);
                allEncounters = allEncounters.Union(civilizedEncounters);
            }

            if (ShouldGetAquatic(encounterSpecifications))
            {
                var aquaticEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Aquatic);
                allEncounters = allEncounters.Union(aquaticEncounters);

                //INFO: If the environment is aquatic, we already have these encounters as the specific environment
                if (encounterSpecifications.Environment != EnvironmentConstants.Aquatic)
                {
                    var aquaticSpecifications = encounterSpecifications.Clone();
                    aquaticSpecifications.Environment = EnvironmentConstants.Aquatic;
                    var tempAquaticEncounters = GetEncountersFromEncounterGroup(aquaticSpecifications.SpecificEnvironment);

                    allEncounters = allEncounters.Union(tempAquaticEncounters);
                }
            }

            if (ShouldGetUnderground(encounterSpecifications))
            {
                var undergroundEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Underground);
                allEncounters = allEncounters.Union(undergroundEncounters);
            }

            if (ShouldGetUndergroundAquatic(encounterSpecifications))
            {
                var undergroundAquaticEncounters = GetEncountersFromEncounterGroup(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic);
                allEncounters = allEncounters.Union(undergroundAquaticEncounters);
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

        private IEnumerable<string> GetEncountersFromEncounterGroup(string encounterGroup) =>
            collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, encounterGroup);

        private IEnumerable<string> FilterOutInvalidEncounters(IEnumerable<string> source, EncounterSpecifications specifications, string timeOfDay)
        {
            var validEncounters = source;

            if (!validEncounters.Any())
                return [];

            var levelEncounters = collectionSelector.SelectFrom(Config.Name, TableNameConstants.AverageEncounterLevels, specifications.Level.ToString());
            validEncounters = validEncounters.Intersect(levelEncounters);

            if (!validEncounters.Any())
                return [];

            if (specifications.CreatureTypeFilters.Any())
            {
                var filterEncounters = GetEncountersFromFilters(specifications.CreatureTypeFilters);
                validEncounters = validEncounters.Intersect(filterEncounters);
            }

            if (!validEncounters.Any())
                return [];

            if (specifications.Environment == EnvironmentConstants.Civilized)
            {
                var wildlife = GetEncountersFromEncounterGroup(GroupConstants.Wilderness);
                validEncounters = validEncounters.Except(wildlife);
            }

            if (!validEncounters.Any())
                return [];

            var timeOfDayEncounters = GetEncountersFromEncounterGroup(timeOfDay);
            validEncounters = validEncounters.Intersect(timeOfDayEncounters);

            return validEncounters;
        }

        private IEnumerable<string> GetEncountersFromFilters(IEnumerable<string> creatureTypeFilters)
        {
            var encounters = new List<string>();

            foreach (var filter in creatureTypeFilters)
            {
                var filterCreatures = GetEncountersFromEncounterGroup(filter);
                encounters.AddRange(filterCreatures);
            }

            return encounters.Distinct();
        }

        public string SelectRandomEncounterFrom(EncounterSpecifications encounterSpecifications)
        {
            var weightedEncounters = GetWeightedEncounters(encounterSpecifications);

            if (!weightedEncounters.Common.Any() && !weightedEncounters.Uncommon.Any() && !weightedEncounters.Rare.Any())
                throw new ArgumentException($"No valid encounters exist for {encounterSpecifications.Description}");

            return collectionSelector.SelectRandomFrom(weightedEncounters.Common, weightedEncounters.Uncommon, weightedEncounters.Rare);
        }

        public IEnumerable<string> SelectPossibleEncountersFrom(EncounterSpecifications encounterSpecifications)
        {
            return GetValidEncounters(encounterSpecifications);
        }
    }
}
