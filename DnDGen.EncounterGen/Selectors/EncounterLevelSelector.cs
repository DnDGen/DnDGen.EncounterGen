using DnDGen.CharacterGen.Characters;
using DnDGen.EncounterGen.Generators;
using System;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Selectors
{
    internal class EncounterLevelSelector : IEncounterLevelSelector
    {
        private const double EncounterLevelCoefficient = 2.885;

        private readonly IChallengeRatingSelector challengeRatingSelector;

        public EncounterLevelSelector(IChallengeRatingSelector challengeRatingSelector)
        {
            this.challengeRatingSelector = challengeRatingSelector;
        }

        //INFO: Characters count by their generated challenge ratings, not their creatures'
        public int Select(IEnumerable<RolledCreature> creatures, IEnumerable<Character> characters)
        {
            var challengeRatingsAndAmounts = new Dictionary<string, double>();

            foreach (var creature in creatures)
            {
                if (IsCharacter(creature))
                    continue;

                var challengeRating = creature.Creature.ChallengeRating;

                if (!challengeRatingsAndAmounts.ContainsKey(challengeRating))
                    challengeRatingsAndAmounts[challengeRating] = 0;

                challengeRatingsAndAmounts[challengeRating] += Math.Max(creature.Quantity, 0);
            }

            foreach (var character in characters)
            {
                var characterChallengeRating = challengeRatingSelector.Select(character.ChallengeRating);

                if (!challengeRatingsAndAmounts.ContainsKey(characterChallengeRating))
                    challengeRatingsAndAmounts[characterChallengeRating] = 0;

                challengeRatingsAndAmounts[characterChallengeRating]++;
            }

            return ComputeEncounterLevel(challengeRatingsAndAmounts);
        }

        private int ComputeEncounterLevel(Dictionary<string, double> challengeRatingsAndAmounts)
        {
            var amountInOnes = 0.0;

            foreach (var challengeRatingAndAmount in challengeRatingsAndAmounts)
            {
                var challengeRating = challengeRatingAndAmount.Key;
                var amount = challengeRatingAndAmount.Value;

                amountInOnes += ComputeAmountOfOnes(challengeRating, amount);
            }

            return ComputeEncounterLevelForChallengeRatingOne(amountInOnes);
        }

        private double ComputeAmountOfOnes(string challengeRating, double amount)
        {
            var challengeRatingInOnes = challengeRatingSelector.Select(challengeRating);

            if (challengeRatingInOnes > 1)
            {
                var exponent = challengeRatingInOnes / EncounterLevelCoefficient;
                challengeRatingInOnes = Math.Pow(Math.E, exponent);
            }

            return amount * challengeRatingInOnes;
        }

        private int ComputeEncounterLevelForChallengeRatingOne(double amountInOnes)
        {
            var encounterLevel = 0.0;

            if (amountInOnes <= 1)
                encounterLevel = 1;
            else if (amountInOnes <= Math.E)
                encounterLevel = Math.Round(amountInOnes, MidpointRounding.AwayFromZero);
            else
                encounterLevel = EncounterLevelCoefficient * Math.Log(amountInOnes);

            return Convert.ToInt32(encounterLevel);
        }

        private static bool IsCharacter(RolledCreature creature)
        {
            if (creature.Creature.IsCharacter)
                return true;

            return creature.SubCreature?.IsCharacter == true;
        }
    }
}
