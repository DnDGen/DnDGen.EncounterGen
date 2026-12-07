using DnDGen.EncounterGen.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Selectors
{
    internal class ChallengeRatingSelector : IChallengeRatingSelector
    {
        private readonly Dictionary<string, double> fractionalChallengeRatings;

        public ChallengeRatingSelector()
        {
            fractionalChallengeRatings = new Dictionary<string, double>
            {
                [ChallengeRatingConstants.OneEighth] = 1 / 8d,
                [ChallengeRatingConstants.OneFourth] = 1 / 4d,
                [ChallengeRatingConstants.OneHalf] = 1 / 2d,
                [ChallengeRatingConstants.OneSixth] = 1 / 6d,
                [ChallengeRatingConstants.OneTenth] = 1 / 10d,
                [ChallengeRatingConstants.OneThird] = 1 / 3d
            };
        }

        public string Select(double numericChallengeRating)
        {
            if (fractionalChallengeRatings.Any(kvp => kvp.Value == numericChallengeRating))
                return fractionalChallengeRatings.First(kvp => kvp.Value == numericChallengeRating).Key;

            return Convert.ToInt32(numericChallengeRating).ToString();
        }

        public double Select(string challengeRating)
        {
            if (fractionalChallengeRatings.ContainsKey(challengeRating))
                return fractionalChallengeRatings[challengeRating];

            return Convert.ToDouble(challengeRating);
        }
    }
}
