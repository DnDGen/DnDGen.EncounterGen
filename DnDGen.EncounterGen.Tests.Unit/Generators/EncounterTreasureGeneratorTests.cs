using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.TreasureGen.Coins;
using DnDGen.TreasureGen.Goods;
using DnDGen.TreasureGen.Items;
using DnDGen.TreasureGen.Items.Magical;
using DnDGen.TreasureGen.Items.Mundane;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Unit.Generators
{
    [TestFixture]
    public class EncounterTreasureGeneratorTests
    {
        private IEncounterTreasureGenerator encounterTreasureGenerator;
        private Mock<ICoinGenerator> mockCoinGenerator;
        private Mock<IGoodsGenerator> mockGoodsGenerator;
        private Mock<IItemsGenerator> mockItemsGenerator;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private int level;
        private List<EncounterCreaturePrototype> creatures;
        private EncounterCreaturePrototype creature;
        private List<Good> goods;
        private List<Item> items;
        private Coin coin;
        private Mock<ICollectionDataSelector<ItemDataSelection>> mockItemDataSelector;
        private Mock<JustInTimeFactory> mockJustInTimeFactory;

        [SetUp]
        public void Setup()
        {
            mockCoinGenerator = new Mock<ICoinGenerator>();
            mockGoodsGenerator = new Mock<IGoodsGenerator>();
            mockItemsGenerator = new Mock<IItemsGenerator>();
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockItemDataSelector = new Mock<ICollectionDataSelector<ItemDataSelection>>();
            mockJustInTimeFactory = new Mock<JustInTimeFactory>();

            encounterTreasureGenerator = new EncounterTreasureGenerator(
                mockPercentileSelector.Object,
                mockItemDataSelector.Object,
                mockJustInTimeFactory.Object,
                mockCoinGenerator.Object,
                mockGoodsGenerator.Object,
                mockItemsGenerator.Object);

            creature = new EncounterCreaturePrototype();
            creatures = [];
            goods = [new Good(), new Good()];
            items = [new Item(), new Item()];
            coin = new Coin { Currency = "currency", Quantity = 600 };

            level = 9266;
            creature.Key = "creature";
            creature.Quantity = 1;
            creatures.Add(creature);
            creature.CoinRate = 1;
            creature.GoodsRate = 1;
            creature.ItemsRate = 1;

            mockPercentileSelector.Setup(s => s.SelectFrom(It.IsAny<double>())).Returns((double d) => d < 1);

            mockCoinGenerator.Setup(g => g.GenerateAtLevel(level)).Returns(coin);
            mockGoodsGenerator.Setup(g => g.GenerateAtLevel(level)).Returns(goods);
            mockItemsGenerator.Setup(g => g.GenerateRandomAtLevel(level)).Returns(items);
        }

        [Test]
        public void GetTreasures()
        {
            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(600));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(2));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items.Count, Is.EqualTo(2));
        }

        [Test]
        public void GetTreasuresForMultipleCreatures()
        {
            var otherCreature = new EncounterCreaturePrototype
            {
                Key = "other creature",
                Quantity = 90210,
                CoinRate = 1,
                GoodsRate = 1,
                ItemsRate = 1,
            };

            creatures.Add(otherCreature);

            var otherGoods = new List<Good>() { new(), new() };
            var otherItems = new List<Item>() { new(), new() };
            var otherCoin = new Coin { Currency = "other currency", Quantity = 42 };

            mockCoinGenerator.SetupSequence(g => g.GenerateAtLevel(level)).Returns(coin).Returns(otherCoin);
            mockGoodsGenerator.SetupSequence(g => g.GenerateAtLevel(level)).Returns(goods).Returns(otherGoods);
            mockItemsGenerator.SetupSequence(g => g.GenerateRandomAtLevel(level)).Returns(items).Returns(otherItems);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);
            Assert.That(treasures.Count, Is.EqualTo(2));

            var firstTreasure = treasures.First();
            Assert.That(firstTreasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(firstTreasure.Coin.Quantity, Is.EqualTo(600));
            Assert.That(firstTreasure.Goods, Is.SupersetOf(goods));
            Assert.That(firstTreasure.Goods.Count, Is.EqualTo(2));
            Assert.That(firstTreasure.Items, Is.SupersetOf(items));
            Assert.That(firstTreasure.Items.Count, Is.EqualTo(2));

            var lastTreasure = treasures.Last();
            Assert.That(lastTreasure.Coin.Currency, Is.EqualTo("other currency"));
            Assert.That(lastTreasure.Coin.Quantity, Is.EqualTo(42));
            Assert.That(lastTreasure.Goods, Is.SupersetOf(otherGoods));
            Assert.That(lastTreasure.Goods.Count, Is.EqualTo(2));
            Assert.That(lastTreasure.Items, Is.SupersetOf(otherItems));
            Assert.That(lastTreasure.Items.Count, Is.EqualTo(2));
        }

        [Test]
        public void DoNotGetEmptyTreasures()
        {
            var otherCreature = new EncounterCreaturePrototype
            {
                Key = "other creature",
                Quantity = 90210,
                CoinRate = 1,
                GoodsRate = 1,
                ItemsRate = 1,
            };

            creatures.Add(otherCreature);

            var otherGoods = new List<Good>();
            var otherItems = new List<Item>();
            var otherCoin = new Coin { Currency = "other currency", Quantity = 0 };

            mockCoinGenerator.SetupSequence(g => g.GenerateAtLevel(level)).Returns(coin).Returns(otherCoin);
            mockGoodsGenerator.SetupSequence(g => g.GenerateAtLevel(level)).Returns(goods).Returns(otherGoods);
            mockItemsGenerator.SetupSequence(g => g.GenerateRandomAtLevel(level)).Returns(items).Returns(otherItems);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(600));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(2));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items.Count, Is.EqualTo(2));
        }

        [Test]
        public void GetDifferentQuantitiesOfTreasure()
        {
            creature.CoinRate = 0;
            creature.GoodsRate = 2;
            creature.ItemsRate = 1;

            var secondGoods = new[] { new Good(), new Good() };
            mockGoodsGenerator.SetupSequence(g => g.GenerateAtLevel(level)).Returns(goods).Returns(secondGoods);

            var secondItems = new[] { new Item(), new Item() };
            mockItemsGenerator.SetupSequence(g => g.GenerateRandomAtLevel(level)).Returns(items).Returns(secondItems);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(0));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods, Is.SupersetOf(secondGoods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(4));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items.Count, Is.EqualTo(2));
        }

        [Test]
        public void GetMoreTreasure()
        {
            creature.CoinRate = 2;
            creature.GoodsRate = 2;
            creature.ItemsRate = 2;

            mockCoinGenerator.SetupSequence(g => g.GenerateAtLevel(level)).Returns(coin)
                .Returns(new Coin { Currency = "wrong currency", Quantity = 666 });

            var secondGoods = new[] { new Good(), new Good() };
            mockGoodsGenerator.SetupSequence(g => g.GenerateAtLevel(level)).Returns(goods).Returns(secondGoods);

            var secondItems = new[] { new Item(), new Item() };
            mockItemsGenerator.SetupSequence(g => g.GenerateRandomAtLevel(level)).Returns(items).Returns(secondItems);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(1200));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods, Is.SupersetOf(secondGoods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(4));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items, Is.SupersetOf(secondItems));
            Assert.That(treasure.Items.Count, Is.EqualTo(4));
        }

        [Test]
        public void GetNoTreasureByChance()
        {
            creature.CoinRate = 2;
            creature.GoodsRate = 2;
            creature.ItemsRate = 2;

            mockCoinGenerator.SetupSequence(g => g.GenerateAtLevel(level))
                .Returns(coin)
                .Returns(new Coin { Currency = "wrong currency", Quantity = 666 });

            goods.Clear();
            items.Clear();
            coin.Quantity = 0;

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Empty);
        }

        [Test]
        public void GetNoTreasureIntentionally()
        {
            creature.CoinRate = 0;
            creature.GoodsRate = 0;
            creature.ItemsRate = 0;

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Empty);
        }

        [Test]
        public void GetPartialTreasureWithGoodsAndItems()
        {
            creature.CoinRate = .5;
            creature.GoodsRate = .5;
            creature.ItemsRate = .5;

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(300));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(2));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items.Count, Is.EqualTo(2));
        }

        [Test]
        public void GetDifferentPartialTreasureWithGoodsAndItems()
        {
            creature.CoinRate = .1;
            creature.GoodsRate = .2;
            creature.ItemsRate = .3;

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(60));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(2));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items.Count, Is.EqualTo(2));
        }

        [Test]
        public void GetPartialTreasureWithGoods()
        {
            creature.CoinRate = .1;
            creature.GoodsRate = .2;
            creature.ItemsRate = .3;

            mockPercentileSelector.Setup(s => s.SelectFrom(.7)).Returns(false);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(60));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(2));
            Assert.That(treasure.Items, Is.Empty);
        }

        [Test]
        public void GetPartialTreasureWithItems()
        {
            creature.CoinRate = .1;
            creature.GoodsRate = .2;
            creature.ItemsRate = .3;

            mockPercentileSelector.Setup(s => s.SelectFrom(.8)).Returns(false);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(60));
            Assert.That(treasure.Goods, Is.Empty);
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items.Count, Is.EqualTo(2));
        }

        [Test]
        public void GetPartialTreasureWithNoGoodsOrItems()
        {
            creature.CoinRate = .1;
            creature.GoodsRate = .2;
            creature.ItemsRate = .3;

            mockPercentileSelector.Setup(s => s.SelectFrom(.8)).Returns(false);
            mockPercentileSelector.Setup(s => s.SelectFrom(.7)).Returns(false);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(60));
            Assert.That(treasure.Goods, Is.Empty);
            Assert.That(treasure.Items, Is.Empty);
        }

        [Test]
        public void GetMoreAndPartialTreasure()
        {
            creature.CoinRate = 2.1;
            creature.GoodsRate = 2.2;
            creature.ItemsRate = 2.3;

            var secondGoods = new[] { new Good(), new Good() };
            var thirdGoods = new[] { new Good(), new Good() };
            mockGoodsGenerator.SetupSequence(g => g.GenerateAtLevel(level)).Returns(goods).Returns(secondGoods).Returns(thirdGoods);

            var secondItems = new[] { new Item(), new Item() };
            var thirdItems = new[] { new Item(), new Item() };
            mockItemsGenerator.SetupSequence(g => g.GenerateRandomAtLevel(level)).Returns(items).Returns(secondItems).Returns(thirdItems);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(1260));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods, Is.SupersetOf(secondGoods));
            Assert.That(treasure.Goods, Is.SupersetOf(thirdGoods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(6));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items, Is.SupersetOf(secondItems));
            Assert.That(treasure.Items, Is.SupersetOf(thirdItems));
            Assert.That(treasure.Items.Count, Is.EqualTo(6));
        }

        [Test]
        public void GetMoreAndNoPartialTreasure()
        {
            creature.CoinRate = 2.1;
            creature.GoodsRate = 2.2;
            creature.ItemsRate = 2.3;

            mockPercentileSelector.Setup(s => s.SelectFrom(It.Is<double>(p => p > 0))).Returns(false);

            var secondGoods = new[] { new Good(), new Good() };
            mockGoodsGenerator.SetupSequence(g => g.GenerateAtLevel(level)).Returns(goods).Returns(secondGoods);

            var secondItems = new[] { new Item(), new Item() };
            mockItemsGenerator.SetupSequence(g => g.GenerateRandomAtLevel(level)).Returns(items).Returns(secondItems);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(1260));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods, Is.SupersetOf(secondGoods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(4));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items, Is.SupersetOf(secondItems));
            Assert.That(treasure.Items.Count, Is.EqualTo(4));
        }

        [Test]
        public void GetSetTreasure()
        {
            var setItemData = new[]
            {
                new ItemDataSelection { Name = "item 1", ItemType = "item type" },
                new ItemDataSelection { Name = "item 2", ItemType = "other item type" },
            };
            mockItemDataSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.TreasureGroups, creature.Key)).Returns(setItemData);


            var mockMundaneItemGenerator = new Mock<MundaneItemGenerator>();
            var mockOtherMundaneItemGenerator = new Mock<MundaneItemGenerator>();
            mockJustInTimeFactory.Setup(f => f.Build<MundaneItemGenerator>("item type")).Returns(mockMundaneItemGenerator.Object);
            mockJustInTimeFactory.Setup(f => f.Build<MundaneItemGenerator>("other item type")).Returns(mockOtherMundaneItemGenerator.Object);

            var setItem = new Item();
            var otherSetItem = new Item();
            mockMundaneItemGenerator.Setup(g => g.Generate(It.Is<Item>(t => t.Name == "item 1"), true)).Returns(setItem);
            mockOtherMundaneItemGenerator.Setup(g => g.Generate(It.Is<Item>(t => t.Name == "item 2"), true)).Returns(otherSetItem);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(600));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(2));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items, Contains.Item(setItem));
            Assert.That(treasure.Items, Contains.Item(otherSetItem));
            Assert.That(treasure.Items.Count, Is.EqualTo(4));
        }

        [Test]
        public void GetSetMagicalTreasure()
        {
            var setItemData = new[]
            {
                new ItemDataSelection { Name = "item 1", ItemType = "item type", MagicBonus = 1 },
                new ItemDataSelection { Name = "item 2", ItemType = "other item type", MagicBonus = 1 },
            };
            mockItemDataSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.TreasureGroups, creature.Key)).Returns(setItemData);


            var mockMagicalItemGenerator = new Mock<MagicalItemGenerator>();
            var mockOtherMagicalItemGenerator = new Mock<MagicalItemGenerator>();
            mockJustInTimeFactory.Setup(f => f.Build<MagicalItemGenerator>("item type")).Returns(mockMagicalItemGenerator.Object);
            mockJustInTimeFactory.Setup(f => f.Build<MagicalItemGenerator>("other item type")).Returns(mockOtherMagicalItemGenerator.Object);

            var setItem = new Item();
            var otherSetItem = new Item();
            mockMagicalItemGenerator.Setup(g => g.Generate(It.Is<Item>(t => t.Name == "item 1"), true)).Returns(setItem);
            mockOtherMagicalItemGenerator.Setup(g => g.Generate(It.Is<Item>(t => t.Name == "item 2"), true)).Returns(otherSetItem);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(600));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(2));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items, Contains.Item(setItem));
            Assert.That(treasure.Items, Contains.Item(otherSetItem));
            Assert.That(treasure.Items.Count, Is.EqualTo(4));
        }

        [Test]
        public void GetSetTreasurePerCreature()
        {
            var setItemData = new[]
            {
                new ItemDataSelection { Name = "item 1", ItemType = "item type" },
                new ItemDataSelection { Name = "item 2", ItemType = "other item type" },
            };
            mockItemDataSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.TreasureGroups, creature.Key)).Returns(setItemData);


            var mockMundaneItemGenerator = new Mock<MundaneItemGenerator>();
            var mockOtherMundaneItemGenerator = new Mock<MundaneItemGenerator>();
            mockJustInTimeFactory.Setup(f => f.Build<MundaneItemGenerator>("item type")).Returns(mockMundaneItemGenerator.Object);
            mockJustInTimeFactory.Setup(f => f.Build<MundaneItemGenerator>("other item type")).Returns(mockOtherMundaneItemGenerator.Object);

            mockMundaneItemGenerator.Setup(g => g.Generate(It.Is<Item>(t => t.Name == "item 1"), true)).Returns((Item t, bool a) => t.Clone());
            mockOtherMundaneItemGenerator.Setup(g => g.Generate(It.Is<Item>(t => t.Name == "item 2"), true)).Returns((Item t, bool a) => t.Clone());

            creature.Quantity = 42;

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            Assert.That(treasures, Is.Not.Null);
            Assert.That(treasures, Is.Not.Empty);

            var treasure = treasures.Single();
            Assert.That(treasure.Coin.Currency, Is.EqualTo("currency"));
            Assert.That(treasure.Coin.Quantity, Is.EqualTo(600));
            Assert.That(treasure.Goods, Is.SupersetOf(goods));
            Assert.That(treasure.Goods.Count, Is.EqualTo(2));
            Assert.That(treasure.Items, Is.SupersetOf(items));
            Assert.That(treasure.Items.Count(i => i.ItemType == "item type"), Is.EqualTo(42));
            Assert.That(treasure.Items.Count(i => i.ItemType == "other item type"), Is.EqualTo(42));
            Assert.That(treasure.Items.Count, Is.EqualTo(86));
        }

        [Test]
        public void GetSetTreasure_TemplateCarriesItemData()
        {
            var setItemData = new ItemDataSelection
            {
                Name = "item",
                ItemType = "item type",
                Traits = ["trait", "other trait"],
                MagicBonus = 2,
                SpecialAbilities =
                [
                    new ItemDataSelection.SpecialAbilityDataSelection { Name = "ability" },
                    new ItemDataSelection.SpecialAbilityDataSelection { Name = "other ability", BonusEquivalent = 5 },
                ],
            };
            mockItemDataSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.TreasureGroups, creature.Key)).Returns([setItemData]);

            var mockMagicalItemGenerator = new Mock<MagicalItemGenerator>();
            mockJustInTimeFactory.Setup(f => f.Build<MagicalItemGenerator>("item type")).Returns(mockMagicalItemGenerator.Object);

            Item template = null;
            var setItem = new Item();
            mockMagicalItemGenerator
                .Setup(g => g.Generate(It.IsAny<Item>(), true))
                .Callback((Item t, bool a) => template = t)
                .Returns(setItem);

            var treasures = encounterTreasureGenerator.GenerateFor(creatures, level);
            var treasure = treasures.Single();
            Assert.That(treasure.Items, Contains.Item(setItem));

            Assert.That(template, Is.Not.Null);
            Assert.That(template.Name, Is.EqualTo("item"));
            Assert.That(template.ItemType, Is.EqualTo("item type"));
            Assert.That(template.Traits, Is.EquivalentTo(new[] { "trait", "other trait" }));
            Assert.That(template.Magic.Bonus, Is.EqualTo(2));
            Assert.That(template.IsMagical, Is.True);

            var abilities = template.Magic.SpecialAbilities.ToArray();
            Assert.That(abilities, Has.Length.EqualTo(2));
            Assert.That(abilities[0].Name, Is.EqualTo("ability"));
            Assert.That(abilities[0].BonusEquivalent, Is.Zero);
            Assert.That(abilities[1].Name, Is.EqualTo("other ability"));
            Assert.That(abilities[1].BonusEquivalent, Is.EqualTo(5));
        }

        [Test]
        public void GetSetTreasure_MundaneTemplateIsNotMagical()
        {
            var setItemData = new ItemDataSelection { Name = "item", ItemType = "item type", Traits = ["trait"] };
            mockItemDataSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.TreasureGroups, creature.Key)).Returns([setItemData]);

            var mockMundaneItemGenerator = new Mock<MundaneItemGenerator>();
            mockJustInTimeFactory.Setup(f => f.Build<MundaneItemGenerator>("item type")).Returns(mockMundaneItemGenerator.Object);

            Item template = null;
            mockMundaneItemGenerator
                .Setup(g => g.Generate(It.IsAny<Item>(), true))
                .Callback((Item t, bool a) => template = t)
                .Returns(new Item());

            encounterTreasureGenerator.GenerateFor(creatures, level);

            Assert.That(template, Is.Not.Null);
            Assert.That(template.IsMagical, Is.False);
            Assert.That(template.Magic.SpecialAbilities, Is.Empty);
        }
    }
}
