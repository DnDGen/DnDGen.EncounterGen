using DnDGen.EncounterGen.Models;
using DnDGen.RollGen;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration
{
    public class EncounterAsserter(Dice dice)
    {
        public void AssertEncounter(Encounter encounter)
        {
            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty, encounter.Description);
            Assert.That(encounter.Creatures, Is.All.Not.Null, encounter.Description);
            Assert.That(encounter.Characters, Is.Not.Null, encounter.Description);
            Assert.That(encounter.Characters, Is.All.Not.Null, encounter.Description);

            foreach (var creature in encounter.Creatures)
            {
                AssertEncounterCreature(creature);
            }

            Assert.That(encounter.Treasures, Is.Not.Null, encounter.Description);
            Assert.That(encounter.Treasures, Is.All.Not.Null, encounter.Description);
            Assert.That(encounter.Treasures.Select(t => t.IsAny), Is.All.True, encounter.Description);

            //INFO: Creatures named Character always become characters; others (such as a Ghost) may too, but the public model cannot tell
            var totalCreatures = encounter.Creatures.Sum(c => c.Quantity);
            var totalNamedCharacters = encounter.Creatures
                .Where(c => c.Name == EncounterCreatureConstants.Character)
                .Sum(c => c.Quantity);
            Assert.That(encounter.Characters.Count, Is.InRange(totalNamedCharacters, totalCreatures), encounter.Description);
            Assert.That(encounter.Treasures.Count, Is.LessThanOrEqualTo(encounter.Creatures.Count()), encounter.Description);

            Assert.That(encounter.TargetEncounterLevel, Is.Positive, encounter.Description);
            Assert.That(encounter.AverageEncounterLevel, Is.Positive, encounter.Description);
            Assert.That(encounter.ActualEncounterLevel, Is.Positive, encounter.Description);

            Assert.That(encounter.AverageDifficulty, Is.Not.Empty, encounter.Description);
            Assert.That(encounter.ActualDifficulty, Is.Not.Empty, encounter.Description);
        }

        public void AssertEncounterCreature(EncounterCreature creature)
        {
            Assert.That(creature.Name, Is.Not.Empty);
            Assert.That(creature.Description, Is.Not.Null, creature.Name);
            Assert.That(creature.Quantity, Is.Positive, creature.Name);
            Assert.That(creature.ChallengeRating, Is.Not.Empty, creature.Name);

            Assert.That(dice.ContainsRoll(creature.Name), Is.False, creature.Name);
            Assert.That(dice.ContainsRoll(creature.Description), Is.False, creature.Name);
        }
    }
}
