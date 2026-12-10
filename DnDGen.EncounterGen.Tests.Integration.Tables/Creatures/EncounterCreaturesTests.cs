using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Helpers;
using DnDGen.Infrastructure.Models;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.RollGen;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Creatures
{
    [TestFixture]
    public class EncounterCreaturesTests : CollectionTests
    {
        protected override string tableName => TableNameConstants.EncounterCreatures;

        private Dice dice;
        private IEncounterLevelSelector encounterLevelSelector;
        private IChallengeRatingSelector challengeRatingSelector;
        private ICollectionDataSelector<CreatureDataSelection> creatureDataSelector;
        private ICollectionDataSelector<CharacterDataSelection> characterDataSelector;

        private static IEnumerable<string> AllEncounters => EncounterConstants.GetAll();

        [SetUp]
        public void Setup()
        {
            dice = GetNewInstanceOf<Dice>();
            encounterLevelSelector = GetNewInstanceOf<IEncounterLevelSelector>();
            challengeRatingSelector = GetNewInstanceOf<IChallengeRatingSelector>();
            creatureDataSelector = GetNewInstanceOf<ICollectionDataSelector<CreatureDataSelection>>();
            characterDataSelector = GetNewInstanceOf<ICollectionDataSelector<CharacterDataSelection>>();
        }

        [Test]
        public override void EntriesAreComplete()
        {
            var allEncounters = EncounterConstants.GetAll();
            AssertNamesAreComplete(allEncounters);
        }

        [TestCase(EncounterConstants.Aasimar_Solitary, EncounterCreatureConstants.Aasimar_Warrior, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Aasimar_Pair, EncounterCreatureConstants.Aasimar_Warrior, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Aasimar_Team, EncounterCreatureConstants.Aasimar_Warrior, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Aboleth_Solitary, EncounterCreatureConstants.Aboleth, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Aboleth_Brood, EncounterCreatureConstants.Aboleth, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aboleth_SlaverBrood, EncounterCreatureConstants.Aboleth, AmountConstants.Range2To4,
            EncounterCreatureConstants.Skum, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Aboleth_Mage_Solitary, EncounterCreatureConstants.Aboleth_Mage, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Achaierai_Solitary, EncounterCreatureConstants.Achaierai, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Achaierai_Flock, EncounterCreatureConstants.Achaierai, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Adept_Doctor_Level1_Solitary, EncounterCreatureConstants.Adept_Doctor_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level2_Solitary, EncounterCreatureConstants.Adept_Doctor_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level3_Solitary, EncounterCreatureConstants.Adept_Doctor_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level4_Solitary, EncounterCreatureConstants.Adept_Doctor_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level5_Solitary, EncounterCreatureConstants.Adept_Doctor_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level6_Solitary, EncounterCreatureConstants.Adept_Doctor_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level7_Solitary, EncounterCreatureConstants.Adept_Doctor_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level8_Solitary, EncounterCreatureConstants.Adept_Doctor_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level9_Solitary, EncounterCreatureConstants.Adept_Doctor_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level10_Solitary, EncounterCreatureConstants.Adept_Doctor_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level11_Solitary, EncounterCreatureConstants.Adept_Doctor_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level12_Solitary, EncounterCreatureConstants.Adept_Doctor_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level13_Solitary, EncounterCreatureConstants.Adept_Doctor_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level14_Solitary, EncounterCreatureConstants.Adept_Doctor_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level15_Solitary, EncounterCreatureConstants.Adept_Doctor_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level16_Solitary, EncounterCreatureConstants.Adept_Doctor_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level17_Solitary, EncounterCreatureConstants.Adept_Doctor_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level18_Solitary, EncounterCreatureConstants.Adept_Doctor_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level19_Solitary, EncounterCreatureConstants.Adept_Doctor_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Doctor_Level20_Solitary, EncounterCreatureConstants.Adept_Doctor_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level1_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level2_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level3_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level4_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level5_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level6_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level7_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level8_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level9_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level10_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level11_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level12_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level13_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level14_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level15_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level16_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level17_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level18_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level19_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Fortuneteller_Level20_Solitary, EncounterCreatureConstants.Adept_Fortuneteller_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Adept_Missionary_Level1_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level1, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level2_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level2, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level3_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level3, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level4_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level4, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level5_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level5, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level6_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level6, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level7_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level7, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level8_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level8, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level9_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level9, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level10_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level10, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level11_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level11, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level12_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level12, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level13_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level13, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level14_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level14, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level15_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level15, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level16_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level16, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level17_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level17, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level18_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level18, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level19_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level19, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_Missionary_Level20_MissionTeam, EncounterCreatureConstants.Adept_Missionary_Level20, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level1_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level1, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level2_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level2, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level3_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level3, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level4_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level4, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level5_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level5, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level6_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level6, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level7_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level7, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level8_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level8, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level9_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level9, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level10_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level10, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level11_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level11, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level12_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level12, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level13_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level13, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level14_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level14, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level15_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level15, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level16_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level16, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level17_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level17, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level18_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level18, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level19_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level19, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Adept_StreetPerformer_Level20_Crew, EncounterCreatureConstants.Adept_StreetPerformer_Level20, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level1_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level1, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level2_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level2, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level3_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level3, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level4_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level4, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level5_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level5, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level6_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level6, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level7_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level7, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level8_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level8, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level9_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level9, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level10_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level10, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level11_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level11, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level12_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level12, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level13_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level13, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level14_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level14, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level15_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level15, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level16_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level16, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level17_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level17, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level18_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level18, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level19_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level19, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_BusinessPeople_Level20_Group, EncounterCreatureConstants.Aristocrat_BusinessPerson_Level20, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level1, EncounterCreatureConstants.Aristocrat_Gentry_Level1, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level2, EncounterCreatureConstants.Aristocrat_Gentry_Level2, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level3, EncounterCreatureConstants.Aristocrat_Gentry_Level3, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level4, EncounterCreatureConstants.Aristocrat_Gentry_Level4, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level5, EncounterCreatureConstants.Aristocrat_Gentry_Level5, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level6_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level6, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level1, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level8_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level8, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level3, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level10_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level10, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level5, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level12_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level12, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level7, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level14_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level14, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level9, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level16_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level16, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level11, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level18_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level18, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level13, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level7_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level7, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level2, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level9_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level9, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level4, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level11_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level11, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level6, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level13_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level13, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level8, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level15_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level15, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level10, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level17_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level17, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level12, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level19_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level19, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level14, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Gentry_Level20_WithServants,
            EncounterCreatureConstants.Aristocrat_Gentry_Level20, AmountConstants.Range1To2,
            EncounterCreatureConstants.Commoner_Servant_Level15, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level1_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level1, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level1, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level2_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level2, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level2, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level4_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level4, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level4, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level6_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level6, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level6, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level8_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level8, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level8, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level10_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level10, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level10, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level12_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level12, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level12, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level14_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level14, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level14, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level16_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level16, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level16, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level18_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level18, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level18, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level3_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level3, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level3, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level5_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level5, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level5, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level7_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level7, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level7, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level9_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level9, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level9, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level11_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level11, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level11, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level13_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level13, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level13, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level15_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level15, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level15, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level17_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level17, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level17, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level19_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level19, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level19, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Aristocrat_Politician_Level20_WithAdvisersAndGuards,
            EncounterCreatureConstants.Aristocrat_Politician_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Expert_Adviser_Level20, AmountConstants.Range0To2,
            EncounterCreatureConstants.Warrior_Guard_Level20, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Allip_Solitary, EncounterCreatureConstants.Allip, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Androsphinx_Solitary, EncounterCreatureConstants.Androsphinx, AmountConstants.Range1)]
        [TestCase(EncounterConstants.AnimatedObject_Tiny_Group, EncounterCreatureConstants.AnimatedObject_Tiny, AmountConstants.Range4)]
        [TestCase(EncounterConstants.AnimatedObject_Small_Pair, EncounterCreatureConstants.AnimatedObject_Small, AmountConstants.Range2)]
        [TestCase(EncounterConstants.AnimatedObject_Medium_Solitary, EncounterCreatureConstants.AnimatedObject_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.AnimatedObject_Large_Solitary, EncounterCreatureConstants.AnimatedObject_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.AnimatedObject_Huge_Solitary, EncounterCreatureConstants.AnimatedObject_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.AnimatedObject_Gargantuan_Solitary, EncounterCreatureConstants.AnimatedObject_Gargantuan, AmountConstants.Range1)]
        [TestCase(EncounterConstants.AnimatedObject_Colossal_Solitary, EncounterCreatureConstants.AnimatedObject_Colossal, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ankheg_Solitary, EncounterCreatureConstants.Ankheg, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ankheg_Cluster, EncounterCreatureConstants.Ankheg, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Annis_Solitary, EncounterCreatureConstants.Annis, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ant_Giant_Worker_Gang, EncounterCreatureConstants.Ant_Giant_Worker, AmountConstants.Range2To6)]
        [TestCase(EncounterConstants.Ant_Giant_Worker_Crew, EncounterCreatureConstants.Ant_Giant_Worker, AmountConstants.Range6To11,
            EncounterCreatureConstants.Ant_Giant_Soldier, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ant_Giant_Soldier_Solitary, EncounterCreatureConstants.Ant_Giant_Soldier, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ant_Giant_Soldier_Gang, EncounterCreatureConstants.Ant_Giant_Soldier, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ant_Giant_Queen_Hive, EncounterCreatureConstants.Ant_Giant_Queen, AmountConstants.Range1,
            EncounterCreatureConstants.Ant_Giant_Worker, AmountConstants.Range10To100,
            EncounterCreatureConstants.Ant_Giant_Soldier, AmountConstants.Range5To20)]
        [TestCase(EncounterConstants.Ape_Solitary, EncounterCreatureConstants.Ape, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ape_Pair, EncounterCreatureConstants.Ape, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Ape_Company, EncounterCreatureConstants.Ape, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Ape_Dire_Solitary, EncounterCreatureConstants.Ape_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ape_Dire_Company, EncounterCreatureConstants.Ape_Dire, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Aranea_Solitary, EncounterCreatureConstants.Aranea, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Aranea_Colony, EncounterCreatureConstants.Aranea, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Arrowhawk_Juvenile_Solitary, EncounterCreatureConstants.Arrowhawk_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Arrowhawk_Juvenile_Clutch, EncounterCreatureConstants.Arrowhawk_Juvenile, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Arrowhawk_Adult_Solitary, EncounterCreatureConstants.Arrowhawk_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Arrowhawk_Adult_Clutch, EncounterCreatureConstants.Arrowhawk_Adult, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Arrowhawk_Elder_Solitary, EncounterCreatureConstants.Arrowhawk_Elder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Arrowhawk_Elder_Clutch, EncounterCreatureConstants.Arrowhawk_Elder, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.AssassinVine_Solitary, EncounterCreatureConstants.AssassinVine, AmountConstants.Range1)]
        [TestCase(EncounterConstants.AssassinVine_Patch, EncounterCreatureConstants.AssassinVine, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.AstralDeva_Solitary, EncounterCreatureConstants.AstralDeva, AmountConstants.Range1)]
        [TestCase(EncounterConstants.AstralDeva_Pair, EncounterCreatureConstants.AstralDeva, AmountConstants.Range2)]
        [TestCase(EncounterConstants.AstralDeva_Squad, EncounterCreatureConstants.AstralDeva, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Athach_Solitary, EncounterCreatureConstants.Athach, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Athach_Gang, EncounterCreatureConstants.Athach, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Athach_Tribe, EncounterCreatureConstants.Athach, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Avoral_Solitary, EncounterCreatureConstants.Avoral, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Avoral_Pair, EncounterCreatureConstants.Avoral, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Avoral_Squad, EncounterCreatureConstants.Avoral, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Azer_Solitary, EncounterCreatureConstants.Azer, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Azer_Pair, EncounterCreatureConstants.Azer, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Azer_Team, EncounterCreatureConstants.Azer, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Azer_Squad, EncounterCreatureConstants.Azer, AmountConstants.Range11To20,
            EncounterCreatureConstants.Azer_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Azer_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Azer_Clan, EncounterCreatureConstants.Azer, AmountConstants.Range30To100,
            EncounterCreatureConstants.Azer_Noncombatant, AmountConstants.Range15To50,
            EncounterCreatureConstants.Azer_Sergeant, AmountConstants.Range2To5,
            EncounterCreatureConstants.Azer_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Azer_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Babau_Solitary, EncounterCreatureConstants.Babau, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Babau_Gang, EncounterCreatureConstants.Babau, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Baboon_Solitary, EncounterCreatureConstants.Baboon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Baboon_Troop, EncounterCreatureConstants.Baboon, AmountConstants.Range10To40)]
        [TestCase(EncounterConstants.Badger_Solitary, EncounterCreatureConstants.Badger, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Badger_Pair, EncounterCreatureConstants.Badger, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Badger_Cete, EncounterCreatureConstants.Badger, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Badger_Dire_Solitary, EncounterCreatureConstants.Badger_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Badger_Dire_Cete, EncounterCreatureConstants.Badger_Dire, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Badger_Celestial_Solitary, EncounterCreatureConstants.Badger_Celestial, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Badger_Celestial_Pair, EncounterCreatureConstants.Badger_Celestial, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Badger_Celestial_Cete, EncounterCreatureConstants.Badger_Celestial, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Balor_Solitary, EncounterCreatureConstants.Balor, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Balor_Troupe, EncounterCreatureConstants.Balor, AmountConstants.Range1,
            EncounterCreatureConstants.Marilith, AmountConstants.Range1,
            EncounterCreatureConstants.Hezrou, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.BarbedDevil_Solitary, EncounterCreatureConstants.BarbedDevil_Hamatula, AmountConstants.Range1)]
        [TestCase(EncounterConstants.BarbedDevil_Pair, EncounterCreatureConstants.BarbedDevil_Hamatula, AmountConstants.Range2)]
        [TestCase(EncounterConstants.BarbedDevil_Team, EncounterCreatureConstants.BarbedDevil_Hamatula, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.BarbedDevil_Squad, EncounterCreatureConstants.BarbedDevil_Hamatula, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Barghest_Solitary, EncounterCreatureConstants.Barghest, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Barghest_Pack, EncounterCreatureConstants.Barghest, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Barghest_Greater_Solitary, EncounterCreatureConstants.Barghest_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Barghest_Greater_Pack, EncounterCreatureConstants.Barghest_Greater, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Bat_Colony, EncounterCreatureConstants.Bat, AmountConstants.Range10To40)]
        [TestCase(EncounterConstants.Bat_Crowd, EncounterCreatureConstants.Bat, AmountConstants.Range10To50)]
        [TestCase(EncounterConstants.Bat_Dire_Solitary, EncounterCreatureConstants.Bat_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bat_Dire_Colony, EncounterCreatureConstants.Bat_Dire, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Bat_Swarm_Solitary, EncounterCreatureConstants.Bat_Swarm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bat_Swarm_Tangle, EncounterCreatureConstants.Bat_Swarm, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Bat_Swarm_Colony, EncounterCreatureConstants.Bat_Swarm, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Basilisk_Solitary, EncounterCreatureConstants.Basilisk, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Basilisk_Colony, EncounterCreatureConstants.Basilisk, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Basilisk_AbyssalGreater_Solitary, EncounterCreatureConstants.Basilisk_AbyssalGreater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Basilisk_AbyssalGreater_Colony, EncounterCreatureConstants.Basilisk_AbyssalGreater, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Bear_Black_Solitary, EncounterCreatureConstants.Bear_Black, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bear_Black_Pair, EncounterCreatureConstants.Bear_Black, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Bear_Brown_Solitary, EncounterCreatureConstants.Bear_Brown, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bear_Brown_Pair, EncounterCreatureConstants.Bear_Brown, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Bear_Dire_Solitary, EncounterCreatureConstants.Bear_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bear_Dire_Pair, EncounterCreatureConstants.Bear_Dire, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Bear_Polar_Solitary, EncounterCreatureConstants.Bear_Polar, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bear_Polar_Pair, EncounterCreatureConstants.Bear_Polar, AmountConstants.Range2)]
        [TestCase(EncounterConstants.BeardedDevil_Solitary, EncounterCreatureConstants.BeardedDevil_Barbazu, AmountConstants.Range1)]
        [TestCase(EncounterConstants.BeardedDevil_Pair, EncounterCreatureConstants.BeardedDevil_Barbazu, AmountConstants.Range2)]
        [TestCase(EncounterConstants.BeardedDevil_Team, EncounterCreatureConstants.BeardedDevil_Barbazu, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.BeardedDevil_Squad, EncounterCreatureConstants.BeardedDevil_Barbazu, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Bebilith_Solitary, EncounterCreatureConstants.Bebilith, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bee_Giant_Solitary, EncounterCreatureConstants.Bee_Giant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bee_Giant_Buzz, EncounterCreatureConstants.Bee_Giant, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Bee_Giant_Hive, EncounterCreatureConstants.Bee_Giant, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Behir_Solitary, EncounterCreatureConstants.Behir, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Behir_Pair, EncounterCreatureConstants.Behir, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Beholder_Solitary, EncounterCreatureConstants.Beholder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Beholder_Pair, EncounterCreatureConstants.Beholder, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Beholder_Cluster, EncounterCreatureConstants.Beholder, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Belker_Solitary, EncounterCreatureConstants.Belker, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Belker_Pair, EncounterCreatureConstants.Belker, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Belker_Clutch, EncounterCreatureConstants.Belker, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Bison_Solitary, EncounterCreatureConstants.Bison, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bison_Herd, EncounterCreatureConstants.Bison, AmountConstants.Range6To30)]
        [TestCase(EncounterConstants.BlackPudding_Solitary, EncounterCreatureConstants.BlackPudding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.BlackPudding_Elder_Solitary, EncounterCreatureConstants.BlackPudding_Elder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.BlinkDog_Solitary, EncounterCreatureConstants.BlinkDog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.BlinkDog_Pair, EncounterCreatureConstants.BlinkDog, AmountConstants.Range2)]
        [TestCase(EncounterConstants.BlinkDog_Pack, EncounterCreatureConstants.BlinkDog, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Boar_Solitary, EncounterCreatureConstants.Boar, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Boar_Herd, EncounterCreatureConstants.Boar, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Boar_Dire_Solitary, EncounterCreatureConstants.Boar_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Boar_Dire_Herd, EncounterCreatureConstants.Boar_Dire, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Bodak_Solitary, EncounterCreatureConstants.Bodak, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bodak_Gang, EncounterCreatureConstants.Bodak, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.BombardierBeetle_Giant_Cluster, EncounterCreatureConstants.BombardierBeetle_Giant, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.BombardierBeetle_Giant_Click, EncounterCreatureConstants.BombardierBeetle_Giant, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.BoneDevil_Solitary, EncounterCreatureConstants.BoneDevil_Osyluth, AmountConstants.Range1)]
        [TestCase(EncounterConstants.BoneDevil_Team, EncounterCreatureConstants.BoneDevil_Osyluth, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.BoneDevil_Squad, EncounterCreatureConstants.BoneDevil_Osyluth, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Bralani_Solitary, EncounterCreatureConstants.Bralani, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bralani_Pair, EncounterCreatureConstants.Bralani, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Bralani_Squad, EncounterCreatureConstants.Bralani, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Bugbear_Solitary, EncounterCreatureConstants.Bugbear, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bugbear_Gang, EncounterCreatureConstants.Bugbear, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Bugbear_Tribe, EncounterCreatureConstants.Bugbear, AmountConstants.Range11To20,
            EncounterCreatureConstants.Bugbear_Noncombatant, AmountConstants.Range15To30,
            EncounterCreatureConstants.Bugbear_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Bugbear_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bulette_Solitary, EncounterCreatureConstants.Bulette, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Bulette_Pair, EncounterCreatureConstants.Bulette, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Camel_Herd, EncounterCreatureConstants.Camel, AmountConstants.Range6To30)]
        [TestCase(EncounterConstants.CarrionCrawler_Solitary, EncounterCreatureConstants.CarrionCrawler, AmountConstants.Range1)]
        [TestCase(EncounterConstants.CarrionCrawler_Pair, EncounterCreatureConstants.CarrionCrawler, AmountConstants.Range2)]
        [TestCase(EncounterConstants.CarrionCrawler_Cluster, EncounterCreatureConstants.CarrionCrawler, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Cat_Solitary, EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centaur_Solitary, EncounterCreatureConstants.Centaur, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centaur_Company, EncounterCreatureConstants.Centaur, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Centaur_Troop, EncounterCreatureConstants.Centaur, AmountConstants.Range8To18,
            EncounterCreatureConstants.Centaur_Leader_2ndTo5th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centaur_Tribe, EncounterCreatureConstants.Centaur, AmountConstants.Range20To150,
            EncounterCreatureConstants.Centaur_Noncombatant, AmountConstants.Range6To45,
            EncounterCreatureConstants.Centaur_Sergeant, AmountConstants.Range10,
            EncounterCreatureConstants.Centaur_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Centaur_Leader_5thTo9th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Tiny_Colony, EncounterCreatureConstants.Centipede_Monstrous_Tiny, AmountConstants.Range8To16)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Small_Colony, EncounterCreatureConstants.Centipede_Monstrous_Small, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Small_Swarm, EncounterCreatureConstants.Centipede_Monstrous_Small, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Medium_Solitary, EncounterCreatureConstants.Centipede_Monstrous_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Medium_Colony, EncounterCreatureConstants.Centipede_Monstrous_Medium, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Large_Solitary, EncounterCreatureConstants.Centipede_Monstrous_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Large_Colony, EncounterCreatureConstants.Centipede_Monstrous_Large, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Huge_Solitary, EncounterCreatureConstants.Centipede_Monstrous_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Huge_Colony, EncounterCreatureConstants.Centipede_Monstrous_Huge, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Gargantuan_Solitary, EncounterCreatureConstants.Centipede_Monstrous_Gargantuan, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Colossal_Solitary, EncounterCreatureConstants.Centipede_Monstrous_Colossal, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Fiendish_Medium_Solitary, EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Fiendish_Medium_Colony, EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Medium, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Fiendish_Large_Solitary, EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Fiendish_Large_Colony, EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Large, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Fiendish_Huge_Solitary, EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Fiendish_Huge_Colony, EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Huge, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Fiendish_Gargantuan_Solitary, EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Gargantuan, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Monstrous_Fiendish_Colossal_Solitary, EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Colossal, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Swarm_Solitary, EncounterCreatureConstants.Centipede_Swarm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Centipede_Swarm_Tangle, EncounterCreatureConstants.Centipede_Swarm, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Centipede_Swarm_Colony, EncounterCreatureConstants.Centipede_Swarm, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.ChainDevil_Solitary, EncounterCreatureConstants.ChainDevil_Kyton, AmountConstants.Range1)]
        [TestCase(EncounterConstants.ChainDevil_Gang, EncounterCreatureConstants.ChainDevil_Kyton, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.ChainDevil_Band, EncounterCreatureConstants.ChainDevil_Kyton, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.ChainDevil_Mob, EncounterCreatureConstants.ChainDevil_Kyton, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.ChaosBeast_Solitary, EncounterCreatureConstants.ChaosBeast, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level1_Solitary, EncounterCreatureConstants.Character_Adventurer_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level2_Solitary, EncounterCreatureConstants.Character_Adventurer_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level3_Solitary, EncounterCreatureConstants.Character_Adventurer_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level4_Solitary, EncounterCreatureConstants.Character_Adventurer_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level5_Solitary, EncounterCreatureConstants.Character_Adventurer_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level6_Solitary, EncounterCreatureConstants.Character_Adventurer_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level7_Solitary, EncounterCreatureConstants.Character_Adventurer_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level8_Solitary, EncounterCreatureConstants.Character_Adventurer_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level9_Solitary, EncounterCreatureConstants.Character_Adventurer_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level10_Solitary, EncounterCreatureConstants.Character_Adventurer_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level11_Solitary, EncounterCreatureConstants.Character_Adventurer_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level12_Solitary, EncounterCreatureConstants.Character_Adventurer_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level13_Solitary, EncounterCreatureConstants.Character_Adventurer_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level14_Solitary, EncounterCreatureConstants.Character_Adventurer_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level15_Solitary, EncounterCreatureConstants.Character_Adventurer_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level16_Solitary, EncounterCreatureConstants.Character_Adventurer_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level17_Solitary, EncounterCreatureConstants.Character_Adventurer_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level18_Solitary, EncounterCreatureConstants.Character_Adventurer_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level19_Solitary, EncounterCreatureConstants.Character_Adventurer_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level20_Solitary, EncounterCreatureConstants.Character_Adventurer_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Adventurer_Level1_Party, EncounterCreatureConstants.Character_Adventurer_Level1, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level2_Party, EncounterCreatureConstants.Character_Adventurer_Level2, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level3_Party, EncounterCreatureConstants.Character_Adventurer_Level3, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level4_Party, EncounterCreatureConstants.Character_Adventurer_Level4, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level5_Party, EncounterCreatureConstants.Character_Adventurer_Level5, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level6_Party, EncounterCreatureConstants.Character_Adventurer_Level6, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level7_Party, EncounterCreatureConstants.Character_Adventurer_Level7, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level8_Party, EncounterCreatureConstants.Character_Adventurer_Level8, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level9_Party, EncounterCreatureConstants.Character_Adventurer_Level9, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level10_Party, EncounterCreatureConstants.Character_Adventurer_Level10, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level11_Party, EncounterCreatureConstants.Character_Adventurer_Level11, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level12_Party, EncounterCreatureConstants.Character_Adventurer_Level12, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level13_Party, EncounterCreatureConstants.Character_Adventurer_Level13, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level14_Party, EncounterCreatureConstants.Character_Adventurer_Level14, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level15_Party, EncounterCreatureConstants.Character_Adventurer_Level15, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level16_Party, EncounterCreatureConstants.Character_Adventurer_Level16, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level17_Party, EncounterCreatureConstants.Character_Adventurer_Level17, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level18_Party, EncounterCreatureConstants.Character_Adventurer_Level18, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level19_Party, EncounterCreatureConstants.Character_Adventurer_Level19, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Adventurer_Level20_Party, EncounterCreatureConstants.Character_Adventurer_Level20, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithCat, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithDog, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithDonkey, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithMule, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithLightHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithHeavyHorse, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithLightWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithHeavyWarhorse, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithCamel, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithPony, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithWarpony, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level1_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level2_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level3_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level4_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level5_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level6_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level7_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level8_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level9_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level10_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level11_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level12_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level13_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level14_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level15_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level16_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level17_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level18_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level19_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_AnimalTrainer_Level20_WithRidingDog, EncounterCreatureConstants.Character_AnimalTrainer_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level1_Solitary, EncounterCreatureConstants.Character_Doctor_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level2_Solitary, EncounterCreatureConstants.Character_Doctor_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level3_Solitary, EncounterCreatureConstants.Character_Doctor_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level4_Solitary, EncounterCreatureConstants.Character_Doctor_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level5_Solitary, EncounterCreatureConstants.Character_Doctor_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level6_Solitary, EncounterCreatureConstants.Character_Doctor_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level7_Solitary, EncounterCreatureConstants.Character_Doctor_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level8_Solitary, EncounterCreatureConstants.Character_Doctor_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level9_Solitary, EncounterCreatureConstants.Character_Doctor_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level10_Solitary, EncounterCreatureConstants.Character_Doctor_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level11_Solitary, EncounterCreatureConstants.Character_Doctor_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level12_Solitary, EncounterCreatureConstants.Character_Doctor_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level13_Solitary, EncounterCreatureConstants.Character_Doctor_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level14_Solitary, EncounterCreatureConstants.Character_Doctor_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level15_Solitary, EncounterCreatureConstants.Character_Doctor_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level16_Solitary, EncounterCreatureConstants.Character_Doctor_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level17_Solitary, EncounterCreatureConstants.Character_Doctor_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level18_Solitary, EncounterCreatureConstants.Character_Doctor_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level19_Solitary, EncounterCreatureConstants.Character_Doctor_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Doctor_Level20_Solitary, EncounterCreatureConstants.Character_Doctor_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousEntertainer_Level11_Solitary, EncounterCreatureConstants.Character_FamousEntertainer_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousEntertainer_Level12_Solitary, EncounterCreatureConstants.Character_FamousEntertainer_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousEntertainer_Level13_Solitary, EncounterCreatureConstants.Character_FamousEntertainer_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousEntertainer_Level14_Solitary, EncounterCreatureConstants.Character_FamousEntertainer_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousEntertainer_Level15_Solitary, EncounterCreatureConstants.Character_FamousEntertainer_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousEntertainer_Level16_Solitary, EncounterCreatureConstants.Character_FamousEntertainer_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousEntertainer_Level17_Solitary, EncounterCreatureConstants.Character_FamousEntertainer_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousEntertainer_Level18_Solitary, EncounterCreatureConstants.Character_FamousEntertainer_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousEntertainer_Level19_Solitary, EncounterCreatureConstants.Character_FamousEntertainer_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousEntertainer_Level20_Solitary, EncounterCreatureConstants.Character_FamousEntertainer_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousPriest_Level11_Solitary, EncounterCreatureConstants.Character_FamousPriest_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousPriest_Level12_Solitary, EncounterCreatureConstants.Character_FamousPriest_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousPriest_Level13_Solitary, EncounterCreatureConstants.Character_FamousPriest_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousPriest_Level14_Solitary, EncounterCreatureConstants.Character_FamousPriest_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousPriest_Level15_Solitary, EncounterCreatureConstants.Character_FamousPriest_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousPriest_Level16_Solitary, EncounterCreatureConstants.Character_FamousPriest_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousPriest_Level17_Solitary, EncounterCreatureConstants.Character_FamousPriest_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousPriest_Level18_Solitary, EncounterCreatureConstants.Character_FamousPriest_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousPriest_Level19_Solitary, EncounterCreatureConstants.Character_FamousPriest_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_FamousPriest_Level20_Solitary, EncounterCreatureConstants.Character_FamousPriest_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Merchant_Level1_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level1, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level1, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level2_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level2, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level2, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level4_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level4, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level4, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level6_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level6, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level6, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level8_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level8, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level8, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level10_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level10, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level10, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level12_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level12, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level12, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level14_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level14, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level14, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level16_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level16, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level16, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level18_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level18, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level18, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level3_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level3, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level3, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level5_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level5, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level5, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level7_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level7, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level7, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level9_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level9, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level9, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level11_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level11, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level11, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level13_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level13, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level13, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level15_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level15, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level15, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level17_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level17, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level17, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level19_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level19, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level19, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Merchant_Level20_Caravan,
            EncounterCreatureConstants.Character_Merchant_Level20, AmountConstants.Range2To5,
            EncounterCreatureConstants.Warrior_Guard_Level20, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Minstrel_Level1_Group,
            EncounterCreatureConstants.Character_Minstrel_Level1, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level1, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level2_Group,
            EncounterCreatureConstants.Character_Minstrel_Level2, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level2, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level4_Group,
            EncounterCreatureConstants.Character_Minstrel_Level4, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level4, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level6_Group,
            EncounterCreatureConstants.Character_Minstrel_Level6, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level6, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level8_Group,
            EncounterCreatureConstants.Character_Minstrel_Level8, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level8, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level10_Group,
            EncounterCreatureConstants.Character_Minstrel_Level10, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level10, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level12_Group,
            EncounterCreatureConstants.Character_Minstrel_Level12, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level12, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level14_Group,
            EncounterCreatureConstants.Character_Minstrel_Level14, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level14, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level16_Group,
            EncounterCreatureConstants.Character_Minstrel_Level16, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level16, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level18_Group,
            EncounterCreatureConstants.Character_Minstrel_Level18, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level18, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level3_Group,
            EncounterCreatureConstants.Character_Minstrel_Level3, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level3, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level5_Group,
            EncounterCreatureConstants.Character_Minstrel_Level5, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level5, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level7_Group,
            EncounterCreatureConstants.Character_Minstrel_Level7, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level7, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level9_Group,
            EncounterCreatureConstants.Character_Minstrel_Level9, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level9, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level11_Group,
            EncounterCreatureConstants.Character_Minstrel_Level11, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level11, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level13_Group,
            EncounterCreatureConstants.Character_Minstrel_Level13, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level13, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level15_Group,
            EncounterCreatureConstants.Character_Minstrel_Level15, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level15, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level17_Group,
            EncounterCreatureConstants.Character_Minstrel_Level17, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level17, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level19_Group,
            EncounterCreatureConstants.Character_Minstrel_Level19, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level19, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_Minstrel_Level20_Group,
            EncounterCreatureConstants.Character_Minstrel_Level20, AmountConstants.Range3To9,
            EncounterCreatureConstants.Bard_Leader_Level20, AmountConstants.Range10PercentTo1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level1_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level2_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level3_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level4_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level5_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level6_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level7_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level8_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level9_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level10_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level11_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level12_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level13_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level14_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level15_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level16_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level17_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level18_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level19_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_ContractKiller_Level20_Solitary, EncounterCreatureConstants.Character_ContractKiller_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Hunter_Level1_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level1, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level2_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level2, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level3_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level3, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level4_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level4, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level5_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level5, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level6_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level6, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level7_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level7, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level8_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level8, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level9_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level9, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level10_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level10, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level11_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level11, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level12_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level12, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level13_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level13, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level14_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level14, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level15_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level15, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level16_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level16, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level17_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level17, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level18_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level18, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level19_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level19, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Hunter_Level20_HuntingParty, EncounterCreatureConstants.Character_Hunter_Level20, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level1_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level1, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level2_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level2, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level3_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level3, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level4_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level4, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level5_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level5, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level6_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level6, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level7_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level7, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level8_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level8, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level9_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level9, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level10_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level10, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level11_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level11, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level12_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level12, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level13_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level13, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level14_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level14, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level15_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level15, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level16_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level16, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level17_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level17, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level18_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level18, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level19_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level19, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Missionary_Level20_MissionTeam, EncounterCreatureConstants.Character_Missionary_Level20, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_RetiredAdventurer_Level11_Solitary, EncounterCreatureConstants.Character_RetiredAdventurer_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_RetiredAdventurer_Level12_Solitary, EncounterCreatureConstants.Character_RetiredAdventurer_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_RetiredAdventurer_Level13_Solitary, EncounterCreatureConstants.Character_RetiredAdventurer_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_RetiredAdventurer_Level14_Solitary, EncounterCreatureConstants.Character_RetiredAdventurer_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_RetiredAdventurer_Level15_Solitary, EncounterCreatureConstants.Character_RetiredAdventurer_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_RetiredAdventurer_Level16_Solitary, EncounterCreatureConstants.Character_RetiredAdventurer_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_RetiredAdventurer_Level17_Solitary, EncounterCreatureConstants.Character_RetiredAdventurer_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_RetiredAdventurer_Level18_Solitary, EncounterCreatureConstants.Character_RetiredAdventurer_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_RetiredAdventurer_Level19_Solitary, EncounterCreatureConstants.Character_RetiredAdventurer_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_RetiredAdventurer_Level20_Solitary, EncounterCreatureConstants.Character_RetiredAdventurer_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level1_Solitary, EncounterCreatureConstants.Character_Scholar_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level2_Solitary, EncounterCreatureConstants.Character_Scholar_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level3_Solitary, EncounterCreatureConstants.Character_Scholar_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level4_Solitary, EncounterCreatureConstants.Character_Scholar_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level5_Solitary, EncounterCreatureConstants.Character_Scholar_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level6_Solitary, EncounterCreatureConstants.Character_Scholar_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level7_Solitary, EncounterCreatureConstants.Character_Scholar_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level8_Solitary, EncounterCreatureConstants.Character_Scholar_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level9_Solitary, EncounterCreatureConstants.Character_Scholar_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level10_Solitary, EncounterCreatureConstants.Character_Scholar_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level11_Solitary, EncounterCreatureConstants.Character_Scholar_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level12_Solitary, EncounterCreatureConstants.Character_Scholar_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level13_Solitary, EncounterCreatureConstants.Character_Scholar_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level14_Solitary, EncounterCreatureConstants.Character_Scholar_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level15_Solitary, EncounterCreatureConstants.Character_Scholar_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level16_Solitary, EncounterCreatureConstants.Character_Scholar_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level17_Solitary, EncounterCreatureConstants.Character_Scholar_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level18_Solitary, EncounterCreatureConstants.Character_Scholar_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level19_Solitary, EncounterCreatureConstants.Character_Scholar_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Scholar_Level20_Solitary, EncounterCreatureConstants.Character_Scholar_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level1_Solitary, EncounterCreatureConstants.Character_Sellsword_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level2_Solitary, EncounterCreatureConstants.Character_Sellsword_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level3_Solitary, EncounterCreatureConstants.Character_Sellsword_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level4_Solitary, EncounterCreatureConstants.Character_Sellsword_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level5_Solitary, EncounterCreatureConstants.Character_Sellsword_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level6_Solitary, EncounterCreatureConstants.Character_Sellsword_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level7_Solitary, EncounterCreatureConstants.Character_Sellsword_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level8_Solitary, EncounterCreatureConstants.Character_Sellsword_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level9_Solitary, EncounterCreatureConstants.Character_Sellsword_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level10_Solitary, EncounterCreatureConstants.Character_Sellsword_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level11_Solitary, EncounterCreatureConstants.Character_Sellsword_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level12_Solitary, EncounterCreatureConstants.Character_Sellsword_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level13_Solitary, EncounterCreatureConstants.Character_Sellsword_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level14_Solitary, EncounterCreatureConstants.Character_Sellsword_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level15_Solitary, EncounterCreatureConstants.Character_Sellsword_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level16_Solitary, EncounterCreatureConstants.Character_Sellsword_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level17_Solitary, EncounterCreatureConstants.Character_Sellsword_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level18_Solitary, EncounterCreatureConstants.Character_Sellsword_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level19_Solitary, EncounterCreatureConstants.Character_Sellsword_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_Sellsword_Level20_Solitary, EncounterCreatureConstants.Character_Sellsword_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level1_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level1, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level2_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level2, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level3_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level3, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level4_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level4, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level5_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level5, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level6_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level6, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level7_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level7, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level8_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level8, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level9_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level9, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level10_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level10, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level11_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level11, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level12_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level12, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level13_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level13, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level14_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level14, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level15_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level15, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level16_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level16, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level17_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level17, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level18_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level18, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level19_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level19, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_StreetPerformer_Level20_Crew, EncounterCreatureConstants.Character_StreetPerformer_Level20, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Character_Teacher_Level11_WithStudents, EncounterCreatureConstants.Character_Teacher_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Character_StarStudent_Level6, AmountConstants.Range0To2,
            EncounterCreatureConstants.Character_Student_Level1, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Teacher_Level12_WithStudents, EncounterCreatureConstants.Character_Teacher_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Character_StarStudent_Level7, AmountConstants.Range0To2,
            EncounterCreatureConstants.Character_Student_Level2, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Teacher_Level13_WithStudents, EncounterCreatureConstants.Character_Teacher_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Character_StarStudent_Level8, AmountConstants.Range0To2,
            EncounterCreatureConstants.Character_Student_Level3, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Teacher_Level14_WithStudents, EncounterCreatureConstants.Character_Teacher_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Character_StarStudent_Level9, AmountConstants.Range0To2,
            EncounterCreatureConstants.Character_Student_Level4, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Teacher_Level15_WithStudents, EncounterCreatureConstants.Character_Teacher_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Character_StarStudent_Level10, AmountConstants.Range0To2,
            EncounterCreatureConstants.Character_Student_Level5, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Teacher_Level16_WithStudents, EncounterCreatureConstants.Character_Teacher_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Character_StarStudent_Level11, AmountConstants.Range0To2,
            EncounterCreatureConstants.Character_Student_Level6, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Teacher_Level17_WithStudents, EncounterCreatureConstants.Character_Teacher_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Character_StarStudent_Level12, AmountConstants.Range0To2,
            EncounterCreatureConstants.Character_Student_Level7, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Teacher_Level18_WithStudents, EncounterCreatureConstants.Character_Teacher_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Character_StarStudent_Level13, AmountConstants.Range0To2,
            EncounterCreatureConstants.Character_Student_Level8, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Teacher_Level19_WithStudents, EncounterCreatureConstants.Character_Teacher_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Character_StarStudent_Level14, AmountConstants.Range0To2,
            EncounterCreatureConstants.Character_Student_Level9, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_Teacher_Level20_WithStudents, EncounterCreatureConstants.Character_Teacher_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Character_StarStudent_Level15, AmountConstants.Range0To2,
            EncounterCreatureConstants.Character_Student_Level10, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Character_WarHero_Level11_Solitary, EncounterCreatureConstants.Character_WarHero_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_WarHero_Level12_Solitary, EncounterCreatureConstants.Character_WarHero_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_WarHero_Level13_Solitary, EncounterCreatureConstants.Character_WarHero_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_WarHero_Level14_Solitary, EncounterCreatureConstants.Character_WarHero_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_WarHero_Level15_Solitary, EncounterCreatureConstants.Character_WarHero_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_WarHero_Level16_Solitary, EncounterCreatureConstants.Character_WarHero_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_WarHero_Level17_Solitary, EncounterCreatureConstants.Character_WarHero_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_WarHero_Level18_Solitary, EncounterCreatureConstants.Character_WarHero_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_WarHero_Level19_Solitary, EncounterCreatureConstants.Character_WarHero_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Character_WarHero_Level20_Solitary, EncounterCreatureConstants.Character_WarHero_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cheetah_Solitary, EncounterCreatureConstants.Cheetah, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cheetah_Pair, EncounterCreatureConstants.Cheetah, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Cheetah_Family, EncounterCreatureConstants.Cheetah, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Chimera_Solitary, EncounterCreatureConstants.Chimera, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Chimera_Pride, EncounterCreatureConstants.Chimera, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Chimera_Flight, EncounterCreatureConstants.Chimera, AmountConstants.Range6To13)]
        [TestCase(EncounterConstants.Choker_Solitary, EncounterCreatureConstants.Choker, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Chuul_Solitary, EncounterCreatureConstants.Chuul, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Chuul_Pair, EncounterCreatureConstants.Chuul, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Chuul_Pack, EncounterCreatureConstants.Chuul, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Cloaker_Solitary, EncounterCreatureConstants.Cloaker, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cloaker_Mob, EncounterCreatureConstants.Cloaker, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Cloaker_Flock, EncounterCreatureConstants.Cloaker, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Cockatrice_Solitary, EncounterCreatureConstants.Cockatrice, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cockatrice_Pair, EncounterCreatureConstants.Cockatrice, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Cockatrice_Flight, EncounterCreatureConstants.Cockatrice, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Cockatrice_Flock, EncounterCreatureConstants.Cockatrice, AmountConstants.Range6To13)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level1_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level2_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level3_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level4_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level5_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level6_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level7_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level8_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level9_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level10_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level11_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level12_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level13_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level14_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level15_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level16_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level17_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level18_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level19_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Beggar_Level20_Solitary, EncounterCreatureConstants.Commoner_Beggar_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level1_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level1, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level2_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level2, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level4_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level4, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level6_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level6, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level8_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level8, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level10_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level10, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level12_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level12, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level14_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level14, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level16_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level16, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level18_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level18, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level3_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level3, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level5_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level5, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level7_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level7, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level9_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level9, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level11_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level11, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level13_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level13, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level15_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level15, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level17_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level17, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level19_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level19, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_ConstructionWorker_Level20_Crew,
            EncounterCreatureConstants.Commoner_ConstructionWorker_Level20, AmountConstants.Range2To8,
            EncounterCreatureConstants.Expert_Architect_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level1_Group, EncounterCreatureConstants.Commoner_Farmer_Level1, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level2_Group, EncounterCreatureConstants.Commoner_Farmer_Level2, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level3_Group, EncounterCreatureConstants.Commoner_Farmer_Level3, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level4_Group, EncounterCreatureConstants.Commoner_Farmer_Level4, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level5_Group, EncounterCreatureConstants.Commoner_Farmer_Level5, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level6_Group, EncounterCreatureConstants.Commoner_Farmer_Level6, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level7_Group, EncounterCreatureConstants.Commoner_Farmer_Level7, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level8_Group, EncounterCreatureConstants.Commoner_Farmer_Level8, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level9_Group, EncounterCreatureConstants.Commoner_Farmer_Level9, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level10_Group, EncounterCreatureConstants.Commoner_Farmer_Level10, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level11_Group, EncounterCreatureConstants.Commoner_Farmer_Level11, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level12_Group, EncounterCreatureConstants.Commoner_Farmer_Level12, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level13_Group, EncounterCreatureConstants.Commoner_Farmer_Level13, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level14_Group, EncounterCreatureConstants.Commoner_Farmer_Level14, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level15_Group, EncounterCreatureConstants.Commoner_Farmer_Level15, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level16_Group, EncounterCreatureConstants.Commoner_Farmer_Level16, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level17_Group, EncounterCreatureConstants.Commoner_Farmer_Level17, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level18_Group, EncounterCreatureConstants.Commoner_Farmer_Level18, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level19_Group, EncounterCreatureConstants.Commoner_Farmer_Level19, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Farmer_Level20_Group, EncounterCreatureConstants.Commoner_Farmer_Level20, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Commoner_Herder_Level1_Group, EncounterCreatureConstants.Commoner_Herder_Level1, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level2_Group, EncounterCreatureConstants.Commoner_Herder_Level2, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level4_Group, EncounterCreatureConstants.Commoner_Herder_Level4, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level6_Group, EncounterCreatureConstants.Commoner_Herder_Level6, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level8_Group, EncounterCreatureConstants.Commoner_Herder_Level8, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level10_Group, EncounterCreatureConstants.Commoner_Herder_Level10, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level12_Group, EncounterCreatureConstants.Commoner_Herder_Level12, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level14_Group, EncounterCreatureConstants.Commoner_Herder_Level14, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level16_Group, EncounterCreatureConstants.Commoner_Herder_Level16, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level18_Group, EncounterCreatureConstants.Commoner_Herder_Level18, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level3_Group, EncounterCreatureConstants.Commoner_Herder_Level3, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level5_Group, EncounterCreatureConstants.Commoner_Herder_Level5, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level7_Group, EncounterCreatureConstants.Commoner_Herder_Level7, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level9_Group, EncounterCreatureConstants.Commoner_Herder_Level9, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level11_Group, EncounterCreatureConstants.Commoner_Herder_Level11, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level13_Group, EncounterCreatureConstants.Commoner_Herder_Level13, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level15_Group, EncounterCreatureConstants.Commoner_Herder_Level15, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level17_Group, EncounterCreatureConstants.Commoner_Herder_Level17, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level19_Group, EncounterCreatureConstants.Commoner_Herder_Level19, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Herder_Level20_Group, EncounterCreatureConstants.Commoner_Herder_Level20, AmountConstants.Range1To4,
            EncounterCreatureConstants.Livestock_Noncombatant, AmountConstants.Range5To30)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level1_Caravan, EncounterCreatureConstants.Commoner_Pilgrim_Level1, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level2_Caravan, EncounterCreatureConstants.Commoner_Pilgrim_Level2, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level3_Caravan, EncounterCreatureConstants.Commoner_Pilgrim_Level3, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level4_Caravan, EncounterCreatureConstants.Commoner_Pilgrim_Level4, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level5_Caravan, EncounterCreatureConstants.Commoner_Pilgrim_Level5, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level6_Caravan, EncounterCreatureConstants.Commoner_Pilgrim_Level6, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level7_Caravan, EncounterCreatureConstants.Commoner_Pilgrim_Level7, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level8_Caravan, EncounterCreatureConstants.Commoner_Pilgrim_Level8, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level9_Caravan, EncounterCreatureConstants.Commoner_Pilgrim_Level9, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level10_Caravan, EncounterCreatureConstants.Commoner_Pilgrim_Level10, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level1_CaravanWithLeader,
            EncounterCreatureConstants.Commoner_Pilgrim_Level1, AmountConstants.Range7To16,
            EncounterCreatureConstants.Warrior_Guard_Level1, AmountConstants.Range0To5,
            EncounterCreatureConstants.Cleric_Leader_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level2_CaravanWithLeader,
            EncounterCreatureConstants.Commoner_Pilgrim_Level2, AmountConstants.Range7To16,
            EncounterCreatureConstants.Warrior_Guard_Level2, AmountConstants.Range0To5,
            EncounterCreatureConstants.Cleric_Leader_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level4_CaravanWithLeader,
            EncounterCreatureConstants.Commoner_Pilgrim_Level4, AmountConstants.Range7To16,
            EncounterCreatureConstants.Warrior_Guard_Level4, AmountConstants.Range0To5,
            EncounterCreatureConstants.Cleric_Leader_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level6_CaravanWithLeader,
            EncounterCreatureConstants.Commoner_Pilgrim_Level6, AmountConstants.Range7To16,
            EncounterCreatureConstants.Warrior_Guard_Level6, AmountConstants.Range0To5,
            EncounterCreatureConstants.Cleric_Leader_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level8_CaravanWithLeader,
            EncounterCreatureConstants.Commoner_Pilgrim_Level8, AmountConstants.Range7To16,
            EncounterCreatureConstants.Warrior_Guard_Level8, AmountConstants.Range0To5,
            EncounterCreatureConstants.Cleric_Leader_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level10_CaravanWithLeader,
            EncounterCreatureConstants.Commoner_Pilgrim_Level10, AmountConstants.Range7To16,
            EncounterCreatureConstants.Warrior_Guard_Level10, AmountConstants.Range0To5,
            EncounterCreatureConstants.Cleric_Leader_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level3_CaravanWithLeader,
            EncounterCreatureConstants.Commoner_Pilgrim_Level3, AmountConstants.Range7To16,
            EncounterCreatureConstants.Warrior_Guard_Level3, AmountConstants.Range0To5,
            EncounterCreatureConstants.Cleric_Leader_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level5_CaravanWithLeader,
            EncounterCreatureConstants.Commoner_Pilgrim_Level5, AmountConstants.Range7To16,
            EncounterCreatureConstants.Warrior_Guard_Level5, AmountConstants.Range0To5,
            EncounterCreatureConstants.Cleric_Leader_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level7_CaravanWithLeader,
            EncounterCreatureConstants.Commoner_Pilgrim_Level7, AmountConstants.Range7To16,
            EncounterCreatureConstants.Warrior_Guard_Level7, AmountConstants.Range0To5,
            EncounterCreatureConstants.Cleric_Leader_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Pilgrim_Level9_CaravanWithLeader,
            EncounterCreatureConstants.Commoner_Pilgrim_Level9, AmountConstants.Range7To16,
            EncounterCreatureConstants.Warrior_Guard_Level9, AmountConstants.Range0To5,
            EncounterCreatureConstants.Cleric_Leader_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level1_Protest, EncounterCreatureConstants.Commoner_Protestor_Level1, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level2_Protest, EncounterCreatureConstants.Commoner_Protestor_Level2, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level3_Protest, EncounterCreatureConstants.Commoner_Protestor_Level3, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level4_Protest, EncounterCreatureConstants.Commoner_Protestor_Level4, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level5_Protest, EncounterCreatureConstants.Commoner_Protestor_Level5, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level6_Protest, EncounterCreatureConstants.Commoner_Protestor_Level6, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level7_Protest, EncounterCreatureConstants.Commoner_Protestor_Level7, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level8_Protest, EncounterCreatureConstants.Commoner_Protestor_Level8, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level9_Protest, EncounterCreatureConstants.Commoner_Protestor_Level9, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level10_Protest, EncounterCreatureConstants.Commoner_Protestor_Level10, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level11_Protest, EncounterCreatureConstants.Commoner_Protestor_Level11, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level12_Protest, EncounterCreatureConstants.Commoner_Protestor_Level12, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level13_Protest, EncounterCreatureConstants.Commoner_Protestor_Level13, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level14_Protest, EncounterCreatureConstants.Commoner_Protestor_Level14, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level15_Protest, EncounterCreatureConstants.Commoner_Protestor_Level15, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level16_Protest, EncounterCreatureConstants.Commoner_Protestor_Level16, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level17_Protest, EncounterCreatureConstants.Commoner_Protestor_Level17, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level18_Protest, EncounterCreatureConstants.Commoner_Protestor_Level18, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level19_Protest, EncounterCreatureConstants.Commoner_Protestor_Level19, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Commoner_Protestor_Level20_Protest, EncounterCreatureConstants.Commoner_Protestor_Level20, AmountConstants.Range1To10)]
        [TestCase(EncounterConstants.Couatl_Solitary, EncounterCreatureConstants.Couatl, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Couatl_Pair, EncounterCreatureConstants.Couatl, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Couatl_Flight, EncounterCreatureConstants.Couatl, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Criosphinx_Solitary, EncounterCreatureConstants.Criosphinx, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Crocodile_Solitary, EncounterCreatureConstants.Crocodile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Crocodile_Colony, EncounterCreatureConstants.Crocodile, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Crocodile_Giant_Solitary, EncounterCreatureConstants.Crocodile_Giant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Crocodile_Giant_Colony, EncounterCreatureConstants.Crocodile_Giant, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Cryohydra_5Heads_Solitary, EncounterCreatureConstants.Cryohydra_5Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cryohydra_6Heads_Solitary, EncounterCreatureConstants.Cryohydra_6Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cryohydra_7Heads_Solitary, EncounterCreatureConstants.Cryohydra_7Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cryohydra_8Heads_Solitary, EncounterCreatureConstants.Cryohydra_8Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cryohydra_9Heads_Solitary, EncounterCreatureConstants.Cryohydra_9Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cryohydra_10Heads_Solitary, EncounterCreatureConstants.Cryohydra_10Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cryohydra_11Heads_Solitary, EncounterCreatureConstants.Cryohydra_11Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Cryohydra_12Heads_Solitary, EncounterCreatureConstants.Cryohydra_12Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Darkmantle_Solitary, EncounterCreatureConstants.Darkmantle, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Darkmantle_Pair, EncounterCreatureConstants.Darkmantle, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Darkmantle_Clutch, EncounterCreatureConstants.Darkmantle, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Darkmantle_Swarm, EncounterCreatureConstants.Darkmantle, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Deinonychus_Solitary, EncounterCreatureConstants.Deinonychus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Deinonychus_Pair, EncounterCreatureConstants.Deinonychus, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Deinonychus_Pack, EncounterCreatureConstants.Deinonychus, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Delver_Solitary, EncounterCreatureConstants.Delver, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Derro_Team, EncounterCreatureConstants.Derro, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Derro_Squad, EncounterCreatureConstants.Derro, AmountConstants.Range5To8,
            EncounterCreatureConstants.Derro_Sorcerer_3rd, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Derro_Band, EncounterCreatureConstants.Derro, AmountConstants.Range11To20,
            EncounterCreatureConstants.Derro_Noncombatant, AmountConstants.Range3To6,
            EncounterCreatureConstants.Derro_Sorcerer_3rd, AmountConstants.Range3,
            EncounterCreatureConstants.Derro_Sorcerer_5thTo8th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Destrachan_Solitary, EncounterCreatureConstants.Destrachan, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Destrachan_Pack, EncounterCreatureConstants.Destrachan, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Devourer_Solitary, EncounterCreatureConstants.Devourer, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Digester_Solitary, EncounterCreatureConstants.Digester, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Digester_Pack, EncounterCreatureConstants.Digester, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.DisplacerBeast_Solitary, EncounterCreatureConstants.DisplacerBeast, AmountConstants.Range1)]
        [TestCase(EncounterConstants.DisplacerBeast_Pair, EncounterCreatureConstants.DisplacerBeast, AmountConstants.Range2)]
        [TestCase(EncounterConstants.DisplacerBeast_Pride, EncounterCreatureConstants.DisplacerBeast, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.DisplacerBeast_PackLord_Solitary, EncounterCreatureConstants.DisplacerBeast_PackLord, AmountConstants.Range1)]
        [TestCase(EncounterConstants.DisplacerBeast_PackLord_Pair, EncounterCreatureConstants.DisplacerBeast_PackLord, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Djinni_Solitary, EncounterCreatureConstants.Djinni, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Djinni_Company, EncounterCreatureConstants.Djinni, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Djinni_Band, EncounterCreatureConstants.Djinni, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Djinni_Noble_Solitary, EncounterCreatureConstants.Djinni_Noble, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dog_Solitary, EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dog_Pack, EncounterCreatureConstants.Dog, AmountConstants.Range5To12)]
        [TestCase(EncounterConstants.Dog_Celestial_Solitary, EncounterCreatureConstants.Dog_Celestial, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dog_Celestial_Pack, EncounterCreatureConstants.Dog_Celestial, AmountConstants.Range5To12)]
        [TestCase(EncounterConstants.Dog_Riding_Solitary, EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dog_Riding_Pack, EncounterCreatureConstants.Dog_Riding, AmountConstants.Range5To12)]
        [TestCase(EncounterConstants.Donkey_Solitary, EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Doppelganger_Solitary, EncounterCreatureConstants.Doppelganger, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Doppelganger_Pair, EncounterCreatureConstants.Doppelganger, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Doppelganger_Gang, EncounterCreatureConstants.Doppelganger, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Dragon_Black_Wyrmling_Solitary, EncounterCreatureConstants.Dragon_Black_Wyrmling, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_Wyrmling_Clutch, EncounterCreatureConstants.Dragon_Black_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Black_VeryYoung_Solitary, EncounterCreatureConstants.Dragon_Black_VeryYoung, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_VeryYoung_Clutch, EncounterCreatureConstants.Dragon_Black_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Black_Young_Solitary, EncounterCreatureConstants.Dragon_Black_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_Young_Clutch, EncounterCreatureConstants.Dragon_Black_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Black_Juvenile_Solitary, EncounterCreatureConstants.Dragon_Black_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_Juvenile_Clutch, EncounterCreatureConstants.Dragon_Black_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Black_YoungAdult_Solitary, EncounterCreatureConstants.Dragon_Black_YoungAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_YoungAdult_Clutch, EncounterCreatureConstants.Dragon_Black_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Black_Adult_Solitary, EncounterCreatureConstants.Dragon_Black_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_Adult_Pair, EncounterCreatureConstants.Dragon_Black_Adult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Black_Adult_Family, EncounterCreatureConstants.Dragon_Black_Adult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Black_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Black_MatureAdult_Solitary, EncounterCreatureConstants.Dragon_Black_MatureAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_MatureAdult_Pair, EncounterCreatureConstants.Dragon_Black_MatureAdult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Black_MatureAdult_Family, EncounterCreatureConstants.Dragon_Black_MatureAdult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Black_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Black_Old_Solitary, EncounterCreatureConstants.Dragon_Black_Old, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_Old_Pair, EncounterCreatureConstants.Dragon_Black_Old, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Black_Old_Family, EncounterCreatureConstants.Dragon_Black_Old, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Black_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Black_VeryOld_Solitary, EncounterCreatureConstants.Dragon_Black_VeryOld, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_VeryOld_Pair, EncounterCreatureConstants.Dragon_Black_VeryOld, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Black_VeryOld_Family, EncounterCreatureConstants.Dragon_Black_VeryOld, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Black_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Black_Ancient_Solitary, EncounterCreatureConstants.Dragon_Black_Ancient, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_Ancient_Pair, EncounterCreatureConstants.Dragon_Black_Ancient, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Black_Ancient_Family, EncounterCreatureConstants.Dragon_Black_Ancient, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Black_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Black_Wyrm_Solitary, EncounterCreatureConstants.Dragon_Black_Wyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_Wyrm_Pair, EncounterCreatureConstants.Dragon_Black_Wyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Black_Wyrm_Family, EncounterCreatureConstants.Dragon_Black_Wyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Black_Adult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Black_Wyrmling, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Black_GreatWyrm_Solitary, EncounterCreatureConstants.Dragon_Black_GreatWyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Black_GreatWyrm_Pair, EncounterCreatureConstants.Dragon_Black_GreatWyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Black_GreatWyrm_Family, EncounterCreatureConstants.Dragon_Black_GreatWyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Black_MatureAdult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Black_VeryYoung, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Blue_Wyrmling_Solitary, EncounterCreatureConstants.Dragon_Blue_Wyrmling, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_Wyrmling_Clutch, EncounterCreatureConstants.Dragon_Blue_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Blue_VeryYoung_Solitary, EncounterCreatureConstants.Dragon_Blue_VeryYoung, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_VeryYoung_Clutch, EncounterCreatureConstants.Dragon_Blue_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Blue_Young_Solitary, EncounterCreatureConstants.Dragon_Blue_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_Young_Clutch, EncounterCreatureConstants.Dragon_Blue_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Blue_Juvenile_Solitary, EncounterCreatureConstants.Dragon_Blue_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_Juvenile_Clutch, EncounterCreatureConstants.Dragon_Blue_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Blue_YoungAdult_Solitary, EncounterCreatureConstants.Dragon_Blue_YoungAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_YoungAdult_Clutch, EncounterCreatureConstants.Dragon_Blue_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Blue_Adult_Solitary, EncounterCreatureConstants.Dragon_Blue_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_Adult_Pair, EncounterCreatureConstants.Dragon_Blue_Adult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Blue_Adult_Family, EncounterCreatureConstants.Dragon_Blue_Adult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Blue_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Blue_MatureAdult_Solitary, EncounterCreatureConstants.Dragon_Blue_MatureAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_MatureAdult_Pair, EncounterCreatureConstants.Dragon_Blue_MatureAdult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Blue_MatureAdult_Family, EncounterCreatureConstants.Dragon_Blue_MatureAdult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Blue_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Blue_Old_Solitary, EncounterCreatureConstants.Dragon_Blue_Old, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_Old_Pair, EncounterCreatureConstants.Dragon_Blue_Old, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Blue_Old_Family, EncounterCreatureConstants.Dragon_Blue_Old, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Blue_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Blue_VeryOld_Solitary, EncounterCreatureConstants.Dragon_Blue_VeryOld, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_VeryOld_Pair, EncounterCreatureConstants.Dragon_Blue_VeryOld, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Blue_VeryOld_Family, EncounterCreatureConstants.Dragon_Blue_VeryOld, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Blue_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Blue_Ancient_Solitary, EncounterCreatureConstants.Dragon_Blue_Ancient, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_Ancient_Pair, EncounterCreatureConstants.Dragon_Blue_Ancient, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Blue_Ancient_Family, EncounterCreatureConstants.Dragon_Blue_Ancient, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Blue_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Blue_Wyrm_Solitary, EncounterCreatureConstants.Dragon_Blue_Wyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_Wyrm_Pair, EncounterCreatureConstants.Dragon_Blue_Wyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Blue_Wyrm_Family, EncounterCreatureConstants.Dragon_Blue_Wyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Blue_Adult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Blue_Wyrmling, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Blue_GreatWyrm_Solitary, EncounterCreatureConstants.Dragon_Blue_GreatWyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Blue_GreatWyrm_Pair, EncounterCreatureConstants.Dragon_Blue_GreatWyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Blue_GreatWyrm_Family, EncounterCreatureConstants.Dragon_Blue_GreatWyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Blue_MatureAdult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Blue_VeryYoung, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Bronze_Wyrmling_Solitary, EncounterCreatureConstants.Dragon_Bronze_Wyrmling, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_Wyrmling_Clutch, EncounterCreatureConstants.Dragon_Bronze_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Bronze_VeryYoung_Solitary, EncounterCreatureConstants.Dragon_Bronze_VeryYoung, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_VeryYoung_Clutch, EncounterCreatureConstants.Dragon_Bronze_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Bronze_Young_Solitary, EncounterCreatureConstants.Dragon_Bronze_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_Young_Clutch, EncounterCreatureConstants.Dragon_Bronze_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Bronze_Juvenile_Solitary, EncounterCreatureConstants.Dragon_Bronze_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_Juvenile_Clutch, EncounterCreatureConstants.Dragon_Bronze_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Bronze_YoungAdult_Solitary, EncounterCreatureConstants.Dragon_Bronze_YoungAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_YoungAdult_Clutch, EncounterCreatureConstants.Dragon_Bronze_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Bronze_Adult_Solitary, EncounterCreatureConstants.Dragon_Bronze_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_Adult_Pair, EncounterCreatureConstants.Dragon_Bronze_Adult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Bronze_Adult_Family, EncounterCreatureConstants.Dragon_Bronze_Adult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Bronze_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Bronze_MatureAdult_Solitary, EncounterCreatureConstants.Dragon_Bronze_MatureAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_MatureAdult_Pair, EncounterCreatureConstants.Dragon_Bronze_MatureAdult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Bronze_MatureAdult_Family, EncounterCreatureConstants.Dragon_Bronze_MatureAdult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Bronze_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Bronze_Old_Solitary, EncounterCreatureConstants.Dragon_Bronze_Old, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_Old_Pair, EncounterCreatureConstants.Dragon_Bronze_Old, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Bronze_Old_Family, EncounterCreatureConstants.Dragon_Bronze_Old, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Bronze_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Bronze_VeryOld_Solitary, EncounterCreatureConstants.Dragon_Bronze_VeryOld, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_VeryOld_Pair, EncounterCreatureConstants.Dragon_Bronze_VeryOld, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Bronze_VeryOld_Family, EncounterCreatureConstants.Dragon_Bronze_VeryOld, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Bronze_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Bronze_Ancient_Solitary, EncounterCreatureConstants.Dragon_Bronze_Ancient, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_Ancient_Pair, EncounterCreatureConstants.Dragon_Bronze_Ancient, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Bronze_Ancient_Family, EncounterCreatureConstants.Dragon_Bronze_Ancient, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Bronze_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Bronze_Wyrm_Solitary, EncounterCreatureConstants.Dragon_Bronze_Wyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_Wyrm_Pair, EncounterCreatureConstants.Dragon_Bronze_Wyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Bronze_Wyrm_Family, EncounterCreatureConstants.Dragon_Bronze_Wyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Bronze_Adult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Bronze_Wyrmling, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Bronze_GreatWyrm_Solitary, EncounterCreatureConstants.Dragon_Bronze_GreatWyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Bronze_GreatWyrm_Pair, EncounterCreatureConstants.Dragon_Bronze_GreatWyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Bronze_GreatWyrm_Family, EncounterCreatureConstants.Dragon_Bronze_GreatWyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Bronze_MatureAdult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Bronze_VeryYoung, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Brass_Wyrmling_Solitary, EncounterCreatureConstants.Dragon_Brass_Wyrmling, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_Wyrmling_Clutch, EncounterCreatureConstants.Dragon_Brass_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Brass_VeryYoung_Solitary, EncounterCreatureConstants.Dragon_Brass_VeryYoung, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_VeryYoung_Clutch, EncounterCreatureConstants.Dragon_Brass_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Brass_Young_Solitary, EncounterCreatureConstants.Dragon_Brass_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_Young_Clutch, EncounterCreatureConstants.Dragon_Brass_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Brass_Juvenile_Solitary, EncounterCreatureConstants.Dragon_Brass_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_Juvenile_Clutch, EncounterCreatureConstants.Dragon_Brass_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Brass_YoungAdult_Solitary, EncounterCreatureConstants.Dragon_Brass_YoungAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_YoungAdult_Clutch, EncounterCreatureConstants.Dragon_Brass_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Brass_Adult_Solitary, EncounterCreatureConstants.Dragon_Brass_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_Adult_Pair, EncounterCreatureConstants.Dragon_Brass_Adult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Brass_Adult_Family, EncounterCreatureConstants.Dragon_Brass_Adult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Brass_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Brass_MatureAdult_Solitary, EncounterCreatureConstants.Dragon_Brass_MatureAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_MatureAdult_Pair, EncounterCreatureConstants.Dragon_Brass_MatureAdult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Brass_MatureAdult_Family, EncounterCreatureConstants.Dragon_Brass_MatureAdult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Brass_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Brass_Old_Solitary, EncounterCreatureConstants.Dragon_Brass_Old, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_Old_Pair, EncounterCreatureConstants.Dragon_Brass_Old, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Brass_Old_Family, EncounterCreatureConstants.Dragon_Brass_Old, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Brass_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Brass_VeryOld_Solitary, EncounterCreatureConstants.Dragon_Brass_VeryOld, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_VeryOld_Pair, EncounterCreatureConstants.Dragon_Brass_VeryOld, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Brass_VeryOld_Family, EncounterCreatureConstants.Dragon_Brass_VeryOld, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Brass_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Brass_Ancient_Solitary, EncounterCreatureConstants.Dragon_Brass_Ancient, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_Ancient_Pair, EncounterCreatureConstants.Dragon_Brass_Ancient, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Brass_Ancient_Family, EncounterCreatureConstants.Dragon_Brass_Ancient, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Brass_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Brass_Wyrm_Solitary, EncounterCreatureConstants.Dragon_Brass_Wyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_Wyrm_Pair, EncounterCreatureConstants.Dragon_Brass_Wyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Brass_Wyrm_Family, EncounterCreatureConstants.Dragon_Brass_Wyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Brass_Adult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Brass_Wyrmling, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Brass_GreatWyrm_Solitary, EncounterCreatureConstants.Dragon_Brass_GreatWyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Brass_GreatWyrm_Pair, EncounterCreatureConstants.Dragon_Brass_GreatWyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Brass_GreatWyrm_Family, EncounterCreatureConstants.Dragon_Brass_GreatWyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Brass_MatureAdult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Brass_VeryYoung, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Copper_Wyrmling_Solitary, EncounterCreatureConstants.Dragon_Copper_Wyrmling, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_Wyrmling_Clutch, EncounterCreatureConstants.Dragon_Copper_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Copper_VeryYoung_Solitary, EncounterCreatureConstants.Dragon_Copper_VeryYoung, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_VeryYoung_Clutch, EncounterCreatureConstants.Dragon_Copper_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Copper_Young_Solitary, EncounterCreatureConstants.Dragon_Copper_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_Young_Clutch, EncounterCreatureConstants.Dragon_Copper_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Copper_Juvenile_Solitary, EncounterCreatureConstants.Dragon_Copper_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_Juvenile_Clutch, EncounterCreatureConstants.Dragon_Copper_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Copper_YoungAdult_Solitary, EncounterCreatureConstants.Dragon_Copper_YoungAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_YoungAdult_Clutch, EncounterCreatureConstants.Dragon_Copper_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Copper_Adult_Solitary, EncounterCreatureConstants.Dragon_Copper_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_Adult_Pair, EncounterCreatureConstants.Dragon_Copper_Adult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Copper_Adult_Family, EncounterCreatureConstants.Dragon_Copper_Adult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Copper_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Copper_MatureAdult_Solitary, EncounterCreatureConstants.Dragon_Copper_MatureAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_MatureAdult_Pair, EncounterCreatureConstants.Dragon_Copper_MatureAdult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Copper_MatureAdult_Family, EncounterCreatureConstants.Dragon_Copper_MatureAdult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Copper_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Copper_Old_Solitary, EncounterCreatureConstants.Dragon_Copper_Old, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_Old_Pair, EncounterCreatureConstants.Dragon_Copper_Old, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Copper_Old_Family, EncounterCreatureConstants.Dragon_Copper_Old, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Copper_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Copper_VeryOld_Solitary, EncounterCreatureConstants.Dragon_Copper_VeryOld, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_VeryOld_Pair, EncounterCreatureConstants.Dragon_Copper_VeryOld, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Copper_VeryOld_Family, EncounterCreatureConstants.Dragon_Copper_VeryOld, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Copper_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Copper_Ancient_Solitary, EncounterCreatureConstants.Dragon_Copper_Ancient, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_Ancient_Pair, EncounterCreatureConstants.Dragon_Copper_Ancient, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Copper_Ancient_Family, EncounterCreatureConstants.Dragon_Copper_Ancient, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Copper_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Copper_Wyrm_Solitary, EncounterCreatureConstants.Dragon_Copper_Wyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_Wyrm_Pair, EncounterCreatureConstants.Dragon_Copper_Wyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Copper_Wyrm_Family, EncounterCreatureConstants.Dragon_Copper_Wyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Copper_Adult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Copper_Wyrmling, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Copper_GreatWyrm_Solitary, EncounterCreatureConstants.Dragon_Copper_GreatWyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Copper_GreatWyrm_Pair, EncounterCreatureConstants.Dragon_Copper_GreatWyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Copper_GreatWyrm_Family, EncounterCreatureConstants.Dragon_Copper_GreatWyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Copper_MatureAdult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Copper_VeryYoung, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Green_Wyrmling_Solitary, EncounterCreatureConstants.Dragon_Green_Wyrmling, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_Wyrmling_Clutch, EncounterCreatureConstants.Dragon_Green_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Green_VeryYoung_Solitary, EncounterCreatureConstants.Dragon_Green_VeryYoung, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_VeryYoung_Clutch, EncounterCreatureConstants.Dragon_Green_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Green_Young_Solitary, EncounterCreatureConstants.Dragon_Green_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_Young_Clutch, EncounterCreatureConstants.Dragon_Green_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Green_Juvenile_Solitary, EncounterCreatureConstants.Dragon_Green_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_Juvenile_Clutch, EncounterCreatureConstants.Dragon_Green_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Green_YoungAdult_Solitary, EncounterCreatureConstants.Dragon_Green_YoungAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_YoungAdult_Clutch, EncounterCreatureConstants.Dragon_Green_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Green_Adult_Solitary, EncounterCreatureConstants.Dragon_Green_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_Adult_Pair, EncounterCreatureConstants.Dragon_Green_Adult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Green_Adult_Family, EncounterCreatureConstants.Dragon_Green_Adult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Green_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Green_MatureAdult_Solitary, EncounterCreatureConstants.Dragon_Green_MatureAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_MatureAdult_Pair, EncounterCreatureConstants.Dragon_Green_MatureAdult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Green_MatureAdult_Family, EncounterCreatureConstants.Dragon_Green_MatureAdult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Green_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Green_Old_Solitary, EncounterCreatureConstants.Dragon_Green_Old, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_Old_Pair, EncounterCreatureConstants.Dragon_Green_Old, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Green_Old_Family, EncounterCreatureConstants.Dragon_Green_Old, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Green_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Green_VeryOld_Solitary, EncounterCreatureConstants.Dragon_Green_VeryOld, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_VeryOld_Pair, EncounterCreatureConstants.Dragon_Green_VeryOld, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Green_VeryOld_Family, EncounterCreatureConstants.Dragon_Green_VeryOld, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Green_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Green_Ancient_Solitary, EncounterCreatureConstants.Dragon_Green_Ancient, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_Ancient_Pair, EncounterCreatureConstants.Dragon_Green_Ancient, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Green_Ancient_Family, EncounterCreatureConstants.Dragon_Green_Ancient, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Green_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Green_Wyrm_Solitary, EncounterCreatureConstants.Dragon_Green_Wyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_Wyrm_Pair, EncounterCreatureConstants.Dragon_Green_Wyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Green_Wyrm_Family, EncounterCreatureConstants.Dragon_Green_Wyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Green_Adult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Green_Wyrmling, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Green_GreatWyrm_Solitary, EncounterCreatureConstants.Dragon_Green_GreatWyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Green_GreatWyrm_Pair, EncounterCreatureConstants.Dragon_Green_GreatWyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Green_GreatWyrm_Family, EncounterCreatureConstants.Dragon_Green_GreatWyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Green_MatureAdult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Green_VeryYoung, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Gold_Wyrmling_Solitary, EncounterCreatureConstants.Dragon_Gold_Wyrmling, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_Wyrmling_Clutch, EncounterCreatureConstants.Dragon_Gold_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Gold_VeryYoung_Solitary, EncounterCreatureConstants.Dragon_Gold_VeryYoung, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_VeryYoung_Clutch, EncounterCreatureConstants.Dragon_Gold_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Gold_Young_Solitary, EncounterCreatureConstants.Dragon_Gold_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_Young_Clutch, EncounterCreatureConstants.Dragon_Gold_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Gold_Juvenile_Solitary, EncounterCreatureConstants.Dragon_Gold_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_Juvenile_Clutch, EncounterCreatureConstants.Dragon_Gold_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Gold_YoungAdult_Solitary, EncounterCreatureConstants.Dragon_Gold_YoungAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_YoungAdult_Clutch, EncounterCreatureConstants.Dragon_Gold_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Gold_Adult_Solitary, EncounterCreatureConstants.Dragon_Gold_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_Adult_Pair, EncounterCreatureConstants.Dragon_Gold_Adult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Gold_Adult_Family, EncounterCreatureConstants.Dragon_Gold_Adult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Gold_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Gold_MatureAdult_Solitary, EncounterCreatureConstants.Dragon_Gold_MatureAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_MatureAdult_Pair, EncounterCreatureConstants.Dragon_Gold_MatureAdult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Gold_MatureAdult_Family, EncounterCreatureConstants.Dragon_Gold_MatureAdult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Gold_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Gold_Old_Solitary, EncounterCreatureConstants.Dragon_Gold_Old, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_Old_Pair, EncounterCreatureConstants.Dragon_Gold_Old, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Gold_Old_Family, EncounterCreatureConstants.Dragon_Gold_Old, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Gold_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Gold_VeryOld_Solitary, EncounterCreatureConstants.Dragon_Gold_VeryOld, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_VeryOld_Pair, EncounterCreatureConstants.Dragon_Gold_VeryOld, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Gold_VeryOld_Family, EncounterCreatureConstants.Dragon_Gold_VeryOld, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Gold_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Gold_Ancient_Solitary, EncounterCreatureConstants.Dragon_Gold_Ancient, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_Ancient_Pair, EncounterCreatureConstants.Dragon_Gold_Ancient, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Gold_Ancient_Family, EncounterCreatureConstants.Dragon_Gold_Ancient, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Gold_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Gold_Wyrm_Solitary, EncounterCreatureConstants.Dragon_Gold_Wyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_Wyrm_Pair, EncounterCreatureConstants.Dragon_Gold_Wyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Gold_Wyrm_Family, EncounterCreatureConstants.Dragon_Gold_Wyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Gold_Adult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Gold_Wyrmling, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Gold_GreatWyrm_Solitary, EncounterCreatureConstants.Dragon_Gold_GreatWyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Gold_GreatWyrm_Pair, EncounterCreatureConstants.Dragon_Gold_GreatWyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Gold_GreatWyrm_Family, EncounterCreatureConstants.Dragon_Gold_GreatWyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Gold_MatureAdult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Gold_VeryYoung, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Red_Wyrmling_Solitary, EncounterCreatureConstants.Dragon_Red_Wyrmling, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_Wyrmling_Clutch, EncounterCreatureConstants.Dragon_Red_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Red_VeryYoung_Solitary, EncounterCreatureConstants.Dragon_Red_VeryYoung, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_VeryYoung_Clutch, EncounterCreatureConstants.Dragon_Red_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Red_Young_Solitary, EncounterCreatureConstants.Dragon_Red_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_Young_Clutch, EncounterCreatureConstants.Dragon_Red_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Red_Juvenile_Solitary, EncounterCreatureConstants.Dragon_Red_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_Juvenile_Clutch, EncounterCreatureConstants.Dragon_Red_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Red_YoungAdult_Solitary, EncounterCreatureConstants.Dragon_Red_YoungAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_YoungAdult_Clutch, EncounterCreatureConstants.Dragon_Red_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Red_Adult_Solitary, EncounterCreatureConstants.Dragon_Red_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_Adult_Pair, EncounterCreatureConstants.Dragon_Red_Adult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Red_Adult_Family, EncounterCreatureConstants.Dragon_Red_Adult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Red_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Red_MatureAdult_Solitary, EncounterCreatureConstants.Dragon_Red_MatureAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_MatureAdult_Pair, EncounterCreatureConstants.Dragon_Red_MatureAdult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Red_MatureAdult_Family, EncounterCreatureConstants.Dragon_Red_MatureAdult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Red_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Red_Old_Solitary, EncounterCreatureConstants.Dragon_Red_Old, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_Old_Pair, EncounterCreatureConstants.Dragon_Red_Old, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Red_Old_Family, EncounterCreatureConstants.Dragon_Red_Old, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Red_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Red_VeryOld_Solitary, EncounterCreatureConstants.Dragon_Red_VeryOld, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_VeryOld_Pair, EncounterCreatureConstants.Dragon_Red_VeryOld, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Red_VeryOld_Family, EncounterCreatureConstants.Dragon_Red_VeryOld, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Red_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Red_Ancient_Solitary, EncounterCreatureConstants.Dragon_Red_Ancient, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_Ancient_Pair, EncounterCreatureConstants.Dragon_Red_Ancient, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Red_Ancient_Family, EncounterCreatureConstants.Dragon_Red_Ancient, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Red_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Red_Wyrm_Solitary, EncounterCreatureConstants.Dragon_Red_Wyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_Wyrm_Pair, EncounterCreatureConstants.Dragon_Red_Wyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Red_Wyrm_Family, EncounterCreatureConstants.Dragon_Red_Wyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Red_Adult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Red_Wyrmling, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Red_GreatWyrm_Solitary, EncounterCreatureConstants.Dragon_Red_GreatWyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Red_GreatWyrm_Pair, EncounterCreatureConstants.Dragon_Red_GreatWyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Red_GreatWyrm_Family, EncounterCreatureConstants.Dragon_Red_GreatWyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Red_MatureAdult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Red_VeryYoung, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Silver_Wyrmling_Solitary, EncounterCreatureConstants.Dragon_Silver_Wyrmling, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_Wyrmling_Clutch, EncounterCreatureConstants.Dragon_Silver_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Silver_VeryYoung_Solitary, EncounterCreatureConstants.Dragon_Silver_VeryYoung, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_VeryYoung_Clutch, EncounterCreatureConstants.Dragon_Silver_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Silver_Young_Solitary, EncounterCreatureConstants.Dragon_Silver_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_Young_Clutch, EncounterCreatureConstants.Dragon_Silver_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Silver_Juvenile_Solitary, EncounterCreatureConstants.Dragon_Silver_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_Juvenile_Clutch, EncounterCreatureConstants.Dragon_Silver_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Silver_YoungAdult_Solitary, EncounterCreatureConstants.Dragon_Silver_YoungAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_YoungAdult_Clutch, EncounterCreatureConstants.Dragon_Silver_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Silver_Adult_Solitary, EncounterCreatureConstants.Dragon_Silver_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_Adult_Pair, EncounterCreatureConstants.Dragon_Silver_Adult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Silver_Adult_Family, EncounterCreatureConstants.Dragon_Silver_Adult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Silver_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Silver_MatureAdult_Solitary, EncounterCreatureConstants.Dragon_Silver_MatureAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_MatureAdult_Pair, EncounterCreatureConstants.Dragon_Silver_MatureAdult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Silver_MatureAdult_Family, EncounterCreatureConstants.Dragon_Silver_MatureAdult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Silver_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Silver_Old_Solitary, EncounterCreatureConstants.Dragon_Silver_Old, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_Old_Pair, EncounterCreatureConstants.Dragon_Silver_Old, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Silver_Old_Family, EncounterCreatureConstants.Dragon_Silver_Old, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Silver_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Silver_VeryOld_Solitary, EncounterCreatureConstants.Dragon_Silver_VeryOld, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_VeryOld_Pair, EncounterCreatureConstants.Dragon_Silver_VeryOld, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Silver_VeryOld_Family, EncounterCreatureConstants.Dragon_Silver_VeryOld, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Silver_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Silver_Ancient_Solitary, EncounterCreatureConstants.Dragon_Silver_Ancient, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_Ancient_Pair, EncounterCreatureConstants.Dragon_Silver_Ancient, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Silver_Ancient_Family, EncounterCreatureConstants.Dragon_Silver_Ancient, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Silver_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_Silver_Wyrm_Solitary, EncounterCreatureConstants.Dragon_Silver_Wyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_Wyrm_Pair, EncounterCreatureConstants.Dragon_Silver_Wyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Silver_Wyrm_Family, EncounterCreatureConstants.Dragon_Silver_Wyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Silver_Adult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Silver_Wyrmling, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_Silver_GreatWyrm_Solitary, EncounterCreatureConstants.Dragon_Silver_GreatWyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_Silver_GreatWyrm_Pair, EncounterCreatureConstants.Dragon_Silver_GreatWyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_Silver_GreatWyrm_Family, EncounterCreatureConstants.Dragon_Silver_GreatWyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_Silver_MatureAdult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_Silver_VeryYoung, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_White_Wyrmling_Solitary, EncounterCreatureConstants.Dragon_White_Wyrmling, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_Wyrmling_Clutch, EncounterCreatureConstants.Dragon_White_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_White_VeryYoung_Solitary, EncounterCreatureConstants.Dragon_White_VeryYoung, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_VeryYoung_Clutch, EncounterCreatureConstants.Dragon_White_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_White_Young_Solitary, EncounterCreatureConstants.Dragon_White_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_Young_Clutch, EncounterCreatureConstants.Dragon_White_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_White_Juvenile_Solitary, EncounterCreatureConstants.Dragon_White_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_Juvenile_Clutch, EncounterCreatureConstants.Dragon_White_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_White_YoungAdult_Solitary, EncounterCreatureConstants.Dragon_White_YoungAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_YoungAdult_Clutch, EncounterCreatureConstants.Dragon_White_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_White_Adult_Solitary, EncounterCreatureConstants.Dragon_White_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_Adult_Pair, EncounterCreatureConstants.Dragon_White_Adult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_White_Adult_Family, EncounterCreatureConstants.Dragon_White_Adult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_White_Wyrmling, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_White_MatureAdult_Solitary, EncounterCreatureConstants.Dragon_White_MatureAdult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_MatureAdult_Pair, EncounterCreatureConstants.Dragon_White_MatureAdult, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_White_MatureAdult_Family, EncounterCreatureConstants.Dragon_White_MatureAdult, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_White_VeryYoung, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_White_Old_Solitary, EncounterCreatureConstants.Dragon_White_Old, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_Old_Pair, EncounterCreatureConstants.Dragon_White_Old, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_White_Old_Family, EncounterCreatureConstants.Dragon_White_Old, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_White_Young, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_White_VeryOld_Solitary, EncounterCreatureConstants.Dragon_White_VeryOld, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_VeryOld_Pair, EncounterCreatureConstants.Dragon_White_VeryOld, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_White_VeryOld_Family, EncounterCreatureConstants.Dragon_White_VeryOld, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_White_Juvenile, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_White_Ancient_Solitary, EncounterCreatureConstants.Dragon_White_Ancient, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_Ancient_Pair, EncounterCreatureConstants.Dragon_White_Ancient, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_White_Ancient_Family, EncounterCreatureConstants.Dragon_White_Ancient, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_White_YoungAdult, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Dragon_White_Wyrm_Solitary, EncounterCreatureConstants.Dragon_White_Wyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_Wyrm_Pair, EncounterCreatureConstants.Dragon_White_Wyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_White_Wyrm_Family, EncounterCreatureConstants.Dragon_White_Wyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_White_Adult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_White_Wyrmling, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dragon_White_GreatWyrm_Solitary, EncounterCreatureConstants.Dragon_White_GreatWyrm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragon_White_GreatWyrm_Pair, EncounterCreatureConstants.Dragon_White_GreatWyrm, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragon_White_GreatWyrm_Family, EncounterCreatureConstants.Dragon_White_GreatWyrm, AmountConstants.Range1To2,
            EncounterCreatureConstants.Dragon_White_MatureAdult, AmountConstants.Range2To5,
            EncounterCreatureConstants.Dragon_White_VeryYoung, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.DragonTurtle_Solitary, EncounterCreatureConstants.DragonTurtle, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragonne_Solitary, EncounterCreatureConstants.Dragonne, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dragonne_Pair, EncounterCreatureConstants.Dragonne, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dragonne_Pride, EncounterCreatureConstants.Dragonne, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Dretch_Solitary, EncounterCreatureConstants.Dretch, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dretch_Pair, EncounterCreatureConstants.Dretch, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Dretch_Gang, EncounterCreatureConstants.Dretch, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Dretch_Crowd, EncounterCreatureConstants.Dretch, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Dretch_Mob, EncounterCreatureConstants.Dretch, AmountConstants.Range10To40)]
        [TestCase(EncounterConstants.Drider_Solitary, EncounterCreatureConstants.Drider, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Drider_Pair, EncounterCreatureConstants.Drider, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Drider_Troupe, EncounterCreatureConstants.Drider, AmountConstants.Range1To2,
            EncounterCreatureConstants.Spider_Monstrous_Medium, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Drow_Squad, EncounterCreatureConstants.Drow_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Drow_Patrol, EncounterCreatureConstants.Drow_Warrior, AmountConstants.Range5To8,
            EncounterCreatureConstants.Drow_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Drow_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Drow_Band, EncounterCreatureConstants.Drow_Warrior, AmountConstants.Range20To50,
            EncounterCreatureConstants.Drow_Noncombatant, AmountConstants.Range2To5,
            EncounterCreatureConstants.Drow_Sergeant, AmountConstants.Range4To10,
            EncounterCreatureConstants.Drow_Lieutenant, AmountConstants.Range2To8,
            EncounterCreatureConstants.Drow_Captain, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Dryad_Solitary, EncounterCreatureConstants.Dryad, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dryad_Grove, EncounterCreatureConstants.Dryad, AmountConstants.Range4To7)]
        [TestCase(EncounterConstants.Duergar_Team, EncounterCreatureConstants.Duergar_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Duergar_Squad, EncounterCreatureConstants.Duergar_Warrior, AmountConstants.Range9To16,
            EncounterCreatureConstants.Duergar_Sergeant, AmountConstants.Range3,
            EncounterCreatureConstants.Duergar_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Duergar_Clan, EncounterCreatureConstants.Duergar_Warrior, AmountConstants.Range20To80,
            EncounterCreatureConstants.Duergar_Noncombatant, AmountConstants.Range5To20,
            EncounterCreatureConstants.Duergar_Sergeant, AmountConstants.Range4To16,
            EncounterCreatureConstants.Duergar_Lieutenant, AmountConstants.Range3To6,
            EncounterCreatureConstants.Duergar_Captain, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Dwarf_Deep_Team, EncounterCreatureConstants.Dwarf_Deep_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Dwarf_Deep_Squad, EncounterCreatureConstants.Dwarf_Deep_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Dwarf_Deep_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Dwarf_Deep_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dwarf_Deep_Clan, EncounterCreatureConstants.Dwarf_Deep_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Dwarf_Deep_Noncombatant, AmountConstants.Range9To30,
            EncounterCreatureConstants.Dwarf_Deep_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Dwarf_Deep_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Dwarf_Deep_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Dwarf_Hill_Team, EncounterCreatureConstants.Dwarf_Hill_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Dwarf_Hill_Squad, EncounterCreatureConstants.Dwarf_Hill_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Dwarf_Hill_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Dwarf_Hill_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dwarf_Hill_Clan, EncounterCreatureConstants.Dwarf_Hill_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Dwarf_Hill_Noncombatant, AmountConstants.Range9To30,
            EncounterCreatureConstants.Dwarf_Hill_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Dwarf_Hill_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Dwarf_Hill_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Dwarf_Mountain_Team, EncounterCreatureConstants.Dwarf_Mountain_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Dwarf_Mountain_Squad, EncounterCreatureConstants.Dwarf_Mountain_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Dwarf_Mountain_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Dwarf_Mountain_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Dwarf_Mountain_Clan, EncounterCreatureConstants.Dwarf_Mountain_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Dwarf_Mountain_Noncombatant, AmountConstants.Range9To30,
            EncounterCreatureConstants.Dwarf_Mountain_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Dwarf_Mountain_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Dwarf_Mountain_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Eagle_Solitary, EncounterCreatureConstants.Eagle, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Eagle_Pair, EncounterCreatureConstants.Eagle, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Eagle_Giant_Solitary, EncounterCreatureConstants.Eagle_Giant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Eagle_Giant_Pair, EncounterCreatureConstants.Eagle_Giant, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Eagle_Giant_Eyrie, EncounterCreatureConstants.Eagle_Giant, AmountConstants.Range5To12)]
        [TestCase(EncounterConstants.Efreeti_Solitary, EncounterCreatureConstants.Efreeti, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Efreeti_Company, EncounterCreatureConstants.Efreeti, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Efreeti_Band, EncounterCreatureConstants.Efreeti, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Elasmosaurus_Solitary, EncounterCreatureConstants.Elasmosaurus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elasmosaurus_Pair, EncounterCreatureConstants.Elasmosaurus, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Elasmosaurus_Herd, EncounterCreatureConstants.Elasmosaurus, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Elemental_Air_Small_Solitary, EncounterCreatureConstants.Elemental_Air_Small, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Air_Medium_Solitary, EncounterCreatureConstants.Elemental_Air_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Air_Large_Solitary, EncounterCreatureConstants.Elemental_Air_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Air_Huge_Solitary, EncounterCreatureConstants.Elemental_Air_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Air_Greater_Solitary, EncounterCreatureConstants.Elemental_Air_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Air_Elder_Solitary, EncounterCreatureConstants.Elemental_Air_Elder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Earth_Small_Solitary, EncounterCreatureConstants.Elemental_Earth_Small, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Earth_Medium_Solitary, EncounterCreatureConstants.Elemental_Earth_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Earth_Large_Solitary, EncounterCreatureConstants.Elemental_Earth_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Earth_Huge_Solitary, EncounterCreatureConstants.Elemental_Earth_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Earth_Greater_Solitary, EncounterCreatureConstants.Elemental_Earth_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Earth_Elder_Solitary, EncounterCreatureConstants.Elemental_Earth_Elder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Fire_Small_Solitary, EncounterCreatureConstants.Elemental_Fire_Small, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Fire_Medium_Solitary, EncounterCreatureConstants.Elemental_Fire_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Fire_Large_Solitary, EncounterCreatureConstants.Elemental_Fire_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Fire_Huge_Solitary, EncounterCreatureConstants.Elemental_Fire_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Fire_Greater_Solitary, EncounterCreatureConstants.Elemental_Fire_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Fire_Elder_Solitary, EncounterCreatureConstants.Elemental_Fire_Elder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Water_Small_Solitary, EncounterCreatureConstants.Elemental_Water_Small, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Water_Medium_Solitary, EncounterCreatureConstants.Elemental_Water_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Water_Large_Solitary, EncounterCreatureConstants.Elemental_Water_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Water_Huge_Solitary, EncounterCreatureConstants.Elemental_Water_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Water_Greater_Solitary, EncounterCreatureConstants.Elemental_Water_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elemental_Water_Elder_Solitary, EncounterCreatureConstants.Elemental_Water_Elder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elephant_Solitary, EncounterCreatureConstants.Elephant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elephant_Herd, EncounterCreatureConstants.Elephant, AmountConstants.Range6To30)]
        [TestCase(EncounterConstants.Elf_Aquatic_Squad, EncounterCreatureConstants.Elf_Aquatic_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Elf_Aquatic_Company, EncounterCreatureConstants.Elf_Aquatic_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Elf_Aquatic_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Elf_Aquatic_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elf_Aquatic_Band, EncounterCreatureConstants.Elf_Aquatic_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Elf_Aquatic_Noncombatant, AmountConstants.Range6To20,
            EncounterCreatureConstants.Elf_Aquatic_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Elf_Aquatic_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Elf_Aquatic_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Elf_Gray_Squad, EncounterCreatureConstants.Elf_Gray_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Elf_Gray_Company, EncounterCreatureConstants.Elf_Gray_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Elf_Gray_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Elf_Gray_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elf_Gray_Band, EncounterCreatureConstants.Elf_Gray_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Elf_Gray_Noncombatant, AmountConstants.Range6To20,
            EncounterCreatureConstants.Elf_Gray_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Elf_Gray_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Elf_Gray_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Elf_Half_Squad, EncounterCreatureConstants.Elf_Half_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Elf_Half_Company, EncounterCreatureConstants.Elf_Half_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Elf_Half_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Elf_Half_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elf_Half_Band, EncounterCreatureConstants.Elf_Half_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Elf_Half_Noncombatant, AmountConstants.Range6To20,
            EncounterCreatureConstants.Elf_Half_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Elf_Half_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Elf_Half_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Elf_High_Squad, EncounterCreatureConstants.Elf_High_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Elf_High_Company, EncounterCreatureConstants.Elf_High_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Elf_High_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Elf_High_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elf_High_Band, EncounterCreatureConstants.Elf_High_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Elf_High_Noncombatant, AmountConstants.Range6To20,
            EncounterCreatureConstants.Elf_High_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Elf_High_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Elf_High_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Elf_Wild_Squad, EncounterCreatureConstants.Elf_Wild_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Elf_Wild_Company, EncounterCreatureConstants.Elf_Wild_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Elf_Wild_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Elf_Wild_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elf_Wild_Band, EncounterCreatureConstants.Elf_Wild_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Elf_Wild_Noncombatant, AmountConstants.Range6To20,
            EncounterCreatureConstants.Elf_Wild_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Elf_Wild_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Elf_Wild_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Elf_Wood_Squad, EncounterCreatureConstants.Elf_Wood_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Elf_Wood_Company, EncounterCreatureConstants.Elf_Wood_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Elf_Wood_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Elf_Wood_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Elf_Wood_Band, EncounterCreatureConstants.Elf_Wood_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Elf_Wood_Noncombatant, AmountConstants.Range6To20,
            EncounterCreatureConstants.Elf_Wood_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Elf_Wood_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Elf_Wood_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Erinyes_Solitary, EncounterCreatureConstants.Erinyes, AmountConstants.Range1)]
        [TestCase(EncounterConstants.EtherealFilcher_Solitary, EncounterCreatureConstants.EtherealFilcher, AmountConstants.Range1)]
        [TestCase(EncounterConstants.EtherealMarauder_Solitary, EncounterCreatureConstants.EtherealMarauder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ettercap_Solitary, EncounterCreatureConstants.Ettercap, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ettercap_Pair, EncounterCreatureConstants.Ettercap, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Ettercap_Troupe, EncounterCreatureConstants.Ettercap, AmountConstants.Range1To2,
            EncounterCreatureConstants.Spider_Monstrous_Medium, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ettin_Solitary, EncounterCreatureConstants.Ettin, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ettin_Gang, EncounterCreatureConstants.Ettin, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ettin_Troupe, EncounterCreatureConstants.Ettin, AmountConstants.Range1To2,
            EncounterCreatureConstants.Bear_Brown, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Ettin_Band, EncounterCreatureConstants.Ettin, AmountConstants.Range3To5,
            EncounterCreatureConstants.Bear_Brown, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Ettin_Colony_WithOrcs, EncounterCreatureConstants.Ettin, AmountConstants.Range3To5,
            EncounterCreatureConstants.Bear_Brown, AmountConstants.Range1To2,
            EncounterCreatureConstants.Orc_Warrior, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ettin_Colony_WithGoblins, EncounterCreatureConstants.Ettin, AmountConstants.Range3To5,
            EncounterCreatureConstants.Bear_Brown, AmountConstants.Range1To2,
            EncounterCreatureConstants.Goblin_Warrior, AmountConstants.Range9To16)]
        [TestCase(EncounterConstants.Expert_Artisan_Level1_Solitary, EncounterCreatureConstants.Expert_Artisan_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level2_Solitary, EncounterCreatureConstants.Expert_Artisan_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level3_Solitary, EncounterCreatureConstants.Expert_Artisan_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level4_Solitary, EncounterCreatureConstants.Expert_Artisan_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level5_Solitary, EncounterCreatureConstants.Expert_Artisan_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level6_Solitary, EncounterCreatureConstants.Expert_Artisan_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level7_Solitary, EncounterCreatureConstants.Expert_Artisan_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level8_Solitary, EncounterCreatureConstants.Expert_Artisan_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level9_Solitary, EncounterCreatureConstants.Expert_Artisan_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level10_Solitary, EncounterCreatureConstants.Expert_Artisan_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level11_Solitary, EncounterCreatureConstants.Expert_Artisan_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level12_Solitary, EncounterCreatureConstants.Expert_Artisan_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level13_Solitary, EncounterCreatureConstants.Expert_Artisan_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level14_Solitary, EncounterCreatureConstants.Expert_Artisan_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level15_Solitary, EncounterCreatureConstants.Expert_Artisan_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level16_Solitary, EncounterCreatureConstants.Expert_Artisan_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level17_Solitary, EncounterCreatureConstants.Expert_Artisan_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level18_Solitary, EncounterCreatureConstants.Expert_Artisan_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level19_Solitary, EncounterCreatureConstants.Expert_Artisan_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Expert_Artisan_Level20_Solitary, EncounterCreatureConstants.Expert_Artisan_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.FireBeetle_Giant_Cluster, EncounterCreatureConstants.FireBeetle_Giant, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.FireBeetle_Giant_Colony, EncounterCreatureConstants.FireBeetle_Giant, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.FireBeetle_Giant_Celestial_Cluster, EncounterCreatureConstants.FireBeetle_Giant_Celestial, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.FireBeetle_Giant_Celestial_Colony, EncounterCreatureConstants.FireBeetle_Giant_Celestial, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.FormianWorker_Team, EncounterCreatureConstants.FormianWorker, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.FormianWorker_Crew, EncounterCreatureConstants.FormianWorker, AmountConstants.Range7To18)]
        [TestCase(EncounterConstants.FormianWarrior_Solitary, EncounterCreatureConstants.FormianWarrior, AmountConstants.Range1)]
        [TestCase(EncounterConstants.FormianWarrior_Team, EncounterCreatureConstants.FormianWarrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.FormianWarrior_Troop, EncounterCreatureConstants.FormianWarrior, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.FormianTaskmaster_Solitary, EncounterCreatureConstants.FormianTaskmaster, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.FormianTaskmaster_ConscriptionTeam, EncounterCreatureConstants.FormianTaskmaster, AmountConstants.Range2To4,
            EncounterCreatureConstants.DominatedCreature_CR4, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.FormianMyrmarch_Solitary, EncounterCreatureConstants.FormianMyrmarch, AmountConstants.Range1)]
        [TestCase(EncounterConstants.FormianMyrmarch_Team, EncounterCreatureConstants.FormianMyrmarch, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.FormianMyrmarch_Platoon, EncounterCreatureConstants.FormianMyrmarch, AmountConstants.Range1,
            EncounterCreatureConstants.FormianWorker, AmountConstants.Range7To18,
            EncounterCreatureConstants.FormianWarrior, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.FormianQueen_Hive, EncounterCreatureConstants.FormianQueen, AmountConstants.Range1,
            EncounterCreatureConstants.FormianWorker, AmountConstants.Range100To400,
            EncounterCreatureConstants.FormianWarrior, AmountConstants.Range11To40,
            EncounterCreatureConstants.FormianTaskmaster, AmountConstants.Range4To7,
            EncounterCreatureConstants.DominatedCreature_CR4, AmountConstants.Range4To7,
            EncounterCreatureConstants.FormianMyrmarch, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.FrostWorm_Solitary, EncounterCreatureConstants.FrostWorm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Gargoyle_Solitary, EncounterCreatureConstants.Gargoyle, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Gargoyle_Pair, EncounterCreatureConstants.Gargoyle, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Gargoyle_Wing, EncounterCreatureConstants.Gargoyle, AmountConstants.Range5To16)]
        [TestCase(EncounterConstants.Gargoyle_Kapoacinth_Solitary, EncounterCreatureConstants.Gargoyle_Kapoacinth, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Gargoyle_Kapoacinth_Pair, EncounterCreatureConstants.Gargoyle_Kapoacinth, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Gargoyle_Kapoacinth_Wing, EncounterCreatureConstants.Gargoyle_Kapoacinth, AmountConstants.Range5To16)]
        [TestCase(EncounterConstants.GelatinousCube_Solitary, EncounterCreatureConstants.GelatinousCube, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghaele_Solitary, EncounterCreatureConstants.Ghaele, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghaele_Pair, EncounterCreatureConstants.Ghaele, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Ghaele_Squad, EncounterCreatureConstants.Ghaele, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Ghoul_Solitary, EncounterCreatureConstants.Ghoul, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghoul_Gang, EncounterCreatureConstants.Ghoul, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghoul_Pack, EncounterCreatureConstants.Ghoul, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghoul_Lacedon_Solitary, EncounterCreatureConstants.Ghoul_Lacedon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghoul_Lacedon_Gang, EncounterCreatureConstants.Ghoul_Lacedon, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghoul_Lacedon_Pack, EncounterCreatureConstants.Ghoul_Lacedon, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghast_Solitary, EncounterCreatureConstants.Ghoul_Ghast, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghast_Gang, EncounterCreatureConstants.Ghoul_Ghast, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghast_Pack, EncounterCreatureConstants.Ghoul_Ghast, AmountConstants.Range2To4,
            EncounterCreatureConstants.Ghoul, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level1_Solitary, EncounterCreatureConstants.Ghost_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level2_Solitary, EncounterCreatureConstants.Ghost_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level3_Solitary, EncounterCreatureConstants.Ghost_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level4_Solitary, EncounterCreatureConstants.Ghost_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level5_Solitary, EncounterCreatureConstants.Ghost_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level6_Solitary, EncounterCreatureConstants.Ghost_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level7_Solitary, EncounterCreatureConstants.Ghost_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level8_Solitary, EncounterCreatureConstants.Ghost_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level9_Solitary, EncounterCreatureConstants.Ghost_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level10_Solitary, EncounterCreatureConstants.Ghost_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level11_Solitary, EncounterCreatureConstants.Ghost_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level12_Solitary, EncounterCreatureConstants.Ghost_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level13_Solitary, EncounterCreatureConstants.Ghost_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level14_Solitary, EncounterCreatureConstants.Ghost_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level15_Solitary, EncounterCreatureConstants.Ghost_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level16_Solitary, EncounterCreatureConstants.Ghost_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level17_Solitary, EncounterCreatureConstants.Ghost_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level18_Solitary, EncounterCreatureConstants.Ghost_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level19_Solitary, EncounterCreatureConstants.Ghost_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level20_Solitary, EncounterCreatureConstants.Ghost_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ghost_Level1_Gang, EncounterCreatureConstants.Ghost_Level1, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level2_Gang, EncounterCreatureConstants.Ghost_Level2, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level3_Gang, EncounterCreatureConstants.Ghost_Level3, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level4_Gang, EncounterCreatureConstants.Ghost_Level4, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level5_Gang, EncounterCreatureConstants.Ghost_Level5, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level6_Gang, EncounterCreatureConstants.Ghost_Level6, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level7_Gang, EncounterCreatureConstants.Ghost_Level7, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level8_Gang, EncounterCreatureConstants.Ghost_Level8, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level9_Gang, EncounterCreatureConstants.Ghost_Level9, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level10_Gang, EncounterCreatureConstants.Ghost_Level10, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level11_Gang, EncounterCreatureConstants.Ghost_Level11, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level12_Gang, EncounterCreatureConstants.Ghost_Level12, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level13_Gang, EncounterCreatureConstants.Ghost_Level13, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level14_Gang, EncounterCreatureConstants.Ghost_Level14, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level15_Gang, EncounterCreatureConstants.Ghost_Level15, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level16_Gang, EncounterCreatureConstants.Ghost_Level16, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level17_Gang, EncounterCreatureConstants.Ghost_Level17, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level18_Gang, EncounterCreatureConstants.Ghost_Level18, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level19_Gang, EncounterCreatureConstants.Ghost_Level19, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level20_Gang, EncounterCreatureConstants.Ghost_Level20, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ghost_Level1_Mob, EncounterCreatureConstants.Ghost_Level1, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level2_Mob, EncounterCreatureConstants.Ghost_Level2, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level3_Mob, EncounterCreatureConstants.Ghost_Level3, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level4_Mob, EncounterCreatureConstants.Ghost_Level4, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level5_Mob, EncounterCreatureConstants.Ghost_Level5, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level6_Mob, EncounterCreatureConstants.Ghost_Level6, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level7_Mob, EncounterCreatureConstants.Ghost_Level7, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level8_Mob, EncounterCreatureConstants.Ghost_Level8, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level9_Mob, EncounterCreatureConstants.Ghost_Level9, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level10_Mob, EncounterCreatureConstants.Ghost_Level10, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level11_Mob, EncounterCreatureConstants.Ghost_Level11, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level12_Mob, EncounterCreatureConstants.Ghost_Level12, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level13_Mob, EncounterCreatureConstants.Ghost_Level13, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level14_Mob, EncounterCreatureConstants.Ghost_Level14, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level15_Mob, EncounterCreatureConstants.Ghost_Level15, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level16_Mob, EncounterCreatureConstants.Ghost_Level16, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level17_Mob, EncounterCreatureConstants.Ghost_Level17, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level18_Mob, EncounterCreatureConstants.Ghost_Level18, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level19_Mob, EncounterCreatureConstants.Ghost_Level19, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Ghost_Level20_Mob, EncounterCreatureConstants.Ghost_Level20, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Giant_Cloud_Solitary, EncounterCreatureConstants.Giant_Cloud, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Cloud_Gang, EncounterCreatureConstants.Giant_Cloud, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Giant_Cloud_Family_WithGriffons, EncounterCreatureConstants.Giant_Cloud, AmountConstants.Range2To4,
            EncounterCreatureConstants.Giant_Cloud_Noncombatant, AmountConstants.Range0To1,
            EncounterCreatureConstants.Giant_Cloud_Leader, AmountConstants.Range1,
            EncounterCreatureConstants.Griffon, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Giant_Cloud_Family_WithDireLions, EncounterCreatureConstants.Giant_Cloud, AmountConstants.Range2To4,
            EncounterCreatureConstants.Giant_Cloud_Noncombatant, AmountConstants.Range0To1,
            EncounterCreatureConstants.Giant_Cloud_Leader, AmountConstants.Range1,
            EncounterCreatureConstants.Lion_Dire, AmountConstants.Range2To8)]
        [TestCase(EncounterConstants.Giant_Cloud_Band_WithGriffons, EncounterCreatureConstants.Giant_Cloud, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Cloud_Leader, AmountConstants.Range1,
            EncounterCreatureConstants.Griffon, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Giant_Cloud_Band_WithDireLions, EncounterCreatureConstants.Giant_Cloud, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Cloud_Leader, AmountConstants.Range1,
            EncounterCreatureConstants.Lion_Dire, AmountConstants.Range2To8)]
        [TestCase(EncounterConstants.Giant_Fire_Solitary, EncounterCreatureConstants.Giant_Fire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Fire_Gang, EncounterCreatureConstants.Giant_Fire, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Giant_Fire_Band_WithAdept, EncounterCreatureConstants.Giant_Fire, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Fire_Noncombatant, AmountConstants.Range2To3,
            EncounterCreatureConstants.Giant_Fire_Adept_1stTo2nd, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Fire_Band_WithCleric, EncounterCreatureConstants.Giant_Fire, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Fire_Noncombatant, AmountConstants.Range2To3,
            EncounterCreatureConstants.Giant_Fire_Cleric_1stTo2nd, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Fire_HuntingRaidingParty_WithAdept_WithTrolls, EncounterCreatureConstants.Giant_Fire, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Fire_Adept_3rdTo5th, AmountConstants.Range1,
            EncounterCreatureConstants.HellHound, AmountConstants.Range2To4,
            EncounterCreatureConstants.Troll, AmountConstants.Range2To3)]
        [TestCase(EncounterConstants.Giant_Fire_HuntingRaidingParty_WithAdept_WithEttins, EncounterCreatureConstants.Giant_Fire, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Fire_Adept_3rdTo5th, AmountConstants.Range1,
            EncounterCreatureConstants.HellHound, AmountConstants.Range2To4,
            EncounterCreatureConstants.Ettin, AmountConstants.Range2To3)]
        [TestCase(EncounterConstants.Giant_Fire_HuntingRaidingParty_WithSorcerer_WithTrolls, EncounterCreatureConstants.Giant_Fire, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Fire_Sorcerer_3rdTo5th, AmountConstants.Range1,
            EncounterCreatureConstants.HellHound, AmountConstants.Range2To4,
            EncounterCreatureConstants.Troll, AmountConstants.Range2To3)]
        [TestCase(EncounterConstants.Giant_Fire_HuntingRaidingParty_WithSorcerer_WithEttins, EncounterCreatureConstants.Giant_Fire, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Fire_Sorcerer_3rdTo5th, AmountConstants.Range1,
            EncounterCreatureConstants.HellHound, AmountConstants.Range2To4,
            EncounterCreatureConstants.Ettin, AmountConstants.Range2To3)]
        [TestCase(EncounterConstants.Giant_Fire_Tribe_WithAdept, EncounterCreatureConstants.Giant_Fire, AmountConstants.Range21To30,
            EncounterCreatureConstants.Giant_Fire_Adept_6thTo7th, AmountConstants.Range1,
            EncounterCreatureConstants.HellHound, AmountConstants.Range12To30,
            EncounterCreatureConstants.Troll, AmountConstants.Range12To22,
            EncounterCreatureConstants.Ettin, AmountConstants.Range5To12,
            EncounterCreatureConstants.Dragon_Red_Young, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Giant_Fire_Tribe_WithLeader, EncounterCreatureConstants.Giant_Fire, AmountConstants.Range21To30,
            EncounterCreatureConstants.Giant_Fire_Leader_6thTo7th, AmountConstants.Range1,
            EncounterCreatureConstants.HellHound, AmountConstants.Range12To30,
            EncounterCreatureConstants.Troll, AmountConstants.Range12To22,
            EncounterCreatureConstants.Ettin, AmountConstants.Range5To12,
            EncounterCreatureConstants.Dragon_Red_Young, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Giant_Frost_Solitary, EncounterCreatureConstants.Giant_Frost, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Frost_Gang, EncounterCreatureConstants.Giant_Frost, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Giant_Frost_Band_WithAdept, EncounterCreatureConstants.Giant_Frost, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Frost_Noncombatant, AmountConstants.Range2To3,
            EncounterCreatureConstants.Giant_Frost_Adept_1stTo2nd, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Frost_Band_WithCleric, EncounterCreatureConstants.Giant_Frost, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Frost_Noncombatant, AmountConstants.Range2To3,
            EncounterCreatureConstants.Giant_Frost_Cleric_1stTo2nd, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Frost_HuntingRaidingParty_WithAdept, EncounterCreatureConstants.Giant_Frost, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Frost_Noncombatant, AmountConstants.Range2To3,
            EncounterCreatureConstants.Giant_Frost_Adept_3rdTo5th, AmountConstants.Range1,
            EncounterCreatureConstants.WinterWolf, AmountConstants.Range2To4,
            EncounterCreatureConstants.Ogre, AmountConstants.Range2To3)]
        [TestCase(EncounterConstants.Giant_Frost_HuntingRaidingParty_WithSorcerer, EncounterCreatureConstants.Giant_Frost, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Frost_Noncombatant, AmountConstants.Range2To3,
            EncounterCreatureConstants.Giant_Frost_Sorcerer_3rdTo5th, AmountConstants.Range1,
            EncounterCreatureConstants.WinterWolf, AmountConstants.Range2To4,
            EncounterCreatureConstants.Ogre, AmountConstants.Range2To3)]
        [TestCase(EncounterConstants.Giant_Frost_Tribe_WithAdept, EncounterCreatureConstants.Giant_Frost, AmountConstants.Range21To30,
            EncounterCreatureConstants.Giant_Frost_Adept_6thTo7th, AmountConstants.Range1,
            EncounterCreatureConstants.WinterWolf, AmountConstants.Range12To30,
            EncounterCreatureConstants.Ogre, AmountConstants.Range12To22,
            EncounterCreatureConstants.Dragon_White_Young, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Giant_Frost_Tribe_WithLeader, EncounterCreatureConstants.Giant_Frost, AmountConstants.Range21To30,
            EncounterCreatureConstants.Giant_Frost_Leader_6thTo7th, AmountConstants.Range1,
            EncounterCreatureConstants.WinterWolf, AmountConstants.Range12To30,
            EncounterCreatureConstants.Ogre, AmountConstants.Range12To22,
            EncounterCreatureConstants.Dragon_White_Young, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Giant_Frost_Tribe_WithAdept_WithJarl, EncounterCreatureConstants.Giant_Frost, AmountConstants.Range21To30,
            EncounterCreatureConstants.Giant_Frost_Adept_6thTo7th, AmountConstants.Range1,
            EncounterCreatureConstants.WinterWolf, AmountConstants.Range12To30,
            EncounterCreatureConstants.Ogre, AmountConstants.Range12To22,
            EncounterCreatureConstants.Dragon_White_Young, AmountConstants.Range1To2,
            EncounterCreatureConstants.Giant_Frost_Jarl, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Frost_Tribe_WithLeader_WithJarl, EncounterCreatureConstants.Giant_Frost, AmountConstants.Range21To30,
            EncounterCreatureConstants.Giant_Frost_Leader_6thTo7th, AmountConstants.Range1,
            EncounterCreatureConstants.WinterWolf, AmountConstants.Range12To30,
            EncounterCreatureConstants.Ogre, AmountConstants.Range12To22,
            EncounterCreatureConstants.Dragon_White_Young, AmountConstants.Range1To2,
            EncounterCreatureConstants.Giant_Frost_Jarl, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Frost_Jarl_Solitary, EncounterCreatureConstants.Giant_Frost_Jarl, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Hill_Solitary, EncounterCreatureConstants.Giant_Hill, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Hill_Gang, EncounterCreatureConstants.Giant_Hill, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Giant_Hill_Band, EncounterCreatureConstants.Giant_Hill, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Hill_Noncombatant, AmountConstants.Range2To3)]
        [TestCase(EncounterConstants.Giant_Hill_HuntingRaidingParty, EncounterCreatureConstants.Giant_Hill, AmountConstants.Range6To9,
            EncounterCreatureConstants.Wolf_Dire, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Giant_Hill_Tribe, EncounterCreatureConstants.Giant_Hill, AmountConstants.Range21To30,
            EncounterCreatureConstants.Giant_Hill_Noncombatant, AmountConstants.Range7To11,
            EncounterCreatureConstants.Wolf_Dire, AmountConstants.Range12To30,
            EncounterCreatureConstants.Ogre, AmountConstants.Range2To4,
            EncounterCreatureConstants.Orc_Warrior, AmountConstants.Range12To22)]
        [TestCase(EncounterConstants.Giant_Stone_Solitary, EncounterCreatureConstants.Giant_Stone, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Stone_Gang, EncounterCreatureConstants.Giant_Stone, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Giant_Stone_Band, EncounterCreatureConstants.Giant_Stone, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Stone_Noncombatant, AmountConstants.Range2To3)]
        [TestCase(EncounterConstants.Giant_Stone_HuntingRaidingTradingParty, EncounterCreatureConstants.Giant_Stone, AmountConstants.Range6To9,
            EncounterCreatureConstants.Giant_Stone_Elder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Stone_Tribe, EncounterCreatureConstants.Giant_Stone, AmountConstants.Range21To30,
            EncounterCreatureConstants.Giant_Stone_Noncombatant, AmountConstants.Range7To11,
            EncounterCreatureConstants.Giant_Stone_Elder, AmountConstants.Range1To3,
            EncounterCreatureConstants.Bear_Dire, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Giant_Storm_Solitary, EncounterCreatureConstants.Giant_Storm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Giant_Storm_Family_WithRocs, EncounterCreatureConstants.Giant_Storm, AmountConstants.Range2To4,
            EncounterCreatureConstants.Giant_Storm_Noncombatant, AmountConstants.Range0To1,
            EncounterCreatureConstants.Giant_Storm_Leader, AmountConstants.Range1,
            EncounterCreatureConstants.Roc, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Giant_Storm_Family_WithGriffons, EncounterCreatureConstants.Giant_Storm, AmountConstants.Range2To4,
            EncounterCreatureConstants.Giant_Storm_Noncombatant, AmountConstants.Range0To1,
            EncounterCreatureConstants.Giant_Storm_Leader, AmountConstants.Range1,
            EncounterCreatureConstants.Griffon, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.GibberingMouther_Solitary, EncounterCreatureConstants.GibberingMouther, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Girallon_Solitary, EncounterCreatureConstants.Girallon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Girallon_Company, EncounterCreatureConstants.Girallon, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Githyanki_Company, EncounterCreatureConstants.Githyanki_Fighter, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Githyanki_Squad,
            EncounterCreatureConstants.Githyanki_Fighter, AmountConstants.Range11To20,
            EncounterCreatureConstants.Githyanki_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Githyanki_Captain, AmountConstants.Range1,
            EncounterCreatureConstants.Dragon_Red_Young, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Githyanki_Regiment,
            EncounterCreatureConstants.Githyanki_Fighter, AmountConstants.Range30To100,
            EncounterCreatureConstants.Githyanki_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Githyanki_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Githyanki_Captain, AmountConstants.Range3,
            EncounterCreatureConstants.Githyanki_SupremeLeader, AmountConstants.Range1,
            EncounterCreatureConstants.Dragon_Red_Young, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Githzerai_Fellowship, EncounterCreatureConstants.Githzerai_Student, AmountConstants.Range3To12)]
        [TestCase(EncounterConstants.Githzerai_Sect,
            EncounterCreatureConstants.Githzerai_Student, AmountConstants.Range12To24,
            EncounterCreatureConstants.Githzerai_Teacher, AmountConstants.Range2,
            EncounterCreatureConstants.Githzerai_Mentor, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Githzerai_Order,
            EncounterCreatureConstants.Githzerai_Student, AmountConstants.Range30To100,
            EncounterCreatureConstants.Githzerai_Teacher, AmountConstants.Range3To10,
            EncounterCreatureConstants.Githzerai_Mentor, AmountConstants.Range5,
            EncounterCreatureConstants.Githzerai_Master, AmountConstants.Range2,
            EncounterCreatureConstants.Githzerai_Sensei, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Glabrezu_Solitary, EncounterCreatureConstants.Glabrezu, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Glabrezu_Troupe, EncounterCreatureConstants.Glabrezu, AmountConstants.Range1,
            EncounterCreatureConstants.Succubus, AmountConstants.Range1,
            EncounterCreatureConstants.Vrock, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Gnoll_Solitary, EncounterCreatureConstants.Gnoll, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Gnoll_Pair, EncounterCreatureConstants.Gnoll, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Gnoll_HuntingParty, EncounterCreatureConstants.Gnoll, AmountConstants.Range2To5,
            EncounterCreatureConstants.Hyena, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Gnoll_Band, EncounterCreatureConstants.Gnoll, AmountConstants.Range10To100,
            EncounterCreatureConstants.Gnoll_Noncombatant, AmountConstants.Range5To50,
            EncounterCreatureConstants.Gnoll_Sergeant, AmountConstants.Range1To5,
            EncounterCreatureConstants.Gnoll_Leader_4thTo6th, AmountConstants.Range1,
            EncounterCreatureConstants.Hyena, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Gnoll_Tribe, EncounterCreatureConstants.Gnoll, AmountConstants.Range20To200,
            EncounterCreatureConstants.Gnoll_Sergeant, AmountConstants.Range1To10,
            EncounterCreatureConstants.Gnoll_Lieutenant, AmountConstants.Range1To2,
            EncounterCreatureConstants.Gnoll_Leader_6thTo8th, AmountConstants.Range1,
            EncounterCreatureConstants.Hyena, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Gnoll_Tribe_WithTrolls, EncounterCreatureConstants.Gnoll, AmountConstants.Range20To200,
            EncounterCreatureConstants.Gnoll_Sergeant, AmountConstants.Range1To10,
            EncounterCreatureConstants.Gnoll_Lieutenant, AmountConstants.Range1To2,
            EncounterCreatureConstants.Gnoll_Leader_6thTo8th, AmountConstants.Range1,
            EncounterCreatureConstants.Hyena, AmountConstants.Range7To12,
            EncounterCreatureConstants.Troll, AmountConstants.Range1To3)]
        [TestCase(EncounterConstants.Gnome_Forest_Company, EncounterCreatureConstants.Gnome_Forest_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Gnome_Forest_Squad, EncounterCreatureConstants.Gnome_Forest_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Gnome_Forest_Leader, AmountConstants.Range1,
            EncounterCreatureConstants.Gnome_Forest_Lieutenant_3rd, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Gnome_Forest_Band, EncounterCreatureConstants.Gnome_Forest_Warrior, AmountConstants.Range30To50,
            EncounterCreatureConstants.Gnome_Forest_Sergeant, AmountConstants.Range2To3,
            EncounterCreatureConstants.Gnome_Forest_Lieutenant_5th, AmountConstants.Range5,
            EncounterCreatureConstants.Gnome_Forest_Captain, AmountConstants.Range3,
            EncounterCreatureConstants.Badger_Dire, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Gnome_Rock_Company, EncounterCreatureConstants.Gnome_Rock_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Gnome_Rock_Squad, EncounterCreatureConstants.Gnome_Rock_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Gnome_Rock_Leader, AmountConstants.Range1,
            EncounterCreatureConstants.Gnome_Rock_Lieutenant_3rd, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Gnome_Rock_Band, EncounterCreatureConstants.Gnome_Rock_Warrior, AmountConstants.Range30To50,
            EncounterCreatureConstants.Gnome_Rock_Sergeant, AmountConstants.Range2To3,
            EncounterCreatureConstants.Gnome_Rock_Lieutenant_5th, AmountConstants.Range5,
            EncounterCreatureConstants.Gnome_Rock_Captain, AmountConstants.Range3,
            EncounterCreatureConstants.Badger_Dire, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Goblin_Gang, EncounterCreatureConstants.Goblin_Warrior, AmountConstants.Range4To9)]
        [TestCase(EncounterConstants.Goblin_Band, EncounterCreatureConstants.Goblin_Warrior, AmountConstants.Range10To100,
            EncounterCreatureConstants.Goblin_Noncombatant, AmountConstants.Range10To100,
            EncounterCreatureConstants.Goblin_Sergeant, AmountConstants.Range1To5,
            EncounterCreatureConstants.Goblin_Leader_4thTo6th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Goblin_Warband, EncounterCreatureConstants.Goblin_Warrior, AmountConstants.Range10To24,
            EncounterCreatureConstants.Worg, AmountConstants.Range10To24)]
        [TestCase(EncounterConstants.Goblin_Tribe, EncounterCreatureConstants.Goblin_Warrior, AmountConstants.Range40To400,
            EncounterCreatureConstants.Goblin_Noncombatant, AmountConstants.Range40To400,
            EncounterCreatureConstants.Goblin_Sergeant, AmountConstants.Range2To20,
            EncounterCreatureConstants.Goblin_Lieutenant, AmountConstants.Range1To2,
            EncounterCreatureConstants.Goblin_Leader_6thTo8th, AmountConstants.Range1,
            EncounterCreatureConstants.Worg, AmountConstants.Range10To24,
            EncounterCreatureConstants.Wolf_Dire, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Golem_Clay_Solitary, EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Golem_Clay_Gang, EncounterCreatureConstants.Golem_Clay, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Golem_Flesh_Solitary, EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Golem_Flesh_Gang, EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Golem_Iron_Solitary, EncounterCreatureConstants.Golem_Iron, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Golem_Iron_Gang, EncounterCreatureConstants.Golem_Iron, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Golem_Stone_Solitary, EncounterCreatureConstants.Golem_Stone, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Golem_Stone_Gang, EncounterCreatureConstants.Golem_Stone, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Golem_Stone_Greater_Solitary, EncounterCreatureConstants.Golem_Stone_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Golem_Stone_Greater_Gang, EncounterCreatureConstants.Golem_Stone_Greater, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Gorgon_Solitary, EncounterCreatureConstants.Gorgon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Gorgon_Pair, EncounterCreatureConstants.Gorgon, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Gorgon_Pack, EncounterCreatureConstants.Gorgon, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Gorgon_Herd, EncounterCreatureConstants.Gorgon, AmountConstants.Range5To13)]
        [TestCase(EncounterConstants.GrayRender_Solitary, EncounterCreatureConstants.GrayRender, AmountConstants.Range1)]
        [TestCase(EncounterConstants.GreenHag_Solitary, EncounterCreatureConstants.GreenHag, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Grick_Solitary, EncounterCreatureConstants.Grick, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Grick_Cluster, EncounterCreatureConstants.Grick, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Griffon_Solitary, EncounterCreatureConstants.Griffon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Griffon_Pair, EncounterCreatureConstants.Griffon, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Griffon_Pride, EncounterCreatureConstants.Griffon, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Grig_Gang, EncounterCreatureConstants.Grig, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Grig_Band, EncounterCreatureConstants.Grig, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Grig_Tribe, EncounterCreatureConstants.Grig, AmountConstants.Range20To80)]
        [TestCase(EncounterConstants.Grimlock_Gang, EncounterCreatureConstants.Grimlock, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Grimlock_Pack, EncounterCreatureConstants.Grimlock, AmountConstants.Range10To20)]
        [TestCase(EncounterConstants.Grimlock_Tribe, EncounterCreatureConstants.Grimlock, AmountConstants.Range10To60,
            EncounterCreatureConstants.Grimlock_Leader, AmountConstants.Range1To6)]
        [TestCase(EncounterConstants.Gynosphinx_Solitary, EncounterCreatureConstants.Gynosphinx, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Gynosphinx_Covey, EncounterCreatureConstants.Gynosphinx, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Hag_Covey_WithCloudGiants, EncounterCreatureConstants.Annis, AmountConstants.Range1,
            EncounterCreatureConstants.GreenHag, AmountConstants.Range1,
            EncounterCreatureConstants.SeaHag, AmountConstants.Range1,
            EncounterCreatureConstants.Ogre, AmountConstants.Range80PercentTo8,
            EncounterCreatureConstants.Giant_Cloud, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Hag_Covey_WithFireGiants, EncounterCreatureConstants.Annis, AmountConstants.Range1,
            EncounterCreatureConstants.GreenHag, AmountConstants.Range1,
            EncounterCreatureConstants.SeaHag, AmountConstants.Range1,
            EncounterCreatureConstants.Ogre, AmountConstants.Range80PercentTo8,
            EncounterCreatureConstants.Giant_Fire, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Hag_Covey_WithFrostGiants, EncounterCreatureConstants.Annis, AmountConstants.Range1,
            EncounterCreatureConstants.GreenHag, AmountConstants.Range1,
            EncounterCreatureConstants.SeaHag, AmountConstants.Range1,
            EncounterCreatureConstants.Ogre, AmountConstants.Range80PercentTo8,
            EncounterCreatureConstants.Giant_Frost, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Hag_Covey_WithHillGiants, EncounterCreatureConstants.Annis, AmountConstants.Range1,
            EncounterCreatureConstants.GreenHag, AmountConstants.Range1,
            EncounterCreatureConstants.SeaHag, AmountConstants.Range1,
            EncounterCreatureConstants.Ogre, AmountConstants.Range80PercentTo8,
            EncounterCreatureConstants.Giant_Hill, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Halfling_Deep_Company, EncounterCreatureConstants.Halfling_Deep_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Halfling_Deep_Squad, EncounterCreatureConstants.Halfling_Deep_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Halfling_Deep_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Halfling_Deep_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Halfling_Deep_Band, EncounterCreatureConstants.Halfling_Deep_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Halfling_Deep_Noncombatant, AmountConstants.Range30To100,
            EncounterCreatureConstants.Halfling_Deep_Sergeant, AmountConstants.Range2To5,
            EncounterCreatureConstants.Halfling_Deep_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Halfling_Deep_Captain, AmountConstants.Range3,
            EncounterCreatureConstants.Dog, AmountConstants.Range6To10,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Halfling_Lightfoot_Company, EncounterCreatureConstants.Halfling_Lightfoot_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Halfling_Lightfoot_Squad, EncounterCreatureConstants.Halfling_Lightfoot_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Halfling_Lightfoot_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Halfling_Lightfoot_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Halfling_Lightfoot_Band, EncounterCreatureConstants.Halfling_Lightfoot_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Halfling_Lightfoot_Noncombatant, AmountConstants.Range30To100,
            EncounterCreatureConstants.Halfling_Lightfoot_Sergeant, AmountConstants.Range2To5,
            EncounterCreatureConstants.Halfling_Lightfoot_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Halfling_Lightfoot_Captain, AmountConstants.Range3,
            EncounterCreatureConstants.Dog, AmountConstants.Range6To10,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Halfling_Tallfellow_Company, EncounterCreatureConstants.Halfling_Tallfellow_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Halfling_Tallfellow_Squad, EncounterCreatureConstants.Halfling_Tallfellow_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Halfling_Tallfellow_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Halfling_Tallfellow_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Halfling_Tallfellow_Band, EncounterCreatureConstants.Halfling_Tallfellow_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Halfling_Tallfellow_Noncombatant, AmountConstants.Range30To100,
            EncounterCreatureConstants.Halfling_Tallfellow_Sergeant, AmountConstants.Range2To5,
            EncounterCreatureConstants.Halfling_Tallfellow_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Halfling_Tallfellow_Captain, AmountConstants.Range3,
            EncounterCreatureConstants.Dog, AmountConstants.Range6To10,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Harpy_Solitary, EncounterCreatureConstants.Harpy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Harpy_Pair, EncounterCreatureConstants.Harpy, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Harpy_Flight, EncounterCreatureConstants.Harpy, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.HarpyArcher_Solitary, EncounterCreatureConstants.HarpyArcher, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hawk_Solitary, EncounterCreatureConstants.Hawk, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hawk_Pair, EncounterCreatureConstants.Hawk, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Hellcat_Solitary, EncounterCreatureConstants.Hellcat_Bezekira, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hellcat_Pair, EncounterCreatureConstants.Hellcat_Bezekira, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Hellcat_Pride, EncounterCreatureConstants.Hellcat_Bezekira, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.HellHound_Solitary, EncounterCreatureConstants.HellHound, AmountConstants.Range1)]
        [TestCase(EncounterConstants.HellHound_Pair, EncounterCreatureConstants.HellHound, AmountConstants.Range2)]
        [TestCase(EncounterConstants.HellHound_Pack, EncounterCreatureConstants.HellHound, AmountConstants.Range5To12)]
        [TestCase(EncounterConstants.Hellwasp_Swarm_Solitary, EncounterCreatureConstants.Hellwasp_Swarm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hellwasp_Swarm_Fright, EncounterCreatureConstants.Hellwasp_Swarm, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Hellwasp_Swarm_Terror, EncounterCreatureConstants.Hellwasp_Swarm, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Hezrou_Solitary, EncounterCreatureConstants.Hezrou, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hezrou_Gang, EncounterCreatureConstants.Hezrou, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Hieracosphinx_Solitary, EncounterCreatureConstants.Hieracosphinx, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hieracosphinx_Pair, EncounterCreatureConstants.Hieracosphinx, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Hieracosphinx_Flock, EncounterCreatureConstants.Hieracosphinx, AmountConstants.Range4To7)]
        [TestCase(EncounterConstants.Hippogriff_Solitary, EncounterCreatureConstants.Hippogriff, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hippogriff_Pair, EncounterCreatureConstants.Hippogriff, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Hippogriff_Flight, EncounterCreatureConstants.Hippogriff, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Hobgoblin_Gang, EncounterCreatureConstants.Hobgoblin_Warrior, AmountConstants.Range4To9)]
        [TestCase(EncounterConstants.Hobgoblin_Band, EncounterCreatureConstants.Hobgoblin_Warrior, AmountConstants.Range10To100,
            EncounterCreatureConstants.Hobgoblin_Noncombatant, AmountConstants.Range5To50,
            EncounterCreatureConstants.Hobgoblin_Sergeant, AmountConstants.Range1To5,
            EncounterCreatureConstants.Hobgoblin_Leader_4thTo6th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hobgoblin_Warband, EncounterCreatureConstants.Hobgoblin_Warrior, AmountConstants.Range10To24)]
        [TestCase(EncounterConstants.Hobgoblin_Tribe_WithOgres, EncounterCreatureConstants.Hobgoblin_Warrior, AmountConstants.Range30To300,
            EncounterCreatureConstants.Hobgoblin_Noncombatant, AmountConstants.Range15To150,
            EncounterCreatureConstants.Hobgoblin_Sergeant, AmountConstants.Range2To15,
            EncounterCreatureConstants.Hobgoblin_Lieutenant, AmountConstants.Range1To2,
            EncounterCreatureConstants.Hobgoblin_Leader_6thTo8th, AmountConstants.Range1,
            EncounterCreatureConstants.Wolf_Dire, AmountConstants.Range2To4,
            EncounterCreatureConstants.Ogre, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Hobgoblin_Tribe_WithTrolls, EncounterCreatureConstants.Hobgoblin_Warrior, AmountConstants.Range30To300,
            EncounterCreatureConstants.Hobgoblin_Noncombatant, AmountConstants.Range15To150,
            EncounterCreatureConstants.Hobgoblin_Sergeant, AmountConstants.Range2To15,
            EncounterCreatureConstants.Hobgoblin_Lieutenant, AmountConstants.Range1To2,
            EncounterCreatureConstants.Hobgoblin_Leader_6thTo8th, AmountConstants.Range1,
            EncounterCreatureConstants.Wolf_Dire, AmountConstants.Range2To4,
            EncounterCreatureConstants.Troll, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Homunculus_Solitary, EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.HornedDevil_Solitary, EncounterCreatureConstants.HornedDevil_Cornugon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.HornedDevil_Team, EncounterCreatureConstants.HornedDevil_Cornugon, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.HornedDevil_Squad, EncounterCreatureConstants.HornedDevil_Cornugon, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Horse_Light_Herd, EncounterCreatureConstants.Horse_Light, AmountConstants.Range6To30)]
        [TestCase(EncounterConstants.Horse_Light_Solitary, EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Horse_Light_War_Solitary, EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Horse_Heavy_Solitary, EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Horse_Heavy_War_Solitary, EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.HoundArchon_Solitary, EncounterCreatureConstants.HoundArchon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.HoundArchon_Pair, EncounterCreatureConstants.HoundArchon, AmountConstants.Range2)]
        [TestCase(EncounterConstants.HoundArchon_Squad, EncounterCreatureConstants.HoundArchon, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.HoundArchon_Hero_Solitary, EncounterCreatureConstants.HoundArchon_Hero, AmountConstants.Range1)]
        [TestCase(EncounterConstants.HoundArchon_Hero_WithDragon, EncounterCreatureConstants.HoundArchon_Hero, AmountConstants.Range1,
            EncounterCreatureConstants.Dragon_Brass_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Howler_Solitary, EncounterCreatureConstants.Howler, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Howler_Gang, EncounterCreatureConstants.Howler, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Howler_Pack, EncounterCreatureConstants.Howler, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Human_Squad, EncounterCreatureConstants.Human_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Human_Company, EncounterCreatureConstants.Human_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Human_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Human_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Human_Band, EncounterCreatureConstants.Human_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Human_Noncombatant, AmountConstants.Range6To20,
            EncounterCreatureConstants.Human_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Human_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Human_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Hydra_5Heads_Solitary, EncounterCreatureConstants.Hydra_5Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hydra_6Heads_Solitary, EncounterCreatureConstants.Hydra_6Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hydra_7Heads_Solitary, EncounterCreatureConstants.Hydra_7Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hydra_8Heads_Solitary, EncounterCreatureConstants.Hydra_8Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hydra_9Heads_Solitary, EncounterCreatureConstants.Hydra_9Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hydra_10Heads_Solitary, EncounterCreatureConstants.Hydra_10Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hydra_11Heads_Solitary, EncounterCreatureConstants.Hydra_11Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hydra_12Heads_Solitary, EncounterCreatureConstants.Hydra_12Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hyena_Solitary, EncounterCreatureConstants.Hyena, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Hyena_Pair, EncounterCreatureConstants.Hyena, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Hyena_Pack, EncounterCreatureConstants.Hyena, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.IceDevil_Solitary, EncounterCreatureConstants.IceDevil_Gelugon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.IceDevil_Team, EncounterCreatureConstants.IceDevil_Gelugon, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.IceDevil_Squad, EncounterCreatureConstants.IceDevil_Gelugon, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.IceDevil_Troupe, EncounterCreatureConstants.IceDevil_Gelugon, AmountConstants.Range1To2,
            EncounterCreatureConstants.BeardedDevil_Barbazu, AmountConstants.Range7To12,
            EncounterCreatureConstants.BoneDevil_Osyluth, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Imp_Solitary, EncounterCreatureConstants.Imp, AmountConstants.Range1)]
        [TestCase(EncounterConstants.InvisibleStalker_Solitary, EncounterCreatureConstants.InvisibleStalker, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Janni_Solitary, EncounterCreatureConstants.Janni, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Janni_Company, EncounterCreatureConstants.Janni, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Janni_Band, EncounterCreatureConstants.Janni, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Kobold_Gang, EncounterCreatureConstants.Kobold_Warrior, AmountConstants.Range4To9)]
        [TestCase(EncounterConstants.Kobold_Band, EncounterCreatureConstants.Kobold_Warrior, AmountConstants.Range10To100,
            EncounterCreatureConstants.Kobold_Noncombatant, AmountConstants.Range10To100,
            EncounterCreatureConstants.Kobold_Sergeant, AmountConstants.Range1To5,
            EncounterCreatureConstants.Kobold_Leader_4thTo6th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Kobold_Warband, EncounterCreatureConstants.Kobold_Warrior, AmountConstants.Range10To24,
            EncounterCreatureConstants.Weasel_Dire, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Kobold_Tribe, EncounterCreatureConstants.Kobold_Warrior, AmountConstants.Range40To400,
            EncounterCreatureConstants.Kobold_Sergeant, AmountConstants.Range2To20,
            EncounterCreatureConstants.Kobold_Lieutenant, AmountConstants.Range1To2,
            EncounterCreatureConstants.Kobold_Leader_6thTo8th, AmountConstants.Range1,
            EncounterCreatureConstants.Weasel_Dire, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Kolyarut_Solitary, EncounterCreatureConstants.Kolyarut, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Kraken_Solitary, EncounterCreatureConstants.Kraken, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Krenshar_Solitary, EncounterCreatureConstants.Krenshar, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Krenshar_Pair, EncounterCreatureConstants.Krenshar, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Krenshar_Pride, EncounterCreatureConstants.Krenshar, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.KuoToa_Patrol,
            EncounterCreatureConstants.KuoToa, AmountConstants.Range2To4,
            EncounterCreatureConstants.KuoToa_Whip_3rd, AmountConstants.Range1)]
        [TestCase(EncounterConstants.KuoToa_Squad,
            EncounterCreatureConstants.KuoToa, AmountConstants.Range6To11,
            EncounterCreatureConstants.KuoToa_Whip_3rd, AmountConstants.Range1To2,
            EncounterCreatureConstants.KuoToa_Monitor, AmountConstants.Range1To2,
            EncounterCreatureConstants.KuoToa_Fighter_8th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.KuoToa_Band,
            EncounterCreatureConstants.KuoToa, AmountConstants.Range20To50,
            EncounterCreatureConstants.KuoToa_Noncombatant, AmountConstants.Range20To50,
            EncounterCreatureConstants.KuoToa_Whip_3rd, AmountConstants.Range2,
            EncounterCreatureConstants.KuoToa_Fighter_8th, AmountConstants.Range2,
            EncounterCreatureConstants.KuoToa_Fighter_10th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.KuoToa_Tribe,
            EncounterCreatureConstants.KuoToa, AmountConstants.Range40To400,
            EncounterCreatureConstants.KuoToa_Whip_3rd, AmountConstants.Range2To20,
            EncounterCreatureConstants.KuoToa_Monitor, AmountConstants.Range1,
            EncounterCreatureConstants.KuoToa_Fighter_8th, AmountConstants.Range4,
            EncounterCreatureConstants.KuoToa_Whip_10th, AmountConstants.Range1,
            EncounterCreatureConstants.KuoToa_Fighter_10th, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Lamia_Solitary, EncounterCreatureConstants.Lamia, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lamia_Pair, EncounterCreatureConstants.Lamia, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Lamia_Gang, EncounterCreatureConstants.Lamia, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Lammasu_Solitary, EncounterCreatureConstants.Lammasu, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lammasu_GoldenProtector_Solitary, EncounterCreatureConstants.Lammasu_GoldenProtector, AmountConstants.Range1)]
        [TestCase(EncounterConstants.LanternArchon_Solitary, EncounterCreatureConstants.LanternArchon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.LanternArchon_Pair, EncounterCreatureConstants.LanternArchon, AmountConstants.Range2)]
        [TestCase(EncounterConstants.LanternArchon_Squad, EncounterCreatureConstants.LanternArchon, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Lemure_Solitary, EncounterCreatureConstants.Lemure, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lemure_Pair, EncounterCreatureConstants.Lemure, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Lemure_Gang, EncounterCreatureConstants.Lemure, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Lemure_Swarm, EncounterCreatureConstants.Lemure, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Lemure_Mob, EncounterCreatureConstants.Lemure, AmountConstants.Range10To40)]
        [TestCase(EncounterConstants.Leonal_Solitary, EncounterCreatureConstants.Leonal, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Leonal_Pride, EncounterCreatureConstants.Leonal, AmountConstants.Range4To9)]
        [TestCase(EncounterConstants.Leopard_Solitary, EncounterCreatureConstants.Leopard, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Leopard_Pair, EncounterCreatureConstants.Leopard, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Lich_Level11_Solitary, EncounterCreatureConstants.Lich_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lich_Level12_Solitary, EncounterCreatureConstants.Lich_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lich_Level13_Solitary, EncounterCreatureConstants.Lich_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lich_Level14_Solitary, EncounterCreatureConstants.Lich_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lich_Level15_Solitary, EncounterCreatureConstants.Lich_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lich_Level16_Solitary, EncounterCreatureConstants.Lich_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lich_Level17_Solitary, EncounterCreatureConstants.Lich_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lich_Level18_Solitary, EncounterCreatureConstants.Lich_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lich_Level19_Solitary, EncounterCreatureConstants.Lich_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lich_Level20_Solitary, EncounterCreatureConstants.Lich_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lich_Level11_Troupe, EncounterCreatureConstants.Lich_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Vampire_Level7, AmountConstants.Range2To4,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Lich_Level12_Troupe, EncounterCreatureConstants.Lich_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Vampire_Level8, AmountConstants.Range2To4,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Lich_Level13_Troupe, EncounterCreatureConstants.Lich_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Vampire_Level9, AmountConstants.Range2To4,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Lich_Level14_Troupe, EncounterCreatureConstants.Lich_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Vampire_Level10, AmountConstants.Range2To4,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Lich_Level15_Troupe, EncounterCreatureConstants.Lich_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Vampire_Level11, AmountConstants.Range2To4,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Lich_Level16_Troupe, EncounterCreatureConstants.Lich_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Vampire_Level12, AmountConstants.Range2To4,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Lich_Level17_Troupe, EncounterCreatureConstants.Lich_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Vampire_Level13, AmountConstants.Range2To4,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Lich_Level18_Troupe, EncounterCreatureConstants.Lich_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Vampire_Level14, AmountConstants.Range2To4,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Lich_Level19_Troupe, EncounterCreatureConstants.Lich_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Vampire_Level15, AmountConstants.Range2To4,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Lich_Level20_Troupe, EncounterCreatureConstants.Lich_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Vampire_Level16, AmountConstants.Range2To4,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Lillend_Solitary, EncounterCreatureConstants.Lillend, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lillend_Covey, EncounterCreatureConstants.Lillend, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Lion_Solitary, EncounterCreatureConstants.Lion, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lion_Pair, EncounterCreatureConstants.Lion, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Lion_Pride, EncounterCreatureConstants.Lion, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Lion_Dire_Solitary, EncounterCreatureConstants.Lion_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lion_Dire_Pair, EncounterCreatureConstants.Lion_Dire, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Lion_Dire_Pride, EncounterCreatureConstants.Lion_Dire, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Lizard_Solitary, EncounterCreatureConstants.Lizard, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lizard_Monitor_Solitary, EncounterCreatureConstants.Lizard_Monitor, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lizardfolk_Gang, EncounterCreatureConstants.Lizardfolk, AmountConstants.Range2To3)]
        [TestCase(EncounterConstants.Lizardfolk_Band, EncounterCreatureConstants.Lizardfolk, AmountConstants.Range6To10,
            EncounterCreatureConstants.Lizardfolk_Noncombatant, AmountConstants.Range3To5,
            EncounterCreatureConstants.Lizardfolk_Leader_3rdTo6th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Lizardfolk_Tribe, EncounterCreatureConstants.Lizardfolk, AmountConstants.Range30To60,
            EncounterCreatureConstants.Lizardfolk_Lieutenant, AmountConstants.Range2,
            EncounterCreatureConstants.Lizardfolk_Leader_4thTo10th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Locathah_Company, EncounterCreatureConstants.Locathah_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Locathah_Patrol, EncounterCreatureConstants.Locathah_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Locathah_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Locathah_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Locathah_Tribe, EncounterCreatureConstants.Locathah_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Locathah_Noncombatant, AmountConstants.Range30To100,
            EncounterCreatureConstants.Locathah_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Locathah_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Locathah_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Locust_Swarm_Solitary, EncounterCreatureConstants.Locust_Swarm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Locust_Swarm_Cloud, EncounterCreatureConstants.Locust_Swarm, AmountConstants.Range2To7)]
        [TestCase(EncounterConstants.Locust_Swarm_Plague, EncounterCreatureConstants.Locust_Swarm, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Magmin_Solitary, EncounterCreatureConstants.Magmin, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Magmin_Gang, EncounterCreatureConstants.Magmin, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Magmin_Squad, EncounterCreatureConstants.Magmin, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.MantaRay_Solitary, EncounterCreatureConstants.MantaRay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.MantaRay_School, EncounterCreatureConstants.MantaRay, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Manticore_Solitary, EncounterCreatureConstants.Manticore, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Manticore_Pair, EncounterCreatureConstants.Manticore, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Manticore_Pride, EncounterCreatureConstants.Manticore, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Marilith_Solitary, EncounterCreatureConstants.Marilith, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Marilith_Pair, EncounterCreatureConstants.Marilith, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Marut_Solitary, EncounterCreatureConstants.Marut, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Medusa_Solitary, EncounterCreatureConstants.Medusa, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Medusa_Covey, EncounterCreatureConstants.Medusa, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Megaraptor_Solitary, EncounterCreatureConstants.Megaraptor, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Megaraptor_Pair, EncounterCreatureConstants.Megaraptor, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Megaraptor_Pack, EncounterCreatureConstants.Megaraptor, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Mephit_Solitary, EncounterCreatureConstants.Mephit_CR3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Mephit_Gang, EncounterCreatureConstants.Mephit_CR3, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Mephit_Mob, EncounterCreatureConstants.Mephit_CR3, AmountConstants.Range5To12)]
        [TestCase(EncounterConstants.Merfolk_Company, EncounterCreatureConstants.Merfolk_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Merfolk_Patrol, EncounterCreatureConstants.Merfolk_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Merfolk_Lieutenant_3rd, AmountConstants.Range2,
            EncounterCreatureConstants.Merfolk_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Merfolk_Band, EncounterCreatureConstants.Merfolk_Warrior, AmountConstants.Range30To60,
            EncounterCreatureConstants.Merfolk_Sergeant, AmountConstants.Range2To3,
            EncounterCreatureConstants.Merfolk_Lieutenant_5th, AmountConstants.Range5,
            EncounterCreatureConstants.Merfolk_Captain, AmountConstants.Range3,
            EncounterCreatureConstants.Porpoise, AmountConstants.Range10)]
        [TestCase(EncounterConstants.Mimic_Solitary, EncounterCreatureConstants.Mimic, AmountConstants.Range1)]
        [TestCase(EncounterConstants.MindFlayer_Solitary, EncounterCreatureConstants.MindFlayer, AmountConstants.Range1)]
        [TestCase(EncounterConstants.MindFlayer_Pair, EncounterCreatureConstants.MindFlayer, AmountConstants.Range2)]
        [TestCase(EncounterConstants.MindFlayer_Inquisition, EncounterCreatureConstants.MindFlayer, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.MindFlayer_Cult, EncounterCreatureConstants.MindFlayer, AmountConstants.Range3To5,
            EncounterCreatureConstants.Grimlock, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.MindFlayer_Sorcerer_Solitary, EncounterCreatureConstants.MindFlayer_Sorcerer, AmountConstants.Range1)]
        [TestCase(EncounterConstants.MindFlayer_Sorcerer_Inquisition, EncounterCreatureConstants.MindFlayer_Sorcerer, AmountConstants.Range1,
            EncounterCreatureConstants.MindFlayer, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.MindFlayer_Sorcerer_Cult, EncounterCreatureConstants.MindFlayer_Sorcerer, AmountConstants.Range2,
            EncounterCreatureConstants.MindFlayer, AmountConstants.Range2To4,
            EncounterCreatureConstants.Grimlock, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Minotaur_Solitary, EncounterCreatureConstants.Minotaur, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Minotaur_Pair, EncounterCreatureConstants.Minotaur, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Minotaur_Gang, EncounterCreatureConstants.Minotaur, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Mohrg_Solitary, EncounterCreatureConstants.Mohrg, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Mohrg_Gang, EncounterCreatureConstants.Mohrg, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Mohrg_Mob, EncounterCreatureConstants.Mohrg, AmountConstants.Range2To4,
            EncounterCreatureConstants.Zombie_Human, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Monkey_Troop, EncounterCreatureConstants.Monkey, AmountConstants.Range10To40)]
        [TestCase(EncounterConstants.Monkey_Celestial_Troop, EncounterCreatureConstants.Monkey_Celestial, AmountConstants.Range10To40)]
        [TestCase(EncounterConstants.Mule_Solitary, EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Mummy_Solitary, EncounterCreatureConstants.Mummy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Mummy_WardenSquad, EncounterCreatureConstants.Mummy, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Mummy_GuardianDetail, EncounterCreatureConstants.Mummy, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.MummyLord_Solitary, EncounterCreatureConstants.MummyLord, AmountConstants.Range1)]
        [TestCase(EncounterConstants.MummyLord_TombGuard, EncounterCreatureConstants.MummyLord, AmountConstants.Range1,
            EncounterCreatureConstants.Mummy, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Naga_Dark_Solitary, EncounterCreatureConstants.Naga_Dark, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Naga_Dark_Nest, EncounterCreatureConstants.Naga_Dark, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Naga_Guardian_Solitary, EncounterCreatureConstants.Naga_Guardian, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Naga_Guardian_Nest, EncounterCreatureConstants.Naga_Guardian, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Naga_Spirit_Solitary, EncounterCreatureConstants.Naga_Spirit, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Naga_Spirit_Nest, EncounterCreatureConstants.Naga_Spirit, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Naga_Water_Solitary, EncounterCreatureConstants.Naga_Water, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Naga_Water_Pair, EncounterCreatureConstants.Naga_Water, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Naga_Water_Nest, EncounterCreatureConstants.Naga_Water, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Nalfeshnee_Solitary, EncounterCreatureConstants.Nalfeshnee, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Nalfeshnee_Troupe, EncounterCreatureConstants.Nalfeshnee, AmountConstants.Range1,
            EncounterCreatureConstants.Hezrou, AmountConstants.Range1,
            EncounterCreatureConstants.Vrock, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.NessianWarhound_Solitary, EncounterCreatureConstants.NessianWarhound, AmountConstants.Range1)]
        [TestCase(EncounterConstants.NessianWarhound_Pair, EncounterCreatureConstants.NessianWarhound, AmountConstants.Range2)]
        [TestCase(EncounterConstants.NessianWarhound_Pack, EncounterCreatureConstants.NessianWarhound, AmountConstants.Range1To2,
            EncounterCreatureConstants.HellHound, AmountConstants.Range5To12)]
        [TestCase(EncounterConstants.NightHag_Solitary, EncounterCreatureConstants.NightHag, AmountConstants.Range1)]
        [TestCase(EncounterConstants.NightHag_Mounted, EncounterCreatureConstants.NightHag, AmountConstants.Range1,
            EncounterCreatureConstants.Nightmare, AmountConstants.Range1)]
        [TestCase(EncounterConstants.NightHag_Covey, EncounterCreatureConstants.NightHag, AmountConstants.Range3,
            EncounterCreatureConstants.Nightmare, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Nightcrawler_Solitary, EncounterCreatureConstants.Nightcrawler, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Nightcrawler_Pair, EncounterCreatureConstants.Nightcrawler, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Nightmare_Solitary, EncounterCreatureConstants.Nightmare, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Nightmare_Cauchemar_Solitary, EncounterCreatureConstants.Nightmare_Cauchemar, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Nightwalker_Solitary, EncounterCreatureConstants.Nightwalker, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Nightwalker_Pair, EncounterCreatureConstants.Nightwalker, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Nightwalker_Gang, EncounterCreatureConstants.Nightwalker, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Nightwing_Solitary, EncounterCreatureConstants.Nightwing, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Nightwing_Pair, EncounterCreatureConstants.Nightwing, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Nightwing_Flock, EncounterCreatureConstants.Nightwing, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Nixie_Gang, EncounterCreatureConstants.Nixie, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Nixie_Band, EncounterCreatureConstants.Nixie, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Nixie_Tribe, EncounterCreatureConstants.Nixie, AmountConstants.Range20To80)]
        [TestCase(EncounterConstants.Traveler_Level1_Group, EncounterCreatureConstants.NPC_Traveler_Level1, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level2_Group, EncounterCreatureConstants.NPC_Traveler_Level2, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level3_Group, EncounterCreatureConstants.NPC_Traveler_Level3, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level4_Group, EncounterCreatureConstants.NPC_Traveler_Level4, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level5_Group, EncounterCreatureConstants.NPC_Traveler_Level5, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level6_Group, EncounterCreatureConstants.NPC_Traveler_Level6, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level7_Group, EncounterCreatureConstants.NPC_Traveler_Level7, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level8_Group, EncounterCreatureConstants.NPC_Traveler_Level8, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level9_Group, EncounterCreatureConstants.NPC_Traveler_Level9, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level10_Group, EncounterCreatureConstants.NPC_Traveler_Level10, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level11_Group, EncounterCreatureConstants.NPC_Traveler_Level11, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level12_Group, EncounterCreatureConstants.NPC_Traveler_Level12, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level13_Group, EncounterCreatureConstants.NPC_Traveler_Level13, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level14_Group, EncounterCreatureConstants.NPC_Traveler_Level14, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level15_Group, EncounterCreatureConstants.NPC_Traveler_Level15, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level16_Group, EncounterCreatureConstants.NPC_Traveler_Level16, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level17_Group, EncounterCreatureConstants.NPC_Traveler_Level17, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level18_Group, EncounterCreatureConstants.NPC_Traveler_Level18, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level19_Group, EncounterCreatureConstants.NPC_Traveler_Level19, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Traveler_Level20_Group, EncounterCreatureConstants.NPC_Traveler_Level20, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Local_Level1_Solitary, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_Solitary, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_Solitary, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_Solitary, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_Solitary, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_Solitary, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_Solitary, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_Solitary, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_Solitary, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_Solitary, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_Solitary, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_Solitary, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_Solitary, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_Solitary, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_Solitary, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_Solitary, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_Solitary, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_Solitary, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_Solitary, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_Solitary, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithCat,
            EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithCat,
            EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithCat,
            EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithCat,
            EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithCat,
            EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithCat,
            EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithCat,
            EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithCat,
            EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithCat,
            EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithCat,
            EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithCat,
            EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithCat,
            EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithCat,
            EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithCat,
            EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithCat,
            EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithCat,
            EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithCat,
            EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithCat,
            EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithCat,
            EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithCat,
            EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Cat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithDog, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithDog, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithDog, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithDog, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithDog, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithDog, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithDog, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithDog, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithDog, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithDog, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithDog, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithDog, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithDog, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithDog, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithDog, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithDog, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithDog, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithDog, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithDog, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithDog, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Dog, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithDonkey, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithDonkey, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithDonkey, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithDonkey, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithDonkey, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithDonkey, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithDonkey, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithDonkey, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithDonkey, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithDonkey, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithDonkey, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithDonkey, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithDonkey, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithDonkey, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithDonkey, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithDonkey, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithDonkey, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithDonkey, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithDonkey, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithDonkey, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Donkey, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithMule, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithMule, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithMule, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithMule, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithMule, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithMule, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithMule, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithMule, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithMule, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithMule, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithMule, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithMule, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithMule, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithMule, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithMule, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithMule, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithMule, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithMule, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithMule, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithMule, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Mule, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithLightHorse, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithLightHorse, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithLightHorse, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithLightHorse, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithLightHorse, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithLightHorse, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithLightHorse, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithLightHorse, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithLightHorse, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithLightHorse, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithLightHorse, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithLightHorse, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithLightHorse, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithLightHorse, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithLightHorse, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithLightHorse, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithLightHorse, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithLightHorse, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithLightHorse, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithLightHorse, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithHeavyHorse, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithHeavyHorse, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithHeavyHorse, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithHeavyHorse, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithHeavyHorse, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithHeavyHorse, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithHeavyHorse, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithHeavyHorse, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithHeavyHorse, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithHeavyHorse, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithHeavyHorse, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithHeavyHorse, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithHeavyHorse, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithHeavyHorse, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithHeavyHorse, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithHeavyHorse, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithHeavyHorse, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithHeavyHorse, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithHeavyHorse, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithHeavyHorse, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithLightWarhorse, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithLightWarhorse, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithLightWarhorse, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithLightWarhorse, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithLightWarhorse, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithLightWarhorse, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithLightWarhorse, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithLightWarhorse, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithLightWarhorse, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithLightWarhorse, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithLightWarhorse, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithLightWarhorse, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithLightWarhorse, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithLightWarhorse, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithLightWarhorse, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithLightWarhorse, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithLightWarhorse, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithLightWarhorse, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithLightWarhorse, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithLightWarhorse, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Light_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithHeavyWarhorse, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Horse_Heavy_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithCamel, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithCamel, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithCamel, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithCamel, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithCamel, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithCamel, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithCamel, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithCamel, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithCamel, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithCamel, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithCamel, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithCamel, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithCamel, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithCamel, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithCamel, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithCamel, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithCamel, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithCamel, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithCamel, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithCamel, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Camel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithPony, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithPony, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithPony, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithPony, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithPony, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithPony, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithPony, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithPony, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithPony, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithPony, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithPony, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithPony, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithPony, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithPony, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithPony, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithPony, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithPony, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithPony, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithPony, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithPony, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithWarpony, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithWarpony, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithWarpony, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithWarpony, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithWarpony, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithWarpony, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithWarpony, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithWarpony, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithWarpony, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithWarpony, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithWarpony, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithWarpony, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithWarpony, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithWarpony, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithWarpony, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithWarpony, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithWarpony, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithWarpony, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithWarpony, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithWarpony, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level1_WithRidingDog, EncounterCreatureConstants.NPC_Level1, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level2_WithRidingDog, EncounterCreatureConstants.NPC_Level2, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level4_WithRidingDog, EncounterCreatureConstants.NPC_Level4, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level6_WithRidingDog, EncounterCreatureConstants.NPC_Level6, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level8_WithRidingDog, EncounterCreatureConstants.NPC_Level8, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level10_WithRidingDog, EncounterCreatureConstants.NPC_Level10, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level12_WithRidingDog, EncounterCreatureConstants.NPC_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level14_WithRidingDog, EncounterCreatureConstants.NPC_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level16_WithRidingDog, EncounterCreatureConstants.NPC_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level18_WithRidingDog, EncounterCreatureConstants.NPC_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level3_WithRidingDog, EncounterCreatureConstants.NPC_Level3, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level5_WithRidingDog, EncounterCreatureConstants.NPC_Level5, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level7_WithRidingDog, EncounterCreatureConstants.NPC_Level7, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level9_WithRidingDog, EncounterCreatureConstants.NPC_Level9, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level11_WithRidingDog, EncounterCreatureConstants.NPC_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level13_WithRidingDog, EncounterCreatureConstants.NPC_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level15_WithRidingDog, EncounterCreatureConstants.NPC_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level17_WithRidingDog, EncounterCreatureConstants.NPC_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level19_WithRidingDog, EncounterCreatureConstants.NPC_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Local_Level20_WithRidingDog, EncounterCreatureConstants.NPC_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Dog_Riding, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Nymph_Solitary, EncounterCreatureConstants.Nymph, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Octopus_Solitary, EncounterCreatureConstants.Octopus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Octopus_Giant_Solitary, EncounterCreatureConstants.Octopus_Giant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ogre_Solitary, EncounterCreatureConstants.Ogre, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ogre_Pair, EncounterCreatureConstants.Ogre, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Ogre_Gang, EncounterCreatureConstants.Ogre, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Ogre_Band, EncounterCreatureConstants.Ogre, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Ogre_Barbarian_Solitary, EncounterCreatureConstants.Ogre_Barbarian, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ogre_Barbarian_Pair, EncounterCreatureConstants.Ogre_Barbarian, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Ogre_Barbarian_Gang, EncounterCreatureConstants.Ogre_Barbarian, AmountConstants.Range1,
            EncounterCreatureConstants.Ogre, AmountConstants.Range1To3)]
        [TestCase(EncounterConstants.Ogre_Barbarian_Band, EncounterCreatureConstants.Ogre_Barbarian, AmountConstants.Range1,
            EncounterCreatureConstants.Ogre, AmountConstants.Range4To7)]
        [TestCase(EncounterConstants.Ogre_Merrow_Solitary, EncounterCreatureConstants.Ogre_Merrow, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ogre_Merrow_Pair, EncounterCreatureConstants.Ogre_Merrow, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Ogre_Merrow_Gang, EncounterCreatureConstants.Ogre_Merrow, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Ogre_Merrow_Band, EncounterCreatureConstants.Ogre_Merrow, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Ogre_Merrow_Barbarian_Solitary, EncounterCreatureConstants.Ogre_Merrow_Barbarian, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ogre_Merrow_Barbarian_Pair, EncounterCreatureConstants.Ogre_Merrow_Barbarian, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Ogre_Merrow_Barbarian_Gang, EncounterCreatureConstants.Ogre_Merrow_Barbarian, AmountConstants.Range1,
            EncounterCreatureConstants.Ogre_Merrow, AmountConstants.Range1To3)]
        [TestCase(EncounterConstants.Ogre_Merrow_Barbarian_Band, EncounterCreatureConstants.Ogre_Merrow_Barbarian, AmountConstants.Range1,
            EncounterCreatureConstants.Ogre_Merrow, AmountConstants.Range4To7)]
        [TestCase(EncounterConstants.OgreMage_Solitary, EncounterCreatureConstants.OgreMage, AmountConstants.Range1)]
        [TestCase(EncounterConstants.OgreMage_Pair, EncounterCreatureConstants.OgreMage, AmountConstants.Range2)]
        [TestCase(EncounterConstants.OgreMage_Troupe, EncounterCreatureConstants.OgreMage, AmountConstants.Range1To2,
            EncounterCreatureConstants.Ogre, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Ooze_Gray_Solitary, EncounterCreatureConstants.Ooze_Gray, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ooze_OchreJelly_Solitary, EncounterCreatureConstants.Ooze_OchreJelly, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Orc_Gang, EncounterCreatureConstants.Orc_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Orc_Squad, EncounterCreatureConstants.Orc_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Orc_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Orc_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Orc_Band, EncounterCreatureConstants.Orc_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Orc_Noncombatant, AmountConstants.Range45To150,
            EncounterCreatureConstants.Orc_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Orc_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Orc_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Orc_Half_Gang, EncounterCreatureConstants.Orc_Half_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Orc_Half_Squad, EncounterCreatureConstants.Orc_Half_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Orc_Half_Sergeant, AmountConstants.Range2,
            EncounterCreatureConstants.Orc_Half_Leader, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Orc_Half_Band, EncounterCreatureConstants.Orc_Half_Warrior, AmountConstants.Range30To100,
            EncounterCreatureConstants.Orc_Half_Noncombatant, AmountConstants.Range45To150,
            EncounterCreatureConstants.Orc_Half_Sergeant, AmountConstants.Range3To10,
            EncounterCreatureConstants.Orc_Half_Lieutenant, AmountConstants.Range5,
            EncounterCreatureConstants.Orc_Half_Captain, AmountConstants.Range3)]
        [TestCase(EncounterConstants.Otyugh_Solitary, EncounterCreatureConstants.Otyugh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Otyugh_Pair, EncounterCreatureConstants.Otyugh, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Otyugh_Cluster, EncounterCreatureConstants.Otyugh, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Owl_Solitary, EncounterCreatureConstants.Owl, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Owl_Celestial_Solitary, EncounterCreatureConstants.Owl_Celestial, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Owl_Giant_Solitary, EncounterCreatureConstants.Owl_Giant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Owl_Giant_Pair, EncounterCreatureConstants.Owl_Giant, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Owl_Giant_Company, EncounterCreatureConstants.Owl_Giant, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Owlbear_Solitary, EncounterCreatureConstants.Owlbear, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Owlbear_Pair, EncounterCreatureConstants.Owlbear, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Owlbear_Pack, EncounterCreatureConstants.Owlbear, AmountConstants.Range3To8)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level1_Band, EncounterCreatureConstants.Paladin_Crusader_Level1, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level2_Band, EncounterCreatureConstants.Paladin_Crusader_Level2, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level3_Band, EncounterCreatureConstants.Paladin_Crusader_Level3, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level4_Band, EncounterCreatureConstants.Paladin_Crusader_Level4, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level5_Band, EncounterCreatureConstants.Paladin_Crusader_Level5, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level6_Band, EncounterCreatureConstants.Paladin_Crusader_Level6, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level7_Band, EncounterCreatureConstants.Paladin_Crusader_Level7, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level8_Band, EncounterCreatureConstants.Paladin_Crusader_Level8, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level9_Band, EncounterCreatureConstants.Paladin_Crusader_Level9, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level10_Band, EncounterCreatureConstants.Paladin_Crusader_Level10, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level11_Band, EncounterCreatureConstants.Paladin_Crusader_Level11, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level12_Band, EncounterCreatureConstants.Paladin_Crusader_Level12, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level13_Band, EncounterCreatureConstants.Paladin_Crusader_Level13, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level14_Band, EncounterCreatureConstants.Paladin_Crusader_Level14, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level15_Band, EncounterCreatureConstants.Paladin_Crusader_Level15, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level16_Band, EncounterCreatureConstants.Paladin_Crusader_Level16, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level17_Band, EncounterCreatureConstants.Paladin_Crusader_Level17, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level18_Band, EncounterCreatureConstants.Paladin_Crusader_Level18, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level19_Band, EncounterCreatureConstants.Paladin_Crusader_Level19, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Paladin_Crusader_Level20_Band, EncounterCreatureConstants.Paladin_Crusader_Level20, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Pegasus_Solitary, EncounterCreatureConstants.Pegasus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pegasus_Pair, EncounterCreatureConstants.Pegasus, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Pegasus_Herd, EncounterCreatureConstants.Pegasus, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.PhantomFungus_Solitary, EncounterCreatureConstants.PhantomFungus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.PhaseSpider_Solitary, EncounterCreatureConstants.PhaseSpider, AmountConstants.Range1)]
        [TestCase(EncounterConstants.PhaseSpider_Cluster, EncounterCreatureConstants.PhaseSpider, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Phasm_Solitary, EncounterCreatureConstants.Phasm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.PitFiend_Solitary, EncounterCreatureConstants.PitFiend, AmountConstants.Range1)]
        [TestCase(EncounterConstants.PitFiend_Pair, EncounterCreatureConstants.PitFiend, AmountConstants.Range2)]
        [TestCase(EncounterConstants.PitFiend_Team, EncounterCreatureConstants.PitFiend, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.PitFiend_Troupe, EncounterCreatureConstants.PitFiend, AmountConstants.Range1To2,
            EncounterCreatureConstants.HornedDevil_Cornugon, AmountConstants.Range2To5,
            EncounterCreatureConstants.BarbedDevil_Hamatula, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Pixie_Gang, EncounterCreatureConstants.Pixie, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Pixie_Band, EncounterCreatureConstants.Pixie, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Pixie_Tribe, EncounterCreatureConstants.Pixie, AmountConstants.Range20To80)]
        [TestCase(EncounterConstants.Pixie_WithIrresistableDance_Band, EncounterCreatureConstants.Pixie_WithIrresistableDance, AmountConstants.Range1,
            EncounterCreatureConstants.Pixie, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Pixie_WithIrresistableDance_Tribe, EncounterCreatureConstants.Pixie_WithIrresistableDance, AmountConstants.Range2To8,
            EncounterCreatureConstants.Pixie, AmountConstants.Range18To72)]
        [TestCase(EncounterConstants.Planetar_Solitary, EncounterCreatureConstants.Planetar, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Planetar_Pair, EncounterCreatureConstants.Planetar, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Pony_Solitary, EncounterCreatureConstants.Pony, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pony_War_Solitary, EncounterCreatureConstants.Pony_War, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Porpoise_Solitary, EncounterCreatureConstants.Porpoise, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Porpoise_Pair, EncounterCreatureConstants.Porpoise, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Porpoise_School, EncounterCreatureConstants.Porpoise, AmountConstants.Range3To20)]
        [TestCase(EncounterConstants.Porpoise_Celestial_Solitary, EncounterCreatureConstants.Porpoise_Celestial, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Porpoise_Celestial_Pair, EncounterCreatureConstants.Porpoise_Celestial, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Porpoise_Celestial_School, EncounterCreatureConstants.Porpoise_Celestial, AmountConstants.Range3To20)]
        [TestCase(EncounterConstants.PrayingMantis_Giant_Solitary, EncounterCreatureConstants.PrayingMantis_Giant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pseudodragon_Solitary, EncounterCreatureConstants.Pseudodragon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pseudodragon_Pair, EncounterCreatureConstants.Pseudodragon, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Pseudodragon_Clutch, EncounterCreatureConstants.Pseudodragon, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.PurpleWorm_Solitary, EncounterCreatureConstants.PurpleWorm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pyrohydra_5Heads_Solitary, EncounterCreatureConstants.Pyrohydra_5Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pyrohydra_6Heads_Solitary, EncounterCreatureConstants.Pyrohydra_6Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pyrohydra_7Heads_Solitary, EncounterCreatureConstants.Pyrohydra_7Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pyrohydra_8Heads_Solitary, EncounterCreatureConstants.Pyrohydra_8Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pyrohydra_9Heads_Solitary, EncounterCreatureConstants.Pyrohydra_9Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pyrohydra_10Heads_Solitary, EncounterCreatureConstants.Pyrohydra_10Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pyrohydra_11Heads_Solitary, EncounterCreatureConstants.Pyrohydra_11Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Pyrohydra_12Heads_Solitary, EncounterCreatureConstants.Pyrohydra_12Heads, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Quasit_Solitary, EncounterCreatureConstants.Quasit, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rakshasa_Solitary, EncounterCreatureConstants.Rakshasa, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rast_Solitary, EncounterCreatureConstants.Rast, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rast_Pair, EncounterCreatureConstants.Rast, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Rast_Cluster, EncounterCreatureConstants.Rast, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Rat_Plague, EncounterCreatureConstants.Rat, AmountConstants.Range10To100)]
        [TestCase(EncounterConstants.Rat_Dire_Solitary, EncounterCreatureConstants.Rat_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rat_Dire_Pack, EncounterCreatureConstants.Rat_Dire, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Rat_Dire_Fiendish_Solitary, EncounterCreatureConstants.Rat_Dire_Fiendish, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rat_Dire_Fiendish_Pack, EncounterCreatureConstants.Rat_Dire_Fiendish, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Rat_Swarm_Solitary, EncounterCreatureConstants.Rat_Swarm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rat_Swarm_Pack, EncounterCreatureConstants.Rat_Swarm, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Rat_Swarm_Infestation, EncounterCreatureConstants.Rat_Swarm, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.Raven_Solitary, EncounterCreatureConstants.Raven, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Ravid_WithAnimatedObjects, EncounterCreatureConstants.Ravid, AmountConstants.Range1,
            EncounterCreatureConstants.AnimatedObject_Colossal, AmountConstants.Range17PercentTo1,
            EncounterCreatureConstants.AnimatedObject_Gargantuan, AmountConstants.Range25PercentTo1,
            EncounterCreatureConstants.AnimatedObject_Huge, AmountConstants.Range33PercentTo1,
            EncounterCreatureConstants.AnimatedObject_Large, AmountConstants.Range0To1,
            EncounterCreatureConstants.AnimatedObject_Medium, AmountConstants.Range0To1,
            EncounterCreatureConstants.AnimatedObject_Small, AmountConstants.Range0To2,
            EncounterCreatureConstants.AnimatedObject_Tiny, AmountConstants.Range0To4)]
        [TestCase(EncounterConstants.Raven_Fiendish_Solitary, EncounterCreatureConstants.Raven_Fiendish, AmountConstants.Range1)]
        [TestCase(EncounterConstants.RazorBoar_Solitary, EncounterCreatureConstants.RazorBoar, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Remorhaz_Solitary, EncounterCreatureConstants.Remorhaz, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Retriever_Solitary, EncounterCreatureConstants.Retriever, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rhinoceras_Solitary, EncounterCreatureConstants.Rhinoceras, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rhinoceras_Herd, EncounterCreatureConstants.Rhinoceras, AmountConstants.Range2To12)]
        [TestCase(EncounterConstants.Roc_Solitary, EncounterCreatureConstants.Roc, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Roc_Pair, EncounterCreatureConstants.Roc, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level1_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level2_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level3_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level4_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level5_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level6_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level7_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level8_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level9_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level10_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level11_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level12_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level13_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level14_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level15_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level16_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level17_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level18_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level19_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Rogue_Pickpocket_Level20_Solitary, EncounterCreatureConstants.Rogue_Pickpocket_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Roper_Solitary, EncounterCreatureConstants.Roper, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Roper_Pair, EncounterCreatureConstants.Roper, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Roper_Cluster, EncounterCreatureConstants.Roper, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.RustMonster_Solitary, EncounterCreatureConstants.RustMonster, AmountConstants.Range1)]
        [TestCase(EncounterConstants.RustMonster_Pair, EncounterCreatureConstants.RustMonster, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Sahuagin_Solitary, EncounterCreatureConstants.Sahuagin, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Sahuagin_Pair, EncounterCreatureConstants.Sahuagin, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Sahuagin_Team, EncounterCreatureConstants.Sahuagin, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Sahuagin_Patrol_WithDireSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range11To20,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range1,
            EncounterCreatureConstants.Shark_Dire, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Sahuagin_Patrol_WithMediumSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range11To20,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range1,
            EncounterCreatureConstants.Shark_Medium, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Sahuagin_Patrol_WithLargeSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range11To20,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range1,
            EncounterCreatureConstants.Shark_Large, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Sahuagin_Patrol_WithHugeSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range11To20,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range1,
            EncounterCreatureConstants.Shark_Huge, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Sahuagin_Band_WithDireSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range20To80,
            EncounterCreatureConstants.Sahuagin_Noncombatant, AmountConstants.Range20To80,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range1To4,
            EncounterCreatureConstants.Sahuagin_Chieftan, AmountConstants.Range1To4,
            EncounterCreatureConstants.Shark_Dire, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Sahuagin_Band_WithMediumSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range20To80,
            EncounterCreatureConstants.Sahuagin_Noncombatant, AmountConstants.Range20To80,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range1To4,
            EncounterCreatureConstants.Sahuagin_Chieftan, AmountConstants.Range1To4,
            EncounterCreatureConstants.Shark_Medium, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Sahuagin_Band_WithLargeSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range20To80,
            EncounterCreatureConstants.Sahuagin_Noncombatant, AmountConstants.Range20To80,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range1To4,
            EncounterCreatureConstants.Sahuagin_Chieftan, AmountConstants.Range1To4,
            EncounterCreatureConstants.Shark_Large, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Sahuagin_Band_WithHugeSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range20To80,
            EncounterCreatureConstants.Sahuagin_Noncombatant, AmountConstants.Range20To80,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range1To4,
            EncounterCreatureConstants.Sahuagin_Chieftan, AmountConstants.Range1To4,
            EncounterCreatureConstants.Shark_Huge, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Sahuagin_Tribe_WithDireSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range70To160,
            EncounterCreatureConstants.Sahuagin_Noncombatant, AmountConstants.Range70To160,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range4To8,
            EncounterCreatureConstants.Sahuagin_Chieftan, AmountConstants.Range2To4,
            EncounterCreatureConstants.Sahuagin_Guard, AmountConstants.Range9,
            EncounterCreatureConstants.Sahuagin_Underpriest, AmountConstants.Range1To4,
            EncounterCreatureConstants.Sahuagin_Priest, AmountConstants.Range1,
            EncounterCreatureConstants.Sahuagin_Baron, AmountConstants.Range1,
            EncounterCreatureConstants.Shark_Dire, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Sahuagin_Tribe_WithMediumSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range70To160,
            EncounterCreatureConstants.Sahuagin_Noncombatant, AmountConstants.Range70To160,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range4To8,
            EncounterCreatureConstants.Sahuagin_Chieftan, AmountConstants.Range2To4,
            EncounterCreatureConstants.Sahuagin_Guard, AmountConstants.Range9,
            EncounterCreatureConstants.Sahuagin_Underpriest, AmountConstants.Range1To4,
            EncounterCreatureConstants.Sahuagin_Priest, AmountConstants.Range1,
            EncounterCreatureConstants.Sahuagin_Baron, AmountConstants.Range1,
            EncounterCreatureConstants.Shark_Medium, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Sahuagin_Tribe_WithLargeSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range70To160,
            EncounterCreatureConstants.Sahuagin_Noncombatant, AmountConstants.Range70To160,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range4To8,
            EncounterCreatureConstants.Sahuagin_Chieftan, AmountConstants.Range2To4,
            EncounterCreatureConstants.Sahuagin_Guard, AmountConstants.Range9,
            EncounterCreatureConstants.Sahuagin_Underpriest, AmountConstants.Range1To4,
            EncounterCreatureConstants.Sahuagin_Priest, AmountConstants.Range1,
            EncounterCreatureConstants.Sahuagin_Baron, AmountConstants.Range1,
            EncounterCreatureConstants.Shark_Large, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Sahuagin_Tribe_WithHugeSharks, EncounterCreatureConstants.Sahuagin, AmountConstants.Range70To160,
            EncounterCreatureConstants.Sahuagin_Noncombatant, AmountConstants.Range70To160,
            EncounterCreatureConstants.Sahuagin_Lieutenant, AmountConstants.Range4To8,
            EncounterCreatureConstants.Sahuagin_Chieftan, AmountConstants.Range2To4,
            EncounterCreatureConstants.Sahuagin_Guard, AmountConstants.Range9,
            EncounterCreatureConstants.Sahuagin_Underpriest, AmountConstants.Range1To4,
            EncounterCreatureConstants.Sahuagin_Priest, AmountConstants.Range1,
            EncounterCreatureConstants.Sahuagin_Baron, AmountConstants.Range1,
            EncounterCreatureConstants.Shark_Huge, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Salamander_Flamebrother_Solitary, EncounterCreatureConstants.Salamander_Flamebrother, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Salamander_Flamebrother_Pair, EncounterCreatureConstants.Salamander_Flamebrother, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Salamander_Flamebrother_Cluster, EncounterCreatureConstants.Salamander_Flamebrother, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Salamander_Average_Solitary, EncounterCreatureConstants.Salamander_Average, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Salamander_Average_Pair, EncounterCreatureConstants.Salamander_Average, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Salamander_Average_Cluster, EncounterCreatureConstants.Salamander_Average, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Salamander_Noble_Solitary, EncounterCreatureConstants.Salamander_Noble, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Salamander_Noble_Pair, EncounterCreatureConstants.Salamander_Noble, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Salamander_Noble_NobleParty, EncounterCreatureConstants.Salamander_Noble, AmountConstants.Range9To14)]
        [TestCase(EncounterConstants.Satyr_Solitary, EncounterCreatureConstants.Satyr_WithPipes, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Satyr_Pair, EncounterCreatureConstants.Satyr_WithPipes, AmountConstants.Range1,
            EncounterCreatureConstants.Satyr, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Satyr_Band, EncounterCreatureConstants.Satyr_WithPipes, AmountConstants.Range1,
            EncounterCreatureConstants.Satyr, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Satyr_Troop, EncounterCreatureConstants.Satyr_WithPipes, AmountConstants.Range1,
            EncounterCreatureConstants.Satyr, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Tiny_Colony, EncounterCreatureConstants.Scorpion_Monstrous_Tiny, AmountConstants.Range8To16)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Small_Colony, EncounterCreatureConstants.Scorpion_Monstrous_Small, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Small_Swarm, EncounterCreatureConstants.Scorpion_Monstrous_Small, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Medium_Solitary, EncounterCreatureConstants.Scorpion_Monstrous_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Medium_Colony, EncounterCreatureConstants.Scorpion_Monstrous_Medium, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Large_Solitary, EncounterCreatureConstants.Scorpion_Monstrous_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Large_Colony, EncounterCreatureConstants.Scorpion_Monstrous_Large, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Huge_Solitary, EncounterCreatureConstants.Scorpion_Monstrous_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Huge_Colony, EncounterCreatureConstants.Scorpion_Monstrous_Huge, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Gargantuan_Solitary, EncounterCreatureConstants.Scorpion_Monstrous_Gargantuan, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Scorpion_Monstrous_Colossal_Solitary, EncounterCreatureConstants.Scorpion_Monstrous_Colossal, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Scorpionfolk_Solitary, EncounterCreatureConstants.Scorpionfolk, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Scorpionfolk_Pair, EncounterCreatureConstants.Scorpionfolk, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Scorpionfolk_Company, EncounterCreatureConstants.Scorpionfolk, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Scorpionfolk_Patrol, EncounterCreatureConstants.Scorpionfolk, AmountConstants.Range6To20,
            EncounterCreatureConstants.Scorpion_Monstrous_Medium, AmountConstants.Range2To8,
            EncounterCreatureConstants.Scorpionfolk_Ranger_3rdTo5th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Scorpionfolk_Troop, EncounterCreatureConstants.Scorpionfolk, AmountConstants.Range21To40,
            EncounterCreatureConstants.Scorpion_Monstrous_Medium, AmountConstants.Range4To32,
            EncounterCreatureConstants.Scorpion_Monstrous_Large, AmountConstants.Range1To4,
            EncounterCreatureConstants.Scorpionfolk_Cleric, AmountConstants.Range1,
            EncounterCreatureConstants.Scorpionfolk_Ranger_6thTo8th, AmountConstants.Range1)]
        [TestCase(EncounterConstants.SeaCat_Solitary, EncounterCreatureConstants.SeaCat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.SeaCat_Pair, EncounterCreatureConstants.SeaCat, AmountConstants.Range2)]
        [TestCase(EncounterConstants.SeaCat_Pride, EncounterCreatureConstants.SeaCat, AmountConstants.Range5To12)]
        [TestCase(EncounterConstants.SeaHag_Solitary, EncounterCreatureConstants.SeaHag, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Shadow_Solitary, EncounterCreatureConstants.Shadow, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Shadow_Gang, EncounterCreatureConstants.Shadow, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Shadow_Swarm, EncounterCreatureConstants.Shadow, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Shadow_Greater_Solitary, EncounterCreatureConstants.Shadow_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.ShadowMastiff_Solitary, EncounterCreatureConstants.ShadowMastiff, AmountConstants.Range1)]
        [TestCase(EncounterConstants.ShadowMastiff_Pair, EncounterCreatureConstants.ShadowMastiff, AmountConstants.Range2)]
        [TestCase(EncounterConstants.ShadowMastiff_Pack, EncounterCreatureConstants.ShadowMastiff, AmountConstants.Range5To12)]
        [TestCase(EncounterConstants.ShamblingMound_Solitary, EncounterCreatureConstants.ShamblingMound, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Shark_Dire_Solitary, EncounterCreatureConstants.Shark_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Shark_Dire_School, EncounterCreatureConstants.Shark_Dire, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Shark_Medium_Solitary, EncounterCreatureConstants.Shark_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Shark_Medium_School, EncounterCreatureConstants.Shark_Medium, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Shark_Medium_Pack, EncounterCreatureConstants.Shark_Medium, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Shark_Large_Solitary, EncounterCreatureConstants.Shark_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Shark_Large_School, EncounterCreatureConstants.Shark_Large, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Shark_Large_Pack, EncounterCreatureConstants.Shark_Large, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Shark_Huge_Solitary, EncounterCreatureConstants.Shark_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Shark_Huge_School, EncounterCreatureConstants.Shark_Huge, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Shark_Huge_Pack, EncounterCreatureConstants.Shark_Huge, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.ShieldGuardian_Solitary, EncounterCreatureConstants.ShieldGuardian, AmountConstants.Range1)]
        [TestCase(EncounterConstants.ShockerLizard_Solitary, EncounterCreatureConstants.ShockerLizard, AmountConstants.Range1)]
        [TestCase(EncounterConstants.ShockerLizard_Pair, EncounterCreatureConstants.ShockerLizard, AmountConstants.Range2)]
        [TestCase(EncounterConstants.ShockerLizard_Clutch, EncounterCreatureConstants.ShockerLizard, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.ShockerLizard_Colony, EncounterCreatureConstants.ShockerLizard, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Shrieker_Solitary, EncounterCreatureConstants.Shrieker, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Shrieker_Patch, EncounterCreatureConstants.Shrieker, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Skeleton_Human_SmallGroup, EncounterCreatureConstants.Skeleton_Human, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Skeleton_Human_Group, EncounterCreatureConstants.Skeleton_Human, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Skeleton_Human_LargeGroup, EncounterCreatureConstants.Skeleton_Human, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Skeleton_Wolf_SmallGroup, EncounterCreatureConstants.Skeleton_Wolf, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Skeleton_Wolf_Group, EncounterCreatureConstants.Skeleton_Wolf, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Skeleton_Wolf_LargeGroup, EncounterCreatureConstants.Skeleton_Wolf, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Skeleton_Owlbear_SmallGroup, EncounterCreatureConstants.Skeleton_Owlbear, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Skeleton_Owlbear_Group, EncounterCreatureConstants.Skeleton_Owlbear, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Skeleton_Owlbear_LargeGroup, EncounterCreatureConstants.Skeleton_Owlbear, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Skeleton_Troll_SmallGroup, EncounterCreatureConstants.Skeleton_Troll, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Skeleton_Troll_Group, EncounterCreatureConstants.Skeleton_Troll, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Skeleton_Troll_LargeGroup, EncounterCreatureConstants.Skeleton_Troll, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Skeleton_Chimera_SmallGroup, EncounterCreatureConstants.Skeleton_Chimera, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Skeleton_Chimera_Group, EncounterCreatureConstants.Skeleton_Chimera, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Skeleton_Chimera_LargeGroup, EncounterCreatureConstants.Skeleton_Chimera, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Skeleton_Ettin_SmallGroup, EncounterCreatureConstants.Skeleton_Ettin, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Skeleton_Ettin_Group, EncounterCreatureConstants.Skeleton_Ettin, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Skeleton_Ettin_LargeGroup, EncounterCreatureConstants.Skeleton_Ettin, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Skeleton_Megaraptor_SmallGroup, EncounterCreatureConstants.Skeleton_Megaraptor, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Skeleton_Megaraptor_Group, EncounterCreatureConstants.Skeleton_Megaraptor, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Skeleton_Megaraptor_LargeGroup, EncounterCreatureConstants.Skeleton_Megaraptor, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Skeleton_Giant_Cloud_SmallGroup, EncounterCreatureConstants.Skeleton_Giant_Cloud, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Skeleton_Giant_Cloud_Group, EncounterCreatureConstants.Skeleton_Giant_Cloud, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Skeleton_Giant_Cloud_LargeGroup, EncounterCreatureConstants.Skeleton_Giant_Cloud, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Skeleton_Dragon_Red_YoungAdult_SmallGroup, EncounterCreatureConstants.Skeleton_Dragon_Red_YoungAdult, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Skeleton_Dragon_Red_YoungAdult_Group, EncounterCreatureConstants.Skeleton_Dragon_Red_YoungAdult, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Skeleton_Dragon_Red_YoungAdult_LargeGroup, EncounterCreatureConstants.Skeleton_Dragon_Red_YoungAdult, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Skum_Brood, EncounterCreatureConstants.Skum, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Skum_Pack, EncounterCreatureConstants.Skum, AmountConstants.Range6To15)]
        [TestCase(EncounterConstants.Slaad_Red_Solitary, EncounterCreatureConstants.Slaad_Red, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Slaad_Red_Pair, EncounterCreatureConstants.Slaad_Red, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Slaad_Red_Gang, EncounterCreatureConstants.Slaad_Red, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Slaad_Red_Pack, EncounterCreatureConstants.Slaad_Red, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Slaad_Blue_Solitary, EncounterCreatureConstants.Slaad_Blue, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Slaad_Blue_Pair, EncounterCreatureConstants.Slaad_Blue, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Slaad_Blue_Gang, EncounterCreatureConstants.Slaad_Blue, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Slaad_Blue_Pack, EncounterCreatureConstants.Slaad_Blue, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Slaad_Green_Solitary, EncounterCreatureConstants.Slaad_Green, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Slaad_Green_Gang, EncounterCreatureConstants.Slaad_Green, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Slaad_Gray_Solitary, EncounterCreatureConstants.Slaad_Gray, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Slaad_Gray_Pair, EncounterCreatureConstants.Slaad_Gray, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Slaad_Death_Solitary, EncounterCreatureConstants.Slaad_Death, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Slaad_Death_Pair, EncounterCreatureConstants.Slaad_Death, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Snake_Constrictor_Solitary, EncounterCreatureConstants.Snake_Constrictor, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Snake_Constrictor_Giant_Solitary, EncounterCreatureConstants.Snake_Constrictor_Giant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Snake_Viper_Tiny_Solitary, EncounterCreatureConstants.Snake_Viper_Tiny, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Snake_Viper_Small_Solitary, EncounterCreatureConstants.Snake_Viper_Small, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Snake_Viper_Medium_Solitary, EncounterCreatureConstants.Snake_Viper_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Snake_Viper_Large_Solitary, EncounterCreatureConstants.Snake_Viper_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Snake_Viper_Huge_Solitary, EncounterCreatureConstants.Snake_Viper_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Solar_Solitary, EncounterCreatureConstants.Solar, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Solar_Pair, EncounterCreatureConstants.Solar, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Spectre_Solitary, EncounterCreatureConstants.Spectre, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Spectre_Gang, EncounterCreatureConstants.Spectre, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Spectre_Swarm, EncounterCreatureConstants.Spectre, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Spider_Monstrous_Tiny_Colony, EncounterCreatureConstants.Spider_Monstrous_Tiny, AmountConstants.Range8To16)]
        [TestCase(EncounterConstants.Spider_Monstrous_Small_Colony, EncounterCreatureConstants.Spider_Monstrous_Small, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Spider_Monstrous_Small_Swarm, EncounterCreatureConstants.Spider_Monstrous_Small, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Spider_Monstrous_Medium_Solitary, EncounterCreatureConstants.Spider_Monstrous_Medium, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Spider_Monstrous_Medium_Colony, EncounterCreatureConstants.Spider_Monstrous_Medium, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Spider_Monstrous_Large_Solitary, EncounterCreatureConstants.Spider_Monstrous_Large, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Spider_Monstrous_Large_Colony, EncounterCreatureConstants.Spider_Monstrous_Large, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Spider_Monstrous_Huge_Solitary, EncounterCreatureConstants.Spider_Monstrous_Huge, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Spider_Monstrous_Huge_Colony, EncounterCreatureConstants.Spider_Monstrous_Huge, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Spider_Monstrous_Gargantuan_Solitary, EncounterCreatureConstants.Spider_Monstrous_Gargantuan, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Spider_Monstrous_Colossal_Solitary, EncounterCreatureConstants.Spider_Monstrous_Colossal, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Spider_Swarm_Solitary, EncounterCreatureConstants.Spider_Swarm, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Spider_Swarm_Tangle, EncounterCreatureConstants.Spider_Swarm, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Spider_Swarm_Colony, EncounterCreatureConstants.Spider_Swarm, AmountConstants.Range7To12)]
        [TestCase(EncounterConstants.SpiderEater_Solitary, EncounterCreatureConstants.SpiderEater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Squid_Solitary, EncounterCreatureConstants.Squid, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Squid_School, EncounterCreatureConstants.Squid, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Squid_Giant_Solitary, EncounterCreatureConstants.Squid_Giant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.StagBeetle_Giant_Cluster, EncounterCreatureConstants.StagBeetle_Giant, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.StagBeetle_Giant_Mass, EncounterCreatureConstants.StagBeetle_Giant, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Stirge_Colony, EncounterCreatureConstants.Stirge, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Stirge_Flock, EncounterCreatureConstants.Stirge, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Stirge_Storm, EncounterCreatureConstants.Stirge, AmountConstants.Range9To14)]
        [TestCase(EncounterConstants.Succubus_Solitary, EncounterCreatureConstants.Succubus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Svirfneblin_Company, EncounterCreatureConstants.Svirfneblin_Warrior, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Svirfneblin_Squad, EncounterCreatureConstants.Svirfneblin_Warrior, AmountConstants.Range11To20,
            EncounterCreatureConstants.Svirfneblin_Leader, AmountConstants.Range1,
            EncounterCreatureConstants.Svirfneblin_Lieutenant_3rd, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Svirfneblin_Band, EncounterCreatureConstants.Svirfneblin_Warrior, AmountConstants.Range30To50,
            EncounterCreatureConstants.Svirfneblin_Sergeant, AmountConstants.Range2To3,
            EncounterCreatureConstants.Svirfneblin_Lieutenant_5th, AmountConstants.Range5,
            EncounterCreatureConstants.Svirfneblin_Captain, AmountConstants.Range3,
            EncounterCreatureConstants.Elemental_Earth_Medium, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Tarrasque_Solitary, EncounterCreatureConstants.Tarrasque, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Tendriculos_Solitary, EncounterCreatureConstants.Tendriculos, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Thoqqua_Solitary, EncounterCreatureConstants.Thoqqua, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Thoqqua_Pair, EncounterCreatureConstants.Thoqqua, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Tiefling_Solitary, EncounterCreatureConstants.Tiefling_Warrior, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Tiefling_Pair, EncounterCreatureConstants.Tiefling_Warrior, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Tiefling_Team, EncounterCreatureConstants.Tiefling_Warrior, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Tiger_Solitary, EncounterCreatureConstants.Tiger, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Tiger_Dire_Solitary, EncounterCreatureConstants.Tiger_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Tiger_Dire_Pair, EncounterCreatureConstants.Tiger_Dire, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Titan_Solitary, EncounterCreatureConstants.Titan, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Titan_Pair, EncounterCreatureConstants.Titan, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Toad_Swarm, EncounterCreatureConstants.Toad, AmountConstants.Range10To100)]
        [TestCase(EncounterConstants.Tojanida_Adult_Solitary, EncounterCreatureConstants.Tojanida_Adult, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Tojanida_Adult_Clutch, EncounterCreatureConstants.Tojanida_Adult, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Tojanida_Elder_Solitary, EncounterCreatureConstants.Tojanida_Elder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Tojanida_Elder_Clutch, EncounterCreatureConstants.Tojanida_Elder, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Tojanida_Juvenile_Solitary, EncounterCreatureConstants.Tojanida_Juvenile, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Tojanida_Juvenile_Clutch, EncounterCreatureConstants.Tojanida_Juvenile, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Treant_Solitary, EncounterCreatureConstants.Treant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Treant_Grove, EncounterCreatureConstants.Treant, AmountConstants.Range4To7)]
        [TestCase(EncounterConstants.Triceratops_Solitary, EncounterCreatureConstants.Triceratops, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Triceratops_Pair, EncounterCreatureConstants.Triceratops, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Triceratops_Herd, EncounterCreatureConstants.Triceratops, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Triton_Company, EncounterCreatureConstants.Triton, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Triton_Squad, EncounterCreatureConstants.Triton, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Triton_Band, EncounterCreatureConstants.Triton, AmountConstants.Range20To80)]
        [TestCase(EncounterConstants.Troglodyte_Clutch, EncounterCreatureConstants.Troglodyte, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Troglodyte_Squad, EncounterCreatureConstants.Troglodyte, AmountConstants.Range6To11,
            EncounterCreatureConstants.Lizard_Monitor, AmountConstants.Range1To2)]
        [TestCase(EncounterConstants.Troglodyte_Band, EncounterCreatureConstants.Troglodyte, AmountConstants.Range20To80,
            EncounterCreatureConstants.Troglodyte_Noncombatant, AmountConstants.Range4To16,
            EncounterCreatureConstants.Lizard_Monitor, AmountConstants.Range3To13)]
        [TestCase(EncounterConstants.Troll_Solitary, EncounterCreatureConstants.Troll, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Troll_Gang, EncounterCreatureConstants.Troll, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Troll_Hunter_Solitary, EncounterCreatureConstants.Troll_Hunter, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Troll_Scrag_Solitary, EncounterCreatureConstants.Troll_Scrag, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Troll_Scrag_Gang, EncounterCreatureConstants.Troll_Scrag, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.Troll_Scrag_Hunter_Solitary, EncounterCreatureConstants.Troll_Scrag_Hunter, AmountConstants.Range1)]
        [TestCase(EncounterConstants.TrumpetArchon_Solitary, EncounterCreatureConstants.TrumpetArchon, AmountConstants.Range1)]
        [TestCase(EncounterConstants.TrumpetArchon_Pair, EncounterCreatureConstants.TrumpetArchon, AmountConstants.Range2)]
        [TestCase(EncounterConstants.TrumpetArchon_Squad, EncounterCreatureConstants.TrumpetArchon, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Tyrannosaurus_Solitary, EncounterCreatureConstants.Tyrannosaurus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Tyrannosaurus_Pair, EncounterCreatureConstants.Tyrannosaurus, AmountConstants.Range2)]
        [TestCase(EncounterConstants.UmberHulk_Solitary, EncounterCreatureConstants.UmberHulk, AmountConstants.Range1)]
        [TestCase(EncounterConstants.UmberHulk_Cluster, EncounterCreatureConstants.UmberHulk, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.UmberHulk_TrulyHorrid_Solitary, EncounterCreatureConstants.UmberHulk_TrulyHorrid, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Unicorn_Solitary, EncounterCreatureConstants.Unicorn, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Unicorn_Pair, EncounterCreatureConstants.Unicorn, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Unicorn_Grace, EncounterCreatureConstants.Unicorn, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Unicorn_CelestialCharger_Solitary, EncounterCreatureConstants.Unicorn_CelestialCharger, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level1_Solitary, EncounterCreatureConstants.Vampire_Level1, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level2_Solitary, EncounterCreatureConstants.Vampire_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level3_Solitary, EncounterCreatureConstants.Vampire_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level4_Solitary, EncounterCreatureConstants.Vampire_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level5_Solitary, EncounterCreatureConstants.Vampire_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level6_Solitary, EncounterCreatureConstants.Vampire_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level7_Solitary, EncounterCreatureConstants.Vampire_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level8_Solitary, EncounterCreatureConstants.Vampire_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level9_Solitary, EncounterCreatureConstants.Vampire_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level10_Solitary, EncounterCreatureConstants.Vampire_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level11_Solitary, EncounterCreatureConstants.Vampire_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level12_Solitary, EncounterCreatureConstants.Vampire_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level13_Solitary, EncounterCreatureConstants.Vampire_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level14_Solitary, EncounterCreatureConstants.Vampire_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level15_Solitary, EncounterCreatureConstants.Vampire_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level16_Solitary, EncounterCreatureConstants.Vampire_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level17_Solitary, EncounterCreatureConstants.Vampire_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level18_Solitary, EncounterCreatureConstants.Vampire_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level19_Solitary, EncounterCreatureConstants.Vampire_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level20_Solitary, EncounterCreatureConstants.Vampire_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vampire_Level1_Pair, EncounterCreatureConstants.Vampire_Level1, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level2_Pair, EncounterCreatureConstants.Vampire_Level2, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level3_Pair, EncounterCreatureConstants.Vampire_Level3, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level4_Pair, EncounterCreatureConstants.Vampire_Level4, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level5_Pair, EncounterCreatureConstants.Vampire_Level5, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level6_Pair, EncounterCreatureConstants.Vampire_Level6, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level7_Pair, EncounterCreatureConstants.Vampire_Level7, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level8_Pair, EncounterCreatureConstants.Vampire_Level8, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level9_Pair, EncounterCreatureConstants.Vampire_Level9, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level10_Pair, EncounterCreatureConstants.Vampire_Level10, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level11_Pair, EncounterCreatureConstants.Vampire_Level11, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level12_Pair, EncounterCreatureConstants.Vampire_Level12, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level13_Pair, EncounterCreatureConstants.Vampire_Level13, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level14_Pair, EncounterCreatureConstants.Vampire_Level14, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level15_Pair, EncounterCreatureConstants.Vampire_Level15, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level16_Pair, EncounterCreatureConstants.Vampire_Level16, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level17_Pair, EncounterCreatureConstants.Vampire_Level17, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level18_Pair, EncounterCreatureConstants.Vampire_Level18, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level19_Pair, EncounterCreatureConstants.Vampire_Level19, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level20_Pair, EncounterCreatureConstants.Vampire_Level20, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vampire_Level1_Gang, EncounterCreatureConstants.Vampire_Level1, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level2_Gang, EncounterCreatureConstants.Vampire_Level2, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level3_Gang, EncounterCreatureConstants.Vampire_Level3, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level4_Gang, EncounterCreatureConstants.Vampire_Level4, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level5_Gang, EncounterCreatureConstants.Vampire_Level5, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level6_Gang, EncounterCreatureConstants.Vampire_Level6, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level7_Gang, EncounterCreatureConstants.Vampire_Level7, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level8_Gang, EncounterCreatureConstants.Vampire_Level8, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level9_Gang, EncounterCreatureConstants.Vampire_Level9, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level10_Gang, EncounterCreatureConstants.Vampire_Level10, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level11_Gang, EncounterCreatureConstants.Vampire_Level11, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level12_Gang, EncounterCreatureConstants.Vampire_Level12, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level13_Gang, EncounterCreatureConstants.Vampire_Level13, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level14_Gang, EncounterCreatureConstants.Vampire_Level14, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level15_Gang, EncounterCreatureConstants.Vampire_Level15, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level16_Gang, EncounterCreatureConstants.Vampire_Level16, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level17_Gang, EncounterCreatureConstants.Vampire_Level17, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level18_Gang, EncounterCreatureConstants.Vampire_Level18, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level19_Gang, EncounterCreatureConstants.Vampire_Level19, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level20_Gang, EncounterCreatureConstants.Vampire_Level20, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vampire_Level1_Troupe, EncounterCreatureConstants.Vampire_Level1, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level2_Troupe, EncounterCreatureConstants.Vampire_Level2, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level3_Troupe, EncounterCreatureConstants.Vampire_Level3, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level4_Troupe, EncounterCreatureConstants.Vampire_Level4, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level5_Troupe, EncounterCreatureConstants.Vampire_Level5, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level6_Troupe, EncounterCreatureConstants.Vampire_Level6, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level7_Troupe, EncounterCreatureConstants.Vampire_Level7, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level8_Troupe, EncounterCreatureConstants.Vampire_Level8, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level9_Troupe, EncounterCreatureConstants.Vampire_Level9, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level10_Troupe, EncounterCreatureConstants.Vampire_Level10, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level11_Troupe, EncounterCreatureConstants.Vampire_Level11, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level12_Troupe, EncounterCreatureConstants.Vampire_Level12, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level13_Troupe, EncounterCreatureConstants.Vampire_Level13, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level14_Troupe, EncounterCreatureConstants.Vampire_Level14, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level15_Troupe, EncounterCreatureConstants.Vampire_Level15, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level16_Troupe, EncounterCreatureConstants.Vampire_Level16, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level17_Troupe, EncounterCreatureConstants.Vampire_Level17, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level18_Troupe, EncounterCreatureConstants.Vampire_Level18, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level19_Troupe, EncounterCreatureConstants.Vampire_Level19, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vampire_Level20_Troupe, EncounterCreatureConstants.Vampire_Level20, AmountConstants.Range1To2,
            EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.VampireSpawn_Solitary, EncounterCreatureConstants.VampireSpawn, AmountConstants.Range1)]
        [TestCase(EncounterConstants.VampireSpawn_Pack, EncounterCreatureConstants.VampireSpawn, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vargouille_Cluster, EncounterCreatureConstants.Vargouille, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Vargouille_Mob, EncounterCreatureConstants.Vargouille, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.VioletFungus_Solitary, EncounterCreatureConstants.VioletFungus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.VioletFungus_Patch, EncounterCreatureConstants.VioletFungus, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.VioletFungus_MixedPatch, EncounterCreatureConstants.VioletFungus, AmountConstants.Range2To4,
            EncounterCreatureConstants.Shrieker, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vrock_Solitary, EncounterCreatureConstants.Vrock, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Vrock_Pair, EncounterCreatureConstants.Vrock, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Vrock_Gang, EncounterCreatureConstants.Vrock, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Vrock_Squad, EncounterCreatureConstants.Vrock, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level1_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level1, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level2_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level2, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level4_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level4, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level6_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level6, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level8_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level8, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level10_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level10, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level12_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level12, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level14_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level14, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level16_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level16, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level18_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level18, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level3_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level3, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level5_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level5, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level7_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level7, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level9_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level9, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level11_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level11, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level13_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level13, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level15_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level15, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level17_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level17, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level19_Gang,
            EncounterCreatureConstants.Warrior_Bandit_Level19, AmountConstants.Range5To14,
            EncounterCreatureConstants.Warrior_Leader_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level1_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level1, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level2, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level2_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level2, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level3, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level4_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level4, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level5, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level6_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level6, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level8_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level8, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level10_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level10, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level12_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level12, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level14_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level14, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level16_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level16, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level18_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level18, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level3_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level3, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level4, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level5_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level5, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level7_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level7, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level9_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level9, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level11_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level11, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level13_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level13, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level15_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level15, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level17_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level17, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level19_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level19, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Bandit_Level20_GangWithFighter,
            EncounterCreatureConstants.Warrior_Bandit_Level20, AmountConstants.Range5To14,
            EncounterCreatureConstants.Fighter_Leader_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level1_Patrol, EncounterCreatureConstants.Warrior_Guard_Level1, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Warrior_Guard_Level2_Patrol, EncounterCreatureConstants.Warrior_Guard_Level2, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Warrior_Guard_Level4_Patrol, EncounterCreatureConstants.Warrior_Guard_Level4, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Warrior_Guard_Level6_Patrol, EncounterCreatureConstants.Warrior_Guard_Level6, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Warrior_Guard_Level8_Patrol, EncounterCreatureConstants.Warrior_Guard_Level8, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Warrior_Guard_Level10_Patrol, EncounterCreatureConstants.Warrior_Guard_Level10, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Warrior_Guard_Level3_Patrol, EncounterCreatureConstants.Warrior_Guard_Level3, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Warrior_Guard_Level5_Patrol, EncounterCreatureConstants.Warrior_Guard_Level5, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Warrior_Guard_Level7_Patrol, EncounterCreatureConstants.Warrior_Guard_Level7, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Warrior_Guard_Level9_Patrol, EncounterCreatureConstants.Warrior_Guard_Level9, AmountConstants.Range3To9)]
        [TestCase(EncounterConstants.Warrior_Guard_Level1_PatrolWithLieutenant,
            EncounterCreatureConstants.Warrior_Guard_Level1, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level6, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level2_PatrolWithLieutenant,
            EncounterCreatureConstants.Warrior_Guard_Level2, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level3_PatrolWithLieutenant,
            EncounterCreatureConstants.Warrior_Guard_Level3, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level4_PatrolWithLieutenant,
            EncounterCreatureConstants.Warrior_Guard_Level4, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level5_PatrolWithLieutenant,
            EncounterCreatureConstants.Warrior_Guard_Level5, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level6_PatrolWithLieutenant,
            EncounterCreatureConstants.Warrior_Guard_Level6, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level7_PatrolWithLieutenant,
            EncounterCreatureConstants.Warrior_Guard_Level7, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level8_PatrolWithLieutenant,
            EncounterCreatureConstants.Warrior_Guard_Level8, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level9_PatrolWithLieutenant,
            EncounterCreatureConstants.Warrior_Guard_Level9, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level10_PatrolWithLieutenant,
            EncounterCreatureConstants.Warrior_Guard_Level10, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level1_PatrolWithCaptain,
            EncounterCreatureConstants.Warrior_Guard_Level1, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level6, AmountConstants.Range2To3,
            EncounterCreatureConstants.Fighter_Captain_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level2_PatrolWithCaptain,
            EncounterCreatureConstants.Warrior_Guard_Level2, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level7, AmountConstants.Range2To3,
            EncounterCreatureConstants.Fighter_Captain_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level3_PatrolWithCaptain,
            EncounterCreatureConstants.Warrior_Guard_Level3, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level8, AmountConstants.Range2To3,
            EncounterCreatureConstants.Fighter_Captain_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level4_PatrolWithCaptain,
            EncounterCreatureConstants.Warrior_Guard_Level4, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level9, AmountConstants.Range2To3,
            EncounterCreatureConstants.Fighter_Captain_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level5_PatrolWithCaptain,
            EncounterCreatureConstants.Warrior_Guard_Level5, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level10, AmountConstants.Range2To3,
            EncounterCreatureConstants.Fighter_Captain_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level6_PatrolWithCaptain,
            EncounterCreatureConstants.Warrior_Guard_Level6, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level11, AmountConstants.Range2To3,
            EncounterCreatureConstants.Fighter_Captain_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level7_PatrolWithCaptain,
            EncounterCreatureConstants.Warrior_Guard_Level7, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level12, AmountConstants.Range2To3,
            EncounterCreatureConstants.Fighter_Captain_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level8_PatrolWithCaptain,
            EncounterCreatureConstants.Warrior_Guard_Level8, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level13, AmountConstants.Range2To3,
            EncounterCreatureConstants.Fighter_Captain_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level9_PatrolWithCaptain,
            EncounterCreatureConstants.Warrior_Guard_Level9, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level14, AmountConstants.Range2To3,
            EncounterCreatureConstants.Fighter_Captain_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Warrior_Guard_Level10_PatrolWithCaptain,
            EncounterCreatureConstants.Warrior_Guard_Level10, AmountConstants.Range3To9,
            EncounterCreatureConstants.Warrior_Lieutenant_Level15, AmountConstants.Range2To3,
            EncounterCreatureConstants.Fighter_Captain_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wasp_Giant_Solitary, EncounterCreatureConstants.Wasp_Giant, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wasp_Giant_Swarm, EncounterCreatureConstants.Wasp_Giant, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Wasp_Giant_Nest, EncounterCreatureConstants.Wasp_Giant, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Weasel_Solitary, EncounterCreatureConstants.Weasel, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Weasel_Dire_Solitary, EncounterCreatureConstants.Weasel_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Weasel_Dire_Pair, EncounterCreatureConstants.Weasel_Dire, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Werebear_Solitary, EncounterCreatureConstants.Werebear, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Werebear_Pair, EncounterCreatureConstants.Werebear, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Werebear_Family, EncounterCreatureConstants.Werebear, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Werebear_Troupe, EncounterCreatureConstants.Werebear, AmountConstants.Range2To4,
            EncounterCreatureConstants.Bear_Brown, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Wereboar_Solitary, EncounterCreatureConstants.Wereboar, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wereboar_Pair, EncounterCreatureConstants.Wereboar, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Wereboar_Brood, EncounterCreatureConstants.Wereboar, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Wereboar_Troupe, EncounterCreatureConstants.Wereboar, AmountConstants.Range2To4,
            EncounterCreatureConstants.Boar, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Wereboar_HillGiantDire_Solitary, EncounterCreatureConstants.Wereboar_HillGiantDire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wereboar_HillGiantDire_Pair, EncounterCreatureConstants.Wereboar_HillGiantDire, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Wereboar_HillGiantDire_Brood, EncounterCreatureConstants.Wereboar_HillGiantDire, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.Wereboar_HillGiantDire_Troupe, EncounterCreatureConstants.Wereboar_HillGiantDire, AmountConstants.Range2To4,
            EncounterCreatureConstants.Boar_Dire, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Wererat_Solitary, EncounterCreatureConstants.Wererat, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wererat_Pair, EncounterCreatureConstants.Wererat, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Wererat_Pack, EncounterCreatureConstants.Wererat, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Wererat_Troupe, EncounterCreatureConstants.Wererat, AmountConstants.Range2To5,
            EncounterCreatureConstants.Rat_Dire, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Weretiger_Solitary, EncounterCreatureConstants.Weretiger, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Weretiger_Pair, EncounterCreatureConstants.Weretiger, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Werewolf_Solitary, EncounterCreatureConstants.Werewolf, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Werewolf_Pair, EncounterCreatureConstants.Werewolf, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Werewolf_Pack, EncounterCreatureConstants.Werewolf, AmountConstants.Range6To10)]
        [TestCase(EncounterConstants.Werewolf_Troupe, EncounterCreatureConstants.Werewolf, AmountConstants.Range2To5,
            EncounterCreatureConstants.Wolf, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.WerewolfLord_Solitary, EncounterCreatureConstants.WerewolfLord, AmountConstants.Range1)]
        [TestCase(EncounterConstants.WerewolfLord_Pair, EncounterCreatureConstants.WerewolfLord, AmountConstants.Range2)]
        [TestCase(EncounterConstants.WerewolfLord_Pack, EncounterCreatureConstants.WerewolfLord, AmountConstants.Range1To2,
            EncounterCreatureConstants.Werewolf, AmountConstants.Range2To4,
            EncounterCreatureConstants.Wolf, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Whale_Baleen_Solitary, EncounterCreatureConstants.Whale_Baleen, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Whale_Cachalot_Solitary, EncounterCreatureConstants.Whale_Cachalot, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Whale_Cachalot_Pod, EncounterCreatureConstants.Whale_Cachalot, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Whale_Orca_Solitary, EncounterCreatureConstants.Whale_Orca, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Whale_Orca_Pod, EncounterCreatureConstants.Whale_Orca, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Wight_Solitary, EncounterCreatureConstants.Wight, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wight_Pair, EncounterCreatureConstants.Wight, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Wight_Gang, EncounterCreatureConstants.Wight, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Wight_Pack, EncounterCreatureConstants.Wight, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.WillOWisp_Solitary, EncounterCreatureConstants.WillOWisp, AmountConstants.Range1)]
        [TestCase(EncounterConstants.WillOWisp_Pair, EncounterCreatureConstants.WillOWisp, AmountConstants.Range2)]
        [TestCase(EncounterConstants.WillOWisp_String, EncounterCreatureConstants.WillOWisp, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.WinterWolf_Solitary, EncounterCreatureConstants.WinterWolf, AmountConstants.Range1)]
        [TestCase(EncounterConstants.WinterWolf_Pair, EncounterCreatureConstants.WinterWolf, AmountConstants.Range2)]
        [TestCase(EncounterConstants.WinterWolf_Pack, EncounterCreatureConstants.WinterWolf, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level11_Solitary, EncounterCreatureConstants.Wizard_FamousResearcher_Level11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level12_Solitary, EncounterCreatureConstants.Wizard_FamousResearcher_Level12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level13_Solitary, EncounterCreatureConstants.Wizard_FamousResearcher_Level13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level14_Solitary, EncounterCreatureConstants.Wizard_FamousResearcher_Level14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level15_Solitary, EncounterCreatureConstants.Wizard_FamousResearcher_Level15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level16_Solitary, EncounterCreatureConstants.Wizard_FamousResearcher_Level16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level17_Solitary, EncounterCreatureConstants.Wizard_FamousResearcher_Level17, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level18_Solitary, EncounterCreatureConstants.Wizard_FamousResearcher_Level18, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level19_Solitary, EncounterCreatureConstants.Wizard_FamousResearcher_Level19, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level20_Solitary, EncounterCreatureConstants.Wizard_FamousResearcher_Level20, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level11_WithDominatedCreature, EncounterCreatureConstants.Wizard_FamousResearcher_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR7, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level12_WithDominatedCreature, EncounterCreatureConstants.Wizard_FamousResearcher_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR8, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level13_WithDominatedCreature, EncounterCreatureConstants.Wizard_FamousResearcher_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR9, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level14_WithDominatedCreature, EncounterCreatureConstants.Wizard_FamousResearcher_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR10, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level15_WithDominatedCreature, EncounterCreatureConstants.Wizard_FamousResearcher_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR11, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level16_WithDominatedCreature, EncounterCreatureConstants.Wizard_FamousResearcher_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR12, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level17_WithDominatedCreature, EncounterCreatureConstants.Wizard_FamousResearcher_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR13, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level18_WithDominatedCreature, EncounterCreatureConstants.Wizard_FamousResearcher_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR14, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level19_WithDominatedCreature, EncounterCreatureConstants.Wizard_FamousResearcher_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR15, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level20_WithDominatedCreature, EncounterCreatureConstants.Wizard_FamousResearcher_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.DominatedCreature_CR16, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level11_WithHomunculus, EncounterCreatureConstants.Wizard_FamousResearcher_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level12_WithHomunculus, EncounterCreatureConstants.Wizard_FamousResearcher_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level13_WithHomunculus, EncounterCreatureConstants.Wizard_FamousResearcher_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level14_WithHomunculus, EncounterCreatureConstants.Wizard_FamousResearcher_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level15_WithHomunculus, EncounterCreatureConstants.Wizard_FamousResearcher_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level16_WithHomunculus, EncounterCreatureConstants.Wizard_FamousResearcher_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level17_WithHomunculus, EncounterCreatureConstants.Wizard_FamousResearcher_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level18_WithHomunculus, EncounterCreatureConstants.Wizard_FamousResearcher_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level19_WithHomunculus, EncounterCreatureConstants.Wizard_FamousResearcher_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level20_WithHomunculus, EncounterCreatureConstants.Wizard_FamousResearcher_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Homunculus, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level11_WithClayGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level12_WithClayGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level13_WithClayGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level14_WithClayGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level15_WithClayGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level16_WithClayGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level17_WithClayGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level18_WithClayGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level19_WithClayGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level20_WithClayGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Clay, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level11_WithFleshGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level11, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level12_WithFleshGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level12, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level13_WithFleshGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level13, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level14_WithFleshGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level15_WithFleshGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level16_WithFleshGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level17_WithFleshGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level18_WithFleshGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level19_WithFleshGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level20_WithFleshGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Flesh, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level14_WithStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level15_WithStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level16_WithStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level17_WithStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level18_WithStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level19_WithStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level20_WithStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level14_WithGreaterStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level14, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level15_WithGreaterStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level16_WithGreaterStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level17_WithGreaterStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level18_WithGreaterStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level19_WithGreaterStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level20_WithGreaterStoneGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Stone_Greater, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level16_WithIronGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Iron, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level17_WithIronGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Iron, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level18_WithIronGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Iron, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level19_WithIronGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Iron, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level20_WithIronGolem, EncounterCreatureConstants.Wizard_FamousResearcher_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.Golem_Iron, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level15_WithShieldGuardian, EncounterCreatureConstants.Wizard_FamousResearcher_Level15, AmountConstants.Range1,
            EncounterCreatureConstants.ShieldGuardian, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level16_WithShieldGuardian, EncounterCreatureConstants.Wizard_FamousResearcher_Level16, AmountConstants.Range1,
            EncounterCreatureConstants.ShieldGuardian, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level17_WithShieldGuardian, EncounterCreatureConstants.Wizard_FamousResearcher_Level17, AmountConstants.Range1,
            EncounterCreatureConstants.ShieldGuardian, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level18_WithShieldGuardian, EncounterCreatureConstants.Wizard_FamousResearcher_Level18, AmountConstants.Range1,
            EncounterCreatureConstants.ShieldGuardian, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level19_WithShieldGuardian, EncounterCreatureConstants.Wizard_FamousResearcher_Level19, AmountConstants.Range1,
            EncounterCreatureConstants.ShieldGuardian, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wizard_FamousResearcher_Level20_WithShieldGuardian, EncounterCreatureConstants.Wizard_FamousResearcher_Level20, AmountConstants.Range1,
            EncounterCreatureConstants.ShieldGuardian, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wolf_Solitary, EncounterCreatureConstants.Wolf, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wolf_Pair, EncounterCreatureConstants.Wolf, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Wolf_Pack, EncounterCreatureConstants.Wolf, AmountConstants.Range7To16)]
        [TestCase(EncounterConstants.Wolf_Dire_Solitary, EncounterCreatureConstants.Wolf_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wolf_Dire_Pair, EncounterCreatureConstants.Wolf_Dire, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Wolf_Dire_Pack, EncounterCreatureConstants.Wolf_Dire, AmountConstants.Range5To8)]
        [TestCase(EncounterConstants.Wolverine_Solitary, EncounterCreatureConstants.Wolverine, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wolverine_Dire_Solitary, EncounterCreatureConstants.Wolverine_Dire, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wolverine_Dire_Pair, EncounterCreatureConstants.Wolverine_Dire, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Worg_Solitary, EncounterCreatureConstants.Worg, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Worg_Pair, EncounterCreatureConstants.Worg, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Worg_Pack, EncounterCreatureConstants.Worg, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Wraith_Solitary, EncounterCreatureConstants.Wraith, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wraith_Gang, EncounterCreatureConstants.Wraith, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Wraith_Pack, EncounterCreatureConstants.Wraith, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Wraith_Dread_Solitary, EncounterCreatureConstants.Wraith_Dread, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wyvern_Solitary, EncounterCreatureConstants.Wyvern, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Wyvern_Pair, EncounterCreatureConstants.Wyvern, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Wyvern_Flight, EncounterCreatureConstants.Wyvern, AmountConstants.Range3To6)]
        [TestCase(EncounterConstants.Xill_Solitary, EncounterCreatureConstants.Xill, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Xill_Gang, EncounterCreatureConstants.Xill, AmountConstants.Range2To5)]
        [TestCase(EncounterConstants.Xorn_Minor_Solitary, EncounterCreatureConstants.Xorn_Minor, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Xorn_Minor_Pair, EncounterCreatureConstants.Xorn_Minor, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Xorn_Minor_Cluster, EncounterCreatureConstants.Xorn_Minor, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Xorn_Average_Solitary, EncounterCreatureConstants.Xorn_Average, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Xorn_Average_Pair, EncounterCreatureConstants.Xorn_Average, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Xorn_Average_Cluster, EncounterCreatureConstants.Xorn_Average, AmountConstants.Range3To5)]
        [TestCase(EncounterConstants.Xorn_Elder_Solitary, EncounterCreatureConstants.Xorn_Elder, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Xorn_Elder_Pair, EncounterCreatureConstants.Xorn_Elder, AmountConstants.Range2)]
        [TestCase(EncounterConstants.Xorn_Elder_Party, EncounterCreatureConstants.Xorn_Elder, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.YethHound_Solitary, EncounterCreatureConstants.YethHound, AmountConstants.Range1)]
        [TestCase(EncounterConstants.YethHound_Pair, EncounterCreatureConstants.YethHound, AmountConstants.Range2)]
        [TestCase(EncounterConstants.YethHound_Pack, EncounterCreatureConstants.YethHound, AmountConstants.Range6To11)]
        [TestCase(EncounterConstants.Yrthak_Solitary, EncounterCreatureConstants.Yrthak, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Yrthak_Clutch, EncounterCreatureConstants.Yrthak, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.YuanTi_Pureblood_Solitary, EncounterCreatureConstants.YuanTi_Pureblood, AmountConstants.Range1)]
        [TestCase(EncounterConstants.YuanTi_Pureblood_Pair, EncounterCreatureConstants.YuanTi_Pureblood, AmountConstants.Range2)]
        [TestCase(EncounterConstants.YuanTi_Pureblood_Gang, EncounterCreatureConstants.YuanTi_Pureblood, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.YuanTi_Halfblood_Solitary, EncounterCreatureConstants.YuanTi_Halfblood, AmountConstants.Range1)]
        [TestCase(EncounterConstants.YuanTi_Halfblood_Pair, EncounterCreatureConstants.YuanTi_Halfblood, AmountConstants.Range2)]
        [TestCase(EncounterConstants.YuanTi_Halfblood_Gang, EncounterCreatureConstants.YuanTi_Halfblood, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.YuanTi_Abomination_Solitary, EncounterCreatureConstants.YuanTi_Abomination, AmountConstants.Range1)]
        [TestCase(EncounterConstants.YuanTi_Abomination_Pair, EncounterCreatureConstants.YuanTi_Abomination, AmountConstants.Range2)]
        [TestCase(EncounterConstants.YuanTi_Abomination_Gang, EncounterCreatureConstants.YuanTi_Abomination, AmountConstants.Range3To4)]
        [TestCase(EncounterConstants.YuanTi_Troupe, EncounterCreatureConstants.YuanTi_Pureblood, AmountConstants.Range2To13,
            EncounterCreatureConstants.YuanTi_Halfblood, AmountConstants.Range2To5,
            EncounterCreatureConstants.YuanTi_Abomination, AmountConstants.Range2To4)]
        [TestCase(EncounterConstants.YuanTi_Tribe, EncounterCreatureConstants.YuanTi_Pureblood, AmountConstants.Range20To160,
            EncounterCreatureConstants.YuanTi_Halfblood, AmountConstants.Range10To80,
            EncounterCreatureConstants.YuanTi_Abomination, AmountConstants.Range10To40)]
        [TestCase(EncounterConstants.Zelekhut_Solitary, EncounterCreatureConstants.Zelekhut, AmountConstants.Range1)]
        [TestCase(EncounterConstants.Zombie_Kobold_SmallGroup, EncounterCreatureConstants.Zombie_Kobold, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Zombie_Kobold_Group, EncounterCreatureConstants.Zombie_Kobold, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Zombie_Kobold_LargeGroup, EncounterCreatureConstants.Zombie_Kobold, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Zombie_Human_SmallGroup, EncounterCreatureConstants.Zombie_Human, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Zombie_Human_Group, EncounterCreatureConstants.Zombie_Human, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Zombie_Human_LargeGroup, EncounterCreatureConstants.Zombie_Human, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Zombie_Troglodyte_SmallGroup, EncounterCreatureConstants.Zombie_Troglodyte, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Zombie_Troglodyte_Group, EncounterCreatureConstants.Zombie_Troglodyte, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Zombie_Troglodyte_LargeGroup, EncounterCreatureConstants.Zombie_Troglodyte, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Zombie_Bugbear_SmallGroup, EncounterCreatureConstants.Zombie_Bugbear, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Zombie_Bugbear_Group, EncounterCreatureConstants.Zombie_Bugbear, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Zombie_Bugbear_LargeGroup, EncounterCreatureConstants.Zombie_Bugbear, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Zombie_Ogre_SmallGroup, EncounterCreatureConstants.Zombie_Ogre, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Zombie_Ogre_Group, EncounterCreatureConstants.Zombie_Ogre, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Zombie_Ogre_LargeGroup, EncounterCreatureConstants.Zombie_Ogre, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Zombie_Minotaur_SmallGroup, EncounterCreatureConstants.Zombie_Minotaur, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Zombie_Minotaur_Group, EncounterCreatureConstants.Zombie_Minotaur, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Zombie_Minotaur_LargeGroup, EncounterCreatureConstants.Zombie_Minotaur, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Zombie_Wyvern_SmallGroup, EncounterCreatureConstants.Zombie_Wyvern, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Zombie_Wyvern_Group, EncounterCreatureConstants.Zombie_Wyvern, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Zombie_Wyvern_LargeGroup, EncounterCreatureConstants.Zombie_Wyvern, AmountConstants.Range11To20)]
        [TestCase(EncounterConstants.Zombie_GrayRender_SmallGroup, EncounterCreatureConstants.Zombie_GrayRender, AmountConstants.Range1To4)]
        [TestCase(EncounterConstants.Zombie_GrayRender_Group, EncounterCreatureConstants.Zombie_GrayRender, AmountConstants.Range5To10)]
        [TestCase(EncounterConstants.Zombie_GrayRender_LargeGroup, EncounterCreatureConstants.Zombie_GrayRender, AmountConstants.Range11To20)]
        public void EncounterCreatures(string encounter, params string[] creaturesAndAmounts)
        {
            var creatures = FormatCreatures(creaturesAndAmounts);
            AssertDistinctCollection(encounter, creatures);
        }

        private string[] FormatCreatures(params string[] creaturesAndAmounts)
        {
            if (creaturesAndAmounts.Any() == false)
                Assert.Fail("No creatures or amounts were supplied");
            else if (creaturesAndAmounts.Length % 2 > 0)
                Assert.Fail($"Collection has an odd number of arguments: {string.Join("; ", creaturesAndAmounts)}");

            var formattedTypesAndAmounts = new List<string>();

            for (var i = 0; i < creaturesAndAmounts.Length; i += 2)
            {
                var selection = new TypeAndAmountDataSelection { Type = creaturesAndAmounts[i], Roll = creaturesAndAmounts[i + 1] };
                var entry = DataHelper.Parse(selection);
                formattedTypesAndAmounts.Add(entry);
            }

            return [.. formattedTypesAndAmounts];
        }

        [Test]
        public void EveryCreatureIsACreatureDataKey()
        {
            var creatures = new HashSet<string>();

            foreach (var kvp in table)
            {
                foreach (var creatureAndAmount in kvp.Value)
                {
                    var selection = DataHelper.Parse<TypeAndAmountDataSelection>(creatureAndAmount);
                    creatures.Add(selection.Type);
                }
            }

            var creatureData = collectionSelector.SelectAllFrom(Config.Name, TableNameConstants.CreatureData);
            var creaturesWithoutData = creatures.Except(creatureData.Keys);

            Assert.That(creatures, Is.Not.Empty);
            Assert.That(creaturesWithoutData, Is.Empty);
        }

        [Test]
        public void BUG_NoEncountersHaveMultipleEntriesOfSameCreature()
        {
            foreach (var kvp in table)
            {
                var encounter = kvp.Key;
                var creaturesAndAmounts = kvp.Value;

                var creatures = new List<string>();

                foreach (var creatureAndAmount in creaturesAndAmounts)
                {
                    var selection = DataHelper.Parse<TypeAndAmountDataSelection>(creatureAndAmount);
                    creatures.Add(selection.Type);
                }

                Assert.That(creatures, Is.Unique, encounter);
            }
        }

        //INFO: So the generator never has to reroll an encounter that came out empty
        [TestCaseSource(nameof(AllEncounters))]
        public void EncounterAlwaysHasACreature(string encounter)
        {
            var creaturesAndAmounts = encounterCreatureSelector.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, encounter);
            var lowestAmounts = new List<int>();

            foreach (var creatureAndAmount in creaturesAndAmounts)
            {
                var lowest = dice.Roll(creatureAndAmount.Roll).AsPotentialMinimum();
                lowestAmounts.Add(lowest);
            }

            Assert.That(lowestAmounts, Has.Some.Positive);
        }

        //INFO: So the generator never has to reroll an encounter whose level came out too high.
        //Every amount is at its highest, each group is all its strongest member, and a character counts at its highest level.
        //A character's race and metarace can raise its challenge rating further, which this does not count.
        [TestCaseSource(nameof(AllEncounters))]
        public void EncounterLevelIsAlwaysValid(string encounter)
        {
            var creaturesAndAmounts = encounterCreatureSelector.SelectFrom(Config.Name, TableNameConstants.EncounterCreatures, encounter);
            var strongest = new List<EncounterCreaturePrototype>();

            foreach (var creatureAndAmount in creaturesAndAmounts)
            {
                var highestAmount = dice.Roll(creatureAndAmount.Roll).AsPotentialMaximum();
                var highestChallengeRating = GetHighestChallengeRating(creatureAndAmount.Type);

                var creature = new EncounterCreaturePrototype
                {
                    Key = creatureAndAmount.Type,
                    ChallengeRating = highestChallengeRating,
                    Quantity = highestAmount,
                };

                strongest.Add(creature);
            }

            var highestLevel = encounterLevelSelector.Select(strongest, []);
            Assert.That(highestLevel, Is.InRange(EncounterSpecifications.MinimumLevel, EncounterSpecifications.MaximumLevel));
        }

        private string GetHighestChallengeRating(string creature)
        {
            var creatureData = creatureDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CreatureData, creature);

            if (creatureData.IsCharacter)
            {
                var characterData = characterDataSelector.SelectOneFrom(Config.Name, TableNameConstants.CharacterData, creature);
                var highestLevel = dice.Roll(characterData.Level).AsPotentialMaximum();
                return highestLevel.ToString();
            }

            if (!creatureData.IsGroup)
                return creatureData.ChallengeRating;

            var members = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, creature);
            var highest = "0";

            foreach (var member in members)
            {
                var memberChallengeRating = GetHighestChallengeRating(member);
                var memberValue = challengeRatingSelector.Select(memberChallengeRating);
                var highestValue = challengeRatingSelector.Select(highest);

                if (memberValue > highestValue)
                    highest = memberChallengeRating;
            }

            return highest;
        }
    }
}
