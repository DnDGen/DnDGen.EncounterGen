using DnDGen.CharacterGen.Abilities.Randomizers;
using DnDGen.CharacterGen.Alignments.Randomizers;
using DnDGen.CharacterGen.CharacterClasses.Randomizers.ClassNames;
using DnDGen.CharacterGen.CharacterClasses.Randomizers.Levels;
using DnDGen.CharacterGen.Characters;
using DnDGen.CharacterGen.Races.Randomizers;
using DnDGen.CharacterGen.Races.Randomizers.BaseRaces;
using DnDGen.CharacterGen.Races.Randomizers.Metaraces;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.RollGen;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Unit.Generators
{
    [TestFixture]
    public class EncounterCharacterGeneratorTests
    {
        private IEncounterCharacterGenerator encounterCharacterGenerator;
        private Mock<ICharacterGenerator> mockCharacterGenerator;
        private Mock<IAlignmentRandomizer> mockAnyAlignmentRandomizer;
        private Mock<IClassNameRandomizer> mockAnyPlayerClassNameRandomizer;
        private Mock<IClassNameRandomizer> mockAnyNPCClassNameRandomizer;
        private Mock<ISetLevelRandomizer> mockSetLevelRandomizer;
        private Mock<RaceRandomizer> mockAnyBaseRaceRandomizer;
        private Mock<RaceRandomizer> mockAnyMetaraceRandomizer;
        private Mock<ISetMetaraceRandomizer> mockSetMetaraceRandomizer;
        private Mock<ISetBaseRaceRandomizer> mockSetBaseRaceRandomizer;
        private Mock<IAbilitiesRandomizer> mockRawAbilitiesRandomizer;
        private Mock<ICollectionSelector> mockCollectionSelector;
        private Mock<ISetClassNameRandomizer> mockSetClassNameRandomizer;
        private Mock<Dice> mockDice;
        private Mock<ICollectionDataSelector<CharacterDataSelection>> mockCharacterDataSelector;
        private Dictionary<string, CharacterDataSelection> characterData;
        private Mock<ICollectionDataSelector<CreatureDataSelection>> mockCreatureDataSelector;
        private List<EncounterCreature> creatures;
        private Mock<JustInTimeFactory> mockJustInTimeFactory;

        [SetUp]
        public void Setup()
        {
            mockCharacterGenerator = new Mock<ICharacterGenerator>();
            mockAnyAlignmentRandomizer = new Mock<IAlignmentRandomizer>();
            mockAnyPlayerClassNameRandomizer = new Mock<IClassNameRandomizer>();
            mockSetLevelRandomizer = new Mock<ISetLevelRandomizer>();
            mockAnyBaseRaceRandomizer = new Mock<RaceRandomizer>();
            mockAnyMetaraceRandomizer = new Mock<RaceRandomizer>();
            mockRawAbilitiesRandomizer = new Mock<IAbilitiesRandomizer>();
            mockCollectionSelector = new Mock<ICollectionSelector>();
            mockSetMetaraceRandomizer = new Mock<ISetMetaraceRandomizer>();
            mockSetClassNameRandomizer = new Mock<ISetClassNameRandomizer>();
            mockAnyNPCClassNameRandomizer = new Mock<IClassNameRandomizer>();
            mockDice = new Mock<Dice>();
            mockCharacterDataSelector = new Mock<ICollectionDataSelector<CharacterDataSelection>>(MockBehavior.Strict);
            characterData = [];
            mockCreatureDataSelector = new Mock<ICollectionDataSelector<CreatureDataSelection>>(MockBehavior.Strict);
            mockSetBaseRaceRandomizer = new Mock<ISetBaseRaceRandomizer>();
            mockJustInTimeFactory = new Mock<JustInTimeFactory>();

            encounterCharacterGenerator = new EncounterCharacterGenerator(
                mockCollectionSelector.Object,
                mockDice.Object,
                mockCharacterDataSelector.Object,
                mockJustInTimeFactory.Object,
                mockCharacterGenerator.Object,
                mockCreatureDataSelector.Object);

            creatures = [new EncounterCreature()];
            creatures[0].Quantity = 10;
            creatures[0].Creature.Key = "creature";
            creatures[0].Creature.Description = "description";

            mockSetMetaraceRandomizer.SetupAllProperties();
            mockSetBaseRaceRandomizer.SetupAllProperties();
            mockSetClassNameRandomizer.SetupAllProperties();
            mockSetLevelRandomizer.SetupAllProperties();

            mockDice.Setup(d => d.Roll(It.IsAny<string>())).Returns((string s) => ParseRoll(s));

            mockCollectionSelector.Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>())).Returns((IEnumerable<string> c) => c.Last());

            SetUpCreatureData(creatures[0].Creature.Key, true);

            mockJustInTimeFactory.Setup(f => f.Build<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Default)).Returns(mockAnyAlignmentRandomizer.Object);
            mockJustInTimeFactory.Setup(f => f.Build<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.Default)).Returns(mockAnyPlayerClassNameRandomizer.Object);
            mockJustInTimeFactory.Setup(f => f.Build<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.AnyNPC)).Returns(mockAnyNPCClassNameRandomizer.Object);
            mockJustInTimeFactory.Setup(f => f.Build<ISetClassNameRandomizer>()).Returns(mockSetClassNameRandomizer.Object);
            mockJustInTimeFactory.Setup(f => f.Build<ISetLevelRandomizer>()).Returns(mockSetLevelRandomizer.Object);
            mockJustInTimeFactory.Setup(f => f.Build<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.Default)).Returns(mockAnyBaseRaceRandomizer.Object);
            mockJustInTimeFactory.Setup(f => f.Build<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.Default)).Returns(mockAnyMetaraceRandomizer.Object);
            mockJustInTimeFactory.Setup(f => f.Build<ISetBaseRaceRandomizer>()).Returns(mockSetBaseRaceRandomizer.Object);
            mockJustInTimeFactory.Setup(f => f.Build<ISetMetaraceRandomizer>()).Returns(mockSetMetaraceRandomizer.Object);
            mockJustInTimeFactory.Setup(f => f.Build<IAbilitiesRandomizer>(AbilitiesRandomizerTypeConstants.Default)).Returns(mockRawAbilitiesRandomizer.Object);
        }

        private void SetUpCreatureData(string creature, bool isCharacter)
        {
            mockCreatureDataSelector
                .Setup(s => s.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, creature))
                .Returns(new CreatureDataSelection { Name = creature, IsCharacter = isCharacter });

            if (!isCharacter)
                return;

            characterData[creature] = new CharacterDataSelection { Level = "1337" };
            mockCharacterDataSelector
                .Setup(s => s.SelectOneFrom(Config.Name, TableNameConstants.CharacterData, creature))
                .Returns(characterData[creature]);
        }

        private static PartialRoll ParseRoll(string roll)
        {
            var mockPartialRoll = new Mock<PartialRoll>();

            if (int.TryParse(roll, out int value))
            {
                mockPartialRoll.Setup(r => r.AsSum<int>()).Returns(value);
                return mockPartialRoll.Object;
            }

            throw new ArgumentException("This roll was not set up to be parsed: " + roll);
        }

        [Test]
        public void GenerateCharacters()
        {
            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    mockAnyPlayerClassNameRandomizer.Object,
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);

            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
        }

        private static Character BuildCharacter(int level, string className = "random class name", string metarace = "random metarace", string baseRace = "random base race")
        {
            var character = new Character
            {
                InterestingTrait = Guid.NewGuid().ToString()
            };
            character.Class.Name = className;
            character.Class.Level = level;
            character.Race.Metarace = metarace;
            character.Race.BaseRace = baseRace;

            return character;
        }

        [Test]
        public void DoNotGenerateNonCharacters()
        {
            SetUpCreatureData(creatures[0].Creature.Key, false);
            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Empty);
        }

        [Test]
        public void GenerateCharactersWithVariableLevels()
        {
            characterData[creatures[0].Creature.Key].Level = "13d37";
            mockDice.Setup(d => d.Roll("13d37")).Returns(ParseRoll("1337"));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    mockAnyPlayerClassNameRandomizer.Object,
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Is.All.EqualTo(1337));
        }

        [Test]
        public void VariableLevelsAreUniquePerCharacter()
        {
            characterData[creatures[0].Creature.Key].Level = "13d37";
            creatures[0].Quantity = 2;

            mockDice.SetupSequence(d => d.Roll("13d37")).Returns(ParseRoll("1337")).Returns(ParseRoll("1234"));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    mockAnyPlayerClassNameRandomizer.Object,
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    mockAnyPlayerClassNameRandomizer.Object,
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1234),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1234));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(2));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Contains.Item(1337));
            Assert.That(characters.Select(c => c.Class.Level), Contains.Item(1234));
        }

        [Test]
        public void GenerateWithSetBaseRace()
        {
            characterData[creatures[0].Creature.Key].BaseRace = "base race";

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    mockAnyPlayerClassNameRandomizer.Object,
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    It.Is<ISetBaseRaceRandomizer>(r => r.SetBaseRace == "base race"),
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337, baseRace: "base race"));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Is.All.EqualTo(1337));
            Assert.That(characters.Select(c => c.Race.BaseRace), Is.All.EqualTo("base race"));
        }

        [Test]
        public void GenerateWithSetMetarace()
        {
            characterData[creatures[0].Creature.Key].Metarace = "metarace";

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    mockAnyPlayerClassNameRandomizer.Object,
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    It.Is<ISetMetaraceRandomizer>(r => r.SetMetarace == "metarace"),
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337, metarace: "metarace"));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Is.All.EqualTo(1337));
            Assert.That(characters.Select(c => c.Race.Metarace), Is.All.EqualTo("metarace"));
        }

        [Test]
        public void GenerateWithSetClassName()
        {
            characterData[creatures[0].Creature.Key].Classes = ["class name"];

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337, "class name"));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Is.All.EqualTo(1337));
            Assert.That(characters.Select(c => c.Class.Name), Is.All.EqualTo("class name"));
        }

        [Test]
        public void GenerateWithSetClassNames()
        {
            characterData[creatures[0].Creature.Key].Classes = ["class name", "other class name"];

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "other class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337, "other class name"));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Is.All.EqualTo(1337));
            Assert.That(characters.Select(c => c.Class.Name), Is.All.EqualTo("other class name"));
        }

        [Test]
        public void GenerateWithRandomSetClassNames()
        {
            characterData[creatures[0].Creature.Key].Classes = ["class name", "other class name"];

            var index = 0;
            mockCollectionSelector.Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>())).Returns((IEnumerable<string> c) => c.ElementAt(index++ % c.Count()));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337, "class name"));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "other class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337, "other class name"));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Is.All.EqualTo(1337));
            Assert.That(characters.Select(c => c.Class.Name), Contains.Item("class name"));
            Assert.That(characters.Select(c => c.Class.Name), Contains.Item("other class name"));
        }

        [Test]
        public void GenerateSetToAnyNPC()
        {
            characterData[creatures[0].Creature.Key].Classes = [ClassNameRandomizerTypeConstants.AnyNPC];

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    mockAnyNPCClassNameRandomizer.Object,
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Is.All.EqualTo(1337));
        }

        [Test]
        public void GenerateWithEverything()
        {
            characterData[creatures[0].Creature.Key].Classes = ["class name", "other class name"];
            characterData[creatures[0].Creature.Key].Level = "13d37";
            characterData[creatures[0].Creature.Key].BaseRace = "base race";
            characterData[creatures[0].Creature.Key].Metarace = "metarace";

            var roll = 0;
            mockDice.Setup(d => d.Roll("13d37")).Returns(() => ParseRoll($"{roll++ % 2 + 1}"));

            var index = 0;
            mockCollectionSelector.Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>())).Returns((IEnumerable<string> c) => c.ElementAt(index++ % c.Count()));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1),
                    It.Is<ISetBaseRaceRandomizer>(r => r.SetBaseRace == "base race"),
                    It.Is<ISetMetaraceRandomizer>(r => r.SetMetarace == "metarace"),
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1, "class name", "metarace", "base race"));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "other class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 2),
                    It.Is<ISetBaseRaceRandomizer>(r => r.SetBaseRace == "base race"),
                    It.Is<ISetMetaraceRandomizer>(r => r.SetMetarace == "metarace"),
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(2, "other class name", "metarace", "base race"));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 2),
                    It.Is<ISetBaseRaceRandomizer>(r => r.SetBaseRace == "base race"),
                    It.Is<ISetMetaraceRandomizer>(r => r.SetMetarace == "metarace"),
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(2, "class name", "metarace", "base race"));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "other class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1),
                    It.Is<ISetBaseRaceRandomizer>(r => r.SetBaseRace == "base race"),
                    It.Is<ISetMetaraceRandomizer>(r => r.SetMetarace == "metarace"),
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1, "other class name", "metarace", "base race"));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Contains.Item(1));
            Assert.That(characters.Select(c => c.Class.Level), Contains.Item(2));
            Assert.That(characters.Select(c => c.Class.Name), Contains.Item("class name"));
            Assert.That(characters.Select(c => c.Class.Name), Contains.Item("other class name"));
            Assert.That(characters.Select(c => c.Race.Metarace), Is.All.EqualTo("metarace"));
            Assert.That(characters.Select(c => c.Race.BaseRace), Is.All.EqualTo("base race"));
        }

        [Test]
        public void GenerateWithNothingAfterEverything()
        {
            characterData[creatures[0].Creature.Key].Classes = ["class name", "other class name"];
            characterData[creatures[0].Creature.Key].Level = "13d37";
            characterData[creatures[0].Creature.Key].BaseRace = "base race";
            characterData[creatures[0].Creature.Key].Metarace = "metarace";

            var roll = 0;
            mockDice.Setup(d => d.Roll("13d37")).Returns(() => ParseRoll($"{roll++ % 2 + 1}"));

            var index = 0;
            mockCollectionSelector.Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>())).Returns((IEnumerable<string> c) => c.ElementAt(index++ % c.Count()));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1),
                    It.Is<ISetBaseRaceRandomizer>(r => r.SetBaseRace == "base race"),
                    It.Is<ISetMetaraceRandomizer>(r => r.SetMetarace == "metarace"),
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1, "class name", "metarace", "base race"));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "other class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 2),
                    It.Is<ISetBaseRaceRandomizer>(r => r.SetBaseRace == "base race"),
                    It.Is<ISetMetaraceRandomizer>(r => r.SetMetarace == "metarace"),
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(2, "other class name", "metarace", "base race"));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 2),
                    It.Is<ISetBaseRaceRandomizer>(r => r.SetBaseRace == "base race"),
                    It.Is<ISetMetaraceRandomizer>(r => r.SetMetarace == "metarace"),
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(2, "class name", "metarace", "base race"));

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.Is<ISetClassNameRandomizer>(r => r.SetClassName == "other class name"),
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1),
                    It.Is<ISetBaseRaceRandomizer>(r => r.SetBaseRace == "base race"),
                    It.Is<ISetMetaraceRandomizer>(r => r.SetMetarace == "metarace"),
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1, "other class name", "metarace", "base race"));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Contains.Item(1));
            Assert.That(characters.Select(c => c.Class.Level), Contains.Item(2));
            Assert.That(characters.Select(c => c.Class.Name), Contains.Item("class name"));
            Assert.That(characters.Select(c => c.Class.Name), Contains.Item("other class name"));
            Assert.That(characters.Select(c => c.Race.Metarace), Is.All.EqualTo("metarace"));
            Assert.That(characters.Select(c => c.Race.BaseRace), Is.All.EqualTo("base race"));

            characterData[creatures[0].Creature.Key].Classes = [];
            characterData[creatures[0].Creature.Key].Level = "1337";
            characterData[creatures[0].Creature.Key].BaseRace = string.Empty;
            characterData[creatures[0].Creature.Key].Metarace = string.Empty;

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    mockAnyPlayerClassNameRandomizer.Object,
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337));

            characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
            Assert.That(characters.Select(c => c.Class.Level), Is.All.EqualTo(1337));
            Assert.That(characters.Select(c => c.Class.Name), Is.All.EqualTo("random class name"));
            Assert.That(characters.Select(c => c.Race.Metarace), Is.All.EqualTo("random metarace"));
            Assert.That(characters.Select(c => c.Race.BaseRace), Is.All.EqualTo("random base race"));
        }

        [Test]
        public void GenerateCharactersFromSubtype()
        {
            creatures[0].Creature.Key = "other creature";
            creatures[0].Creature.SubCreature = new Creature
            {
                Key = "creature"
            };

            SetUpCreatureData("other creature", false);

            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    mockAnyPlayerClassNameRandomizer.Object,
                    It.Is<ISetLevelRandomizer>(r => r.SetLevel == 1337),
                    mockAnyBaseRaceRandomizer.Object,
                    mockAnyMetaraceRandomizer.Object,
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(1337));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(10));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);
        }

        [Test]
        public void GenerateMultipleTypesOfCharacters()
        {
            creatures.Add(new EncounterCreature());
            creatures.Add(new EncounterCreature());
            creatures.Add(new EncounterCreature());
            creatures.Add(new EncounterCreature());
            creatures.Add(new EncounterCreature());
            creatures.Add(new EncounterCreature());
            creatures.Add(new EncounterCreature());

            creatures[1].Creature.Key = "any npc creature";
            creatures[1].Quantity = 12;
            creatures[2].Creature.Key = "set class creature";
            creatures[2].Quantity = 9;
            creatures[3].Creature.Key = "set base race creature";
            creatures[3].Quantity = 11;
            creatures[4].Creature.Key = "set metarace creature";
            creatures[4].Quantity = 10;
            creatures[5].Creature.Key = "random class creature";
            creatures[5].Quantity = 7;
            creatures[6].Creature.Key = "random level creature";
            creatures[6].Quantity = 8;
            creatures[7].Creature.Key = "not a character";
            creatures[7].Quantity = 13;

            SetUpCreatureData(creatures[1].Creature.Key, true);
            characterData[creatures[1].Creature.Key].Level = "1337";
            characterData[creatures[1].Creature.Key].Classes = [ClassNameRandomizerTypeConstants.AnyNPC];

            SetUpCreatureData(creatures[2].Creature.Key, true);
            characterData[creatures[2].Creature.Key].Level = "1337";
            characterData[creatures[2].Creature.Key].Classes = ["class name"];

            SetUpCreatureData(creatures[3].Creature.Key, true);
            characterData[creatures[3].Creature.Key].Level = "1337";
            characterData[creatures[3].Creature.Key].BaseRace = "base race";

            SetUpCreatureData(creatures[4].Creature.Key, true);
            characterData[creatures[4].Creature.Key].Level = "1337";
            characterData[creatures[4].Creature.Key].Metarace = "metarace";

            SetUpCreatureData(creatures[5].Creature.Key, true);
            characterData[creatures[5].Creature.Key].Level = "1337";
            characterData[creatures[5].Creature.Key].Classes = ["class name", "other class name"];

            SetUpCreatureData(creatures[6].Creature.Key, true);
            characterData[creatures[6].Creature.Key].Level = "13d37";

            SetUpCreatureData(creatures[7].Creature.Key, false);

            var roll = 0;
            mockDice.Setup(d => d.Roll("13d37")).Returns(() => ParseRoll($"{roll++ % 2 + 1}"));

            var index = 0;
            mockCollectionSelector.Setup(s => s.SelectRandomFrom(It.IsAny<IEnumerable<string>>())).Returns((IEnumerable<string> c) => c.ElementAt(index++ % c.Count()));

            var level = 1;
            mockCharacterGenerator
                .Setup(g => g.GenerateWith(
                    mockAnyAlignmentRandomizer.Object,
                    It.IsAny<IClassNameRandomizer>(),
                    mockSetLevelRandomizer.Object,
                    It.IsAny<RaceRandomizer>(),
                    It.IsAny<RaceRandomizer>(),
                    mockRawAbilitiesRandomizer.Object))
                .Returns(() => BuildCharacter(level++));

            var characters = encounterCharacterGenerator.GenerateFrom(creatures);
            Assert.That(characters, Is.Not.Null);
            Assert.That(characters, Is.All.Not.Null);
            Assert.That(characters.Count, Is.EqualTo(67));
            Assert.That(characters, Is.Unique);
            Assert.That(characters.Select(c => c.InterestingTrait), Is.Unique);

            var levels = Enumerable.Range(1, 67);
            Assert.That(characters.Select(c => c.Class.Level), Is.EquivalentTo(levels));
        }

        [Test]
        public void NotSpecifyingLevelForCharacterThrowsException()
        {
            characterData[creatures[0].Creature.Key].Level = string.Empty;
            Assert.That(() => encounterCharacterGenerator.GenerateFrom(creatures), Throws.InstanceOf<ArgumentException>().With.Message.EqualTo("Character level was not provided for the character creature"));
        }
    }
}
