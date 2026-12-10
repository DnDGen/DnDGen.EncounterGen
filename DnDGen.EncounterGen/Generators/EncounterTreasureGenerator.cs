using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.TreasureGen;
using DnDGen.TreasureGen.Coins;
using DnDGen.TreasureGen.Goods;
using DnDGen.TreasureGen.Items;
using DnDGen.TreasureGen.Items.Magical;
using DnDGen.TreasureGen.Items.Mundane;
using System;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Generators
{
    internal class EncounterTreasureGenerator(
        IPercentileSelector percentileSelector,
        ICollectionDataSelector<ItemDataSelection> itemDataSelector,
        JustInTimeFactory justInTimeFactory,
        ICoinGenerator coinGenerator,
        IGoodsGenerator goodsGenerator,
        IItemsGenerator itemsGenerator) : IEncounterTreasureGenerator
    {
        public IEnumerable<Treasure> GenerateFor(IEnumerable<EncounterCreaturePrototype> creatures, int level)
        {
            var treasures = new List<Treasure>();

            foreach (var creature in creatures)
            {
                var treasure = GenerateFor(creature, level);

                if (treasure.IsAny)
                    treasures.Add(treasure);
            }

            return treasures;
        }

        private Treasure GenerateFor(EncounterCreaturePrototype creature, int level)
        {
            var treasure = new Treasure();
            treasure.Coin = GetCoin(creature.CoinRate, level);
            treasure.Goods = GetGoods(creature.GoodsRate, level);
            treasure.Items = GetItems(creature.ItemsRate, level, creature.Key, creature.Quantity);

            return treasure;
        }

        private Coin GetCoin(double coinRate, int level)
        {
            var coin = coinGenerator.GenerateAtLevel(level);

            var rawQuantity = coinRate * coin.Quantity;
            coin.Quantity = Convert.ToInt32(rawQuantity);

            return coin;
        }

        private IEnumerable<Good> GetGoods(double goodsRate, int level)
        {
            var goods = new List<Good>();

            while (goodsRate > 0)
            {
                //INFO: The rate here might be 25%, meaning only 25% of creatures should have treasure.
                //The percentile selector wants a threshold, where above is true. So 25% likelihood would translate to threshold of 75%
                var threshold = 1 - goodsRate;
                var hasGoods = percentileSelector.SelectFrom(threshold);

                if (hasGoods)
                {
                    var generatedGoods = goodsGenerator.GenerateAtLevel(level);
                    goods.AddRange(generatedGoods);
                }

                goodsRate--;
            }

            return goods;
        }

        private IEnumerable<Item> GetItems(double itemsRate, int level, string creatureName, int quantity)
        {
            var items = new List<Item>();

            while (itemsRate > 0)
            {
                //INFO: The rate here might be 25%, meaning only 25% of creatures should have treasure.
                //The percentile selector wants a threshold, where above is true. So 25% likelihood would translate to threshold of 75%
                var threshold = 1 - itemsRate;
                var hasItems = percentileSelector.SelectFrom(threshold);

                if (hasItems)
                {
                    var generatedItems = itemsGenerator.GenerateRandomAtLevel(level);
                    items.AddRange(generatedItems);
                }

                itemsRate--;
            }

            var setItems = GetSetItems(creatureName, quantity);
            items.AddRange(setItems);

            return items;
        }

        private IEnumerable<Item> GetSetItems(string creatureName, int quantity)
        {
            var setItems = new List<Item>();
            var setItemData = itemDataSelector.SelectFrom(Config.Name, TableNameConstants.TreasureGroups, creatureName);
            var setItemTemplates = BuildTemplates(setItemData);

            while (quantity-- > 0)
            {
                foreach (var template in setItemTemplates)
                {
                    var item = GetItemFrom(template);
                    setItems.Add(item);
                }
            }

            return setItems;
        }

        private Item GetItemFrom(Item template)
        {
            if (template.IsMagical)
            {
                var magicalGenerator = justInTimeFactory.Build<MagicalItemGenerator>(template.ItemType);
                return magicalGenerator.Generate(template, true);
            }

            var mundaneGenerator = justInTimeFactory.Build<MundaneItemGenerator>(template.ItemType);
            return mundaneGenerator.Generate(template, true);
        }

        private static IEnumerable<Item> BuildTemplates(IEnumerable<ItemDataSelection> setItemData)
        {
            var templates = new List<Item>();

            foreach (var itemData in setItemData)
            {
                var template = BuildTemplate(itemData);
                templates.Add(template);
            }

            return templates;
        }

        private static Item BuildTemplate(ItemDataSelection itemData)
        {
            var template = new Item
            {
                Name = itemData.Name,
                ItemType = itemData.ItemType,
            };

            foreach (var trait in itemData.Traits)
            {
                template.Traits.Add(trait);
            }

            template.Magic.Bonus = itemData.MagicBonus;

            var specialAbilities = new List<SpecialAbility>();

            foreach (var abilityData in itemData.SpecialAbilities)
            {
                var ability = new SpecialAbility
                {
                    Name = abilityData.Name,
                    BonusEquivalent = abilityData.BonusEquivalent,
                };
                specialAbilities.Add(ability);
            }

            template.Magic.SpecialAbilities = specialAbilities;

            return template;
        }
    }
}
