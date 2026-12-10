using DnDGen.EncounterGen.Models;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Generators
{
    internal interface ICreatureGenerator
    {
        IEnumerable<EncounterCreaturePrototype> GenerateFor(string encounter, IEnumerable<string> creatureTypes);
    }
}
