using DnDGen.EncounterGen.Selectors;
using DnDGen.TreasureGen.Items;
using DnDGen.TreasureGen.Items.Magical;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Unit.Selectors
{
    [TestFixture]
    public class ItemSelectorTests
    {
        private IItemSelector itemSelector;

        [SetUp]
        public void Setup()
        {
            itemSelector = new ItemSelector();
        }

        [Test]
        public void SelectItem()
        {
            var item = itemSelector.SelectFrom("item[item type]");
            Assert.That(item.Name, Is.EqualTo("item"));
            Assert.That(item.ItemType, Is.EqualTo("item type"));
            Assert.That(item.Traits, Is.Empty);
            Assert.That(item.Magic.SpecialAbilities, Is.Empty);
            Assert.That(item.Magic.Bonus, Is.EqualTo(0));
            Assert.That(item.IsMagical, Is.False);
        }

        [Test]
        public void SelectItemWithMagicBonus()
        {
            var item = itemSelector.SelectFrom("item[item type](9266)");
            Assert.That(item.Name, Is.EqualTo("item"));
            Assert.That(item.ItemType, Is.EqualTo("item type"));
            Assert.That(item.Magic.Bonus, Is.EqualTo(9266));
            Assert.That(item.Traits, Is.Empty);
            Assert.That(item.Magic.SpecialAbilities, Is.Empty);
            Assert.That(item.IsMagical, Is.True);
        }

        [Test]
        public void SelectItemWithSpecialAbilities()
        {
            var item = itemSelector.SelectFrom("item[item type](9266){special ability,other special ability}");
            Assert.That(item.Name, Is.EqualTo("item"));
            Assert.That(item.ItemType, Is.EqualTo("item type"));
            Assert.That(item.Magic.Bonus, Is.EqualTo(9266));
            Assert.That(item.Traits, Is.Empty);
            Assert.That(item.IsMagical, Is.True);
            Assert.That(item.Magic.SpecialAbilities.Count, Is.EqualTo(2));

            var first = item.Magic.SpecialAbilities.First();
            var last = item.Magic.SpecialAbilities.Last();
            Assert.That(first.Name, Is.EqualTo("special ability"));
            Assert.That(first.BonusEquivalent, Is.EqualTo(0));
            Assert.That(last.Name, Is.EqualTo("other special ability"));
            Assert.That(last.BonusEquivalent, Is.EqualTo(0));
        }

        [Test]
        public void SelectItemWithCustomSpecialAbilities()
        {
            var item = itemSelector.SelectFrom("item[item type](9266){special ability$90210$,other special ability$42$}");
            Assert.That(item.Name, Is.EqualTo("item"));
            Assert.That(item.ItemType, Is.EqualTo("item type"));
            Assert.That(item.Magic.Bonus, Is.EqualTo(9266));
            Assert.That(item.Traits, Is.Empty);
            Assert.That(item.IsMagical, Is.True);
            Assert.That(item.Magic.SpecialAbilities.Count, Is.EqualTo(2));

            var first = item.Magic.SpecialAbilities.First();
            var last = item.Magic.SpecialAbilities.Last();
            Assert.That(first.Name, Is.EqualTo("special ability"));
            Assert.That(first.BonusEquivalent, Is.EqualTo(90210));
            Assert.That(last.Name, Is.EqualTo("other special ability"));
            Assert.That(last.BonusEquivalent, Is.EqualTo(42));
        }

        [Test]
        public void SelectItemWithTraits()
        {
            var item = itemSelector.SelectFrom("item[item type]#trait,other trait#");
            Assert.That(item.Name, Is.EqualTo("item"));
            Assert.That(item.ItemType, Is.EqualTo("item type"));
            Assert.That(item.Magic.Bonus, Is.EqualTo(0));
            Assert.That(item.Traits, Contains.Item("trait"));
            Assert.That(item.Traits, Contains.Item("other trait"));
            Assert.That(item.Traits.Count, Is.EqualTo(2));
            Assert.That(item.Magic.SpecialAbilities, Is.Empty);
            Assert.That(item.Magic.Bonus, Is.EqualTo(0));
            Assert.That(item.IsMagical, Is.False);
        }

        [Test]
        public void SelectItemWithMagic()
        {
            var item = itemSelector.SelectFrom("item[item type]@True@");
            Assert.That(item.Name, Is.EqualTo("item"));
            Assert.That(item.ItemType, Is.EqualTo("item type"));
            Assert.That(item.Magic.Bonus, Is.EqualTo(0));
            Assert.That(item.IsMagical, Is.True);
            Assert.That(item.Traits, Is.Empty);
            Assert.That(item.Magic.SpecialAbilities, Is.Empty);
            Assert.That(item.Magic.Bonus, Is.EqualTo(0));
        }

        [Test]
        public void SelectItemWithEverything()
        {
            var item = itemSelector.SelectFrom("item[item type]#trait,other trait#(9266){special ability$90210$,other special ability$42$}@True@");
            Assert.That(item.Name, Is.EqualTo("item"));
            Assert.That(item.ItemType, Is.EqualTo("item type"));
            Assert.That(item.Magic.Bonus, Is.EqualTo(9266));
            Assert.That(item.IsMagical, Is.True);
            Assert.That(item.Traits, Contains.Item("trait"));
            Assert.That(item.Traits, Contains.Item("other trait"));
            Assert.That(item.Traits.Count, Is.EqualTo(2));
            Assert.That(item.Magic.SpecialAbilities.Count, Is.EqualTo(2));

            var first = item.Magic.SpecialAbilities.First();
            var last = item.Magic.SpecialAbilities.Last();
            Assert.That(first.Name, Is.EqualTo("special ability"));
            Assert.That(first.BonusEquivalent, Is.EqualTo(90210));
            Assert.That(last.Name, Is.EqualTo("other special ability"));
            Assert.That(last.BonusEquivalent, Is.EqualTo(42));
        }

    }
}
