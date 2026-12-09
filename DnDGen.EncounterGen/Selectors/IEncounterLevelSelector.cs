using DnDGen.CharacterGen.Characters;
using DnDGen.EncounterGen.Generators;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Selectors
{
    internal interface IEncounterLevelSelector
    {
        int Select(IEnumerable<RolledCreature> creatures, IEnumerable<Character> characters);
    }
}
