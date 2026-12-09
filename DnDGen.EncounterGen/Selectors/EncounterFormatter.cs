using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Selectors
{
    internal class EncounterFormatter : IEncounterFormatter
    {
        public Dictionary<string, string> SelectCreaturesAndAmountsFrom(IEnumerable<string> encounterCreatureData)
        {
            return encounterCreatureData.Select(ca => ca.Split('/')).ToDictionary(ca => ca[0], ca => ca[1]);
        }
    }
}
