namespace DnDGen.EncounterGen.Models
{
    public class EncounterCreature
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public string ChallengeRating { get; set; }

        public EncounterCreature()
        {
            Name = string.Empty;
            Description = string.Empty;
            ChallengeRating = string.Empty;
        }
    }
}
