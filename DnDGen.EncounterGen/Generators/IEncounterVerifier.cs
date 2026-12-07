namespace DnDGen.EncounterGen.Generators
{
    public interface IEncounterVerifier
    {
        bool ValidEncounterExists(EncounterSpecifications encounterSpecifications);
    }
}
