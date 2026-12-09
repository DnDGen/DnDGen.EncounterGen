using DnDGen.TreasureGen.Items;

namespace DnDGen.EncounterGen.Selectors
{
    internal interface IItemSelector
    {
        Item SelectFrom(string source);
    }
}
