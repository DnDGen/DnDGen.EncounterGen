using System.Collections.Generic;

namespace DnDGen.EncounterGen.Generators
{
    internal interface ICreatureGenerator
    {
        IEnumerable<RolledCreature> GenerateFor(string encounter);
    }
}
