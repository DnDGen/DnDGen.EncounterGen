namespace DnDGen.EncounterGen.Selectors
{
    internal interface IChallengeRatingSelector
    {
        double Select(string challengeRating);
        string Select(double challengeRating);
    }
}
