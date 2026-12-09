using DnDGen.CharacterGen.Characters;
using DnDGen.EncounterGen.Models;
using System;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Selectors
{
    internal class EncounterLevelSelector(IChallengeRatingSelector challengeRatingSelector) : IEncounterLevelSelector
    {
        private const double EncounterLevelCoefficient = 2.885;

        //INFO: Characters count by their generated challenge ratings, not their creatures'
        public int Select(IEnumerable<EncounterCreaturePrototype> creatures, IEnumerable<Character> characters)
        {
            var challengeRatingsAndAmounts = new Dictionary<double, double>();

            foreach (var creature in creatures)
            {
                if (creature.IsCharacter)
                    continue;

                var challengeRating = challengeRatingSelector.Select(creature.ChallengeRating);

                if (!challengeRatingsAndAmounts.ContainsKey(challengeRating))
                    challengeRatingsAndAmounts[challengeRating] = 0;

                challengeRatingsAndAmounts[challengeRating] += Math.Max(creature.Quantity, 0);
            }

            foreach (var character in characters)
            {
                var characterChallengeRating = character.ChallengeRating;

                if (!challengeRatingsAndAmounts.ContainsKey(characterChallengeRating))
                    challengeRatingsAndAmounts[characterChallengeRating] = 0;

                challengeRatingsAndAmounts[characterChallengeRating]++;
            }

            return ComputeEncounterLevel(challengeRatingsAndAmounts);
        }

        private static int ComputeEncounterLevel(Dictionary<double, double> challengeRatingsAndAmounts)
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

        private static double ComputeAmountOfOnes(double challengeRating, double amount)
        {
            var challengeRatingInOnes = challengeRating;

            if (challengeRatingInOnes > 1)
            {
                var exponent = challengeRatingInOnes / EncounterLevelCoefficient;
                challengeRatingInOnes = Math.Pow(Math.E, exponent);
            }

            return amount * challengeRatingInOnes;
        }

        private static int ComputeEncounterLevelForChallengeRatingOne(double amountInOnes)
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
    }
}
