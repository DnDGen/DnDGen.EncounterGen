using DnDGen.CharacterGen.Abilities.Randomizers;
using DnDGen.CharacterGen.Alignments.Randomizers;
using DnDGen.CharacterGen.CharacterClasses.Randomizers.ClassNames;
using DnDGen.CharacterGen.CharacterClasses.Randomizers.Levels;
using DnDGen.CharacterGen.Characters;
using DnDGen.CharacterGen.Races.Randomizers;
using DnDGen.CharacterGen.Races.Randomizers.BaseRaces;
using DnDGen.CharacterGen.Races.Randomizers.Metaraces;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.RollGen;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Generators
{
    internal class EncounterCharacterGenerator(
        ICollectionSelector collectionSelector,
        Dice dice,
        ICollectionDataSelector<CharacterDataSelection> characterDataSelector,
        JustInTimeFactory justInTimeFactory,
        ICharacterGenerator characterGenerator) : IEncounterCharacterGenerator
    {
        public IEnumerable<Character> GenerateFrom(IEnumerable<RolledCreature> creatures)
        {
            var characters = new List<Character>();

            foreach (var creature in creatures)
            {
                var characterKey = GetCharacterKey(creature);
                if (string.IsNullOrEmpty(characterKey))
                    continue;

                var characterQuantity = creature.Quantity;

                while (characterQuantity-- > 0)
                {
                    var character = GenerateCharacter(characterKey);
                    characters.Add(character);
                }
            }

            return characters;
        }

        private static string GetCharacterKey(RolledCreature creature)
        {
            if (creature.Creature.IsCharacter)
                return creature.Creature.Key;

            if (creature.SubCreature?.IsCharacter == true)
                return creature.SubCreature.Key;

            return string.Empty;
        }

        private Character GenerateCharacter(string characterKey)
        {
            var characterData = characterDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CharacterData, characterKey);

            var setLevel = GetCharacterLevel(characterKey, characterData.Level);
            var setClassName = string.Empty;

            if (characterData.Classes.Any())
                setClassName = collectionSelector.SelectRandomFrom(characterData.Classes);

            return GenerateCharacter(setLevel, characterData.BaseRace, characterData.Metarace, setClassName);
        }

        private Character GenerateCharacter(int setLevel, string setBaseRace = "", string setMetarace = "", string setClass = "")
        {
            var chosenClassNameRandomizer = justInTimeFactory.Build<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.Default);
            var chosenBaseRaceRandomizer = justInTimeFactory.Build<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.Default);
            var chosenMetaraceRandomizer = justInTimeFactory.Build<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.Default);

            if (setClass == ClassNameRandomizerTypeConstants.AnyNPC)
            {
                chosenClassNameRandomizer = justInTimeFactory.Build<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.AnyNPC);
            }
            else if (!string.IsNullOrEmpty(setClass))
            {
                var setClassNameRandomizer = justInTimeFactory.Build<ISetClassNameRandomizer>();
                setClassNameRandomizer.SetClassName = setClass;
                chosenClassNameRandomizer = setClassNameRandomizer;
            }

            if (!string.IsNullOrEmpty(setBaseRace))
            {
                var setBaseRaceRandomizer = justInTimeFactory.Build<ISetBaseRaceRandomizer>();
                setBaseRaceRandomizer.SetBaseRace = setBaseRace;
                chosenBaseRaceRandomizer = setBaseRaceRandomizer;
            }

            if (!string.IsNullOrEmpty(setMetarace))
            {
                var setMetaraceRandomizer = justInTimeFactory.Build<ISetMetaraceRandomizer>();
                setMetaraceRandomizer.SetMetarace = setMetarace;
                chosenMetaraceRandomizer = setMetaraceRandomizer;
            }

            var alignmentRandomizer = justInTimeFactory.Build<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Default);
            var abilitiesRandomizer = justInTimeFactory.Build<IAbilitiesRandomizer>(AbilitiesRandomizerTypeConstants.Default);
            var setLevelRandomizer = justInTimeFactory.Build<ISetLevelRandomizer>();

            setLevelRandomizer.SetLevel = setLevel;

            return characterGenerator.GenerateWith(
                alignmentRandomizer,
                chosenClassNameRandomizer,
                setLevelRandomizer,
                chosenBaseRaceRandomizer,
                chosenMetaraceRandomizer,
                abilitiesRandomizer);
        }

        private int GetCharacterLevel(string characterTemplate, string levelRoll)
        {
            if (string.IsNullOrEmpty(levelRoll))
                throw new ArgumentException($"Character level was not provided for the character {characterTemplate}");

            return dice.Roll(levelRoll).AsSum();
        }
    }
}
