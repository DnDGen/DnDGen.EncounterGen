using DnDGen.EncounterGen.Generators;

namespace DnDGen.EncounterGen.Selectors.Collections
{
    internal interface IEncounterCollectionSelector
    {
        string SelectRandomEncounterFrom(EncounterSpecifications encounterSpecifications);
        bool EncounterExists(EncounterSpecifications encounterSpecifications);
    }
}
