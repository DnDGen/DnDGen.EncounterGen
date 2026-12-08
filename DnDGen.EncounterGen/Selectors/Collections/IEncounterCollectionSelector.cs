using DnDGen.EncounterGen.Generators;
using System.Collections.Generic;

namespace DnDGen.EncounterGen.Selectors.Collections
{
    internal interface IEncounterCollectionSelector
    {
        string SelectRandomEncounterFrom(EncounterSpecifications encounterSpecifications);
        IEnumerable<string> SelectPossibleEncountersFrom(EncounterSpecifications encounterSpecifications);
    }
}
