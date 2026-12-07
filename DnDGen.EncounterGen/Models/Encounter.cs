using DnDGen.CharacterGen.Characters;
using DnDGen.TreasureGen;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Models
{
    public class Encounter
    {
        public string Description { get; set; }
        public IEnumerable<EncounterCreature> Creatures { get; set; }
        public IEnumerable<Character> Characters { get; set; }
        public IEnumerable<Treasure> Treasures { get; set; }
        public int TargetEncounterLevel { get; set; }
        public int AverageEncounterLevel { get; set; }
        public int ActualEncounterLevel { get; set; }

        public string AverageDifficulty => GetDifficulty(AverageEncounterLevel);
        public string ActualDifficulty => GetDifficulty(ActualEncounterLevel);

        public Encounter()
        {
            Creatures = [];
            Characters = [];
            Treasures = [];
        }

        private string GetDifficulty(int encounterLevel)
        {
            var difference = encounterLevel - TargetEncounterLevel;

            if (difference < -4)
                return DifficultyConstants.VeryEasy;

            if (difference < 0)
                return DifficultyConstants.Easy;

            if (difference == 0)
                return DifficultyConstants.Challenging;

            if (difference < 5)
                return DifficultyConstants.VeryDifficult;

            return DifficultyConstants.Overpowering;
        }
    }
}
