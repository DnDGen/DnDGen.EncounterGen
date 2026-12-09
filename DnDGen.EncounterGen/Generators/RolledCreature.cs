using DnDGen.EncounterGen.Selectors.Selections;

namespace DnDGen.EncounterGen.Generators
{
    /// <summary>
    /// A creature as generation sees it: its data, the data of its sub-creature (a group's member) if it has one, and how many rolled.
    /// EncounterGenerator maps it to the public EncounterCreature last.
    /// </summary>
    internal class RolledCreature
    {
        public CreatureDataSelection Creature { get; set; }
        public CreatureDataSelection SubCreature { get; set; }
        public int Quantity { get; set; }

        public RolledCreature()
        {
            Creature = new CreatureDataSelection();
        }
    }
}
