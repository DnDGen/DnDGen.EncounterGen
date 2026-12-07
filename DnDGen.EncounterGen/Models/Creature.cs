namespace DnDGen.EncounterGen.Models
{
    public class Creature
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Creature SubCreature { get; set; }

        /// <summary>
        /// The creature's key in EncounterGen's tables; Name and Description are for display.
        /// </summary>
        internal string Key { get; set; }

        public Creature()
        {
            Name = string.Empty;
            Description = string.Empty;
            Key = string.Empty;
        }

        public static bool AreEqual(Creature source, Creature target)
        {
            if (source == null && target == null)
                return true;

            if (source == null ^ target == null)
                return false;

            var areEqual = source.Key == target.Key;
            areEqual &= source.Name == target.Name;
            areEqual &= source.Description == target.Description;
            areEqual &= AreEqual(source.SubCreature, target.SubCreature);

            return areEqual;
        }
    }
}
