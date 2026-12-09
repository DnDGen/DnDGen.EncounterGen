using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Creatures.CreatureGroups
{
    [TestFixture]
    public abstract class CreatureGroupsTableTests : CollectionTests
    {
        protected override string tableName => TableNameConstants.CreatureGroups;

        protected void AssertCreatureGroupEntriesAreComplete()
        {
            var entries = new[]
            {
                string.Empty,
                EncounterCreatureConstants.Character,
                DominatedCreatureGroup,
                EncounterCreatureConstants.Mephit,
                EncounterCreatureConstants.Types.Aberration,
                EncounterCreatureConstants.Types.Animal,
                EncounterCreatureConstants.Types.Construct,
                EncounterCreatureConstants.Types.Dragon,
                EncounterCreatureConstants.Types.Elemental,
                EncounterCreatureConstants.Types.Fey,
                EncounterCreatureConstants.Types.Giant,
                EncounterCreatureConstants.Types.Humanoid,
                EncounterCreatureConstants.Types.MagicalBeast,
                EncounterCreatureConstants.Types.MonstrousHumanoid,
                EncounterCreatureConstants.Types.Ooze,
                EncounterCreatureConstants.Types.Outsider,
                EncounterCreatureConstants.Types.Plant,
                EncounterCreatureConstants.Types.Undead,
                EncounterCreatureConstants.Types.Vermin,
                GroupConstants.RequiresSubcreature,
                GroupConstants.UseSubcreatureForTreasure,
            };

            AssertNamesAreComplete(entries);
        }
        protected IEnumerable<string> GetAllCreatures() => table.Values.SelectMany(c => c).Distinct();
    }
}
