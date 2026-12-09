# Proposed creature key renames (draft for review)

Every CreatureData key is an `EncounterCreatureConstants` value, so a rename changes the constant, the CreatureData row, and every table that names the creature. The public `EncounterCreature.Name` and `Description` come from the row's Name and Description sections, which this does not change.

Most names come from DnDGen.CreatureGen, whose `CreatureConstants` uses the same constant names with SRD values.

## Questions

1. **Commas.** CreatureGen writes `Green Dragon, Wyrmling`, `Giant Ant, Queen`, `Animated Object, Colossal`. You suggested `Green Dragon Wyrmling`. I recommend matching CreatureGen exactly, so a creature has one name across DnDGen. Comma or no comma?
2. **Class variants.** `Wizard Famous Researcher Level 11` → `Famous Researcher (Wizard) Level 11`, as discussed. OK for all of them (list below)?
3. **Level ranges.** `Centaur Leader 2nd To 5th` → `Centaur Leader (2nd to 5th level)`. OK?
4. **Templated creatures** put the template in front of CreatureGen's base name (`Celestial Badger`, `Fiendish Monstrous Centipede, Colossal`). OK?
5. **Skeletons and zombies** become `Chimera Skeleton`, `Human Zombie` (SRD order). OK?
6. **Yuan-ti Halfblood.** CreatureGen has four halfblood variants. Keep one generic `Yuan-ti Halfblood` here?
7. **Monstrous spiders.** CreatureGen splits each size into Hunter and Web-Spinner (`Monstrous Spider, Hunter, Large`). Here each size is one creature. Keep `Monstrous Spider, Large`, or split?
8. **The "Unchanged" table** has no CreatureGen match. Flag any you want renamed.

## Counts

| Kind | Keys |
|---|---|
| From CreatureGen, renamed | 306 |
| From CreatureGen, already the same | 222 |
| Drop "Character " | 290 |
| Class variants | 523 |
| Templated | 14 |
| Reordered on a CreatureGen base | 158 |
| By hand | 3 |
| Unchanged | 188 |
| Groups (unchanged) | 17 |

## From CreatureGen

| Constant | Current | Proposed |
|---|---|---|
| `AnimatedObject_Colossal` | Animated Object Colossal | Animated Object, Colossal |
| `AnimatedObject_Gargantuan` | Animated Object Gargantuan | Animated Object, Gargantuan |
| `AnimatedObject_Huge` | Animated Object Huge | Animated Object, Huge |
| `AnimatedObject_Large` | Animated Object Large | Animated Object, Large |
| `AnimatedObject_Medium` | Animated Object Medium | Animated Object, Medium |
| `AnimatedObject_Small` | Animated Object Small | Animated Object, Small |
| `AnimatedObject_Tiny` | Animated Object Tiny | Animated Object, Tiny |
| `Ant_Giant_Queen` | Ant Giant Queen | Giant Ant, Queen |
| `Ant_Giant_Soldier` | Ant Giant Soldier | Giant Ant, Soldier |
| `Ant_Giant_Worker` | Ant Giant Worker | Giant Ant, Worker |
| `Ape_Dire` | Ape Dire | Dire Ape |
| `Arrowhawk_Adult` | Arrowhawk Adult | Adult Arrowhawk |
| `Arrowhawk_Elder` | Arrowhawk Elder | Elder Arrowhawk |
| `Arrowhawk_Juvenile` | Arrowhawk Juvenile | Juvenile Arrowhawk |
| `Badger_Dire` | Badger Dire | Dire Badger |
| `BarbedDevil_Hamatula` | Barbed Devil Hamatula | Barbed Devil (Hamatula) |
| `Barghest_Greater` | Barghest Greater | Greater Barghest |
| `Bat_Dire` | Bat Dire | Dire Bat |
| `Bear_Black` | Bear Black | Black Bear |
| `Bear_Brown` | Bear Brown | Brown Bear |
| `Bear_Dire` | Bear Dire | Dire Bear |
| `Bear_Polar` | Bear Polar | Polar Bear |
| `BeardedDevil_Barbazu` | Bearded Devil Barbazu | Bearded Devil (Barbazu) |
| `Bee_Giant` | Bee Giant | Giant Bee |
| `BlackPudding_Elder` | Black Pudding Elder | Elder Black Pudding |
| `Boar_Dire` | Boar Dire | Dire Boar |
| `BombardierBeetle_Giant` | Bombardier Beetle Giant | Giant Bombardier Beetle |
| `BoneDevil_Osyluth` | Bone Devil Osyluth | Bone Devil (Osyluth) |
| `Centipede_Monstrous_Colossal` | Centipede Monstrous Colossal | Monstrous Centipede, Colossal |
| `Centipede_Monstrous_Gargantuan` | Centipede Monstrous Gargantuan | Monstrous Centipede, Gargantuan |
| `Centipede_Monstrous_Huge` | Centipede Monstrous Huge | Monstrous Centipede, Huge |
| `Centipede_Monstrous_Large` | Centipede Monstrous Large | Monstrous Centipede, Large |
| `Centipede_Monstrous_Medium` | Centipede Monstrous Medium | Monstrous Centipede, Medium |
| `Centipede_Monstrous_Small` | Centipede Monstrous Small | Monstrous Centipede, Small |
| `Centipede_Monstrous_Tiny` | Centipede Monstrous Tiny | Monstrous Centipede, Tiny |
| `ChainDevil_Kyton` | Chain Devil Kyton | Chain Devil (Kyton) |
| `Crocodile_Giant` | Crocodile Giant | Giant Crocodile |
| `Cryohydra_5Heads` | Cryohydra 5 Heads | Five-Headed Cryohydra |
| `Cryohydra_6Heads` | Cryohydra 6 Heads | Six-Headed Cryohydra |
| `Cryohydra_7Heads` | Cryohydra 7 Heads | Seven-Headed Cryohydra |
| `Cryohydra_8Heads` | Cryohydra 8 Heads | Eight-Headed Cryohydra |
| `Cryohydra_9Heads` | Cryohydra 9 Heads | Nine-Headed Cryohydra |
| `Cryohydra_10Heads` | Cryohydra 10 Heads | Ten-Headed Cryohydra |
| `Cryohydra_11Heads` | Cryohydra 11 Heads | Eleven-Headed Cryohydra |
| `Cryohydra_12Heads` | Cryohydra 12 Heads | Twelve-Headed Cryohydra |
| `Djinni_Noble` | Djinni Noble | Noble Djinni |
| `Dog_Riding` | Dog Riding | Dog, Riding |
| `Dragon_Black_Wyrmling` | Dragon Black Wyrmling | Black Dragon, Wyrmling |
| `Dragon_Black_VeryYoung` | Dragon Black Very Young | Black Dragon, Very Young |
| `Dragon_Black_Young` | Dragon Black Young | Black Dragon, Young |
| `Dragon_Black_Juvenile` | Dragon Black Juvenile | Black Dragon, Juvenile |
| `Dragon_Black_YoungAdult` | Dragon Black Young Adult | Black Dragon, Young Adult |
| `Dragon_Black_Adult` | Dragon Black Adult | Black Dragon, Adult |
| `Dragon_Black_MatureAdult` | Dragon Black Mature Adult | Black Dragon, Mature Adult |
| `Dragon_Black_Old` | Dragon Black Old | Black Dragon, Old |
| `Dragon_Black_VeryOld` | Dragon Black Very Old | Black Dragon, Very Old |
| `Dragon_Black_Ancient` | Dragon Black Ancient | Black Dragon, Ancient |
| `Dragon_Black_Wyrm` | Dragon Black Wyrm | Black Dragon, Wyrm |
| `Dragon_Black_GreatWyrm` | Dragon Black Great Wyrm | Black Dragon, Great Wyrm |
| `Dragon_Blue_Wyrmling` | Dragon Blue Wyrmling | Blue Dragon, Wyrmling |
| `Dragon_Blue_VeryYoung` | Dragon Blue Very Young | Blue Dragon, Very Young |
| `Dragon_Blue_Young` | Dragon Blue Young | Blue Dragon, Young |
| `Dragon_Blue_Juvenile` | Dragon Blue Juvenile | Blue Dragon, Juvenile |
| `Dragon_Blue_YoungAdult` | Dragon Blue Young Adult | Blue Dragon, Young Adult |
| `Dragon_Blue_Adult` | Dragon Blue Adult | Blue Dragon, Adult |
| `Dragon_Blue_MatureAdult` | Dragon Blue Mature Adult | Blue Dragon, Mature Adult |
| `Dragon_Blue_Old` | Dragon Blue Old | Blue Dragon, Old |
| `Dragon_Blue_VeryOld` | Dragon Blue Very Old | Blue Dragon, Very Old |
| `Dragon_Blue_Ancient` | Dragon Blue Ancient | Blue Dragon, Ancient |
| `Dragon_Blue_Wyrm` | Dragon Blue Wyrm | Blue Dragon, Wyrm |
| `Dragon_Blue_GreatWyrm` | Dragon Blue Great Wyrm | Blue Dragon, Great Wyrm |
| `Dragon_Brass_Wyrmling` | Dragon Brass Wyrmling | Brass Dragon, Wyrmling |
| `Dragon_Brass_VeryYoung` | Dragon Brass Very Young | Brass Dragon, Very Young |
| `Dragon_Brass_Young` | Dragon Brass Young | Brass Dragon, Young |
| `Dragon_Brass_Juvenile` | Dragon Brass Juvenile | Brass Dragon, Juvenile |
| `Dragon_Brass_YoungAdult` | Dragon Brass Young Adult | Brass Dragon, Young Adult |
| `Dragon_Brass_Adult` | Dragon Brass Adult | Brass Dragon, Adult |
| `Dragon_Brass_MatureAdult` | Dragon Brass Mature Adult | Brass Dragon, Mature Adult |
| `Dragon_Brass_Old` | Dragon Brass Old | Brass Dragon, Old |
| `Dragon_Brass_VeryOld` | Dragon Brass Very Old | Brass Dragon, Very Old |
| `Dragon_Brass_Ancient` | Dragon Brass Ancient | Brass Dragon, Ancient |
| `Dragon_Brass_Wyrm` | Dragon Brass Wyrm | Brass Dragon, Wyrm |
| `Dragon_Brass_GreatWyrm` | Dragon Brass Great Wyrm | Brass Dragon, Great Wyrm |
| `Dragon_Bronze_Wyrmling` | Dragon Bronze Wyrmling | Bronze Dragon, Wyrmling |
| `Dragon_Bronze_VeryYoung` | Dragon Bronze Very Young | Bronze Dragon, Very Young |
| `Dragon_Bronze_Young` | Dragon Bronze Young | Bronze Dragon, Young |
| `Dragon_Bronze_Juvenile` | Dragon Bronze Juvenile | Bronze Dragon, Juvenile |
| `Dragon_Bronze_YoungAdult` | Dragon Bronze Young Adult | Bronze Dragon, Young Adult |
| `Dragon_Bronze_Adult` | Dragon Bronze Adult | Bronze Dragon, Adult |
| `Dragon_Bronze_MatureAdult` | Dragon Bronze Mature Adult | Bronze Dragon, Mature Adult |
| `Dragon_Bronze_Old` | Dragon Bronze Old | Bronze Dragon, Old |
| `Dragon_Bronze_VeryOld` | Dragon Bronze Very Old | Bronze Dragon, Very Old |
| `Dragon_Bronze_Ancient` | Dragon Bronze Ancient | Bronze Dragon, Ancient |
| `Dragon_Bronze_Wyrm` | Dragon Bronze Wyrm | Bronze Dragon, Wyrm |
| `Dragon_Bronze_GreatWyrm` | Dragon Bronze Great Wyrm | Bronze Dragon, Great Wyrm |
| `Dragon_Copper_Wyrmling` | Dragon Copper Wyrmling | Copper Dragon, Wyrmling |
| `Dragon_Copper_VeryYoung` | Dragon Copper Very Young | Copper Dragon, Very Young |
| `Dragon_Copper_Young` | Dragon Copper Young | Copper Dragon, Young |
| `Dragon_Copper_Juvenile` | Dragon Copper Juvenile | Copper Dragon, Juvenile |
| `Dragon_Copper_YoungAdult` | Dragon Copper Young Adult | Copper Dragon, Young Adult |
| `Dragon_Copper_Adult` | Dragon Copper Adult | Copper Dragon, Adult |
| `Dragon_Copper_MatureAdult` | Dragon Copper Mature Adult | Copper Dragon, Mature Adult |
| `Dragon_Copper_Old` | Dragon Copper Old | Copper Dragon, Old |
| `Dragon_Copper_VeryOld` | Dragon Copper Very Old | Copper Dragon, Very Old |
| `Dragon_Copper_Ancient` | Dragon Copper Ancient | Copper Dragon, Ancient |
| `Dragon_Copper_Wyrm` | Dragon Copper Wyrm | Copper Dragon, Wyrm |
| `Dragon_Copper_GreatWyrm` | Dragon Copper Great Wyrm | Copper Dragon, Great Wyrm |
| `Dragon_Gold_Wyrmling` | Dragon Gold Wyrmling | Gold Dragon, Wyrmling |
| `Dragon_Gold_VeryYoung` | Dragon Gold Very Young | Gold Dragon, Very Young |
| `Dragon_Gold_Young` | Dragon Gold Young | Gold Dragon, Young |
| `Dragon_Gold_Juvenile` | Dragon Gold Juvenile | Gold Dragon, Juvenile |
| `Dragon_Gold_YoungAdult` | Dragon Gold Young Adult | Gold Dragon, Young Adult |
| `Dragon_Gold_Adult` | Dragon Gold Adult | Gold Dragon, Adult |
| `Dragon_Gold_MatureAdult` | Dragon Gold Mature Adult | Gold Dragon, Mature Adult |
| `Dragon_Gold_Old` | Dragon Gold Old | Gold Dragon, Old |
| `Dragon_Gold_VeryOld` | Dragon Gold Very Old | Gold Dragon, Very Old |
| `Dragon_Gold_Ancient` | Dragon Gold Ancient | Gold Dragon, Ancient |
| `Dragon_Gold_Wyrm` | Dragon Gold Wyrm | Gold Dragon, Wyrm |
| `Dragon_Gold_GreatWyrm` | Dragon Gold Great Wyrm | Gold Dragon, Great Wyrm |
| `Dragon_Green_Wyrmling` | Dragon Green Wyrmling | Green Dragon, Wyrmling |
| `Dragon_Green_VeryYoung` | Dragon Green Very Young | Green Dragon, Very Young |
| `Dragon_Green_Young` | Dragon Green Young | Green Dragon, Young |
| `Dragon_Green_Juvenile` | Dragon Green Juvenile | Green Dragon, Juvenile |
| `Dragon_Green_YoungAdult` | Dragon Green Young Adult | Green Dragon, Young Adult |
| `Dragon_Green_Adult` | Dragon Green Adult | Green Dragon, Adult |
| `Dragon_Green_MatureAdult` | Dragon Green Mature Adult | Green Dragon, Mature Adult |
| `Dragon_Green_Old` | Dragon Green Old | Green Dragon, Old |
| `Dragon_Green_VeryOld` | Dragon Green Very Old | Green Dragon, Very Old |
| `Dragon_Green_Ancient` | Dragon Green Ancient | Green Dragon, Ancient |
| `Dragon_Green_Wyrm` | Dragon Green Wyrm | Green Dragon, Wyrm |
| `Dragon_Green_GreatWyrm` | Dragon Green Great Wyrm | Green Dragon, Great Wyrm |
| `Dragon_Red_Wyrmling` | Dragon Red Wyrmling | Red Dragon, Wyrmling |
| `Dragon_Red_VeryYoung` | Dragon Red Very Young | Red Dragon, Very Young |
| `Dragon_Red_Young` | Dragon Red Young | Red Dragon, Young |
| `Dragon_Red_Juvenile` | Dragon Red Juvenile | Red Dragon, Juvenile |
| `Dragon_Red_YoungAdult` | Dragon Red Young Adult | Red Dragon, Young Adult |
| `Dragon_Red_Adult` | Dragon Red Adult | Red Dragon, Adult |
| `Dragon_Red_MatureAdult` | Dragon Red Mature Adult | Red Dragon, Mature Adult |
| `Dragon_Red_Old` | Dragon Red Old | Red Dragon, Old |
| `Dragon_Red_VeryOld` | Dragon Red Very Old | Red Dragon, Very Old |
| `Dragon_Red_Ancient` | Dragon Red Ancient | Red Dragon, Ancient |
| `Dragon_Red_Wyrm` | Dragon Red Wyrm | Red Dragon, Wyrm |
| `Dragon_Red_GreatWyrm` | Dragon Red Great Wyrm | Red Dragon, Great Wyrm |
| `Dragon_Silver_Wyrmling` | Dragon Silver Wyrmling | Silver Dragon, Wyrmling |
| `Dragon_Silver_VeryYoung` | Dragon Silver Very Young | Silver Dragon, Very Young |
| `Dragon_Silver_Young` | Dragon Silver Young | Silver Dragon, Young |
| `Dragon_Silver_Juvenile` | Dragon Silver Juvenile | Silver Dragon, Juvenile |
| `Dragon_Silver_YoungAdult` | Dragon Silver Young Adult | Silver Dragon, Young Adult |
| `Dragon_Silver_Adult` | Dragon Silver Adult | Silver Dragon, Adult |
| `Dragon_Silver_MatureAdult` | Dragon Silver Mature Adult | Silver Dragon, Mature Adult |
| `Dragon_Silver_Old` | Dragon Silver Old | Silver Dragon, Old |
| `Dragon_Silver_VeryOld` | Dragon Silver Very Old | Silver Dragon, Very Old |
| `Dragon_Silver_Ancient` | Dragon Silver Ancient | Silver Dragon, Ancient |
| `Dragon_Silver_Wyrm` | Dragon Silver Wyrm | Silver Dragon, Wyrm |
| `Dragon_Silver_GreatWyrm` | Dragon Silver Great Wyrm | Silver Dragon, Great Wyrm |
| `Dragon_White_Wyrmling` | Dragon White Wyrmling | White Dragon, Wyrmling |
| `Dragon_White_VeryYoung` | Dragon White Very Young | White Dragon, Very Young |
| `Dragon_White_Young` | Dragon White Young | White Dragon, Young |
| `Dragon_White_Juvenile` | Dragon White Juvenile | White Dragon, Juvenile |
| `Dragon_White_YoungAdult` | Dragon White Young Adult | White Dragon, Young Adult |
| `Dragon_White_Adult` | Dragon White Adult | White Dragon, Adult |
| `Dragon_White_MatureAdult` | Dragon White Mature Adult | White Dragon, Mature Adult |
| `Dragon_White_Old` | Dragon White Old | White Dragon, Old |
| `Dragon_White_VeryOld` | Dragon White Very Old | White Dragon, Very Old |
| `Dragon_White_Ancient` | Dragon White Ancient | White Dragon, Ancient |
| `Dragon_White_Wyrm` | Dragon White Wyrm | White Dragon, Wyrm |
| `Dragon_White_GreatWyrm` | Dragon White Great Wyrm | White Dragon, Great Wyrm |
| `Eagle_Giant` | Eagle Giant | Giant Eagle |
| `Elemental_Air_Elder` | Elemental Air Elder | Air Elemental, Elder |
| `Elemental_Air_Greater` | Elemental Air Greater | Air Elemental, Greater |
| `Elemental_Air_Huge` | Elemental Air Huge | Air Elemental, Huge |
| `Elemental_Air_Large` | Elemental Air Large | Air Elemental, Large |
| `Elemental_Air_Medium` | Elemental Air Medium | Air Elemental, Medium |
| `Elemental_Air_Small` | Elemental Air Small | Air Elemental, Small |
| `Elemental_Earth_Elder` | Elemental Earth Elder | Earth Elemental, Elder |
| `Elemental_Earth_Greater` | Elemental Earth Greater | Earth Elemental, Greater |
| `Elemental_Earth_Huge` | Elemental Earth Huge | Earth Elemental, Huge |
| `Elemental_Earth_Large` | Elemental Earth Large | Earth Elemental, Large |
| `Elemental_Earth_Medium` | Elemental Earth Medium | Earth Elemental, Medium |
| `Elemental_Earth_Small` | Elemental Earth Small | Earth Elemental, Small |
| `Elemental_Fire_Elder` | Elemental Fire Elder | Fire Elemental, Elder |
| `Elemental_Fire_Greater` | Elemental Fire Greater | Fire Elemental, Greater |
| `Elemental_Fire_Huge` | Elemental Fire Huge | Fire Elemental, Huge |
| `Elemental_Fire_Large` | Elemental Fire Large | Fire Elemental, Large |
| `Elemental_Fire_Medium` | Elemental Fire Medium | Fire Elemental, Medium |
| `Elemental_Fire_Small` | Elemental Fire Small | Fire Elemental, Small |
| `Elemental_Water_Elder` | Elemental Water Elder | Water Elemental, Elder |
| `Elemental_Water_Greater` | Elemental Water Greater | Water Elemental, Greater |
| `Elemental_Water_Huge` | Elemental Water Huge | Water Elemental, Huge |
| `Elemental_Water_Large` | Elemental Water Large | Water Elemental, Large |
| `Elemental_Water_Medium` | Elemental Water Medium | Water Elemental, Medium |
| `Elemental_Water_Small` | Elemental Water Small | Water Elemental, Small |
| `FireBeetle_Giant` | Fire Beetle Giant | Giant Fire Beetle |
| `Gargoyle_Kapoacinth` | Gargoyle Kapoacinth | Kapoacinth |
| `Ghoul_Ghast` | Ghoul Ghast | Ghast |
| `Ghoul_Lacedon` | Ghoul Lacedon | Lacedon |
| `Giant_Cloud` | Giant Cloud | Cloud Giant |
| `Giant_Fire` | Giant Fire | Fire Giant |
| `Giant_Frost` | Giant Frost | Frost Giant |
| `Giant_Hill` | Giant Hill | Hill Giant |
| `Giant_Stone` | Giant Stone | Stone Giant |
| `Giant_Stone_Elder` | Giant Stone Elder | Stone Giant Elder |
| `Giant_Storm` | Giant Storm | Storm Giant |
| `Golem_Clay` | Golem Clay | Clay Golem |
| `Golem_Flesh` | Golem Flesh | Flesh Golem |
| `Golem_Iron` | Golem Iron | Iron Golem |
| `Golem_Stone` | Golem Stone | Stone Golem |
| `Golem_Stone_Greater` | Golem Stone Greater | Greater Stone Golem |
| `Hellcat_Bezekira` | Hellcat Bezekira | Hellcat (Bezekira) |
| `HornedDevil_Cornugon` | Horned Devil Cornugon | Horned Devil (Cornugon) |
| `Horse_Heavy` | Horse Heavy | Heavy Horse |
| `Horse_Heavy_War` | Horse Heavy War | Heavy Warhorse |
| `Horse_Light` | Horse Light | Light Horse |
| `Horse_Light_War` | Horse Light War | Light Warhorse |
| `Hydra_5Heads` | Hydra 5 Heads | Five-Headed Hydra |
| `Hydra_6Heads` | Hydra 6 Heads | Six-Headed Hydra |
| `Hydra_7Heads` | Hydra 7 Heads | Seven-Headed Hydra |
| `Hydra_8Heads` | Hydra 8 Heads | Eight-Headed Hydra |
| `Hydra_9Heads` | Hydra 9 Heads | Nine-Headed Hydra |
| `Hydra_10Heads` | Hydra 10 Heads | Ten-Headed Hydra |
| `Hydra_11Heads` | Hydra 11 Heads | Eleven-Headed Hydra |
| `Hydra_12Heads` | Hydra 12 Heads | Twelve-Headed Hydra |
| `IceDevil_Gelugon` | Ice Devil Gelugon | Ice Devil (Gelugon) |
| `KuoToa` | Kuo Toa | Kuo-toa |
| `Lion_Dire` | Lion Dire | Dire Lion |
| `Lizard_Monitor` | Lizard Monitor | Monitor Lizard |
| `Mephit_Air` | Mephit Air | Air Mephit |
| `Mephit_Dust` | Mephit Dust | Dust Mephit |
| `Mephit_Earth` | Mephit Earth | Earth Mephit |
| `Mephit_Fire` | Mephit Fire | Fire Mephit |
| `Mephit_Ice` | Mephit Ice | Ice Mephit |
| `Mephit_Magma` | Mephit Magma | Magma Mephit |
| `Mephit_Ooze` | Mephit Ooze | Ooze Mephit |
| `Mephit_Salt` | Mephit Salt | Salt Mephit |
| `Mephit_Steam` | Mephit Steam | Steam Mephit |
| `Mephit_Water` | Mephit Water | Water Mephit |
| `MindFlayer` | Mind Flayer | Mind Flayer (Illithid) |
| `Naga_Dark` | Naga Dark | Dark Naga |
| `Naga_Guardian` | Naga Guardian | Guardian Naga |
| `Naga_Spirit` | Naga Spirit | Spirit Naga |
| `Naga_Water` | Naga Water | Water Naga |
| `Nightmare_Cauchemar` | Nightmare Cauchemar | Nightmare, Cauchemar |
| `Octopus_Giant` | Octopus Giant | Giant Octopus |
| `Ogre_Merrow` | Ogre Merrow | Merrow |
| `Owl_Giant` | Owl Giant | Giant Owl |
| `Pony_War` | Pony War | Warpony |
| `PrayingMantis_Giant` | Praying Mantis Giant | Giant Praying Mantis |
| `Pyrohydra_5Heads` | Pyrohydra 5 Heads | Five-Headed Pyrohydra |
| `Pyrohydra_6Heads` | Pyrohydra 6 Heads | Six-Headed Pyrohydra |
| `Pyrohydra_7Heads` | Pyrohydra 7 Heads | Seven-Headed Pyrohydra |
| `Pyrohydra_8Heads` | Pyrohydra 8 Heads | Eight-Headed Pyrohydra |
| `Pyrohydra_9Heads` | Pyrohydra 9 Heads | Nine-Headed Pyrohydra |
| `Pyrohydra_10Heads` | Pyrohydra 10 Heads | Ten-Headed Pyrohydra |
| `Pyrohydra_11Heads` | Pyrohydra 11 Heads | Eleven-Headed Pyrohydra |
| `Pyrohydra_12Heads` | Pyrohydra 12 Heads | Twelve-Headed Pyrohydra |
| `Rat_Dire` | Rat Dire | Dire Rat |
| `Satyr_WithPipes` | Satyr With Pipes | Satyr with pipes |
| `Salamander_Average` | Salamander Average | Average Salamander |
| `Salamander_Flamebrother` | Salamander Flamebrother | Flamebrother Salamander |
| `Salamander_Noble` | Salamander Noble | Noble Salamander |
| `Scorpion_Monstrous_Colossal` | Scorpion Monstrous Colossal | Monstrous Scorpion, Colossal |
| `Scorpion_Monstrous_Gargantuan` | Scorpion Monstrous Gargantuan | Monstrous Scorpion, Gargantuan |
| `Scorpion_Monstrous_Huge` | Scorpion Monstrous Huge | Monstrous Scorpion, Huge |
| `Scorpion_Monstrous_Large` | Scorpion Monstrous Large | Monstrous Scorpion, Large |
| `Scorpion_Monstrous_Medium` | Scorpion Monstrous Medium | Monstrous Scorpion, Medium |
| `Scorpion_Monstrous_Small` | Scorpion Monstrous Small | Monstrous Scorpion, Small |
| `Scorpion_Monstrous_Tiny` | Scorpion Monstrous Tiny | Monstrous Scorpion, Tiny |
| `Shadow_Greater` | Shadow Greater | Greater Shadow |
| `Shark_Dire` | Shark Dire | Dire Shark |
| `Shark_Medium` | Shark Medium | Shark, Medium |
| `Shark_Large` | Shark Large | Shark, Large |
| `Shark_Huge` | Shark Huge | Shark, Huge |
| `Slaad_Blue` | Slaad Blue | Blue Slaad |
| `Slaad_Death` | Slaad Death | Death Slaad |
| `Slaad_Gray` | Slaad Gray | Gray Slaad |
| `Slaad_Green` | Slaad Green | Green Slaad |
| `Slaad_Red` | Slaad Red | Red Slaad |
| `Snake_Constrictor` | Snake Constrictor | Constrictor Snake |
| `Snake_Constrictor_Giant` | Snake Constrictor Giant | Giant Constrictor Snake |
| `Snake_Viper_Huge` | Snake Viper Huge | Viper Snake, Huge |
| `Snake_Viper_Large` | Snake Viper Large | Viper Snake, Large |
| `Snake_Viper_Medium` | Snake Viper Medium | Viper Snake, Medium |
| `Snake_Viper_Small` | Snake Viper Small | Viper Snake, Small |
| `Snake_Viper_Tiny` | Snake Viper Tiny | Viper Snake, Tiny |
| `Squid_Giant` | Squid Giant | Giant Squid |
| `StagBeetle_Giant` | Stag Beetle Giant | Giant Stag Beetle |
| `Tiger_Dire` | Tiger Dire | Dire Tiger |
| `Tojanida_Adult` | Tojanida Adult | Adult Tojanida |
| `Tojanida_Elder` | Tojanida Elder | Elder Tojanida |
| `Tojanida_Juvenile` | Tojanida Juvenile | Juvenile Tojanida |
| `Troll_Scrag` | Troll Scrag | Scrag |
| `UmberHulk_TrulyHorrid` | Umber Hulk Truly Horrid | Truly Horrid Umber Hulk |
| `Wasp_Giant` | Wasp Giant | Giant Wasp |
| `Weasel_Dire` | Weasel Dire | Dire Weasel |
| `Whale_Baleen` | Whale Baleen | Baleen Whale |
| `Whale_Cachalot` | Whale Cachalot | Cachalot Whale |
| `Whale_Orca` | Whale Orca | Orca Whale |
| `WillOWisp` | Will O Wisp | Will-O'-Wisp |
| `Wolverine_Dire` | Wolverine Dire | Dire Wolverine |
| `Wolf_Dire` | Wolf Dire | Dire Wolf |
| `Wraith_Dread` | Wraith Dread | Dread Wraith |
| `Xorn_Average` | Xorn Average | Average Xorn |
| `Xorn_Elder` | Xorn Elder | Elder Xorn |
| `Xorn_Minor` | Xorn Minor | Minor Xorn |
| `YuanTi_Abomination` | Yuan Ti Abomination | Yuan-ti Abomination |
| `YuanTi_Pureblood` | Yuan Ti Pureblood | Yuan-ti Pureblood |

## Drop "Character "

Rule: `Character Adventurer Level 3` → `Adventurer Level 3`. Roles affected:

Adventurer, Animal Trainer, Contract Killer, Doctor, Famous Entertainer, Famous Priest, Hunter, Merchant, Minstrel, Missionary, Retired Adventurer, Scholar, Sellsword, Star Student, Street Performer, Student, Teacher, War Hero

## Class variants

Rule: `<Class> <Role> Level N` → `<Role> (<Class>) Level N`.

| Current | Proposed |
|---|---|
| Adept Doctor Level N | Doctor (Adept) Level N |
| Adept Fortuneteller Level N | Fortuneteller (Adept) Level N |
| Adept Missionary Level N | Missionary (Adept) Level N |
| Adept Street Performer Level N | Street Performer (Adept) Level N |
| Aristocrat Business Person Level N | Business Person (Aristocrat) Level N |
| Aristocrat Gentry Level N | Gentry (Aristocrat) Level N |
| Aristocrat Politician Level N | Politician (Aristocrat) Level N |
| Bard Leader Level N | Leader (Bard) Level N |
| Cleric Leader Level N | Leader (Cleric) Level N |
| Commoner Beggar Level N | Beggar (Commoner) Level N |
| Commoner Construction Worker Level N | Construction Worker (Commoner) Level N |
| Commoner Farmer Level N | Farmer (Commoner) Level N |
| Commoner Herder Level N | Herder (Commoner) Level N |
| Commoner Pilgrim Level N | Pilgrim (Commoner) Level N |
| Commoner Protestor Level N | Protestor (Commoner) Level N |
| Commoner Servant Level N | Servant (Commoner) Level N |
| Expert Adviser Level N | Adviser (Expert) Level N |
| Expert Architect Level N | Architect (Expert) Level N |
| Expert Artisan Level N | Artisan (Expert) Level N |
| Fighter Leader Level N | Leader (Fighter) Level N |
| Fighter Captain Level N | Captain (Fighter) Level N |
| NPC Traveler Level N | Traveler (NPC) Level N |
| Paladin Crusader Level N | Crusader (Paladin) Level N |
| Rogue Pickpocket Level N | Pickpocket (Rogue) Level N |
| Warrior Bandit Level N | Bandit (Warrior) Level N |
| Warrior Lieutenant Level N | Lieutenant (Warrior) Level N |
| Warrior Guard Level N | Guard (Warrior) Level N |
| Warrior Leader Level N | Leader (Warrior) Level N |
| Wizard Famous Researcher Level N | Famous Researcher (Wizard) Level N |

## Templated

| Constant | Current | Proposed |
|---|---|---|
| `Badger_Celestial` | Badger Celestial | Celestial Badger |
| `Basilisk_AbyssalGreater` | Basilisk Abyssal Greater | Greater Abyssal Basilisk |
| `Centipede_Monstrous_Fiendish_Colossal` | Centipede Monstrous Fiendish Colossal | Fiendish Monstrous Centipede, Colossal |
| `Centipede_Monstrous_Fiendish_Gargantuan` | Centipede Monstrous Fiendish Gargantuan | Fiendish Monstrous Centipede, Gargantuan |
| `Centipede_Monstrous_Fiendish_Huge` | Centipede Monstrous Fiendish Huge | Fiendish Monstrous Centipede, Huge |
| `Centipede_Monstrous_Fiendish_Large` | Centipede Monstrous Fiendish Large | Fiendish Monstrous Centipede, Large |
| `Centipede_Monstrous_Fiendish_Medium` | Centipede Monstrous Fiendish Medium | Fiendish Monstrous Centipede, Medium |
| `Dog_Celestial` | Dog Celestial | Celestial Dog |
| `FireBeetle_Giant_Celestial` | Fire Beetle Giant Celestial | Celestial Giant Fire Beetle |
| `Monkey_Celestial` | Monkey Celestial | Celestial Monkey |
| `Owl_Celestial` | Owl Celestial | Celestial Owl |
| `Porpoise_Celestial` | Porpoise Celestial | Celestial Porpoise |
| `Rat_Dire_Fiendish` | Rat Dire Fiendish | Fiendish Dire Rat |
| `Raven_Fiendish` | Raven Fiendish | Fiendish Raven |

## Reordered on a CreatureGen base

The base creature takes CreatureGen's name; ranks, roles and levels follow it.

| Constant | Current | Proposed |
|---|---|---|
| `Centaur_Leader_2ndTo5th` | Centaur Leader 2nd To 5th | Centaur Leader (2nd to 5th level) |
| `Centaur_Leader_5thTo9th` | Centaur Leader 5th To 9th | Centaur Leader (5th to 9th level) |
| `Derro_Sorcerer_3rd` | Derro Sorcerer 3rd | Derro Sorcerer (3rd level) |
| `Derro_Sorcerer_5thTo8th` | Derro Sorcerer 5th To 8th | Derro Sorcerer (5th to 8th level) |
| `Dwarf_Deep_Captain` | Dwarf Deep Captain | Deep Dwarf Captain |
| `Dwarf_Deep_Leader` | Dwarf Deep Leader | Deep Dwarf Leader |
| `Dwarf_Deep_Lieutenant` | Dwarf Deep Lieutenant | Deep Dwarf Lieutenant |
| `Dwarf_Deep_Noncombatant` | Dwarf Deep Noncombatant | Deep Dwarf Noncombatant |
| `Dwarf_Deep_Sergeant` | Dwarf Deep Sergeant | Deep Dwarf Sergeant |
| `Dwarf_Deep_Warrior` | Dwarf Deep Warrior | Deep Dwarf Warrior |
| `Dwarf_Hill_Captain` | Dwarf Hill Captain | Hill Dwarf Captain |
| `Dwarf_Hill_Leader` | Dwarf Hill Leader | Hill Dwarf Leader |
| `Dwarf_Hill_Lieutenant` | Dwarf Hill Lieutenant | Hill Dwarf Lieutenant |
| `Dwarf_Hill_Noncombatant` | Dwarf Hill Noncombatant | Hill Dwarf Noncombatant |
| `Dwarf_Hill_Sergeant` | Dwarf Hill Sergeant | Hill Dwarf Sergeant |
| `Dwarf_Hill_Warrior` | Dwarf Hill Warrior | Hill Dwarf Warrior |
| `Dwarf_Mountain_Captain` | Dwarf Mountain Captain | Mountain Dwarf Captain |
| `Dwarf_Mountain_Leader` | Dwarf Mountain Leader | Mountain Dwarf Leader |
| `Dwarf_Mountain_Lieutenant` | Dwarf Mountain Lieutenant | Mountain Dwarf Lieutenant |
| `Dwarf_Mountain_Noncombatant` | Dwarf Mountain Noncombatant | Mountain Dwarf Noncombatant |
| `Dwarf_Mountain_Sergeant` | Dwarf Mountain Sergeant | Mountain Dwarf Sergeant |
| `Dwarf_Mountain_Warrior` | Dwarf Mountain Warrior | Mountain Dwarf Warrior |
| `Elf_Aquatic_Captain` | Elf Aquatic Captain | Aquatic Elf Captain |
| `Elf_Aquatic_Leader` | Elf Aquatic Leader | Aquatic Elf Leader |
| `Elf_Aquatic_Lieutenant` | Elf Aquatic Lieutenant | Aquatic Elf Lieutenant |
| `Elf_Aquatic_Noncombatant` | Elf Aquatic Noncombatant | Aquatic Elf Noncombatant |
| `Elf_Aquatic_Sergeant` | Elf Aquatic Sergeant | Aquatic Elf Sergeant |
| `Elf_Aquatic_Warrior` | Elf Aquatic Warrior | Aquatic Elf Warrior |
| `Elf_Gray_Captain` | Elf Gray Captain | Gray Elf Captain |
| `Elf_Gray_Leader` | Elf Gray Leader | Gray Elf Leader |
| `Elf_Gray_Lieutenant` | Elf Gray Lieutenant | Gray Elf Lieutenant |
| `Elf_Gray_Noncombatant` | Elf Gray Noncombatant | Gray Elf Noncombatant |
| `Elf_Gray_Sergeant` | Elf Gray Sergeant | Gray Elf Sergeant |
| `Elf_Gray_Warrior` | Elf Gray Warrior | Gray Elf Warrior |
| `Elf_Half_Captain` | Elf Half Captain | Half-Elf Captain |
| `Elf_Half_Leader` | Elf Half Leader | Half-Elf Leader |
| `Elf_Half_Lieutenant` | Elf Half Lieutenant | Half-Elf Lieutenant |
| `Elf_Half_Noncombatant` | Elf Half Noncombatant | Half-Elf Noncombatant |
| `Elf_Half_Sergeant` | Elf Half Sergeant | Half-Elf Sergeant |
| `Elf_Half_Warrior` | Elf Half Warrior | Half-Elf Warrior |
| `Elf_High_Captain` | Elf High Captain | High Elf Captain |
| `Elf_High_Leader` | Elf High Leader | High Elf Leader |
| `Elf_High_Lieutenant` | Elf High Lieutenant | High Elf Lieutenant |
| `Elf_High_Noncombatant` | Elf High Noncombatant | High Elf Noncombatant |
| `Elf_High_Sergeant` | Elf High Sergeant | High Elf Sergeant |
| `Elf_High_Warrior` | Elf High Warrior | High Elf Warrior |
| `Elf_Wild_Captain` | Elf Wild Captain | Wild Elf Captain |
| `Elf_Wild_Leader` | Elf Wild Leader | Wild Elf Leader |
| `Elf_Wild_Lieutenant` | Elf Wild Lieutenant | Wild Elf Lieutenant |
| `Elf_Wild_Noncombatant` | Elf Wild Noncombatant | Wild Elf Noncombatant |
| `Elf_Wild_Sergeant` | Elf Wild Sergeant | Wild Elf Sergeant |
| `Elf_Wild_Warrior` | Elf Wild Warrior | Wild Elf Warrior |
| `Elf_Wood_Captain` | Elf Wood Captain | Wood Elf Captain |
| `Elf_Wood_Leader` | Elf Wood Leader | Wood Elf Leader |
| `Elf_Wood_Lieutenant` | Elf Wood Lieutenant | Wood Elf Lieutenant |
| `Elf_Wood_Noncombatant` | Elf Wood Noncombatant | Wood Elf Noncombatant |
| `Elf_Wood_Sergeant` | Elf Wood Sergeant | Wood Elf Sergeant |
| `Elf_Wood_Warrior` | Elf Wood Warrior | Wood Elf Warrior |
| `Giant_Cloud_Noncombatant` | Giant Cloud Noncombatant | Cloud Giant Noncombatant |
| `Giant_Cloud_Leader` | Giant Cloud Leader | Cloud Giant Leader |
| `Giant_Fire_Adept_1stTo2nd` | Giant Fire Adept 1st To 2nd | Fire Giant Adept (1st to 2nd level) |
| `Giant_Fire_Adept_3rdTo5th` | Giant Fire Adept 3rd To 5th | Fire Giant Adept (3rd to 5th level) |
| `Giant_Fire_Adept_6thTo7th` | Giant Fire Adept 6th To 7th | Fire Giant Adept (6th to 7th level) |
| `Giant_Fire_Cleric_1stTo2nd` | Giant Fire Cleric 1st To 2nd | Fire Giant Cleric (1st to 2nd level) |
| `Giant_Fire_Leader_6thTo7th` | Giant Fire Leader 6th To 7th | Fire Giant Leader (6th to 7th level) |
| `Giant_Fire_Noncombatant` | Giant Fire Noncombatant | Fire Giant Noncombatant |
| `Giant_Fire_Sorcerer_3rdTo5th` | Giant Fire Sorcerer 3rd To 5th | Fire Giant Sorcerer (3rd to 5th level) |
| `Giant_Frost_Adept_1stTo2nd` | Giant Frost Adept 1st To 2nd | Frost Giant Adept (1st to 2nd level) |
| `Giant_Frost_Adept_3rdTo5th` | Giant Frost Adept 3rd To 5th | Frost Giant Adept (3rd to 5th level) |
| `Giant_Frost_Adept_6thTo7th` | Giant Frost Adept 6th To 7th | Frost Giant Adept (6th to 7th level) |
| `Giant_Frost_Cleric_1stTo2nd` | Giant Frost Cleric 1st To 2nd | Frost Giant Cleric (1st to 2nd level) |
| `Giant_Frost_Leader_6thTo7th` | Giant Frost Leader 6th To 7th | Frost Giant Leader (6th to 7th level) |
| `Giant_Frost_Noncombatant` | Giant Frost Noncombatant | Frost Giant Noncombatant |
| `Giant_Frost_Sorcerer_3rdTo5th` | Giant Frost Sorcerer 3rd To 5th | Frost Giant Sorcerer (3rd to 5th level) |
| `Giant_Frost_Jarl` | Giant Frost Jarl | Frost Giant Jarl |
| `Giant_Hill_Noncombatant` | Giant Hill Noncombatant | Hill Giant Noncombatant |
| `Giant_Stone_Noncombatant` | Giant Stone Noncombatant | Stone Giant Noncombatant |
| `Giant_Storm_Leader` | Giant Storm Leader | Storm Giant Leader |
| `Giant_Storm_Noncombatant` | Giant Storm Noncombatant | Storm Giant Noncombatant |
| `Gnoll_Leader_4thTo6th` | Gnoll Leader 4th To 6th | Gnoll Leader (4th to 6th level) |
| `Gnoll_Leader_6thTo8th` | Gnoll Leader 6th To 8th | Gnoll Leader (6th to 8th level) |
| `Gnome_Forest_Captain` | Gnome Forest Captain | Forest Gnome Captain |
| `Gnome_Forest_Leader` | Gnome Forest Leader | Forest Gnome Leader |
| `Gnome_Forest_Lieutenant_3rd` | Gnome Forest Lieutenant 3rd | Forest Gnome Lieutenant (3rd level) |
| `Gnome_Forest_Lieutenant_5th` | Gnome Forest Lieutenant 5th | Forest Gnome Lieutenant (5th level) |
| `Gnome_Forest_Sergeant` | Gnome Forest Sergeant | Forest Gnome Sergeant |
| `Gnome_Forest_Warrior` | Gnome Forest Warrior | Forest Gnome Warrior |
| `Gnome_Rock_Captain` | Gnome Rock Captain | Rock Gnome Captain |
| `Gnome_Rock_Leader` | Gnome Rock Leader | Rock Gnome Leader |
| `Gnome_Rock_Lieutenant_3rd` | Gnome Rock Lieutenant 3rd | Rock Gnome Lieutenant (3rd level) |
| `Gnome_Rock_Lieutenant_5th` | Gnome Rock Lieutenant 5th | Rock Gnome Lieutenant (5th level) |
| `Gnome_Rock_Sergeant` | Gnome Rock Sergeant | Rock Gnome Sergeant |
| `Gnome_Rock_Warrior` | Gnome Rock Warrior | Rock Gnome Warrior |
| `Goblin_Leader_4thTo6th` | Goblin Leader 4th To 6th | Goblin Leader (4th to 6th level) |
| `Goblin_Leader_6thTo8th` | Goblin Leader 6th To 8th | Goblin Leader (6th to 8th level) |
| `Halfling_Deep_Captain` | Halfling Deep Captain | Deep Halfling Captain |
| `Halfling_Deep_Leader` | Halfling Deep Leader | Deep Halfling Leader |
| `Halfling_Deep_Lieutenant` | Halfling Deep Lieutenant | Deep Halfling Lieutenant |
| `Halfling_Deep_Noncombatant` | Halfling Deep Noncombatant | Deep Halfling Noncombatant |
| `Halfling_Deep_Sergeant` | Halfling Deep Sergeant | Deep Halfling Sergeant |
| `Halfling_Deep_Warrior` | Halfling Deep Warrior | Deep Halfling Warrior |
| `Halfling_Lightfoot_Captain` | Halfling Lightfoot Captain | Lightfoot Halfling Captain |
| `Halfling_Lightfoot_Leader` | Halfling Lightfoot Leader | Lightfoot Halfling Leader |
| `Halfling_Lightfoot_Lieutenant` | Halfling Lightfoot Lieutenant | Lightfoot Halfling Lieutenant |
| `Halfling_Lightfoot_Noncombatant` | Halfling Lightfoot Noncombatant | Lightfoot Halfling Noncombatant |
| `Halfling_Lightfoot_Sergeant` | Halfling Lightfoot Sergeant | Lightfoot Halfling Sergeant |
| `Halfling_Lightfoot_Warrior` | Halfling Lightfoot Warrior | Lightfoot Halfling Warrior |
| `Halfling_Tallfellow_Captain` | Halfling Tallfellow Captain | Tallfellow Halfling Captain |
| `Halfling_Tallfellow_Leader` | Halfling Tallfellow Leader | Tallfellow Halfling Leader |
| `Halfling_Tallfellow_Lieutenant` | Halfling Tallfellow Lieutenant | Tallfellow Halfling Lieutenant |
| `Halfling_Tallfellow_Noncombatant` | Halfling Tallfellow Noncombatant | Tallfellow Halfling Noncombatant |
| `Halfling_Tallfellow_Sergeant` | Halfling Tallfellow Sergeant | Tallfellow Halfling Sergeant |
| `Halfling_Tallfellow_Warrior` | Halfling Tallfellow Warrior | Tallfellow Halfling Warrior |
| `Hobgoblin_Leader_4thTo6th` | Hobgoblin Leader 4th To 6th | Hobgoblin Leader (4th to 6th level) |
| `Hobgoblin_Leader_6thTo8th` | Hobgoblin Leader 6th To 8th | Hobgoblin Leader (6th to 8th level) |
| `Kobold_Leader_4thTo6th` | Kobold Leader 4th To 6th | Kobold Leader (4th to 6th level) |
| `Kobold_Leader_6thTo8th` | Kobold Leader 6th To 8th | Kobold Leader (6th to 8th level) |
| `KuoToa_Noncombatant` | Kuo Toa Noncombatant | Kuo-toa Noncombatant |
| `KuoToa_Whip_3rd` | Kuo Toa Whip 3rd | Kuo-toa Whip (3rd level) |
| `KuoToa_Monitor` | Kuo Toa Monitor | Kuo-toa Monitor |
| `KuoToa_Whip_10th` | Kuo Toa Whip 10th | Kuo-toa Whip (10th level) |
| `KuoToa_Fighter_8th` | Kuo Toa Fighter 8th | Kuo-toa Fighter (8th level) |
| `KuoToa_Fighter_10th` | Kuo Toa Fighter 10th | Kuo-toa Fighter (10th level) |
| `Lizardfolk_Leader_3rdTo6th` | Lizardfolk Leader 3rd To 6th | Lizardfolk Leader (3rd to 6th level) |
| `Lizardfolk_Leader_4thTo10th` | Lizardfolk Leader 4th To 10th | Lizardfolk Leader (4th to 10th level) |
| `Merfolk_Lieutenant_3rd` | Merfolk Lieutenant 3rd | Merfolk Lieutenant (3rd level) |
| `Merfolk_Lieutenant_5th` | Merfolk Lieutenant 5th | Merfolk Lieutenant (5th level) |
| `MindFlayer_Sorcerer` | Mind Flayer Sorcerer | Mind Flayer (Illithid) Sorcerer |
| `Ogre_Merrow_Barbarian` | Ogre Merrow Barbarian | Merrow Barbarian |
| `Ooze_Gray` | Ooze Gray | Gray Ooze |
| `Ooze_OchreJelly` | Ooze Ochre Jelly | Ochre Jelly |
| `Orc_Half_Captain` | Orc Half Captain | Half-Orc Captain |
| `Orc_Half_Leader` | Orc Half Leader | Half-Orc Leader |
| `Orc_Half_Lieutenant` | Orc Half Lieutenant | Half-Orc Lieutenant |
| `Orc_Half_Noncombatant` | Orc Half Noncombatant | Half-Orc Noncombatant |
| `Orc_Half_Sergeant` | Orc Half Sergeant | Half-Orc Sergeant |
| `Orc_Half_Warrior` | Orc Half Warrior | Half-Orc Warrior |
| `Scorpionfolk_Ranger_3rdTo5th` | Scorpionfolk Ranger 3rd To 5th | Scorpionfolk Ranger (3rd to 5th level) |
| `Scorpionfolk_Ranger_6thTo8th` | Scorpionfolk Ranger 6th To 8th | Scorpionfolk Ranger (6th to 8th level) |
| `Skeleton_Dragon_Red_YoungAdult` | Skeleton Dragon Red Young Adult | Red Dragon, Young Adult Skeleton |
| `Skeleton_Ettin` | Skeleton Ettin | Ettin Skeleton |
| `Skeleton_Giant_Cloud` | Skeleton Giant Cloud | Cloud Giant Skeleton |
| `Skeleton_Human` | Skeleton Human | Human Skeleton |
| `Skeleton_Megaraptor` | Skeleton Megaraptor | Megaraptor Skeleton |
| `Skeleton_Owlbear` | Skeleton Owlbear | Owlbear Skeleton |
| `Skeleton_Troll` | Skeleton Troll | Troll Skeleton |
| `Skeleton_Wolf` | Skeleton Wolf | Wolf Skeleton |
| `Svirfneblin_Lieutenant_3rd` | Svirfneblin Lieutenant 3rd | Svirfneblin Lieutenant (3rd level) |
| `Svirfneblin_Lieutenant_5th` | Svirfneblin Lieutenant 5th | Svirfneblin Lieutenant (5th level) |
| `Troll_Scrag_Hunter` | Troll Scrag Hunter | Scrag Hunter |
| `Zombie_Kobold` | Zombie Kobold | Kobold Zombie |
| `Zombie_Human` | Zombie Human | Human Zombie |
| `Zombie_Troglodyte` | Zombie Troglodyte | Troglodyte Zombie |
| `Zombie_Bugbear` | Zombie Bugbear | Bugbear Zombie |
| `Zombie_Ogre` | Zombie Ogre | Ogre Zombie |
| `Zombie_Minotaur` | Zombie Minotaur | Minotaur Zombie |
| `Zombie_Wyvern` | Zombie Wyvern | Wyvern Zombie |
| `Zombie_GrayRender` | Zombie Gray Render | Gray Render Zombie |

## By hand

| Constant | Current | Proposed | Why |
|---|---|---|---|
| `Pixie_WithIrresistableDance` | Pixie With Irresistable Dance | Pixie with Irresistible Dance | CreatureGen spelling; the current key misspells Irresistible |
| `Sahuagin_Chieftan` | Sahuagin Chieftan | Sahuagin Chieftain | the current key misspells Chieftain |
| `YuanTi_Halfblood` | Yuan Ti Halfblood | Yuan-ti Halfblood | question 6 |

## Unchanged

| Constant | Current |
|---|---|
| `Aasimar_Warrior` | Aasimar Warrior |
| `Aboleth_Mage` | Aboleth Mage |
| `AstralDeva` | Astral Deva |
| `Azer_Captain` | Azer Captain |
| `Azer_Leader` | Azer Leader |
| `Azer_Lieutenant` | Azer Lieutenant |
| `Azer_Noncombatant` | Azer Noncombatant |
| `Azer_Sergeant` | Azer Sergeant |
| `Bugbear_Leader` | Bugbear Leader |
| `Bugbear_Noncombatant` | Bugbear Noncombatant |
| `Bugbear_Sergeant` | Bugbear Sergeant |
| `Camel` | Camel |
| `Centaur_Lieutenant` | Centaur Lieutenant |
| `Centaur_Noncombatant` | Centaur Noncombatant |
| `Centaur_Sergeant` | Centaur Sergeant |
| `Chimera` | Chimera |
| `Derro_Noncombatant` | Derro Noncombatant |
| `Drow_Warrior` | Drow Warrior |
| `Drow_Captain` | Drow Captain |
| `Drow_Leader` | Drow Leader |
| `Drow_Lieutenant` | Drow Lieutenant |
| `Drow_Noncombatant` | Drow Noncombatant |
| `Drow_Sergeant` | Drow Sergeant |
| `Duergar_Warrior` | Duergar Warrior |
| `Duergar_Captain` | Duergar Captain |
| `Duergar_Leader` | Duergar Leader |
| `Duergar_Lieutenant` | Duergar Lieutenant |
| `Duergar_Noncombatant` | Duergar Noncombatant |
| `Duergar_Sergeant` | Duergar Sergeant |
| `Ghost_Level1` | Ghost Level 1 |
| `Ghost_Level2` | Ghost Level 2 |
| `Ghost_Level3` | Ghost Level 3 |
| `Ghost_Level4` | Ghost Level 4 |
| `Ghost_Level5` | Ghost Level 5 |
| `Ghost_Level6` | Ghost Level 6 |
| `Ghost_Level7` | Ghost Level 7 |
| `Ghost_Level8` | Ghost Level 8 |
| `Ghost_Level9` | Ghost Level 9 |
| `Ghost_Level10` | Ghost Level 10 |
| `Ghost_Level11` | Ghost Level 11 |
| `Ghost_Level12` | Ghost Level 12 |
| `Ghost_Level13` | Ghost Level 13 |
| `Ghost_Level14` | Ghost Level 14 |
| `Ghost_Level15` | Ghost Level 15 |
| `Ghost_Level16` | Ghost Level 16 |
| `Ghost_Level17` | Ghost Level 17 |
| `Ghost_Level18` | Ghost Level 18 |
| `Ghost_Level19` | Ghost Level 19 |
| `Ghost_Level20` | Ghost Level 20 |
| `Githyanki_Fighter` | Githyanki Fighter |
| `Githyanki_Sergeant` | Githyanki Sergeant |
| `Githyanki_Captain` | Githyanki Captain |
| `Githyanki_Lieutenant` | Githyanki Lieutenant |
| `Githyanki_SupremeLeader` | Githyanki Supreme Leader |
| `Githzerai_Student` | Githzerai Student |
| `Githzerai_Teacher` | Githzerai Teacher |
| `Githzerai_Mentor` | Githzerai Mentor |
| `Githzerai_Master` | Githzerai Master |
| `Githzerai_Sensei` | Githzerai Sensei |
| `Gnoll_Lieutenant` | Gnoll Lieutenant |
| `Gnoll_Noncombatant` | Gnoll Noncombatant |
| `Gnoll_Sergeant` | Gnoll Sergeant |
| `Goblin_Lieutenant` | Goblin Lieutenant |
| `Goblin_Noncombatant` | Goblin Noncombatant |
| `Goblin_Sergeant` | Goblin Sergeant |
| `Goblin_Warrior` | Goblin Warrior |
| `Grimlock_Leader` | Grimlock Leader |
| `HarpyArcher` | Harpy Archer |
| `Hobgoblin_Lieutenant` | Hobgoblin Lieutenant |
| `Hobgoblin_Noncombatant` | Hobgoblin Noncombatant |
| `Hobgoblin_Sergeant` | Hobgoblin Sergeant |
| `Hobgoblin_Warrior` | Hobgoblin Warrior |
| `HoundArchon_Hero` | Hound Archon Hero |
| `Human_Captain` | Human Captain |
| `Human_Leader` | Human Leader |
| `Human_Lieutenant` | Human Lieutenant |
| `Human_Noncombatant` | Human Noncombatant |
| `Human_Sergeant` | Human Sergeant |
| `Human_Warrior` | Human Warrior |
| `Kobold_Lieutenant` | Kobold Lieutenant |
| `Kobold_Noncombatant` | Kobold Noncombatant |
| `Kobold_Sergeant` | Kobold Sergeant |
| `Kobold_Warrior` | Kobold Warrior |
| `Lammasu_GoldenProtector` | Lammasu Golden Protector |
| `Lich_Level11` | Lich Level 11 |
| `Lich_Level12` | Lich Level 12 |
| `Lich_Level13` | Lich Level 13 |
| `Lich_Level14` | Lich Level 14 |
| `Lich_Level15` | Lich Level 15 |
| `Lich_Level16` | Lich Level 16 |
| `Lich_Level17` | Lich Level 17 |
| `Lich_Level18` | Lich Level 18 |
| `Lich_Level19` | Lich Level 19 |
| `Lich_Level20` | Lich Level 20 |
| `Livestock_Noncombatant` | Livestock Noncombatant |
| `Lizardfolk_Lieutenant` | Lizardfolk Lieutenant |
| `Lizardfolk_Noncombatant` | Lizardfolk Noncombatant |
| `Locathah_Noncombatant` | Locathah Noncombatant |
| `Locathah_Captain` | Locathah Captain |
| `Locathah_Leader` | Locathah Leader |
| `Locathah_Lieutenant` | Locathah Lieutenant |
| `Locathah_Sergeant` | Locathah Sergeant |
| `Locathah_Warrior` | Locathah Warrior |
| `Merfolk_Captain` | Merfolk Captain |
| `Merfolk_Leader` | Merfolk Leader |
| `Merfolk_Sergeant` | Merfolk Sergeant |
| `Merfolk_Warrior` | Merfolk Warrior |
| `MummyLord` | Mummy Lord |
| `NessianWarhound` | Nessian Warhound |
| `NPC_Level1` | NPC Level 1 |
| `NPC_Level2` | NPC Level 2 |
| `NPC_Level3` | NPC Level 3 |
| `NPC_Level4` | NPC Level 4 |
| `NPC_Level5` | NPC Level 5 |
| `NPC_Level6` | NPC Level 6 |
| `NPC_Level7` | NPC Level 7 |
| `NPC_Level8` | NPC Level 8 |
| `NPC_Level9` | NPC Level 9 |
| `NPC_Level10` | NPC Level 10 |
| `NPC_Level11` | NPC Level 11 |
| `NPC_Level12` | NPC Level 12 |
| `NPC_Level13` | NPC Level 13 |
| `NPC_Level14` | NPC Level 14 |
| `NPC_Level15` | NPC Level 15 |
| `NPC_Level16` | NPC Level 16 |
| `NPC_Level17` | NPC Level 17 |
| `NPC_Level18` | NPC Level 18 |
| `NPC_Level19` | NPC Level 19 |
| `NPC_Level20` | NPC Level 20 |
| `Ogre_Barbarian` | Ogre Barbarian |
| `Orc_Captain` | Orc Captain |
| `Orc_Leader` | Orc Leader |
| `Orc_Lieutenant` | Orc Lieutenant |
| `Orc_Noncombatant` | Orc Noncombatant |
| `Orc_Sergeant` | Orc Sergeant |
| `Orc_Warrior` | Orc Warrior |
| `Planetar` | Planetar |
| `Sahuagin_Noncombatant` | Sahuagin Noncombatant |
| `Sahuagin_Lieutenant` | Sahuagin Lieutenant |
| `Sahuagin_Guard` | Sahuagin Guard |
| `Sahuagin_Underpriest` | Sahuagin Underpriest |
| `Sahuagin_Priest` | Sahuagin Priest |
| `Sahuagin_Baron` | Sahuagin Baron |
| `Scorpionfolk_Cleric` | Scorpionfolk Cleric |
| `Skeleton_Chimera` | Skeleton Chimera |
| `Solar` | Solar |
| `Spider_Monstrous_Colossal` | Spider Monstrous Colossal |
| `Spider_Monstrous_Gargantuan` | Spider Monstrous Gargantuan |
| `Spider_Monstrous_Huge` | Spider Monstrous Huge |
| `Spider_Monstrous_Large` | Spider Monstrous Large |
| `Spider_Monstrous_Medium` | Spider Monstrous Medium |
| `Spider_Monstrous_Small` | Spider Monstrous Small |
| `Spider_Monstrous_Tiny` | Spider Monstrous Tiny |
| `Svirfneblin_Captain` | Svirfneblin Captain |
| `Svirfneblin_Leader` | Svirfneblin Leader |
| `Svirfneblin_Sergeant` | Svirfneblin Sergeant |
| `Svirfneblin_Warrior` | Svirfneblin Warrior |
| `Tiefling_Warrior` | Tiefling Warrior |
| `Troglodyte_Noncombatant` | Troglodyte Noncombatant |
| `Troll_Hunter` | Troll Hunter |
| `Unicorn_CelestialCharger` | Unicorn Celestial Charger |
| `Vampire_Level1` | Vampire Level 1 |
| `Vampire_Level2` | Vampire Level 2 |
| `Vampire_Level3` | Vampire Level 3 |
| `Vampire_Level4` | Vampire Level 4 |
| `Vampire_Level5` | Vampire Level 5 |
| `Vampire_Level6` | Vampire Level 6 |
| `Vampire_Level7` | Vampire Level 7 |
| `Vampire_Level8` | Vampire Level 8 |
| `Vampire_Level9` | Vampire Level 9 |
| `Vampire_Level10` | Vampire Level 10 |
| `Vampire_Level11` | Vampire Level 11 |
| `Vampire_Level12` | Vampire Level 12 |
| `Vampire_Level13` | Vampire Level 13 |
| `Vampire_Level14` | Vampire Level 14 |
| `Vampire_Level15` | Vampire Level 15 |
| `Vampire_Level16` | Vampire Level 16 |
| `Vampire_Level17` | Vampire Level 17 |
| `Vampire_Level18` | Vampire Level 18 |
| `Vampire_Level19` | Vampire Level 19 |
| `Vampire_Level20` | Vampire Level 20 |
| `Werebear` | Werebear |
| `Wereboar` | Wereboar |
| `Wereboar_HillGiantDire` | Wereboar Hill Giant Dire |
| `Wererat` | Wererat |
| `Weretiger` | Weretiger |
| `Werewolf` | Werewolf |
| `WerewolfLord` | Werewolf Lord |
