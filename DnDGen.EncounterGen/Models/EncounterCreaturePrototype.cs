namespace DnDGen.EncounterGen.Models
{
    /// <summary>
    /// A creature as generation sees it: a group creature has already become its member, with the group in its description.
    /// EncounterGenerator maps it to the public EncounterCreature last.
    /// </summary>
    internal class EncounterCreaturePrototype
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ChallengeRating { get; set; }
        public bool IsCharacter { get; set; }
        public double CoinRate { get; set; }
        public double GoodsRate { get; set; }
        public double ItemsRate { get; set; }
        public int Quantity { get; set; }

        public EncounterCreaturePrototype()
        {
            Key = string.Empty;
            Name = string.Empty;
            Description = string.Empty;
            ChallengeRating = string.Empty;
        }
    }
}
