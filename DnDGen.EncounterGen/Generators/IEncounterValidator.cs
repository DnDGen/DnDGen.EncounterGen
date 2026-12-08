namespace DnDGen.EncounterGen.Generators
{
    /// <summary>
    /// Says whether EncounterGen can make an encounter for some specifications.
    /// </summary>
    public interface IEncounterValidator
    {
        bool ValidEncounterExists(EncounterSpecifications encounterSpecifications);
    }
}
