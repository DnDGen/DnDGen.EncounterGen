using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Models;
using System;

namespace DnDGen.EncounterGen.Selectors.Selections
{
    internal class CreatureDataSelection : DataSelection<CreatureDataSelection>
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ChallengeRating { get; set; }
        public bool IsCharacter { get; set; }
        public bool IsGroup { get; set; }
        public double CoinRate { get; set; }
        public double GoodsRate { get; set; }
        public double ItemsRate { get; set; }

        public override Func<string[], CreatureDataSelection> MapTo => Map;
        public override Func<CreatureDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 9;

        public CreatureDataSelection()
        {
            Key = string.Empty;
            Name = string.Empty;
            Description = string.Empty;
            ChallengeRating = string.Empty;
        }

        public static CreatureDataSelection Map(string[] splitData)
        {
            return new CreatureDataSelection
            {
                Key = splitData[DataIndexConstants.CreatureData.Key],
                Name = splitData[DataIndexConstants.CreatureData.Name],
                Description = splitData[DataIndexConstants.CreatureData.Description],
                ChallengeRating = splitData[DataIndexConstants.CreatureData.ChallengeRating],
                IsCharacter = Convert.ToBoolean(splitData[DataIndexConstants.CreatureData.IsCharacter]),
                IsGroup = Convert.ToBoolean(splitData[DataIndexConstants.CreatureData.IsGroup]),
                CoinRate = Convert.ToDouble(splitData[DataIndexConstants.CreatureData.CoinRate]),
                GoodsRate = Convert.ToDouble(splitData[DataIndexConstants.CreatureData.GoodsRate]),
                ItemsRate = Convert.ToDouble(splitData[DataIndexConstants.CreatureData.ItemsRate]),
            };
        }

        public static string[] Map(CreatureDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.CreatureData.Key] = selection.Key;
            data[DataIndexConstants.CreatureData.Name] = selection.Name;
            data[DataIndexConstants.CreatureData.Description] = selection.Description;
            data[DataIndexConstants.CreatureData.ChallengeRating] = selection.ChallengeRating;
            data[DataIndexConstants.CreatureData.IsCharacter] = selection.IsCharacter.ToString();
            data[DataIndexConstants.CreatureData.IsGroup] = selection.IsGroup.ToString();
            data[DataIndexConstants.CreatureData.CoinRate] = selection.CoinRate.ToString();
            data[DataIndexConstants.CreatureData.GoodsRate] = selection.GoodsRate.ToString();
            data[DataIndexConstants.CreatureData.ItemsRate] = selection.ItemsRate.ToString();

            return data;
        }
    }
}
