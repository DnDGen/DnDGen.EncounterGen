using DnDGen.CharacterGen.Characters;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Generators
{
    internal interface IEncounterCharacterGenerator
    {
        IEnumerable<Character> GenerateFrom(IEnumerable<RolledCreature> creatures);
    }
}
