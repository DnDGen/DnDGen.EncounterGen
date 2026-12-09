using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Mappers.Collections;
using DnDGen.Infrastructure.Models;
using DnDGen.Infrastructure.Selectors.Collections;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables
{
    [TestFixture]
    public abstract class CollectionTests : TableTests
    {
        internal CollectionMapper collectionMapper;
        internal ICollectionSelector collectionSelector;
        internal ICollectionDataSelector<TypeAndAmountDataSelection> encounterCreatureSelector;

        protected Dictionary<string, IEnumerable<string>> table;

        //INFO: A group creature becomes its members, which carry the type, treasure, and character data
        protected static readonly string[] GroupCreatures =
        [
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
        ];

        [SetUp]
        public void CollectionSetup()
        {
            collectionMapper = GetNewInstanceOf<CollectionMapper>();
            collectionSelector = GetNewInstanceOf<ICollectionSelector>();
            encounterCreatureSelector = GetNewInstanceOf<ICollectionDataSelector<TypeAndAmountDataSelection>>();

            table = collectionMapper.Map(Config.Name, tableName);
        }

        public abstract void EntriesAreComplete();

        protected void AssertNamesAreComplete(IEnumerable<string> entries)
        {
            Assert.That(entries, Is.Unique);
            Assert.That(table.Keys, Is.Unique);
            AssertCollection(entries, table.Keys);
        }

        protected IEnumerable<string> GetEntries()
        {
            return table.Keys;
        }

        protected IEnumerable<string> GetCollection(string entry)
        {
            return table[entry];
        }

        protected IEnumerable<string> GetAllCreaturesFromEncounters(bool addExtra = true) => GetAllCreaturesFromEncounterGroup(GroupConstants.All, addExtra);

        protected IEnumerable<string> GetAllCreaturesFromEncounterGroup(string group, bool addExtra = true)
        {
            var encounters = collectionSelector.SelectFrom(Config.Name, TableNameConstants.EncounterGroups, group);
            var creaturesAndAmounts = encounterCreatureSelector.SelectAllFrom(Config.Name, TableNameConstants.EncounterCreatures);
            var allCreatures = creaturesAndAmounts
                .Where(kvp => encounters.Contains(kvp.Key))
                .SelectMany(kvp => kvp.Value)
                .Select(s => s.Type)
                .Distinct();

            if (group == GroupConstants.All && addExtra)
            {
                //INFO: These are creatues that do not explicitly appear in encounters, but we wish to include them anyway
                var extraCreatures = new[]
                {
                    EncounterCreatureConstants.DominatedCreature_CR1,
                    EncounterCreatureConstants.DominatedCreature_CR2,
                    EncounterCreatureConstants.DominatedCreature_CR3,
                    EncounterCreatureConstants.DominatedCreature_CR4,
                    EncounterCreatureConstants.DominatedCreature_CR5,
                    EncounterCreatureConstants.DominatedCreature_CR6,
                    EncounterCreatureConstants.Mephit_Air,
                    EncounterCreatureConstants.Mephit_Dust,
                    EncounterCreatureConstants.Mephit_Earth,
                    EncounterCreatureConstants.Mephit_Fire,
                    EncounterCreatureConstants.Mephit_Ice,
                    EncounterCreatureConstants.Mephit_Magma,
                    EncounterCreatureConstants.Mephit_Ooze,
                    EncounterCreatureConstants.Mephit_Salt,
                    EncounterCreatureConstants.Mephit_Steam,
                    EncounterCreatureConstants.Mephit_Water,
                };

                allCreatures = allCreatures.Union(extraCreatures);
            }

            return allCreatures;
        }

        protected static void AssertCollection(IEnumerable<string> expected, IEnumerable<string> actual)
        {
            if (expected.Count() >= 300)
            {
                //When there are a lot of expected items, it truncates the test message and won't let you see what is missing
                //Example tests that run into this are EncounterGroupTests: AllGroupHasAllEncounters and CharacterEncounterGroup
                Assert.That(expected.Except(actual), Is.Empty, $"Missing {expected.Except(actual).Count()} (Add to table)");
                Assert.That(actual.Except(expected), Is.Empty, $"Extra {actual.Except(expected).Count()} (Delete from table)");
            }

            Assert.That(actual, Is.EquivalentTo(expected));
        }

        protected static void AssertOrderedCollection(IEnumerable<string> expected, IEnumerable<string> actual)
        {
            Assert.That(actual, Is.EqualTo(expected));
        }

        protected static void AssertContainedCollection(IEnumerable<string> contained, IEnumerable<string> container)
        {
            Assert.That(contained, Is.SubsetOf(container));
        }

        public virtual void AssertDistinctCollection(IEnumerable<string> expected, IEnumerable<string> actual)
        {
            Assert.That(expected, Is.Unique, "Expected");
            Assert.That(actual, Is.Unique, "Actual");
            AssertCollection(expected, actual);
        }

        public virtual void AssertCollection(string entry, params string[] items)
        {
            Assert.That(table, Contains.Key(entry));
            AssertCollection(items, table[entry]);
        }

        public virtual void AssertDistinctCollection(string entry, params string[] items)
        {
            Assert.That(table, Contains.Key(entry));
            AssertDistinctCollection(items, table[entry]);
        }

        public virtual void AssertOrderedCollection(string entry, params string[] items)
        {
            Assert.That(table, Contains.Key(entry));
            AssertOrderedCollection(items, table[entry]);
        }
    }
}
