using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class ItemDataSelectionTests
    {
        private ItemDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new ItemDataSelection();
        }

        [Test]
        public void ItemDataSelectionIsInitialized()
        {
            Assert.That(selection.Name, Is.Empty);
            Assert.That(selection.ItemType, Is.Empty);
            Assert.That(selection.Traits, Is.Empty);
            Assert.That(selection.MagicBonus, Is.Zero);
            Assert.That(selection.SpecialAbilities, Is.Empty);
        }

        [Test]
        public void SectionCountIs5()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(5));
        }

        [Test]
        public void SectionCountIs2_SpecialAbility()
        {
            var ability = new ItemDataSelection.SpecialAbilityDataSelection();
            Assert.That(ability.SectionCount, Is.EqualTo(2));
        }

        [Test]
        public void SpecialAbilityDataSelectionIsInitialized()
        {
            var ability = new ItemDataSelection.SpecialAbilityDataSelection();
            Assert.That(ability.Name, Is.Empty);
            Assert.That(ability.BonusEquivalent, Is.Zero);
        }

        [Test]
        public void SeparatorsDoNotCollide()
        {
            var ability = new ItemDataSelection.SpecialAbilityDataSelection();

            Assert.That(selection.Separator, Is.EqualTo('@')
                .And.Not.EqualTo(ability.Separator)
                .And.Not.EqualTo(ItemDataSelection.Delimiter));
            Assert.That(ItemDataSelection.Delimiter, Is.EqualTo('|')
                .And.Not.EqualTo(selection.Separator)
                .And.Not.EqualTo(ability.Separator));
            Assert.That(ability.Separator, Is.EqualTo('#')
                .And.Not.EqualTo(selection.Separator)
                .And.Not.EqualTo(ItemDataSelection.Delimiter));
        }

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                yield return new TestCaseData("my item", "my type", new string[0], 0, new string[0], new int[0]);
                yield return new TestCaseData("my item", "my type", new[] { "my trait" }, 0, new string[0], new int[0]);
                yield return new TestCaseData("my item", "my type", new[] { "my trait", "+4 other trait" }, 0, new string[0], new int[0]);
                yield return new TestCaseData("my item", "my type", new string[0], 9266, new string[0], new int[0]);
                yield return new TestCaseData("my item", "my type", new string[0], 1, new[] { "my ability" }, new[] { 0 });
                yield return new TestCaseData("my item", "my type", new string[0], 1, new[] { "my ability", "other ability" }, new[] { 0, 5 });
                yield return new TestCaseData("Rope, 50 ft.", "my type", new[] { "my trait", "other trait" }, 2, new[] { "my ability" }, new[] { 90210 });
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string name, string itemType, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var data = BuildData(name, itemType, traits, bonus, abilities, abilityBonuses);

            var newSelection = ItemDataSelection.Map(data);
            AssertSelection(newSelection, name, itemType, traits, bonus, abilities, abilityBonuses);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string name, string itemType, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var newSelection = BuildSelection(name, itemType, traits, bonus, abilities, abilityBonuses);

            var data = ItemDataSelection.Map(newSelection);
            var expected = BuildData(name, itemType, traits, bonus, abilities, abilityBonuses);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_ReturnsSelection(string name, string itemType, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var data = BuildData(name, itemType, traits, bonus, abilities, abilityBonuses);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, name, itemType, traits, bonus, abilities, abilityBonuses);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_ReturnsString(string name, string itemType, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var newSelection = BuildSelection(name, itemType, traits, bonus, abilities, abilityBonuses);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(name, itemType, traits, bonus, abilities, abilityBonuses);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCase("my ability", 0)]
        [TestCase("my ability", 5)]
        [TestCase("Creates slaying arrows keyed to any creature type or subtype", 90210)]
        public void Map_FromString_ReturnsSelection_SpecialAbility(string name, int bonus)
        {
            var data = BuildAbilityData(name, bonus);

            var ability = ItemDataSelection.SpecialAbilityDataSelection.Map(data);
            Assert.That(ability.Name, Is.EqualTo(name));
            Assert.That(ability.BonusEquivalent, Is.EqualTo(bonus));
        }

        [TestCase("my ability", 0)]
        [TestCase("my ability", 5)]
        [TestCase("Creates slaying arrows keyed to any creature type or subtype", 90210)]
        public void Map_FromSelection_ReturnsString_SpecialAbility(string name, int bonus)
        {
            var ability = new ItemDataSelection.SpecialAbilityDataSelection { Name = name, BonusEquivalent = bonus };

            var data = ItemDataSelection.SpecialAbilityDataSelection.Map(ability);
            var expected = BuildAbilityData(name, bonus);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string name, string itemType, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var rawAbilities = new List<string>();

            for (var i = 0; i < abilities.Length; i++)
            {
                var abilityData = BuildAbilityData(abilities[i], abilityBonuses[i]);
                var rawAbility = string.Join('#', abilityData);
                rawAbilities.Add(rawAbility);
            }

            var data = new string[selection.SectionCount];
            data[DataIndexConstants.ItemData.Name] = name;
            data[DataIndexConstants.ItemData.ItemType] = itemType;
            data[DataIndexConstants.ItemData.Traits] = string.Join('|', traits);
            data[DataIndexConstants.ItemData.MagicBonus] = bonus.ToString();
            data[DataIndexConstants.ItemData.SpecialAbilities] = string.Join('|', rawAbilities);

            return data;
        }

        private static string[] BuildAbilityData(string name, int bonus)
        {
            var data = new string[2];
            data[DataIndexConstants.ItemData.SpecialAbilityData.Name] = name;
            data[DataIndexConstants.ItemData.SpecialAbilityData.BonusEquivalent] = bonus.ToString();

            return data;
        }

        private static ItemDataSelection BuildSelection(string name, string itemType, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var specialAbilities = new List<ItemDataSelection.SpecialAbilityDataSelection>();

            for (var i = 0; i < abilities.Length; i++)
            {
                var ability = new ItemDataSelection.SpecialAbilityDataSelection { Name = abilities[i], BonusEquivalent = abilityBonuses[i] };
                specialAbilities.Add(ability);
            }

            return new ItemDataSelection
            {
                Name = name,
                ItemType = itemType,
                Traits = traits,
                MagicBonus = bonus,
                SpecialAbilities = specialAbilities,
            };
        }

        private static void AssertSelection(ItemDataSelection actual, string name, string itemType, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            Assert.That(actual.Name, Is.EqualTo(name));
            Assert.That(actual.ItemType, Is.EqualTo(itemType));
            Assert.That(actual.Traits, Is.EqualTo(traits));
            Assert.That(actual.MagicBonus, Is.EqualTo(bonus));

            var actualAbilities = actual.SpecialAbilities.ToArray();

            for (var i = 0; i < abilities.Length; i++)
            {
                Assert.That(actualAbilities[i].Name, Is.EqualTo(abilities[i]), $"Index {i}");
                Assert.That(actualAbilities[i].BonusEquivalent, Is.EqualTo(abilityBonuses[i]), $"Index {i}");
            }

            Assert.That(actualAbilities, Has.Length.EqualTo(abilities.Length));
        }
    }
}
