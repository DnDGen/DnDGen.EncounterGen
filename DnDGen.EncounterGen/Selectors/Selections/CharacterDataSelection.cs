using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Selectors.Selections
{
    internal class CharacterDataSelection : DataSelection<CharacterDataSelection>
    {
        public string BaseRace { get; set; }
        public string Metarace { get; set; }
        public IEnumerable<string> Classes { get; set; }
        public string Level { get; set; }

        public override Func<string[], CharacterDataSelection> MapTo => Map;
        public override Func<CharacterDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 4;
        public static char Delimiter => '|';

        public CharacterDataSelection()
        {
            BaseRace = string.Empty;
            Metarace = string.Empty;
            Classes = [];
            Level = string.Empty;
        }

        public static CharacterDataSelection Map(string[] splitData)
        {
            return new CharacterDataSelection
            {
                BaseRace = splitData[DataIndexConstants.CharacterData.BaseRace],
                Metarace = splitData[DataIndexConstants.CharacterData.Metarace],
                Classes = splitData[DataIndexConstants.CharacterData.Classes].Split(Delimiter, StringSplitOptions.RemoveEmptyEntries),
                Level = splitData[DataIndexConstants.CharacterData.Level],
            };
        }

        public static string[] Map(CharacterDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.CharacterData.BaseRace] = selection.BaseRace;
            data[DataIndexConstants.CharacterData.Metarace] = selection.Metarace;
            data[DataIndexConstants.CharacterData.Classes] = string.Join(Delimiter, selection.Classes);
            data[DataIndexConstants.CharacterData.Level] = selection.Level;

            return data;
        }
    }
}
