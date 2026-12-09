using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.TreasureGen.Items;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Generators
{
    [TestFixture]
    internal class EncounterTreasureGeneratorTests : IntegrationTests
    {
        private IEncounterTreasureGenerator encounterTreasureGenerator;

        [SetUp]
        public void Setup()
        {
            encounterTreasureGenerator = GetNewInstanceOf<IEncounterTreasureGenerator>();
        }

        //INFO: No coin, goods, or random items, so the only treasure is the creature's set items
        private Item[] GenerateSetItems(string creature, int quantity = 1)
        {
            var prototype = new EncounterCreaturePrototype { Key = creature, Quantity = quantity };
            var treasures = encounterTreasureGenerator.GenerateFor([prototype], 10);

            return treasures.Single().Items.ToArray();
        }

        [Test]
        public void GenerateFor_Athach_GeneratesHugeMorningstars()
        {
            var items = GenerateSetItems(EncounterCreatureConstants.Athach, 2);
            Assert.That(items, Has.Length.EqualTo(6).And.All.InstanceOf<Weapon>());

            foreach (var item in items)
            {
                var weapon = item as Weapon;
                Assert.That(weapon.Name, Is.EqualTo(WeaponConstants.Morningstar));
                Assert.That(weapon.Size, Is.EqualTo(TraitConstants.Sizes.Huge));
                Assert.That(weapon.IsMagical, Is.False);
            }
        }

        [Test]
        public void GenerateFor_Solar_GeneratesMagicWeaponsWithSpecialAbilities()
        {
            var items = GenerateSetItems(EncounterCreatureConstants.Solar);
            Assert.That(items, Has.Length.EqualTo(2).And.All.InstanceOf<Weapon>());

            var greatsword = items.Single(i => i.Name == WeaponConstants.Greatsword) as Weapon;
            Assert.That(greatsword.Size, Is.EqualTo(TraitConstants.Sizes.Large));
            Assert.That(greatsword.Magic.Bonus, Is.EqualTo(5));
            Assert.That(greatsword.Magic.SpecialAbilities.Select(a => a.Name), Is.EqualTo(new[] { "Dancing" }));

            var longbow = items.Single(i => i.Name == WeaponConstants.CompositeLongbow) as Weapon;
            Assert.That(longbow.Size, Is.EqualTo(TraitConstants.Sizes.Large));
            Assert.That(longbow.Magic.Bonus, Is.EqualTo(2));
            Assert.That(longbow.Magic.SpecialAbilities, Has.Exactly(1).Items);

            var ability = longbow.Magic.SpecialAbilities.Single();
            Assert.That(ability.Name, Is.EqualTo("Creates slaying arrows keyed to any creature type or subtype"));
            Assert.That(ability.BonusEquivalent, Is.EqualTo(5));
        }

        [Test]
        public void GenerateFor_Erinyes_GeneratesWeaponsAndRope()
        {
            var items = GenerateSetItems(EncounterCreatureConstants.Erinyes);
            var names = items.Select(i => i.Name);
            Assert.That(names, Is.EquivalentTo(new[] { WeaponConstants.Longsword, WeaponConstants.CompositeLongbow, "Rope, 50 ft." }));

            var longbow = items.Single(i => i.Name == WeaponConstants.CompositeLongbow);
            Assert.That(longbow.Magic.Bonus, Is.EqualTo(1));
            Assert.That(longbow.Magic.SpecialAbilities.Select(a => a.Name), Is.EqualTo(new[] { "Flaming" }));
        }
    }
}
