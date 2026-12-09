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
        public void SeparatorIsAt()
        {
            Assert.That(selection.Separator, Is.EqualTo('@'));
        }

        [Test]
        public void DelimiterIsPipe()
        {
            Assert.That(ItemDataSelection.Delimiter, Is.EqualTo('|'));
        }

        private static IEnumerable<TestCaseData> AllData
        {
            get
            {
                yield return new TestCaseData("my item@my type@@0@", new string[0], 0, new string[0], new int[0]);
                yield return new TestCaseData("my item@my type@my trait@0@", new[] { "my trait" }, 0, new string[0], new int[0]);
                yield return new TestCaseData("my item@my type@my trait|+4 other trait@0@", new[] { "my trait", "+4 other trait" }, 0, new string[0], new int[0]);
                yield return new TestCaseData("my item@my type@@9266@", new string[0], 9266, new string[0], new int[0]);
                yield return new TestCaseData("my item@my type@@1@my ability#0", new string[0], 1, new[] { "my ability" }, new[] { 0 });
                yield return new TestCaseData("my item@my type@@1@my ability#0|other ability#5", new string[0], 1, new[] { "my ability", "other ability" }, new[] { 0, 5 });
                yield return new TestCaseData("my item@my type@my trait|other trait@2@my ability#90210", new[] { "my trait", "other trait" }, 2, new[] { "my ability" }, new[] { 90210 });
            }
        }

        [TestCaseSource(nameof(AllData))]
        public void Parse_FromString_ReturnsSelection(string data, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var newSelection = DataHelper.Parse<ItemDataSelection>(data);
            AssertSelection(newSelection, traits, bonus, abilities, abilityBonuses);
        }

        [TestCaseSource(nameof(AllData))]
        public void Parse_FromSelection_ReturnsString(string data, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var newSelection = BuildSelection(traits, bonus, abilities, abilityBonuses);

            var parsed = DataHelper.Parse(newSelection);
            Assert.That(parsed, Is.EqualTo(data));
        }

        [TestCaseSource(nameof(AllData))]
        public void MapTo_ReturnsSelection(string data, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var splitData = data.Split('@');

            var newSelection = selection.MapTo(splitData);
            AssertSelection(newSelection, traits, bonus, abilities, abilityBonuses);
        }

        [TestCaseSource(nameof(AllData))]
        public void MapFrom_ReturnsString(string data, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var newSelection = BuildSelection(traits, bonus, abilities, abilityBonuses);

            var splitData = selection.MapFrom(newSelection);
            var expected = data.Split('@');
            Assert.That(splitData, Is.EqualTo(expected));
        }

        [Test]
        public void MapTo_UsesDataIndices()
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.ItemData.Name] = "my item";
            data[DataIndexConstants.ItemData.ItemType] = "my type";
            data[DataIndexConstants.ItemData.Traits] = "my trait";
            data[DataIndexConstants.ItemData.MagicBonus] = "3";
            data[DataIndexConstants.ItemData.SpecialAbilities] = "my ability#4";

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, ["my trait"], 3, ["my ability"], [4]);
        }

        [Test]
        public void SpecialAbilityDataSelectionIsInitialized()
        {
            var ability = new ItemDataSelection.SpecialAbilityDataSelection();
            Assert.That(ability.Name, Is.Empty);
            Assert.That(ability.BonusEquivalent, Is.Zero);
            Assert.That(ability.SectionCount, Is.EqualTo(2));
            Assert.That(ability.Separator, Is.EqualTo('#'));
        }

        [Test]
        public void SpecialAbilityDataSelection_UsesDataIndices()
        {
            var data = new string[2];
            data[DataIndexConstants.ItemData.SpecialAbilityData.Name] = "my ability";
            data[DataIndexConstants.ItemData.SpecialAbilityData.BonusEquivalent] = "42";

            var ability = ItemDataSelection.SpecialAbilityDataSelection.Map(data);
            Assert.That(ability.Name, Is.EqualTo("my ability"));
            Assert.That(ability.BonusEquivalent, Is.EqualTo(42));

            var mapped = ItemDataSelection.SpecialAbilityDataSelection.Map(ability);
            Assert.That(mapped, Is.EqualTo(data));
        }

        private static ItemDataSelection BuildSelection(string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            var specialAbilities = new List<ItemDataSelection.SpecialAbilityDataSelection>();

            for (var i = 0; i < abilities.Length; i++)
            {
                var ability = new ItemDataSelection.SpecialAbilityDataSelection { Name = abilities[i], BonusEquivalent = abilityBonuses[i] };
                specialAbilities.Add(ability);
            }

            return new ItemDataSelection
            {
                Name = "my item",
                ItemType = "my type",
                Traits = traits,
                MagicBonus = bonus,
                SpecialAbilities = specialAbilities,
            };
        }

        private static void AssertSelection(ItemDataSelection actual, string[] traits, int bonus, string[] abilities, int[] abilityBonuses)
        {
            Assert.That(actual.Name, Is.EqualTo("my item"));
            Assert.That(actual.ItemType, Is.EqualTo("my type"));
            Assert.That(actual.Traits, Is.EqualTo(traits));
            Assert.That(actual.MagicBonus, Is.EqualTo(bonus));
            Assert.That(actual.SpecialAbilities.Select(a => a.Name), Is.EqualTo(abilities));
            Assert.That(actual.SpecialAbilities.Select(a => a.BonusEquivalent), Is.EqualTo(abilityBonuses));
        }
    }
}
