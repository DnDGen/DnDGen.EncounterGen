using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Selectors.Selections
{
    /// <summary>
    /// What is always true of an encounter, wherever it is generated: its level, the creature types it is sure to have,
    /// when it is about, and which kinds of places it belongs to.
    /// </summary>
    internal class EncounterDataSelection : DataSelection<EncounterDataSelection>
    {
        public string Name { get; set; }
        public int AverageLevel { get; set; }
        public IEnumerable<string> CreatureTypes { get; set; }
        public IEnumerable<string> TimesOfDay { get; set; }
        public bool IsExtraplanar { get; set; }
        public bool IsCharacter { get; set; }
        public bool IsWilderness { get; set; }
        public bool IsAquaticOnly { get; set; }
        public bool IsUndergroundOnly { get; set; }

        public override Func<string[], EncounterDataSelection> MapTo => Map;
        public override Func<EncounterDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 9;
        public static char Delimiter => '|';

        public EncounterDataSelection()
        {
            Name = string.Empty;
            CreatureTypes = [];
            TimesOfDay = [];
        }

        public static EncounterDataSelection Map(string[] splitData)
        {
            return new EncounterDataSelection
            {
                Name = splitData[DataIndexConstants.EncounterData.Name],
                AverageLevel = Convert.ToInt32(splitData[DataIndexConstants.EncounterData.AverageLevel]),
                CreatureTypes = Split(splitData[DataIndexConstants.EncounterData.CreatureTypes]),
                TimesOfDay = Split(splitData[DataIndexConstants.EncounterData.TimesOfDay]),
                IsExtraplanar = Convert.ToBoolean(splitData[DataIndexConstants.EncounterData.IsExtraplanar]),
                IsCharacter = Convert.ToBoolean(splitData[DataIndexConstants.EncounterData.IsCharacter]),
                IsWilderness = Convert.ToBoolean(splitData[DataIndexConstants.EncounterData.IsWilderness]),
                IsAquaticOnly = Convert.ToBoolean(splitData[DataIndexConstants.EncounterData.IsAquaticOnly]),
                IsUndergroundOnly = Convert.ToBoolean(splitData[DataIndexConstants.EncounterData.IsUndergroundOnly]),
            };
        }

        private static string[] Split(string data)
        {
            return data
                .Split(Delimiter)
                .Where(d => d != string.Empty)
                .ToArray();
        }

        public static string[] Map(EncounterDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.EncounterData.Name] = selection.Name;
            data[DataIndexConstants.EncounterData.AverageLevel] = selection.AverageLevel.ToString();
            data[DataIndexConstants.EncounterData.CreatureTypes] = string.Join(Delimiter, selection.CreatureTypes);
            data[DataIndexConstants.EncounterData.TimesOfDay] = string.Join(Delimiter, selection.TimesOfDay);
            data[DataIndexConstants.EncounterData.IsExtraplanar] = selection.IsExtraplanar.ToString();
            data[DataIndexConstants.EncounterData.IsCharacter] = selection.IsCharacter.ToString();
            data[DataIndexConstants.EncounterData.IsWilderness] = selection.IsWilderness.ToString();
            data[DataIndexConstants.EncounterData.IsAquaticOnly] = selection.IsAquaticOnly.ToString();
            data[DataIndexConstants.EncounterData.IsUndergroundOnly] = selection.IsUndergroundOnly.ToString();

            return data;
        }
    }
}
