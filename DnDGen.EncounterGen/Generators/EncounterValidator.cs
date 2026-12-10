using DnDGen.EncounterGen.Selectors.Collections;

namespace DnDGen.EncounterGen.Generators
{
    internal class EncounterValidator(IEncounterCollectionSelector encounterCollectionSelector) : IEncounterValidator
    {
        public bool ValidEncounterExists(EncounterSpecifications encounterSpecifications)
        {
            if (!encounterSpecifications.IsValid())
                return false;

            return encounterCollectionSelector.EncounterExists(encounterSpecifications);
        }
    }
}
