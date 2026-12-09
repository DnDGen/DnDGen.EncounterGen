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
                EncounterCreatureConstants.Mephit_CR3,
                EncounterCreatureConstants.DominatedCreature_CR1,
                EncounterCreatureConstants.DominatedCreature_CR2,
                EncounterCreatureConstants.DominatedCreature_CR3,
                EncounterCreatureConstants.DominatedCreature_CR4,
                EncounterCreatureConstants.DominatedCreature_CR5,
                EncounterCreatureConstants.DominatedCreature_CR6,
                EncounterCreatureConstants.DominatedCreature_CR7,
                EncounterCreatureConstants.DominatedCreature_CR8,
                EncounterCreatureConstants.DominatedCreature_CR9,
                EncounterCreatureConstants.DominatedCreature_CR10,
                EncounterCreatureConstants.DominatedCreature_CR11,
                EncounterCreatureConstants.DominatedCreature_CR12,
                EncounterCreatureConstants.DominatedCreature_CR13,
                EncounterCreatureConstants.DominatedCreature_CR14,
                EncounterCreatureConstants.DominatedCreature_CR15,
                EncounterCreatureConstants.DominatedCreature_CR16,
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
            };

            AssertNamesAreComplete(entries);
        }
    }
}
