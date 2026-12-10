using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Selectors.Collections
{
    internal class EncounterCollectionSelector(
        ICollectionSelector collectionSelector,
        ICollectionDataSelector<EncounterDataSelection> encounterDataSelector)
        : IEncounterCollectionSelector
    {
        private enum Rarity
        {
            Common,
            Uncommon,
            Rare,
        }

        public string SelectRandomEncounterFrom(EncounterSpecifications encounterSpecifications)
        {
            var validEncounters = GetValidEncounters(encounterSpecifications);
            if (validEncounters.Count == 0)
                throw new ArgumentException($"No valid encounters exist for {encounterSpecifications.Summary}");

            var common = new List<string>();
            var uncommon = new List<string>();
            var rare = new List<string>();

            foreach (var encounter in validEncounters)
            {
                var rarity = GetRarity(encounter, encounterSpecifications);
                var tier = rarity switch
                {
                    Rarity.Rare => rare,
                    Rarity.Uncommon => uncommon,
                    _ => common,
                };
                tier.Add(encounter.Name);
            }

            return collectionSelector.SelectRandomFrom(common, uncommon, rare);
        }

        public bool EncounterExists(EncounterSpecifications encounterSpecifications)
        {
            var environmentEncounters = GetEnvironmentEncounters(encounterSpecifications);

            foreach (var encounter in environmentEncounters)
            {
                var encounterData = encounterDataSelector.SelectOneFrom(Config.Name, TableNameConstants.EncounterData, encounter);
                if (IsValid(encounterData, encounterSpecifications))
                    return true;
            }

            return false;
        }

        private List<EncounterDataSelection> GetValidEncounters(EncounterSpecifications specifications)
        {
            var environmentEncounters = GetEnvironmentEncounters(specifications);
            var validEncounters = new List<EncounterDataSelection>();

            foreach (var encounter in environmentEncounters)
            {
                var encounterData = encounterDataSelector.SelectOneFrom(Config.Name, TableNameConstants.EncounterData, encounter);
                if (IsValid(encounterData, specifications))
                    validEncounters.Add(encounterData);
            }

            return validEncounters;
        }

        private IEnumerable<string> GetEnvironmentEncounters(EncounterSpecifications specifications)
        {
            var environmentGroups = GetEnvironmentGroups(specifications);
            var encounters = new List<string>();

            foreach (var group in environmentGroups)
            {
                var groupEncounters = collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, group);
                encounters.AddRange(groupEncounters);
            }

            return encounters.Distinct();
        }

        private static List<string> GetEnvironmentGroups(EncounterSpecifications specifications)
        {
            var groups = new List<string>
            {
                specifications.SpecificEnvironment,
                EnvironmentConstants.Any,
                GroupConstants.Extraplanar,
            };

            if (specifications.Environment != EnvironmentConstants.Aquatic)
                groups.Add(EnvironmentConstants.Land);

            if (specifications.Environment == EnvironmentConstants.Civilized)
                groups.Add(EnvironmentConstants.Civilized);

            //INFO: When the environment is aquatic, its specific environment already is the temperature's aquatic group
            if (ShouldGetAquatic(specifications))
            {
                groups.Add(EnvironmentConstants.Aquatic);
                groups.Add(specifications.Temperature + EnvironmentConstants.Aquatic);
            }

            if (ShouldGetUnderground(specifications))
                groups.Add(EnvironmentConstants.Underground);

            if (ShouldGetUnderground(specifications) && ShouldGetAquatic(specifications))
                groups.Add(EnvironmentConstants.Underground + EnvironmentConstants.Aquatic);

            return groups;
        }

        private static bool IsValid(EncounterDataSelection encounter, EncounterSpecifications specifications)
        {
            if (encounter.AverageLevel != specifications.Level)
                return false;

            var timeOfDay = GetTimeOfDay(specifications);
            if (!encounter.TimesOfDay.Contains(timeOfDay))
                return false;

            if (specifications.Environment == EnvironmentConstants.Civilized && encounter.IsWilderness)
                return false;

            if (!specifications.CreatureTypeFilters.Any())
                return true;

            return encounter.CreatureTypes.Intersect(specifications.CreatureTypeFilters).Any();
        }

        //INFO: It is always night underground
        private static string GetTimeOfDay(EncounterSpecifications specifications)
        {
            if (ShouldGetUnderground(specifications))
                return EnvironmentConstants.TimesOfDay.Night;

            return specifications.TimeOfDay;
        }

        private static Rarity GetRarity(EncounterDataSelection encounter, EncounterSpecifications specifications)
        {
            var isCivilized = specifications.Environment == EnvironmentConstants.Civilized;

            if (encounter.IsExtraplanar)
                return Rarity.Rare;

            //INFO: This is so that character-class undead (such as Vampires, Ghosts, and Liches) don't oversaturate the Character encounter groups
            if (isCivilized && encounter.CreatureTypes.Contains(EncounterCreatureConstants.Types.Undead))
                return Rarity.Rare;

            if (!isCivilized && encounter.IsCharacter)
                return Rarity.Uncommon;

            if (specifications.Environment != EnvironmentConstants.Aquatic && encounter.IsAquaticOnly)
                return Rarity.Uncommon;

            if (specifications.Environment != EnvironmentConstants.Underground && encounter.IsUndergroundOnly)
                return Rarity.Uncommon;

            return Rarity.Common;
        }

        private static bool ShouldGetUnderground(EncounterSpecifications specifications) =>
            specifications.Environment == EnvironmentConstants.Underground || specifications.AllowUnderground;

        private static bool ShouldGetAquatic(EncounterSpecifications specifications) =>
            specifications.Environment == EnvironmentConstants.Aquatic || specifications.AllowAquatic;
    }
}
