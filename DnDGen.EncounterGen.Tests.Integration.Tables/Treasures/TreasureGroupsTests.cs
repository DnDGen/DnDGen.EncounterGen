using DnDGen.EncounterGen.Models;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.EncounterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.TreasureGen.Items;
using DnDGen.TreasureGen.Items.Magical;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Tests.Integration.Tables.Treasures
{
    [TestFixture]
    public class TreasureGroupsTests : CollectionTests
    {
        protected override string tableName => TableNameConstants.TreasureGroups;

        [Test]
        public override void EntriesAreComplete()
        {
            var allCreatures = GetAllCreaturesFromEncounters();
            var groupCreatures = GetGroupCreatures();
            allCreatures = allCreatures.Except(groupCreatures);

            AssertNamesAreComplete(allCreatures);
        }

        [TestCase(EncounterCreatureConstants.Aboleth)]
        [TestCase(EncounterCreatureConstants.Aboleth_Mage)]
        [TestCase(EncounterCreatureConstants.Achaierai)]
        [TestCase(EncounterCreatureConstants.Allip)]
        [TestCase(EncounterCreatureConstants.Androsphinx)]
        [TestCase(EncounterCreatureConstants.AnimatedObject_Colossal)]
        [TestCase(EncounterCreatureConstants.AnimatedObject_Gargantuan)]
        [TestCase(EncounterCreatureConstants.AnimatedObject_Huge)]
        [TestCase(EncounterCreatureConstants.AnimatedObject_Large)]
        [TestCase(EncounterCreatureConstants.AnimatedObject_Medium)]
        [TestCase(EncounterCreatureConstants.AnimatedObject_Small)]
        [TestCase(EncounterCreatureConstants.AnimatedObject_Tiny)]
        [TestCase(EncounterCreatureConstants.Ankheg)]
        [TestCase(EncounterCreatureConstants.Annis)]
        [TestCase(EncounterCreatureConstants.SeaHag)]
        [TestCase(EncounterCreatureConstants.Ant_Giant_Soldier)]
        [TestCase(EncounterCreatureConstants.Ant_Giant_Worker)]
        [TestCase(EncounterCreatureConstants.Ant_Giant_Queen)]
        [TestCase(EncounterCreatureConstants.Ape)]
        [TestCase(EncounterCreatureConstants.Ape_Dire)]
        [TestCase(EncounterCreatureConstants.Aranea)]
        [TestCase(EncounterCreatureConstants.Arrowhawk_Adult)]
        [TestCase(EncounterCreatureConstants.Arrowhawk_Elder)]
        [TestCase(EncounterCreatureConstants.Arrowhawk_Juvenile)]
        [TestCase(EncounterCreatureConstants.AssassinVine)]
        [TestCase(EncounterCreatureConstants.Avoral)]
        [TestCase(EncounterCreatureConstants.Babau)]
        [TestCase(EncounterCreatureConstants.Baboon)]
        [TestCase(EncounterCreatureConstants.Badger)]
        [TestCase(EncounterCreatureConstants.Badger_Dire)]
        [TestCase(EncounterCreatureConstants.Badger_Celestial)]
        [TestCase(EncounterCreatureConstants.Barghest)]
        [TestCase(EncounterCreatureConstants.Barghest_Greater)]
        [TestCase(EncounterCreatureConstants.Basilisk)]
        [TestCase(EncounterCreatureConstants.Basilisk_AbyssalGreater)]
        [TestCase(EncounterCreatureConstants.Bat)]
        [TestCase(EncounterCreatureConstants.Bat_Dire)]
        [TestCase(EncounterCreatureConstants.Bat_Swarm)]
        [TestCase(EncounterCreatureConstants.Bear_Black)]
        [TestCase(EncounterCreatureConstants.Bear_Brown)]
        [TestCase(EncounterCreatureConstants.Bear_Dire)]
        [TestCase(EncounterCreatureConstants.Bear_Polar)]
        [TestCase(EncounterCreatureConstants.Bebilith)]
        [TestCase(EncounterCreatureConstants.Bee_Giant)]
        [TestCase(EncounterCreatureConstants.Behir)]
        [TestCase(EncounterCreatureConstants.Beholder)]
        [TestCase(EncounterCreatureConstants.Belker)]
        [TestCase(EncounterCreatureConstants.Bison)]
        [TestCase(EncounterCreatureConstants.BlackPudding)]
        [TestCase(EncounterCreatureConstants.BlackPudding_Elder)]
        [TestCase(EncounterCreatureConstants.BlinkDog)]
        [TestCase(EncounterCreatureConstants.Boar)]
        [TestCase(EncounterCreatureConstants.Boar_Dire)]
        [TestCase(EncounterCreatureConstants.Bodak)]
        [TestCase(EncounterCreatureConstants.BombardierBeetle_Giant)]
        [TestCase(EncounterCreatureConstants.Bulette)]
        [TestCase(EncounterCreatureConstants.Camel)]
        [TestCase(EncounterCreatureConstants.CarrionCrawler)]
        [TestCase(EncounterCreatureConstants.Cat)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Colossal)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Gargantuan)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Huge)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Large)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Medium)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Small)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Tiny)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Colossal)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Gargantuan)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Huge)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Large)]
        [TestCase(EncounterCreatureConstants.Centipede_Monstrous_Fiendish_Medium)]
        [TestCase(EncounterCreatureConstants.Centipede_Swarm)]
        [TestCase(EncounterCreatureConstants.ChaosBeast)]
        [TestCase(EncounterCreatureConstants.Cheetah)]
        [TestCase(EncounterCreatureConstants.Chimera)]
        [TestCase(EncounterCreatureConstants.Choker)]
        [TestCase(EncounterCreatureConstants.Chuul)]
        [TestCase(EncounterCreatureConstants.Cloaker)]
        [TestCase(EncounterCreatureConstants.Cockatrice)]
        [TestCase(EncounterCreatureConstants.Couatl)]
        [TestCase(EncounterCreatureConstants.Criosphinx)]
        [TestCase(EncounterCreatureConstants.Crocodile)]
        [TestCase(EncounterCreatureConstants.Crocodile_Giant)]
        [TestCase(EncounterCreatureConstants.Cryohydra_10Heads)]
        [TestCase(EncounterCreatureConstants.Cryohydra_11Heads)]
        [TestCase(EncounterCreatureConstants.Cryohydra_12Heads)]
        [TestCase(EncounterCreatureConstants.Cryohydra_5Heads)]
        [TestCase(EncounterCreatureConstants.Cryohydra_6Heads)]
        [TestCase(EncounterCreatureConstants.Cryohydra_7Heads)]
        [TestCase(EncounterCreatureConstants.Cryohydra_8Heads)]
        [TestCase(EncounterCreatureConstants.Cryohydra_9Heads)]
        [TestCase(EncounterCreatureConstants.Darkmantle)]
        [TestCase(EncounterCreatureConstants.Deinonychus)]
        [TestCase(EncounterCreatureConstants.Delver)]
        [TestCase(EncounterCreatureConstants.Destrachan)]
        [TestCase(EncounterCreatureConstants.Devourer)]
        [TestCase(EncounterCreatureConstants.Digester)]
        [TestCase(EncounterCreatureConstants.DisplacerBeast)]
        [TestCase(EncounterCreatureConstants.DisplacerBeast_PackLord)]
        [TestCase(EncounterCreatureConstants.Djinni)]
        [TestCase(EncounterCreatureConstants.Djinni_Noble)]
        [TestCase(EncounterCreatureConstants.Dog)]
        [TestCase(EncounterCreatureConstants.Dog_Celestial)]
        [TestCase(EncounterCreatureConstants.Dog_Riding)]
        [TestCase(EncounterCreatureConstants.Donkey)]
        [TestCase(EncounterCreatureConstants.Doppelganger)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_Adult)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_Ancient)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_GreatWyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_Juvenile)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_MatureAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_Old)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_VeryOld)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_VeryYoung)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_Wyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_Wyrmling)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_Young)]
        [TestCase(EncounterCreatureConstants.Dragon_Black_YoungAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_Adult)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_Ancient)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_GreatWyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_Juvenile)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_MatureAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_Old)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_VeryOld)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_VeryYoung)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_Wyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_Wyrmling)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_Young)]
        [TestCase(EncounterCreatureConstants.Dragon_Blue_YoungAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_Adult)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_Ancient)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_GreatWyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_Juvenile)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_MatureAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_Old)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_VeryOld)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_VeryYoung)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_Wyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_Wyrmling)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_Young)]
        [TestCase(EncounterCreatureConstants.Dragon_Green_YoungAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_Adult)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_Ancient)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_GreatWyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_Juvenile)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_MatureAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_Old)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_VeryOld)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_VeryYoung)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_Wyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_Wyrmling)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_Young)]
        [TestCase(EncounterCreatureConstants.Dragon_Red_YoungAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_White_Adult)]
        [TestCase(EncounterCreatureConstants.Dragon_White_Ancient)]
        [TestCase(EncounterCreatureConstants.Dragon_White_GreatWyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_White_Juvenile)]
        [TestCase(EncounterCreatureConstants.Dragon_White_MatureAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_White_Old)]
        [TestCase(EncounterCreatureConstants.Dragon_White_VeryOld)]
        [TestCase(EncounterCreatureConstants.Dragon_White_VeryYoung)]
        [TestCase(EncounterCreatureConstants.Dragon_White_Wyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_White_Wyrmling)]
        [TestCase(EncounterCreatureConstants.Dragon_White_Young)]
        [TestCase(EncounterCreatureConstants.Dragon_White_YoungAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_Adult)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_Ancient)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_GreatWyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_Juvenile)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_MatureAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_Old)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_VeryOld)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_VeryYoung)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_Wyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_Wyrmling)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_Young)]
        [TestCase(EncounterCreatureConstants.Dragon_Bronze_YoungAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_Adult)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_Ancient)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_GreatWyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_Juvenile)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_MatureAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_Old)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_VeryOld)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_VeryYoung)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_Wyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_Wyrmling)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_Young)]
        [TestCase(EncounterCreatureConstants.Dragon_Copper_YoungAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_Adult)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_Ancient)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_GreatWyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_Juvenile)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_MatureAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_Old)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_VeryOld)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_VeryYoung)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_Wyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_Wyrmling)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_Young)]
        [TestCase(EncounterCreatureConstants.Dragon_Silver_YoungAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_Adult)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_Ancient)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_GreatWyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_Juvenile)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_MatureAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_Old)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_VeryOld)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_VeryYoung)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_Wyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_Wyrmling)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_Young)]
        [TestCase(EncounterCreatureConstants.Dragon_Gold_YoungAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_Adult)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_Ancient)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_GreatWyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_Juvenile)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_MatureAdult)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_Old)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_VeryOld)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_VeryYoung)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_Wyrm)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_Wyrmling)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_Young)]
        [TestCase(EncounterCreatureConstants.Dragon_Brass_YoungAdult)]
        [TestCase(EncounterCreatureConstants.DragonTurtle)]
        [TestCase(EncounterCreatureConstants.Dragonne)]
        [TestCase(EncounterCreatureConstants.Dretch)]
        [TestCase(EncounterCreatureConstants.Eagle)]
        [TestCase(EncounterCreatureConstants.Eagle_Giant)]
        [TestCase(EncounterCreatureConstants.Efreeti)]
        [TestCase(EncounterCreatureConstants.Elasmosaurus)]
        [TestCase(EncounterCreatureConstants.Elephant)]
        [TestCase(EncounterCreatureConstants.Elemental_Air_Elder)]
        [TestCase(EncounterCreatureConstants.Elemental_Air_Greater)]
        [TestCase(EncounterCreatureConstants.Elemental_Air_Huge)]
        [TestCase(EncounterCreatureConstants.Elemental_Air_Large)]
        [TestCase(EncounterCreatureConstants.Elemental_Air_Medium)]
        [TestCase(EncounterCreatureConstants.Elemental_Air_Small)]
        [TestCase(EncounterCreatureConstants.Elemental_Earth_Elder)]
        [TestCase(EncounterCreatureConstants.Elemental_Earth_Greater)]
        [TestCase(EncounterCreatureConstants.Elemental_Earth_Huge)]
        [TestCase(EncounterCreatureConstants.Elemental_Earth_Large)]
        [TestCase(EncounterCreatureConstants.Elemental_Earth_Medium)]
        [TestCase(EncounterCreatureConstants.Elemental_Earth_Small)]
        [TestCase(EncounterCreatureConstants.Elemental_Fire_Elder)]
        [TestCase(EncounterCreatureConstants.Elemental_Fire_Greater)]
        [TestCase(EncounterCreatureConstants.Elemental_Fire_Huge)]
        [TestCase(EncounterCreatureConstants.Elemental_Fire_Large)]
        [TestCase(EncounterCreatureConstants.Elemental_Fire_Medium)]
        [TestCase(EncounterCreatureConstants.Elemental_Fire_Small)]
        [TestCase(EncounterCreatureConstants.Elemental_Water_Elder)]
        [TestCase(EncounterCreatureConstants.Elemental_Water_Greater)]
        [TestCase(EncounterCreatureConstants.Elemental_Water_Huge)]
        [TestCase(EncounterCreatureConstants.Elemental_Water_Large)]
        [TestCase(EncounterCreatureConstants.Elemental_Water_Medium)]
        [TestCase(EncounterCreatureConstants.Elemental_Water_Small)]
        [TestCase(EncounterCreatureConstants.EtherealFilcher)]
        [TestCase(EncounterCreatureConstants.EtherealMarauder)]
        [TestCase(EncounterCreatureConstants.Ettercap)]
        [TestCase(EncounterCreatureConstants.FireBeetle_Giant)]
        [TestCase(EncounterCreatureConstants.FireBeetle_Giant_Celestial)]
        [TestCase(EncounterCreatureConstants.FormianQueen)]
        [TestCase(EncounterCreatureConstants.FormianTaskmaster)]
        [TestCase(EncounterCreatureConstants.FormianWarrior)]
        [TestCase(EncounterCreatureConstants.FormianWorker)]
        [TestCase(EncounterCreatureConstants.FrostWorm)]
        [TestCase(EncounterCreatureConstants.Gargoyle)]
        [TestCase(EncounterCreatureConstants.Gargoyle_Kapoacinth)]
        [TestCase(EncounterCreatureConstants.GelatinousCube)]//Stone and metal only
        [TestCase(EncounterCreatureConstants.Ghoul)]
        [TestCase(EncounterCreatureConstants.Ghoul_Lacedon)]
        [TestCase(EncounterCreatureConstants.Ghoul_Ghast)]
        [TestCase(EncounterCreatureConstants.GibberingMouther)]
        [TestCase(EncounterCreatureConstants.Girallon)]
        [TestCase(EncounterCreatureConstants.Glabrezu)]
        [TestCase(EncounterCreatureConstants.Golem_Clay)]
        [TestCase(EncounterCreatureConstants.Golem_Flesh)]
        [TestCase(EncounterCreatureConstants.Golem_Iron)]
        [TestCase(EncounterCreatureConstants.Golem_Stone)]
        [TestCase(EncounterCreatureConstants.Golem_Stone_Greater)]
        [TestCase(EncounterCreatureConstants.Gorgon)]
        [TestCase(EncounterCreatureConstants.GrayRender)]
        [TestCase(EncounterCreatureConstants.GreenHag)]
        [TestCase(EncounterCreatureConstants.Grick)]
        [TestCase(EncounterCreatureConstants.Griffon)]
        [TestCase(EncounterCreatureConstants.Gynosphinx)]
        [TestCase(EncounterCreatureConstants.BarbedDevil_Hamatula)]
        [TestCase(EncounterCreatureConstants.Hawk)]
        [TestCase(EncounterCreatureConstants.Hellcat_Bezekira)]
        [TestCase(EncounterCreatureConstants.HellHound)]
        [TestCase(EncounterCreatureConstants.Hellwasp_Swarm)]
        [TestCase(EncounterCreatureConstants.Hezrou)]
        [TestCase(EncounterCreatureConstants.Hieracosphinx)]
        [TestCase(EncounterCreatureConstants.Hippogriff)]
        [TestCase(EncounterCreatureConstants.Homunculus)]
        [TestCase(EncounterCreatureConstants.Horse_Heavy)]
        [TestCase(EncounterCreatureConstants.Horse_Heavy_War)]
        [TestCase(EncounterCreatureConstants.Horse_Light)]
        [TestCase(EncounterCreatureConstants.Horse_Light_War)]
        [TestCase(EncounterCreatureConstants.Howler)]
        [TestCase(EncounterCreatureConstants.Hydra_10Heads)]
        [TestCase(EncounterCreatureConstants.Hydra_11Heads)]
        [TestCase(EncounterCreatureConstants.Hydra_12Heads)]
        [TestCase(EncounterCreatureConstants.Hydra_5Heads)]
        [TestCase(EncounterCreatureConstants.Hydra_6Heads)]
        [TestCase(EncounterCreatureConstants.Hydra_7Heads)]
        [TestCase(EncounterCreatureConstants.Hydra_8Heads)]
        [TestCase(EncounterCreatureConstants.Hydra_9Heads)]
        [TestCase(EncounterCreatureConstants.Hyena)]
        [TestCase(EncounterCreatureConstants.Imp)]
        [TestCase(EncounterCreatureConstants.InvisibleStalker)]
        [TestCase(EncounterCreatureConstants.Kraken)]
        [TestCase(EncounterCreatureConstants.Krenshar)]
        [TestCase(EncounterCreatureConstants.Lammasu)]
        [TestCase(EncounterCreatureConstants.Lammasu_GoldenProtector)]
        [TestCase(EncounterCreatureConstants.LanternArchon)]
        [TestCase(EncounterCreatureConstants.Lemure)]
        [TestCase(EncounterCreatureConstants.Leonal)]
        [TestCase(EncounterCreatureConstants.Leopard)]
        [TestCase(EncounterCreatureConstants.Lion)]
        [TestCase(EncounterCreatureConstants.Lion_Dire)]
        [TestCase(EncounterCreatureConstants.Lizard)]
        [TestCase(EncounterCreatureConstants.Lizard_Monitor)]
        [TestCase(EncounterCreatureConstants.Locust_Swarm)]
        [TestCase(EncounterCreatureConstants.Magmin)] //Nonflammable
        [TestCase(EncounterCreatureConstants.MantaRay)]
        [TestCase(EncounterCreatureConstants.Manticore)]
        [TestCase(EncounterCreatureConstants.Marut)]
        [TestCase(EncounterCreatureConstants.Megaraptor)]
        [TestCase(EncounterCreatureConstants.Mephit_Air)]
        [TestCase(EncounterCreatureConstants.Mephit_Dust)]
        [TestCase(EncounterCreatureConstants.Mephit_Earth)]
        [TestCase(EncounterCreatureConstants.Mephit_Fire)]
        [TestCase(EncounterCreatureConstants.Mephit_Ice)]
        [TestCase(EncounterCreatureConstants.Mephit_Magma)]
        [TestCase(EncounterCreatureConstants.Mephit_Ooze)]
        [TestCase(EncounterCreatureConstants.Mephit_Salt)]
        [TestCase(EncounterCreatureConstants.Mephit_Steam)]
        [TestCase(EncounterCreatureConstants.Mephit_Water)]
        [TestCase(EncounterCreatureConstants.Mimic)]
        [TestCase(EncounterCreatureConstants.MindFlayer)]
        [TestCase(EncounterCreatureConstants.Mohrg)]
        [TestCase(EncounterCreatureConstants.Monkey)]
        [TestCase(EncounterCreatureConstants.Monkey_Celestial)]
        [TestCase(EncounterCreatureConstants.Mule)]
        [TestCase(EncounterCreatureConstants.Mummy)]
        [TestCase(EncounterCreatureConstants.Naga_Dark)]
        [TestCase(EncounterCreatureConstants.Naga_Guardian)]
        [TestCase(EncounterCreatureConstants.Naga_Spirit)]
        [TestCase(EncounterCreatureConstants.Naga_Water)]
        [TestCase(EncounterCreatureConstants.Nalfeshnee)]
        [TestCase(EncounterCreatureConstants.NightHag)]
        [TestCase(EncounterCreatureConstants.Nightcrawler)]
        [TestCase(EncounterCreatureConstants.Nightmare)]
        [TestCase(EncounterCreatureConstants.Nightmare_Cauchemar)]
        [TestCase(EncounterCreatureConstants.Nightwalker)]
        [TestCase(EncounterCreatureConstants.Nightwing)]
        [TestCase(EncounterCreatureConstants.Octopus)]
        [TestCase(EncounterCreatureConstants.Octopus_Giant)]
        [TestCase(EncounterCreatureConstants.Ooze_Gray)]
        [TestCase(EncounterCreatureConstants.Ooze_OchreJelly)]
        [TestCase(EncounterCreatureConstants.Otyugh)]
        [TestCase(EncounterCreatureConstants.BoneDevil_Osyluth)]
        [TestCase(EncounterCreatureConstants.Owl)]
        [TestCase(EncounterCreatureConstants.Owl_Giant)]
        [TestCase(EncounterCreatureConstants.Owl_Celestial)]
        [TestCase(EncounterCreatureConstants.Owlbear)]
        [TestCase(EncounterCreatureConstants.Pegasus)]
        [TestCase(EncounterCreatureConstants.PhantomFungus)]
        [TestCase(EncounterCreatureConstants.PhaseSpider)]
        [TestCase(EncounterCreatureConstants.Phasm)]
        [TestCase(EncounterCreatureConstants.PitFiend)]
        [TestCase(EncounterCreatureConstants.Pony)]
        [TestCase(EncounterCreatureConstants.Pony_War)]
        [TestCase(EncounterCreatureConstants.Porpoise)]
        [TestCase(EncounterCreatureConstants.Porpoise_Celestial)]
        [TestCase(EncounterCreatureConstants.PrayingMantis_Giant)]
        [TestCase(EncounterCreatureConstants.Pseudodragon)]
        [TestCase(EncounterCreatureConstants.PurpleWorm)]//Only stone goods
        [TestCase(EncounterCreatureConstants.Pyrohydra_10Heads)]
        [TestCase(EncounterCreatureConstants.Pyrohydra_11Heads)]
        [TestCase(EncounterCreatureConstants.Pyrohydra_12Heads)]
        [TestCase(EncounterCreatureConstants.Pyrohydra_5Heads)]
        [TestCase(EncounterCreatureConstants.Pyrohydra_6Heads)]
        [TestCase(EncounterCreatureConstants.Pyrohydra_7Heads)]
        [TestCase(EncounterCreatureConstants.Pyrohydra_8Heads)]
        [TestCase(EncounterCreatureConstants.Pyrohydra_9Heads)]
        [TestCase(EncounterCreatureConstants.Quasit)]
        [TestCase(EncounterCreatureConstants.Rakshasa)]
        [TestCase(EncounterCreatureConstants.Rast)]
        [TestCase(EncounterCreatureConstants.Rat)]
        [TestCase(EncounterCreatureConstants.Rat_Dire)]
        [TestCase(EncounterCreatureConstants.Rat_Dire_Fiendish)]
        [TestCase(EncounterCreatureConstants.Rat_Swarm)]
        [TestCase(EncounterCreatureConstants.Raven)]
        [TestCase(EncounterCreatureConstants.Raven_Fiendish)]
        [TestCase(EncounterCreatureConstants.Ravid)]
        [TestCase(EncounterCreatureConstants.RazorBoar)]
        [TestCase(EncounterCreatureConstants.Remorhaz)]
        [TestCase(EncounterCreatureConstants.Retriever)]
        [TestCase(EncounterCreatureConstants.Rhinoceras)]
        [TestCase(EncounterCreatureConstants.Roc)]
        [TestCase(EncounterCreatureConstants.Roper)]//only stone goods
        [TestCase(EncounterCreatureConstants.RustMonster)]
        [TestCase(EncounterCreatureConstants.Scorpion_Monstrous_Colossal)]
        [TestCase(EncounterCreatureConstants.Scorpion_Monstrous_Gargantuan)]
        [TestCase(EncounterCreatureConstants.Scorpion_Monstrous_Huge)]
        [TestCase(EncounterCreatureConstants.Scorpion_Monstrous_Large)]
        [TestCase(EncounterCreatureConstants.Scorpion_Monstrous_Medium)]
        [TestCase(EncounterCreatureConstants.Scorpion_Monstrous_Small)]
        [TestCase(EncounterCreatureConstants.Scorpion_Monstrous_Tiny)]
        [TestCase(EncounterCreatureConstants.SeaCat)]
        [TestCase(EncounterCreatureConstants.Shadow)]
        [TestCase(EncounterCreatureConstants.Shadow_Greater)]
        [TestCase(EncounterCreatureConstants.ShadowMastiff)]
        [TestCase(EncounterCreatureConstants.ShamblingMound)]
        [TestCase(EncounterCreatureConstants.Shark_Dire)]
        [TestCase(EncounterCreatureConstants.Shark_Huge)]
        [TestCase(EncounterCreatureConstants.Shark_Large)]
        [TestCase(EncounterCreatureConstants.Shark_Medium)]
        [TestCase(EncounterCreatureConstants.ShieldGuardian)]
        [TestCase(EncounterCreatureConstants.ShockerLizard)]
        [TestCase(EncounterCreatureConstants.Shrieker)]
        [TestCase(EncounterCreatureConstants.Skeleton_Chimera)]
        [TestCase(EncounterCreatureConstants.Skeleton_Dragon_Red_YoungAdult)]
        [TestCase(EncounterCreatureConstants.Skeleton_Ettin)]
        [TestCase(EncounterCreatureConstants.Skeleton_Giant_Cloud)]
        [TestCase(EncounterCreatureConstants.Skeleton_Human)]
        [TestCase(EncounterCreatureConstants.Skeleton_Megaraptor)]
        [TestCase(EncounterCreatureConstants.Skeleton_Owlbear)]
        [TestCase(EncounterCreatureConstants.Skeleton_Troll)]
        [TestCase(EncounterCreatureConstants.Skeleton_Wolf)]
        [TestCase(EncounterCreatureConstants.Skum)]
        [TestCase(EncounterCreatureConstants.Slaad_Blue)]
        [TestCase(EncounterCreatureConstants.Slaad_Death)]
        [TestCase(EncounterCreatureConstants.Slaad_Gray)]
        [TestCase(EncounterCreatureConstants.Slaad_Green)]
        [TestCase(EncounterCreatureConstants.Slaad_Red)]
        [TestCase(EncounterCreatureConstants.Snake_Constrictor)]
        [TestCase(EncounterCreatureConstants.Snake_Constrictor_Giant)]
        [TestCase(EncounterCreatureConstants.Snake_Viper_Huge)]
        [TestCase(EncounterCreatureConstants.Snake_Viper_Large)]
        [TestCase(EncounterCreatureConstants.Snake_Viper_Medium)]
        [TestCase(EncounterCreatureConstants.Snake_Viper_Small)]
        [TestCase(EncounterCreatureConstants.Snake_Viper_Tiny)]
        [TestCase(EncounterCreatureConstants.Spectre)]
        [TestCase(EncounterCreatureConstants.Spider_Monstrous_Colossal)]
        [TestCase(EncounterCreatureConstants.Spider_Monstrous_Gargantuan)]
        [TestCase(EncounterCreatureConstants.Spider_Monstrous_Huge)]
        [TestCase(EncounterCreatureConstants.Spider_Monstrous_Large)]
        [TestCase(EncounterCreatureConstants.Spider_Monstrous_Medium)]
        [TestCase(EncounterCreatureConstants.Spider_Monstrous_Small)]
        [TestCase(EncounterCreatureConstants.Spider_Monstrous_Tiny)]
        [TestCase(EncounterCreatureConstants.Spider_Swarm)]
        [TestCase(EncounterCreatureConstants.SpiderEater)]
        [TestCase(EncounterCreatureConstants.Squid)]
        [TestCase(EncounterCreatureConstants.Squid_Giant)]
        [TestCase(EncounterCreatureConstants.StagBeetle_Giant)]
        [TestCase(EncounterCreatureConstants.Stirge)]
        [TestCase(EncounterCreatureConstants.Succubus)]
        [TestCase(EncounterCreatureConstants.Tarrasque)]
        [TestCase(EncounterCreatureConstants.Tendriculos)]
        [TestCase(EncounterCreatureConstants.Thoqqua)]
        [TestCase(EncounterCreatureConstants.Tiger)]
        [TestCase(EncounterCreatureConstants.Tiger_Dire)]
        [TestCase(EncounterCreatureConstants.Toad)]
        [TestCase(EncounterCreatureConstants.Tojanida_Adult)]
        [TestCase(EncounterCreatureConstants.Tojanida_Elder)]
        [TestCase(EncounterCreatureConstants.Tojanida_Juvenile)]
        [TestCase(EncounterCreatureConstants.Treant)]
        [TestCase(EncounterCreatureConstants.Triceratops)]
        [TestCase(EncounterCreatureConstants.Troll)]
        [TestCase(EncounterCreatureConstants.Troll_Scrag)]
        [TestCase(EncounterCreatureConstants.Tyrannosaurus)]
        [TestCase(EncounterCreatureConstants.UmberHulk)]
        [TestCase(EncounterCreatureConstants.UmberHulk_TrulyHorrid)]
        [TestCase(EncounterCreatureConstants.Unicorn)]
        [TestCase(EncounterCreatureConstants.Unicorn_CelestialCharger)]
        [TestCase(EncounterCreatureConstants.VampireSpawn)]
        [TestCase(EncounterCreatureConstants.Vargouille)]
        [TestCase(EncounterCreatureConstants.VioletFungus)]
        [TestCase(EncounterCreatureConstants.Vrock)]
        [TestCase(EncounterCreatureConstants.Wasp_Giant)]
        [TestCase(EncounterCreatureConstants.Weasel)]
        [TestCase(EncounterCreatureConstants.Weasel_Dire)]
        [TestCase(EncounterCreatureConstants.Whale_Baleen)]
        [TestCase(EncounterCreatureConstants.Whale_Cachalot)]
        [TestCase(EncounterCreatureConstants.Whale_Orca)]
        [TestCase(EncounterCreatureConstants.Wight)]
        [TestCase(EncounterCreatureConstants.WillOWisp)]
        [TestCase(EncounterCreatureConstants.WinterWolf)]
        [TestCase(EncounterCreatureConstants.Wolf)]
        [TestCase(EncounterCreatureConstants.Wolf_Dire)]
        [TestCase(EncounterCreatureConstants.Wolverine)]
        [TestCase(EncounterCreatureConstants.Wolverine_Dire)]
        [TestCase(EncounterCreatureConstants.Worg)]
        [TestCase(EncounterCreatureConstants.Wraith)]
        [TestCase(EncounterCreatureConstants.Wraith_Dread)]
        [TestCase(EncounterCreatureConstants.Wyvern)]
        [TestCase(EncounterCreatureConstants.Xill)]
        [TestCase(EncounterCreatureConstants.Xorn_Average)]
        [TestCase(EncounterCreatureConstants.Xorn_Elder)]
        [TestCase(EncounterCreatureConstants.Xorn_Minor)]
        [TestCase(EncounterCreatureConstants.YethHound)]
        [TestCase(EncounterCreatureConstants.Yrthak)]
        [TestCase(EncounterCreatureConstants.Zombie_Bugbear)]
        [TestCase(EncounterCreatureConstants.Zombie_GrayRender)]
        [TestCase(EncounterCreatureConstants.Zombie_Human)]
        [TestCase(EncounterCreatureConstants.Zombie_Kobold)]
        [TestCase(EncounterCreatureConstants.Zombie_Minotaur)]
        [TestCase(EncounterCreatureConstants.Zombie_Ogre)]
        [TestCase(EncounterCreatureConstants.Zombie_Troglodyte)]
        [TestCase(EncounterCreatureConstants.Zombie_Wyvern)]
        public void TreasureGroupIsEmpty(string entry)
        {
            base.AssertDistinctCollection(entry);
        }

        [TestCase(EncounterCreatureConstants.AstralDeva, WeaponConstants.HeavyMace, ItemTypeConstants.Weapon, 3, SpecialAbilityConstants.Disruption, TraitConstants.Sizes.Medium)]
        [TestCase(EncounterCreatureConstants.BeardedDevil_Barbazu, WeaponConstants.Glaive, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Medium)]
        [TestCase(EncounterCreatureConstants.ChainDevil_Kyton, WeaponConstants.SpikedChain, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Medium)]
        [TestCase(EncounterCreatureConstants.FormianMyrmarch, WeaponConstants.Javelin, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.Ghaele, WeaponConstants.Greatsword, ItemTypeConstants.Weapon, 4, SpecialAbilityConstants.Holy, TraitConstants.Sizes.Medium)]
        [TestCase(EncounterCreatureConstants.Giant_Cloud, WeaponConstants.Morningstar, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Gargantuan)]
        [TestCase(EncounterCreatureConstants.Giant_Fire, WeaponConstants.Greatsword, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.Giant_Stone, WeaponConstants.Greatclub, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.Giant_Stone_Elder, WeaponConstants.Greatclub, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.Grimlock, WeaponConstants.Battleaxe, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Medium)] //only gems, no art objects
        [TestCase(EncounterCreatureConstants.Harpy, WeaponConstants.Club, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Medium)]
        [TestCase(EncounterCreatureConstants.HornedDevil_Cornugon, WeaponConstants.SpikedChain, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.HoundArchon, WeaponConstants.Greatsword, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Medium)]
        [TestCase(EncounterCreatureConstants.IceDevil_Gelugon, WeaponConstants.Longspear, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.Kolyarut, WeaponConstants.Longsword, ItemTypeConstants.Weapon, 2, "", TraitConstants.Sizes.Medium)]
        [TestCase(EncounterCreatureConstants.KuoToa, WeaponConstants.Shortspear, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Medium)]
        [TestCase(EncounterCreatureConstants.Lamia, WeaponConstants.Dagger, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.Lillend, WeaponConstants.ShortSword, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.Minotaur, WeaponConstants.Greataxe, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.NessianWarhound, ArmorConstants.ChainShirt, ItemTypeConstants.Armor, 2, "", "Barding", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.Nymph, WeaponConstants.Dagger, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Medium)]
        [TestCase(EncounterCreatureConstants.Planetar, WeaponConstants.Greatsword, ItemTypeConstants.Weapon, 3, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.Salamander_Average, WeaponConstants.Shortspear, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Medium)] //Non-flammable
        [TestCase(EncounterCreatureConstants.Salamander_Flamebrother, WeaponConstants.Shortspear, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Small)]//Non-flammable
        [TestCase(EncounterCreatureConstants.Salamander_Noble, WeaponConstants.Longspear, ItemTypeConstants.Weapon, 3, "", TraitConstants.Sizes.Large)]//Non-flammable
        [TestCase(EncounterCreatureConstants.Scorpionfolk, WeaponConstants.Lance, ItemTypeConstants.Weapon, 0, "", TraitConstants.Sizes.Large)]
        [TestCase(EncounterCreatureConstants.TrumpetArchon, WeaponConstants.Greatsword, ItemTypeConstants.Weapon, 4, "", TraitConstants.Sizes.Medium)]
        public void TreasureGroupOfOnePresetItem(string entry, string itemName, string itemType, int itemBonus, string abilityName, params string[] traits)
        {
            var setItem = FormatSetItem(itemName, itemType, itemBonus, abilityName, 0, false, traits);
            base.AssertDistinctCollection(entry, [setItem]);
        }

        private string FormatSetItem(string itemName, string itemType, int itemBonus = 0, string abilityName = "", int abilityBonus = 0, bool isMagic = false, params string[] traits)
        {
            var item = new Item
            {
                Name = itemName,
                ItemType = itemType
            };
            item.Magic.Bonus = itemBonus;

            if (!string.IsNullOrEmpty(abilityName))
            {
                var ability = new SpecialAbility
                {
                    Name = abilityName,
                    BonusEquivalent = abilityBonus
                };

                item.Magic.SpecialAbilities = [ability];
            }

            item.IsMagical = isMagic;

            foreach (var trait in traits)
                item.Traits.Add(trait);

            return FormatTemplate(item);
        }

        //INFO: The set item template format that ItemSelector parses
        private static string FormatTemplate(Item item)
        {
            var template = $"{item.Name}[{item.ItemType}]";

            if (item.Traits.Any())
            {
                var traits = string.Join(",", item.Traits);
                template += $"#{traits}#";
            }

            if (item.Magic.Bonus > 0)
                template += $"({item.Magic.Bonus})";

            if (item.Magic.SpecialAbilities.Any())
            {
                var summaries = new List<string>();

                foreach (var ability in item.Magic.SpecialAbilities)
                {
                    var summary = FormatAbility(ability);
                    summaries.Add(summary);
                }

                var joinedSummaries = string.Join(",", summaries);
                template += $"{{{joinedSummaries}}}";
            }

            if (item.IsMagical)
                template += $"@{item.IsMagical}@";

            return template;
        }

        private static string FormatAbility(SpecialAbility ability)
        {
            if (ability.BonusEquivalent > 0)
                return $"{ability.Name}${ability.BonusEquivalent}$";

            return ability.Name;
        }

        [Test]
        public void AthachItems()
        {
            var morningstar = FormatSetItem(WeaponConstants.Morningstar, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Huge);

            base.AssertCollection(EncounterCreatureConstants.Athach, [morningstar, morningstar, morningstar]);
        }

        [Test]
        public void AzerItems()
        {
            var warhammer = FormatSetItem(WeaponConstants.Warhammer, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var spear = FormatSetItem(WeaponConstants.Shortspear, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Azer, [warhammer, spear]);
        }

        [Test]
        public void BalorItems()
        {
            var longsword = FormatSetItem(WeaponConstants.Longsword, ItemTypeConstants.Weapon, 1, SpecialAbilityConstants.Vorpal, 0, false, TraitConstants.Sizes.Large);
            var whip = FormatSetItem(WeaponConstants.Whip, ItemTypeConstants.Weapon, 1, SpecialAbilityConstants.Flaming, 0, false, TraitConstants.Sizes.Large);

            base.AssertDistinctCollection(EncounterCreatureConstants.Balor, [longsword, whip]);
        }

        [Test]
        public void BralaniItems()
        {
            var scimitar = FormatSetItem(WeaponConstants.Scimitar, ItemTypeConstants.Weapon, 1, SpecialAbilityConstants.Holy, 0, false, TraitConstants.Sizes.Medium);
            var longbow = FormatSetItem(WeaponConstants.CompositeLongbow, ItemTypeConstants.Weapon, 1, SpecialAbilityConstants.Holy, 0, false, "+4 Strength bonus", TraitConstants.Sizes.Medium);
            base.AssertDistinctCollection(EncounterCreatureConstants.Bralani, [scimitar, longbow]);
        }

        [Test]
        public void BugbearItems()
        {
            var morningstar = FormatSetItem(WeaponConstants.Morningstar, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var javelin = FormatSetItem(WeaponConstants.Javelin, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Bugbear, [morningstar, javelin]);
        }

        [Test]
        public void CentaurItems()
        {
            var longsword = FormatSetItem(WeaponConstants.Longsword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            var longbow = FormatSetItem(WeaponConstants.CompositeLongbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large, "+4 Strength bonus");

            base.AssertDistinctCollection(EncounterCreatureConstants.Centaur, [longsword, longbow]);
        }

        [Test]
        public void DerroItems()
        {
            var shortSword = FormatSetItem(WeaponConstants.ShortSword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Small);
            var crossbow = FormatSetItem(WeaponConstants.LightRepeatingCrossbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Small);
            base.AssertDistinctCollection(EncounterCreatureConstants.Derro, [shortSword, crossbow]);
        }

        [Test]
        public void DriderItems()
        {
            var dagger = FormatSetItem(WeaponConstants.Dagger, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            var shortbow = FormatSetItem(WeaponConstants.Shortbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);

            base.AssertCollection(EncounterCreatureConstants.Drider, [dagger, dagger, shortbow]);
        }

        [Test]
        public void DryadItems()
        {
            var dagger = FormatSetItem(WeaponConstants.Dagger, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var longbow = FormatSetItem(WeaponConstants.Longbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium, TraitConstants.Masterwork);

            base.AssertDistinctCollection(EncounterCreatureConstants.Dryad, [dagger, longbow]);
        }

        [Test]
        public void ErinyesItems()
        {
            var longsword = FormatSetItem(WeaponConstants.Longsword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var longbow = FormatSetItem(WeaponConstants.CompositeLongbow, ItemTypeConstants.Weapon, 1, SpecialAbilityConstants.Flaming, 0, false, "+5 Strength bonus", TraitConstants.Sizes.Medium);
            var rope = FormatSetItem("Rope, 50 ft.", ItemTypeConstants.Tool);

            base.AssertDistinctCollection(EncounterCreatureConstants.Erinyes, [longsword, longbow, rope]);
        }

        [Test]
        public void EttinItems()
        {
            var morningstar = FormatSetItem(WeaponConstants.Morningstar, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            var javelin = FormatSetItem(WeaponConstants.Javelin, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);

            base.AssertDistinctCollection(EncounterCreatureConstants.Ettin, [morningstar, javelin]);
        }

        [Test]
        public void FrostGiantItems()
        {
            var greataxe = FormatSetItem(WeaponConstants.Greataxe, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            var armor = FormatSetItem(ArmorConstants.ChainShirt, ItemTypeConstants.Armor, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);

            base.AssertDistinctCollection(EncounterCreatureConstants.Giant_Frost, [greataxe, armor]);
        }

        [Test]
        public void HillGiantItems()
        {
            var greatclub = FormatSetItem(WeaponConstants.Greatclub, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            var armor = FormatSetItem(ArmorConstants.HideArmor, ItemTypeConstants.Armor, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);

            base.AssertDistinctCollection(EncounterCreatureConstants.Giant_Hill, [greatclub, armor]);
        }

        [Test]
        public void GnollItems()
        {
            var battleaxe = FormatSetItem(WeaponConstants.Battleaxe, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var shortbow = FormatSetItem(WeaponConstants.Shortbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Gnoll, [battleaxe, shortbow]);
        }

        [Test]
        public void GrigItems()
        {
            var shortSword = FormatSetItem(WeaponConstants.ShortSword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Tiny);
            var longbow = FormatSetItem(WeaponConstants.Longbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Tiny);

            base.AssertDistinctCollection(EncounterCreatureConstants.Grig, [shortSword, longbow]);
        }

        [Test]
        public void JanniItems()
        {
            var scimitar = FormatSetItem(WeaponConstants.Scimitar, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var longbow = FormatSetItem(WeaponConstants.Longbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Janni, [scimitar, longbow]);
        }

        [Test]
        public void LizardfolkItems()
        {
            var club = FormatSetItem(WeaponConstants.Club, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var javelin = FormatSetItem(WeaponConstants.Javelin, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Lizardfolk, [club, javelin]);
        }

        [Test]
        public void MarilithItems()
        {
            var longsword = FormatSetItem(WeaponConstants.Longsword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);

            base.AssertCollection(EncounterCreatureConstants.Marilith, [longsword, longsword, longsword, longsword, longsword, longsword]);
        }

        [Test]
        public void MedusaItems()
        {
            var dagger = FormatSetItem(WeaponConstants.Dagger, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var shortbow = FormatSetItem(WeaponConstants.Shortbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Medusa, [dagger, shortbow]);
        }

        [Test]
        public void NixieItems()
        {
            var shortSword = FormatSetItem(WeaponConstants.ShortSword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Small);
            var crossbow = FormatSetItem(WeaponConstants.LightCrossbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Small);

            base.AssertDistinctCollection(EncounterCreatureConstants.Nixie, [shortSword, crossbow]);
        }

        [Test]
        public void OgreItems()
        {
            var greatclub = FormatSetItem(WeaponConstants.Greatclub, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            var javelin = FormatSetItem(WeaponConstants.Javelin, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);

            base.AssertDistinctCollection(EncounterCreatureConstants.Ogre, [greatclub, javelin]);
        }

        [Test]
        public void OgreMerrowItems()
        {
            var longspear = FormatSetItem(WeaponConstants.Longspear, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            var javelin = FormatSetItem(WeaponConstants.Javelin, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);

            base.AssertDistinctCollection(EncounterCreatureConstants.Ogre_Merrow, [longspear, javelin]);
        }

        [Test]
        public void OgreMageItems()
        {
            var greatsword = FormatSetItem(WeaponConstants.Greatsword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            var longbow = FormatSetItem(WeaponConstants.Longbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);

            base.AssertDistinctCollection(EncounterCreatureConstants.OgreMage, [greatsword, longbow]);
        }

        [Test]
        public void PixieItems()
        {
            var shortSword = FormatSetItem(WeaponConstants.ShortSword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Small);
            var longbow = FormatSetItem(WeaponConstants.Longbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Small);

            base.AssertDistinctCollection(EncounterCreatureConstants.Pixie, [shortSword, longbow]);
        }

        [Test]
        public void PixieWithIrresistableDanceItems()
        {
            var shortSword = FormatSetItem(WeaponConstants.ShortSword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Small);
            var longbow = FormatSetItem(WeaponConstants.Longbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Small);

            base.AssertDistinctCollection(EncounterCreatureConstants.Pixie_WithIrresistableDance, [shortSword, longbow]);
        }

        [Test]
        public void SahuaginItems()
        {
            var trident = FormatSetItem(WeaponConstants.Trident, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var crossbow = FormatSetItem(WeaponConstants.HeavyCrossbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Sahuagin, [trident, crossbow]);
        }

        [Test]
        public void SatyrItems()
        {
            var dagger = FormatSetItem(WeaponConstants.Dagger, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var shortbow = FormatSetItem(WeaponConstants.Shortbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Satyr, [dagger, shortbow]);
        }

        [Test]
        public void SatyrWithPipesItems()
        {
            var dagger = FormatSetItem(WeaponConstants.Dagger, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var shortbow = FormatSetItem(WeaponConstants.Shortbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var pipes = FormatSetItem("Pipes", ItemTypeConstants.Tool);

            base.AssertDistinctCollection(EncounterCreatureConstants.Satyr_WithPipes, [dagger, shortbow, pipes]);
        }

        [Test]
        public void SolarItems()
        {
            var greatsword = FormatSetItem(WeaponConstants.Greatsword, ItemTypeConstants.Weapon, 5, SpecialAbilityConstants.Dancing, 0, false, TraitConstants.Sizes.Large);
            var longbow = FormatSetItem(WeaponConstants.CompositeLongbow, ItemTypeConstants.Weapon, 2, "Creates slaying arrows keyed to any creature type or subtype", 5, false, "+5 Strength bonus", TraitConstants.Sizes.Large);

            base.AssertDistinctCollection(EncounterCreatureConstants.Solar, [greatsword, longbow]);
        }

        [Test]
        public void StormGiantItems()
        {
            var greatsword = FormatSetItem(WeaponConstants.Greatsword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Huge);
            var longbow = FormatSetItem(WeaponConstants.CompositeLongbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Huge, "+14 Strength bonus");

            base.AssertDistinctCollection(EncounterCreatureConstants.Giant_Storm, [greatsword, longbow]);
        }

        [Test]
        public void TitanItems()
        {
            var warhammer = FormatSetItem(WeaponConstants.Warhammer, ItemTypeConstants.Weapon, 3, string.Empty, 0, false, TraitConstants.Sizes.Gargantuan, TraitConstants.SpecialMaterials.Adamantine);
            var armor = FormatSetItem(ArmorConstants.HalfPlate, ItemTypeConstants.Armor, 4, string.Empty, 0, false, TraitConstants.Sizes.Huge);

            base.AssertDistinctCollection(EncounterCreatureConstants.Titan, [warhammer, armor]);
        }

        [Test]
        public void TritonItems()
        {
            var trident = FormatSetItem(WeaponConstants.Trident, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var crossbow = FormatSetItem(WeaponConstants.HeavyCrossbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Triton, [trident, crossbow]);
        }

        [Test]
        public void TroglodyteItems()
        {
            var club = FormatSetItem(WeaponConstants.Club, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var javelin = FormatSetItem(WeaponConstants.Javelin, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Troglodyte, [club, javelin]);
        }

        [Test]
        public void WerebearItems()
        {
            var greataxe = FormatSetItem(WeaponConstants.Greataxe, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var throwingAxe = FormatSetItem(WeaponConstants.ThrowingAxe, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Werebear, [greataxe, throwingAxe]);
        }

        [Test]
        public void WereboarItems()
        {
            var battleaxe = FormatSetItem(WeaponConstants.Battleaxe, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var javelin = FormatSetItem(WeaponConstants.Javelin, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var armor = FormatSetItem(ArmorConstants.ScaleMail, ItemTypeConstants.Armor, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var shield = FormatSetItem(ArmorConstants.HeavyWoodenShield, ItemTypeConstants.Armor, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Wereboar, [battleaxe, javelin, armor, shield]);
        }

        [Test]
        public void HillGiantDireWereboarItems()
        {
            var greatclub = FormatSetItem(WeaponConstants.Greatclub, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            var armor = FormatSetItem(ArmorConstants.HideArmor, ItemTypeConstants.Armor, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            base.AssertDistinctCollection(EncounterCreatureConstants.Wereboar_HillGiantDire, [greatclub, armor]);
        }

        [Test]
        public void WereratItems()
        {
            var rapier = FormatSetItem(WeaponConstants.Rapier, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var lightCrossbow = FormatSetItem(WeaponConstants.LightCrossbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Wererat, [rapier, lightCrossbow]);
        }

        [Test]
        public void WeretigerItems()
        {
            var glaive = FormatSetItem(WeaponConstants.Glaive, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var longbow = FormatSetItem(WeaponConstants.CompositeLongbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium, "+1 Strength bonus");

            base.AssertDistinctCollection(EncounterCreatureConstants.Weretiger, [glaive, longbow]);
        }

        [Test]
        public void WerewolfItems()
        {
            var longsword = FormatSetItem(WeaponConstants.Longsword, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var lightCrossbow = FormatSetItem(WeaponConstants.LightCrossbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.Werewolf, [longsword, lightCrossbow]);
        }

        [Test]
        public void YuanTiPurebloodItems()
        {
            var scimitar = FormatSetItem(WeaponConstants.Scimitar, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var longbow = FormatSetItem(WeaponConstants.Longbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);

            base.AssertDistinctCollection(EncounterCreatureConstants.YuanTi_Pureblood, [scimitar, longbow]);
        }

        [Test]
        public void YuanTiHalfbloodItems()
        {
            var scimitar = FormatSetItem(WeaponConstants.Scimitar, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium);
            var longbow = FormatSetItem(WeaponConstants.CompositeLongbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Medium, "+2 Strength bonus");

            base.AssertDistinctCollection(EncounterCreatureConstants.YuanTi_Halfblood, [scimitar, longbow]);
        }

        [Test]
        public void YuanTiAbominationItems()
        {
            var scimitar = FormatSetItem(WeaponConstants.Scimitar, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);
            var longbow = FormatSetItem(WeaponConstants.CompositeLongbow, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large, "+4 Strength bonus");

            base.AssertDistinctCollection(EncounterCreatureConstants.YuanTi_Abomination, [scimitar, longbow]);
        }

        [Test]
        public void ZelekhutItems()
        {
            var chain = FormatSetItem(WeaponConstants.SpikedChain, ItemTypeConstants.Weapon, 0, string.Empty, 0, false, TraitConstants.Sizes.Large);

            base.AssertCollection(EncounterCreatureConstants.Zelekhut, [chain, chain]);
        }

        [Test]
        public void CharactersDoNotHaveSetItems()
        {
            var entries = GetEntries();
            var allCharacters = collectionSelector.SelectFrom(Config.Name, TableNameConstants.CreatureGroups, GroupConstants.Character);
            var characters = entries.Intersect(allCharacters);
            Assert.That(characters, Is.Not.Empty);

            foreach (var character in characters)
            {
                AssertDistinctCollection(character);
            }
        }

        [Test]
        public void NoncombatantsDoNotHaveSetItems()
        {
            var entries = GetEntries();
            var noncombatants = entries.Where(e => e.Contains(EncounterCreatureConstants.Noncombatant));
            Assert.That(noncombatants, Is.Not.Empty);

            foreach (var noncombatant in noncombatants)
            {
                AssertDistinctCollection(noncombatant);
            }
        }

        [Test]
        public void AllWeaponsAndArmorHaveSize()
        {
            var entries = GetEntries();
            var sizes = TraitConstants.Sizes.GetAll();

            foreach (var entry in entries)
            {
                var items = GetCollection(entry);

                var weapons = items.Where(i => i.Contains(ItemTypeConstants.Weapon));
                foreach (var weapon in weapons)
                    Assert.That(sizes.Any(weapon.Contains), Is.True, $"Item {weapon} for {entry}");

                var armors = items.Where(i => i.Contains(ItemTypeConstants.Armor));
                foreach (var armor in armors)
                    Assert.That(sizes.Any(armor.Contains), Is.True, $"Item {armor} for {entry}");
            }
        }
    }
}
