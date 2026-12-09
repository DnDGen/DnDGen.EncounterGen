using DnDGen.EncounterGen.Models;

namespace DnDGen.EncounterGen.Generators
{
    public interface IEncounterGenerator
    {
        Encounter Generate(EncounterSpecifications encounterSpecifications);
    }
}
