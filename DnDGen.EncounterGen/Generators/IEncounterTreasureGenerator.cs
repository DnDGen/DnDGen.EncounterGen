using DnDGen.TreasureGen;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Generators
{
    internal interface IEncounterTreasureGenerator
    {
        IEnumerable<Treasure> GenerateFor(IEnumerable<RolledCreature> creatures, int level);
    }
}
