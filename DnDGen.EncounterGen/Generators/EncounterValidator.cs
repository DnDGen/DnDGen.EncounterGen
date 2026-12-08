using DnDGen.EncounterGen.Selectors.Collections;
using System.Linq;

namespace DnDGen.EncounterGen.Generators
{
    internal class EncounterValidator(IEncounterCollectionSelector encounterCollectionSelector) : IEncounterValidator
    {
        public bool ValidEncounterExists(EncounterSpecifications encounterSpecifications)
        {
            if (!encounterSpecifications.IsValid())
                return false;

            var possibleEncounters = encounterCollectionSelector.SelectPossibleEncountersFrom(encounterSpecifications);

            return possibleEncounters.Any();
        }
    }
}
