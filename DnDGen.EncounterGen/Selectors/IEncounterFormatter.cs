using System.Collections.Generic;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DnDGen.EncounterGen.Tests.Unit")]
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
[assembly: InternalsVisibleTo("DnDGen.EncounterGen.Tests.Integration")]
[assembly: InternalsVisibleTo("DnDGen.EncounterGen.Tests.Integration.IoC")]
[assembly: InternalsVisibleTo("DnDGen.EncounterGen.Tests.Integration.Tables")]
namespace DnDGen.EncounterGen.Selectors
{
    internal interface IEncounterFormatter
    {
        Dictionary<string, string> SelectCreaturesAndAmountsFrom(IEnumerable<string> encounterCreatureData);
    }
}
