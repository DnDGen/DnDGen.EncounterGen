using DnDGen.CharacterGen.Characters;
using DnDGen.EncounterGen.Models;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Selectors
{
    internal interface IEncounterLevelSelector
    {
        int Select(IEnumerable<EncounterCreaturePrototype> creatures, IEnumerable<Character> characters);
    }
}
