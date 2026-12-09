using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Helpers;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Selectors.Selections
{
    /// <summary>
    /// A set item a creature carries: the template the item generators fill in.
    /// </summary>
    internal class ItemDataSelection : DataSelection<ItemDataSelection>
    {
        public string Name { get; set; }
        public string ItemType { get; set; }
        public IEnumerable<string> Traits { get; set; }
        public int MagicBonus { get; set; }
        public IEnumerable<SpecialAbilityDataSelection> SpecialAbilities { get; set; }

        public override Func<string[], ItemDataSelection> MapTo => Map;
        public override Func<ItemDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 5;
        public static char Delimiter => '|';

        public ItemDataSelection()
        {
            Name = string.Empty;
            ItemType = string.Empty;
            Traits = [];
            SpecialAbilities = [];
        }

        public static ItemDataSelection Map(string[] splitData)
        {
            var rawAbilities = Split(splitData[DataIndexConstants.ItemData.SpecialAbilities]);
            var specialAbilities = new List<SpecialAbilityDataSelection>();

            foreach (var rawAbility in rawAbilities)
            {
                var ability = DataHelper.Parse<SpecialAbilityDataSelection>(rawAbility);
                specialAbilities.Add(ability);
            }

            return new ItemDataSelection
            {
                Name = splitData[DataIndexConstants.ItemData.Name],
                ItemType = splitData[DataIndexConstants.ItemData.ItemType],
                Traits = Split(splitData[DataIndexConstants.ItemData.Traits]),
                MagicBonus = Convert.ToInt32(splitData[DataIndexConstants.ItemData.MagicBonus]),
                SpecialAbilities = specialAbilities,
            };
        }

        private static IEnumerable<string> Split(string data)
        {
            return data
                .Split(Delimiter)
                .Where(d => d != string.Empty);
        }

        public static string[] Map(ItemDataSelection selection)
        {
            var rawAbilities = new List<string>();

            foreach (var ability in selection.SpecialAbilities)
            {
                var rawAbility = DataHelper.Parse(ability);
                rawAbilities.Add(rawAbility);
            }

            var data = new string[selection.SectionCount];
            data[DataIndexConstants.ItemData.Name] = selection.Name;
            data[DataIndexConstants.ItemData.ItemType] = selection.ItemType;
            data[DataIndexConstants.ItemData.Traits] = string.Join(Delimiter, selection.Traits);
            data[DataIndexConstants.ItemData.MagicBonus] = selection.MagicBonus.ToString();
            data[DataIndexConstants.ItemData.SpecialAbilities] = string.Join(Delimiter, rawAbilities);

            return data;
        }

        internal class SpecialAbilityDataSelection : DataSelection<SpecialAbilityDataSelection>
        {
            public string Name { get; set; }
            public int BonusEquivalent { get; set; }

            public override Func<string[], SpecialAbilityDataSelection> MapTo => Map;
            public override Func<SpecialAbilityDataSelection, string[]> MapFrom => Map;

            public override int SectionCount => 2;
            public override char Separator => '#';

            public SpecialAbilityDataSelection()
            {
                Name = string.Empty;
            }

            public static SpecialAbilityDataSelection Map(string[] splitData)
            {
                return new SpecialAbilityDataSelection
                {
                    Name = splitData[DataIndexConstants.ItemData.SpecialAbilityData.Name],
                    BonusEquivalent = Convert.ToInt32(splitData[DataIndexConstants.ItemData.SpecialAbilityData.BonusEquivalent]),
                };
            }

            public static string[] Map(SpecialAbilityDataSelection selection)
            {
                var data = new string[selection.SectionCount];
                data[DataIndexConstants.ItemData.SpecialAbilityData.Name] = selection.Name;
                data[DataIndexConstants.ItemData.SpecialAbilityData.BonusEquivalent] = selection.BonusEquivalent.ToString();

                return data;
            }
        }
    }
}
