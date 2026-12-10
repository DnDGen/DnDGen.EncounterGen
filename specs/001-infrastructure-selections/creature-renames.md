# Creature key renames

Every CreatureData key is an `EncounterCreatureConstants` value. These renames changed the constants and the CreatureData, EncounterCreatures, CreatureGroups, TreasureGroups, and CharacterData tables. The constant names did not change, and neither did the public `EncounterCreature.Name` and `Description`, which come from each row's Name and Description sections.

## Decisions

1. Match DnDGen.CreatureGen exactly where it has the same constant name (`Green Dragon, Wyrmling`), so a later move to CreatureGen is easier.
2. Levels sit in parentheses: `Adventurer (Level 3)`, `Ghost (Level 5)`, `NPC (Level 1)`. Class variants put the class with the level: `Famous Researcher (Wizard Level 11)`, `Doctor (Adept Level 3)`.
3. Level ranges: `Centaur Leader (2nd to 5th level)`.
4. Templates go in front of the base creature: `Celestial Badger`, `Fiendish Monstrous Centipede, Colossal`, `Golden Protector Lammasu`, `Celestial Charger Unicorn`, `Dire Wereboar Hill Giant`.
5. Undead go after the base creature: `Chimera Skeleton`, `Human Zombie`.
6. One generic `Yuan-ti Halfblood` for now; CreatureGen's four variants can come with CreatureGen.
7. One monstrous spider per size for now: `Monstrous Spider, Large`.

## Counts

| Kind | Keys |
|---|---|
| From CreatureGen | 306 |
| Dropped "Character " | 290 |
| Class variants | 523 |
| Templated | 14 |
| Base from CreatureGen, rank or level after it | 190 |
| Skeletons and zombies | 15 |
| Monstrous spiders | 7 |
| Level in parentheses | 22 |
| By hand | 7 |
| **Renamed** | **1374** |

## Rule-based renames

- Dropped "Character ": `Character Adventurer Level 3` → `Adventurer (Level 3)`
- Class variants: `Wizard Famous Researcher Level 11` → `Famous Researcher (Wizard Level 11)`
- Level in parentheses: `NPC Level 1` → `NPC (Level 1)`, `Svirfneblin Lieutenant 3rd` → `Svirfneblin Lieutenant (3rd level)`

## From CreatureGen

| Before | After |
|---|---|
| Animated Object Colossal | Animated Object, Colossal |
| Animated Object Gargantuan | Animated Object, Gargantuan |
| Animated Object Huge | Animated Object, Huge |
| Animated Object Large | Animated Object, Large |
| Animated Object Medium | Animated Object, Medium |
| Animated Object Small | Animated Object, Small |
| Animated Object Tiny | Animated Object, Tiny |
| Ant Giant Queen | Giant Ant, Queen |
| Ant Giant Soldier | Giant Ant, Soldier |
| Ant Giant Worker | Giant Ant, Worker |
| Ape Dire | Dire Ape |
| Arrowhawk Adult | Adult Arrowhawk |
| Arrowhawk Elder | Elder Arrowhawk |
| Arrowhawk Juvenile | Juvenile Arrowhawk |
| Badger Dire | Dire Badger |
| Barbed Devil Hamatula | Barbed Devil (Hamatula) |
| Barghest Greater | Greater Barghest |
| Bat Dire | Dire Bat |
| Bear Black | Black Bear |
| Bear Brown | Brown Bear |
| Bear Dire | Dire Bear |
| Bear Polar | Polar Bear |
| Bearded Devil Barbazu | Bearded Devil (Barbazu) |
| Bee Giant | Giant Bee |
| Black Pudding Elder | Elder Black Pudding |
| Boar Dire | Dire Boar |
| Bombardier Beetle Giant | Giant Bombardier Beetle |
| Bone Devil Osyluth | Bone Devil (Osyluth) |
| Centipede Monstrous Colossal | Monstrous Centipede, Colossal |
| Centipede Monstrous Gargantuan | Monstrous Centipede, Gargantuan |
| Centipede Monstrous Huge | Monstrous Centipede, Huge |
| Centipede Monstrous Large | Monstrous Centipede, Large |
| Centipede Monstrous Medium | Monstrous Centipede, Medium |
| Centipede Monstrous Small | Monstrous Centipede, Small |
| Centipede Monstrous Tiny | Monstrous Centipede, Tiny |
| Chain Devil Kyton | Chain Devil (Kyton) |
| Crocodile Giant | Giant Crocodile |
| Cryohydra 5 Heads | Five-Headed Cryohydra |
| Cryohydra 6 Heads | Six-Headed Cryohydra |
| Cryohydra 7 Heads | Seven-Headed Cryohydra |
| Cryohydra 8 Heads | Eight-Headed Cryohydra |
| Cryohydra 9 Heads | Nine-Headed Cryohydra |
| Cryohydra 10 Heads | Ten-Headed Cryohydra |
| Cryohydra 11 Heads | Eleven-Headed Cryohydra |
| Cryohydra 12 Heads | Twelve-Headed Cryohydra |
| Djinni Noble | Noble Djinni |
| Dog Riding | Dog, Riding |
| Dragon Black Wyrmling | Black Dragon, Wyrmling |
| Dragon Black Very Young | Black Dragon, Very Young |
| Dragon Black Young | Black Dragon, Young |
| Dragon Black Juvenile | Black Dragon, Juvenile |
| Dragon Black Young Adult | Black Dragon, Young Adult |
| Dragon Black Adult | Black Dragon, Adult |
| Dragon Black Mature Adult | Black Dragon, Mature Adult |
| Dragon Black Old | Black Dragon, Old |
| Dragon Black Very Old | Black Dragon, Very Old |
| Dragon Black Ancient | Black Dragon, Ancient |
| Dragon Black Wyrm | Black Dragon, Wyrm |
| Dragon Black Great Wyrm | Black Dragon, Great Wyrm |
| Dragon Blue Wyrmling | Blue Dragon, Wyrmling |
| Dragon Blue Very Young | Blue Dragon, Very Young |
| Dragon Blue Young | Blue Dragon, Young |
| Dragon Blue Juvenile | Blue Dragon, Juvenile |
| Dragon Blue Young Adult | Blue Dragon, Young Adult |
| Dragon Blue Adult | Blue Dragon, Adult |
| Dragon Blue Mature Adult | Blue Dragon, Mature Adult |
| Dragon Blue Old | Blue Dragon, Old |
| Dragon Blue Very Old | Blue Dragon, Very Old |
| Dragon Blue Ancient | Blue Dragon, Ancient |
| Dragon Blue Wyrm | Blue Dragon, Wyrm |
| Dragon Blue Great Wyrm | Blue Dragon, Great Wyrm |
| Dragon Brass Wyrmling | Brass Dragon, Wyrmling |
| Dragon Brass Very Young | Brass Dragon, Very Young |
| Dragon Brass Young | Brass Dragon, Young |
| Dragon Brass Juvenile | Brass Dragon, Juvenile |
| Dragon Brass Young Adult | Brass Dragon, Young Adult |
| Dragon Brass Adult | Brass Dragon, Adult |
| Dragon Brass Mature Adult | Brass Dragon, Mature Adult |
| Dragon Brass Old | Brass Dragon, Old |
| Dragon Brass Very Old | Brass Dragon, Very Old |
| Dragon Brass Ancient | Brass Dragon, Ancient |
| Dragon Brass Wyrm | Brass Dragon, Wyrm |
| Dragon Brass Great Wyrm | Brass Dragon, Great Wyrm |
| Dragon Bronze Wyrmling | Bronze Dragon, Wyrmling |
| Dragon Bronze Very Young | Bronze Dragon, Very Young |
| Dragon Bronze Young | Bronze Dragon, Young |
| Dragon Bronze Juvenile | Bronze Dragon, Juvenile |
| Dragon Bronze Young Adult | Bronze Dragon, Young Adult |
| Dragon Bronze Adult | Bronze Dragon, Adult |
| Dragon Bronze Mature Adult | Bronze Dragon, Mature Adult |
| Dragon Bronze Old | Bronze Dragon, Old |
| Dragon Bronze Very Old | Bronze Dragon, Very Old |
| Dragon Bronze Ancient | Bronze Dragon, Ancient |
| Dragon Bronze Wyrm | Bronze Dragon, Wyrm |
| Dragon Bronze Great Wyrm | Bronze Dragon, Great Wyrm |
| Dragon Copper Wyrmling | Copper Dragon, Wyrmling |
| Dragon Copper Very Young | Copper Dragon, Very Young |
| Dragon Copper Young | Copper Dragon, Young |
| Dragon Copper Juvenile | Copper Dragon, Juvenile |
| Dragon Copper Young Adult | Copper Dragon, Young Adult |
| Dragon Copper Adult | Copper Dragon, Adult |
| Dragon Copper Mature Adult | Copper Dragon, Mature Adult |
| Dragon Copper Old | Copper Dragon, Old |
| Dragon Copper Very Old | Copper Dragon, Very Old |
| Dragon Copper Ancient | Copper Dragon, Ancient |
| Dragon Copper Wyrm | Copper Dragon, Wyrm |
| Dragon Copper Great Wyrm | Copper Dragon, Great Wyrm |
| Dragon Gold Wyrmling | Gold Dragon, Wyrmling |
| Dragon Gold Very Young | Gold Dragon, Very Young |
| Dragon Gold Young | Gold Dragon, Young |
| Dragon Gold Juvenile | Gold Dragon, Juvenile |
| Dragon Gold Young Adult | Gold Dragon, Young Adult |
| Dragon Gold Adult | Gold Dragon, Adult |
| Dragon Gold Mature Adult | Gold Dragon, Mature Adult |
| Dragon Gold Old | Gold Dragon, Old |
| Dragon Gold Very Old | Gold Dragon, Very Old |
| Dragon Gold Ancient | Gold Dragon, Ancient |
| Dragon Gold Wyrm | Gold Dragon, Wyrm |
| Dragon Gold Great Wyrm | Gold Dragon, Great Wyrm |
| Dragon Green Wyrmling | Green Dragon, Wyrmling |
| Dragon Green Very Young | Green Dragon, Very Young |
| Dragon Green Young | Green Dragon, Young |
| Dragon Green Juvenile | Green Dragon, Juvenile |
| Dragon Green Young Adult | Green Dragon, Young Adult |
| Dragon Green Adult | Green Dragon, Adult |
| Dragon Green Mature Adult | Green Dragon, Mature Adult |
| Dragon Green Old | Green Dragon, Old |
| Dragon Green Very Old | Green Dragon, Very Old |
| Dragon Green Ancient | Green Dragon, Ancient |
| Dragon Green Wyrm | Green Dragon, Wyrm |
| Dragon Green Great Wyrm | Green Dragon, Great Wyrm |
| Dragon Red Wyrmling | Red Dragon, Wyrmling |
| Dragon Red Very Young | Red Dragon, Very Young |
| Dragon Red Young | Red Dragon, Young |
| Dragon Red Juvenile | Red Dragon, Juvenile |
| Dragon Red Young Adult | Red Dragon, Young Adult |
| Dragon Red Adult | Red Dragon, Adult |
| Dragon Red Mature Adult | Red Dragon, Mature Adult |
| Dragon Red Old | Red Dragon, Old |
| Dragon Red Very Old | Red Dragon, Very Old |
| Dragon Red Ancient | Red Dragon, Ancient |
| Dragon Red Wyrm | Red Dragon, Wyrm |
| Dragon Red Great Wyrm | Red Dragon, Great Wyrm |
| Dragon Silver Wyrmling | Silver Dragon, Wyrmling |
| Dragon Silver Very Young | Silver Dragon, Very Young |
| Dragon Silver Young | Silver Dragon, Young |
| Dragon Silver Juvenile | Silver Dragon, Juvenile |
| Dragon Silver Young Adult | Silver Dragon, Young Adult |
| Dragon Silver Adult | Silver Dragon, Adult |
| Dragon Silver Mature Adult | Silver Dragon, Mature Adult |
| Dragon Silver Old | Silver Dragon, Old |
| Dragon Silver Very Old | Silver Dragon, Very Old |
| Dragon Silver Ancient | Silver Dragon, Ancient |
| Dragon Silver Wyrm | Silver Dragon, Wyrm |
| Dragon Silver Great Wyrm | Silver Dragon, Great Wyrm |
| Dragon White Wyrmling | White Dragon, Wyrmling |
| Dragon White Very Young | White Dragon, Very Young |
| Dragon White Young | White Dragon, Young |
| Dragon White Juvenile | White Dragon, Juvenile |
| Dragon White Young Adult | White Dragon, Young Adult |
| Dragon White Adult | White Dragon, Adult |
| Dragon White Mature Adult | White Dragon, Mature Adult |
| Dragon White Old | White Dragon, Old |
| Dragon White Very Old | White Dragon, Very Old |
| Dragon White Ancient | White Dragon, Ancient |
| Dragon White Wyrm | White Dragon, Wyrm |
| Dragon White Great Wyrm | White Dragon, Great Wyrm |
| Eagle Giant | Giant Eagle |
| Elemental Air Elder | Air Elemental, Elder |
| Elemental Air Greater | Air Elemental, Greater |
| Elemental Air Huge | Air Elemental, Huge |
| Elemental Air Large | Air Elemental, Large |
| Elemental Air Medium | Air Elemental, Medium |
| Elemental Air Small | Air Elemental, Small |
| Elemental Earth Elder | Earth Elemental, Elder |
| Elemental Earth Greater | Earth Elemental, Greater |
| Elemental Earth Huge | Earth Elemental, Huge |
| Elemental Earth Large | Earth Elemental, Large |
| Elemental Earth Medium | Earth Elemental, Medium |
| Elemental Earth Small | Earth Elemental, Small |
| Elemental Fire Elder | Fire Elemental, Elder |
| Elemental Fire Greater | Fire Elemental, Greater |
| Elemental Fire Huge | Fire Elemental, Huge |
| Elemental Fire Large | Fire Elemental, Large |
| Elemental Fire Medium | Fire Elemental, Medium |
| Elemental Fire Small | Fire Elemental, Small |
| Elemental Water Elder | Water Elemental, Elder |
| Elemental Water Greater | Water Elemental, Greater |
| Elemental Water Huge | Water Elemental, Huge |
| Elemental Water Large | Water Elemental, Large |
| Elemental Water Medium | Water Elemental, Medium |
| Elemental Water Small | Water Elemental, Small |
| Fire Beetle Giant | Giant Fire Beetle |
| Gargoyle Kapoacinth | Kapoacinth |
| Ghoul Ghast | Ghast |
| Ghoul Lacedon | Lacedon |
| Giant Cloud | Cloud Giant |
| Giant Fire | Fire Giant |
| Giant Frost | Frost Giant |
| Giant Hill | Hill Giant |
| Giant Stone | Stone Giant |
| Giant Stone Elder | Stone Giant Elder |
| Giant Storm | Storm Giant |
| Golem Clay | Clay Golem |
| Golem Flesh | Flesh Golem |
| Golem Iron | Iron Golem |
| Golem Stone | Stone Golem |
| Golem Stone Greater | Greater Stone Golem |
| Hellcat Bezekira | Hellcat (Bezekira) |
| Horned Devil Cornugon | Horned Devil (Cornugon) |
| Horse Heavy | Heavy Horse |
| Horse Heavy War | Heavy Warhorse |
| Horse Light | Light Horse |
| Horse Light War | Light Warhorse |
| Hydra 5 Heads | Five-Headed Hydra |
| Hydra 6 Heads | Six-Headed Hydra |
| Hydra 7 Heads | Seven-Headed Hydra |
| Hydra 8 Heads | Eight-Headed Hydra |
| Hydra 9 Heads | Nine-Headed Hydra |
| Hydra 10 Heads | Ten-Headed Hydra |
| Hydra 11 Heads | Eleven-Headed Hydra |
| Hydra 12 Heads | Twelve-Headed Hydra |
| Ice Devil Gelugon | Ice Devil (Gelugon) |
| Kuo Toa | Kuo-toa |
| Lion Dire | Dire Lion |
| Lizard Monitor | Monitor Lizard |
| Mephit Air | Air Mephit |
| Mephit Dust | Dust Mephit |
| Mephit Earth | Earth Mephit |
| Mephit Fire | Fire Mephit |
| Mephit Ice | Ice Mephit |
| Mephit Magma | Magma Mephit |
| Mephit Ooze | Ooze Mephit |
| Mephit Salt | Salt Mephit |
| Mephit Steam | Steam Mephit |
| Mephit Water | Water Mephit |
| Mind Flayer | Mind Flayer (Illithid) |
| Naga Dark | Dark Naga |
| Naga Guardian | Guardian Naga |
| Naga Spirit | Spirit Naga |
| Naga Water | Water Naga |
| Nightmare Cauchemar | Nightmare, Cauchemar |
| Octopus Giant | Giant Octopus |
| Ogre Merrow | Merrow |
| Owl Giant | Giant Owl |
| Pony War | Warpony |
| Praying Mantis Giant | Giant Praying Mantis |
| Pyrohydra 5 Heads | Five-Headed Pyrohydra |
| Pyrohydra 6 Heads | Six-Headed Pyrohydra |
| Pyrohydra 7 Heads | Seven-Headed Pyrohydra |
| Pyrohydra 8 Heads | Eight-Headed Pyrohydra |
| Pyrohydra 9 Heads | Nine-Headed Pyrohydra |
| Pyrohydra 10 Heads | Ten-Headed Pyrohydra |
| Pyrohydra 11 Heads | Eleven-Headed Pyrohydra |
| Pyrohydra 12 Heads | Twelve-Headed Pyrohydra |
| Rat Dire | Dire Rat |
| Satyr With Pipes | Satyr with pipes |
| Salamander Average | Average Salamander |
| Salamander Flamebrother | Flamebrother Salamander |
| Salamander Noble | Noble Salamander |
| Scorpion Monstrous Colossal | Monstrous Scorpion, Colossal |
| Scorpion Monstrous Gargantuan | Monstrous Scorpion, Gargantuan |
| Scorpion Monstrous Huge | Monstrous Scorpion, Huge |
| Scorpion Monstrous Large | Monstrous Scorpion, Large |
| Scorpion Monstrous Medium | Monstrous Scorpion, Medium |
| Scorpion Monstrous Small | Monstrous Scorpion, Small |
| Scorpion Monstrous Tiny | Monstrous Scorpion, Tiny |
| Shadow Greater | Greater Shadow |
| Shark Dire | Dire Shark |
| Shark Medium | Shark, Medium |
| Shark Large | Shark, Large |
| Shark Huge | Shark, Huge |
| Slaad Blue | Blue Slaad |
| Slaad Death | Death Slaad |
| Slaad Gray | Gray Slaad |
| Slaad Green | Green Slaad |
| Slaad Red | Red Slaad |
| Snake Constrictor | Constrictor Snake |
| Snake Constrictor Giant | Giant Constrictor Snake |
| Snake Viper Huge | Viper Snake, Huge |
| Snake Viper Large | Viper Snake, Large |
| Snake Viper Medium | Viper Snake, Medium |
| Snake Viper Small | Viper Snake, Small |
| Snake Viper Tiny | Viper Snake, Tiny |
| Squid Giant | Giant Squid |
| Stag Beetle Giant | Giant Stag Beetle |
| Tiger Dire | Dire Tiger |
| Tojanida Adult | Adult Tojanida |
| Tojanida Elder | Elder Tojanida |
| Tojanida Juvenile | Juvenile Tojanida |
| Troll Scrag | Scrag |
| Umber Hulk Truly Horrid | Truly Horrid Umber Hulk |
| Wasp Giant | Giant Wasp |
| Weasel Dire | Dire Weasel |
| Whale Baleen | Baleen Whale |
| Whale Cachalot | Cachalot Whale |
| Whale Orca | Orca Whale |
| Will O Wisp | Will-O'-Wisp |
| Wolverine Dire | Dire Wolverine |
| Wolf Dire | Dire Wolf |
| Wraith Dread | Dread Wraith |
| Xorn Average | Average Xorn |
| Xorn Elder | Elder Xorn |
| Xorn Minor | Minor Xorn |
| Yuan Ti Abomination | Yuan-ti Abomination |
| Yuan Ti Pureblood | Yuan-ti Pureblood |

## Base from CreatureGen, rank or level after it

| Before | After |
|---|---|
| Centaur Leader 2nd To 5th | Centaur Leader (2nd to 5th level) |
| Centaur Leader 5th To 9th | Centaur Leader (5th to 9th level) |
| Derro Sorcerer 3rd | Derro Sorcerer (3rd level) |
| Derro Sorcerer 5th To 8th | Derro Sorcerer (5th to 8th level) |
| Dwarf Deep Captain | Deep Dwarf Captain |
| Dwarf Deep Leader | Deep Dwarf Leader |
| Dwarf Deep Lieutenant | Deep Dwarf Lieutenant |
| Dwarf Deep Noncombatant | Deep Dwarf Noncombatant |
| Dwarf Deep Sergeant | Deep Dwarf Sergeant |
| Dwarf Deep Warrior | Deep Dwarf Warrior |
| Dwarf Hill Captain | Hill Dwarf Captain |
| Dwarf Hill Leader | Hill Dwarf Leader |
| Dwarf Hill Lieutenant | Hill Dwarf Lieutenant |
| Dwarf Hill Noncombatant | Hill Dwarf Noncombatant |
| Dwarf Hill Sergeant | Hill Dwarf Sergeant |
| Dwarf Hill Warrior | Hill Dwarf Warrior |
| Dwarf Mountain Captain | Mountain Dwarf Captain |
| Dwarf Mountain Leader | Mountain Dwarf Leader |
| Dwarf Mountain Lieutenant | Mountain Dwarf Lieutenant |
| Dwarf Mountain Noncombatant | Mountain Dwarf Noncombatant |
| Dwarf Mountain Sergeant | Mountain Dwarf Sergeant |
| Dwarf Mountain Warrior | Mountain Dwarf Warrior |
| Elf Aquatic Captain | Aquatic Elf Captain |
| Elf Aquatic Leader | Aquatic Elf Leader |
| Elf Aquatic Lieutenant | Aquatic Elf Lieutenant |
| Elf Aquatic Noncombatant | Aquatic Elf Noncombatant |
| Elf Aquatic Sergeant | Aquatic Elf Sergeant |
| Elf Aquatic Warrior | Aquatic Elf Warrior |
| Elf Gray Captain | Gray Elf Captain |
| Elf Gray Leader | Gray Elf Leader |
| Elf Gray Lieutenant | Gray Elf Lieutenant |
| Elf Gray Noncombatant | Gray Elf Noncombatant |
| Elf Gray Sergeant | Gray Elf Sergeant |
| Elf Gray Warrior | Gray Elf Warrior |
| Elf Half Captain | Half-Elf Captain |
| Elf Half Leader | Half-Elf Leader |
| Elf Half Lieutenant | Half-Elf Lieutenant |
| Elf Half Noncombatant | Half-Elf Noncombatant |
| Elf Half Sergeant | Half-Elf Sergeant |
| Elf Half Warrior | Half-Elf Warrior |
| Elf High Captain | High Elf Captain |
| Elf High Leader | High Elf Leader |
| Elf High Lieutenant | High Elf Lieutenant |
| Elf High Noncombatant | High Elf Noncombatant |
| Elf High Sergeant | High Elf Sergeant |
| Elf High Warrior | High Elf Warrior |
| Elf Wild Captain | Wild Elf Captain |
| Elf Wild Leader | Wild Elf Leader |
| Elf Wild Lieutenant | Wild Elf Lieutenant |
| Elf Wild Noncombatant | Wild Elf Noncombatant |
| Elf Wild Sergeant | Wild Elf Sergeant |
| Elf Wild Warrior | Wild Elf Warrior |
| Elf Wood Captain | Wood Elf Captain |
| Elf Wood Leader | Wood Elf Leader |
| Elf Wood Lieutenant | Wood Elf Lieutenant |
| Elf Wood Noncombatant | Wood Elf Noncombatant |
| Elf Wood Sergeant | Wood Elf Sergeant |
| Elf Wood Warrior | Wood Elf Warrior |
| Ghost Level 1 | Ghost (Level 1) |
| Ghost Level 2 | Ghost (Level 2) |
| Ghost Level 3 | Ghost (Level 3) |
| Ghost Level 4 | Ghost (Level 4) |
| Ghost Level 5 | Ghost (Level 5) |
| Ghost Level 6 | Ghost (Level 6) |
| Ghost Level 7 | Ghost (Level 7) |
| Ghost Level 8 | Ghost (Level 8) |
| Ghost Level 9 | Ghost (Level 9) |
| Ghost Level 10 | Ghost (Level 10) |
| Ghost Level 11 | Ghost (Level 11) |
| Ghost Level 12 | Ghost (Level 12) |
| Ghost Level 13 | Ghost (Level 13) |
| Ghost Level 14 | Ghost (Level 14) |
| Ghost Level 15 | Ghost (Level 15) |
| Ghost Level 16 | Ghost (Level 16) |
| Ghost Level 17 | Ghost (Level 17) |
| Ghost Level 18 | Ghost (Level 18) |
| Ghost Level 19 | Ghost (Level 19) |
| Ghost Level 20 | Ghost (Level 20) |
| Giant Cloud Noncombatant | Cloud Giant Noncombatant |
| Giant Cloud Leader | Cloud Giant Leader |
| Giant Fire Adept 1st To 2nd | Fire Giant Adept (1st to 2nd level) |
| Giant Fire Adept 3rd To 5th | Fire Giant Adept (3rd to 5th level) |
| Giant Fire Adept 6th To 7th | Fire Giant Adept (6th to 7th level) |
| Giant Fire Cleric 1st To 2nd | Fire Giant Cleric (1st to 2nd level) |
| Giant Fire Leader 6th To 7th | Fire Giant Leader (6th to 7th level) |
| Giant Fire Noncombatant | Fire Giant Noncombatant |
| Giant Fire Sorcerer 3rd To 5th | Fire Giant Sorcerer (3rd to 5th level) |
| Giant Frost Adept 1st To 2nd | Frost Giant Adept (1st to 2nd level) |
| Giant Frost Adept 3rd To 5th | Frost Giant Adept (3rd to 5th level) |
| Giant Frost Adept 6th To 7th | Frost Giant Adept (6th to 7th level) |
| Giant Frost Cleric 1st To 2nd | Frost Giant Cleric (1st to 2nd level) |
| Giant Frost Leader 6th To 7th | Frost Giant Leader (6th to 7th level) |
| Giant Frost Noncombatant | Frost Giant Noncombatant |
| Giant Frost Sorcerer 3rd To 5th | Frost Giant Sorcerer (3rd to 5th level) |
| Giant Frost Jarl | Frost Giant Jarl |
| Giant Hill Noncombatant | Hill Giant Noncombatant |
| Giant Stone Noncombatant | Stone Giant Noncombatant |
| Giant Storm Leader | Storm Giant Leader |
| Giant Storm Noncombatant | Storm Giant Noncombatant |
| Gnoll Leader 4th To 6th | Gnoll Leader (4th to 6th level) |
| Gnoll Leader 6th To 8th | Gnoll Leader (6th to 8th level) |
| Gnome Forest Captain | Forest Gnome Captain |
| Gnome Forest Leader | Forest Gnome Leader |
| Gnome Forest Lieutenant 3rd | Forest Gnome Lieutenant (3rd level) |
| Gnome Forest Lieutenant 5th | Forest Gnome Lieutenant (5th level) |
| Gnome Forest Sergeant | Forest Gnome Sergeant |
| Gnome Forest Warrior | Forest Gnome Warrior |
| Gnome Rock Captain | Rock Gnome Captain |
| Gnome Rock Leader | Rock Gnome Leader |
| Gnome Rock Lieutenant 3rd | Rock Gnome Lieutenant (3rd level) |
| Gnome Rock Lieutenant 5th | Rock Gnome Lieutenant (5th level) |
| Gnome Rock Sergeant | Rock Gnome Sergeant |
| Gnome Rock Warrior | Rock Gnome Warrior |
| Goblin Leader 4th To 6th | Goblin Leader (4th to 6th level) |
| Goblin Leader 6th To 8th | Goblin Leader (6th to 8th level) |
| Halfling Deep Captain | Deep Halfling Captain |
| Halfling Deep Leader | Deep Halfling Leader |
| Halfling Deep Lieutenant | Deep Halfling Lieutenant |
| Halfling Deep Noncombatant | Deep Halfling Noncombatant |
| Halfling Deep Sergeant | Deep Halfling Sergeant |
| Halfling Deep Warrior | Deep Halfling Warrior |
| Halfling Lightfoot Captain | Lightfoot Halfling Captain |
| Halfling Lightfoot Leader | Lightfoot Halfling Leader |
| Halfling Lightfoot Lieutenant | Lightfoot Halfling Lieutenant |
| Halfling Lightfoot Noncombatant | Lightfoot Halfling Noncombatant |
| Halfling Lightfoot Sergeant | Lightfoot Halfling Sergeant |
| Halfling Lightfoot Warrior | Lightfoot Halfling Warrior |
| Halfling Tallfellow Captain | Tallfellow Halfling Captain |
| Halfling Tallfellow Leader | Tallfellow Halfling Leader |
| Halfling Tallfellow Lieutenant | Tallfellow Halfling Lieutenant |
| Halfling Tallfellow Noncombatant | Tallfellow Halfling Noncombatant |
| Halfling Tallfellow Sergeant | Tallfellow Halfling Sergeant |
| Halfling Tallfellow Warrior | Tallfellow Halfling Warrior |
| Hobgoblin Leader 4th To 6th | Hobgoblin Leader (4th to 6th level) |
| Hobgoblin Leader 6th To 8th | Hobgoblin Leader (6th to 8th level) |
| Kobold Leader 4th To 6th | Kobold Leader (4th to 6th level) |
| Kobold Leader 6th To 8th | Kobold Leader (6th to 8th level) |
| Kuo Toa Noncombatant | Kuo-toa Noncombatant |
| Kuo Toa Whip 3rd | Kuo-toa Whip (3rd level) |
| Kuo Toa Monitor | Kuo-toa Monitor |
| Kuo Toa Whip 10th | Kuo-toa Whip (10th level) |
| Kuo Toa Fighter 8th | Kuo-toa Fighter (8th level) |
| Kuo Toa Fighter 10th | Kuo-toa Fighter (10th level) |
| Lich Level 11 | Lich (Level 11) |
| Lich Level 12 | Lich (Level 12) |
| Lich Level 13 | Lich (Level 13) |
| Lich Level 14 | Lich (Level 14) |
| Lich Level 15 | Lich (Level 15) |
| Lich Level 16 | Lich (Level 16) |
| Lich Level 17 | Lich (Level 17) |
| Lich Level 18 | Lich (Level 18) |
| Lich Level 19 | Lich (Level 19) |
| Lich Level 20 | Lich (Level 20) |
| Lizardfolk Leader 3rd To 6th | Lizardfolk Leader (3rd to 6th level) |
| Lizardfolk Leader 4th To 10th | Lizardfolk Leader (4th to 10th level) |
| Merfolk Lieutenant 3rd | Merfolk Lieutenant (3rd level) |
| Merfolk Lieutenant 5th | Merfolk Lieutenant (5th level) |
| Mind Flayer Sorcerer | Mind Flayer (Illithid) Sorcerer |
| Ogre Merrow Barbarian | Merrow Barbarian |
| Ooze Gray | Gray Ooze |
| Ooze Ochre Jelly | Ochre Jelly |
| Orc Half Captain | Half-Orc Captain |
| Orc Half Leader | Half-Orc Leader |
| Orc Half Lieutenant | Half-Orc Lieutenant |
| Orc Half Noncombatant | Half-Orc Noncombatant |
| Orc Half Sergeant | Half-Orc Sergeant |
| Orc Half Warrior | Half-Orc Warrior |
| Scorpionfolk Ranger 3rd To 5th | Scorpionfolk Ranger (3rd to 5th level) |
| Scorpionfolk Ranger 6th To 8th | Scorpionfolk Ranger (6th to 8th level) |
| Troll Scrag Hunter | Scrag Hunter |
| Vampire Level 1 | Vampire (Level 1) |
| Vampire Level 2 | Vampire (Level 2) |
| Vampire Level 3 | Vampire (Level 3) |
| Vampire Level 4 | Vampire (Level 4) |
| Vampire Level 5 | Vampire (Level 5) |
| Vampire Level 6 | Vampire (Level 6) |
| Vampire Level 7 | Vampire (Level 7) |
| Vampire Level 8 | Vampire (Level 8) |
| Vampire Level 9 | Vampire (Level 9) |
| Vampire Level 10 | Vampire (Level 10) |
| Vampire Level 11 | Vampire (Level 11) |
| Vampire Level 12 | Vampire (Level 12) |
| Vampire Level 13 | Vampire (Level 13) |
| Vampire Level 14 | Vampire (Level 14) |
| Vampire Level 15 | Vampire (Level 15) |
| Vampire Level 16 | Vampire (Level 16) |
| Vampire Level 17 | Vampire (Level 17) |
| Vampire Level 18 | Vampire (Level 18) |
| Vampire Level 19 | Vampire (Level 19) |
| Vampire Level 20 | Vampire (Level 20) |

## Templated

| Before | After |
|---|---|
| Badger Celestial | Celestial Badger |
| Basilisk Abyssal Greater | Greater Abyssal Basilisk |
| Centipede Monstrous Fiendish Colossal | Fiendish Monstrous Centipede, Colossal |
| Centipede Monstrous Fiendish Gargantuan | Fiendish Monstrous Centipede, Gargantuan |
| Centipede Monstrous Fiendish Huge | Fiendish Monstrous Centipede, Huge |
| Centipede Monstrous Fiendish Large | Fiendish Monstrous Centipede, Large |
| Centipede Monstrous Fiendish Medium | Fiendish Monstrous Centipede, Medium |
| Dog Celestial | Celestial Dog |
| Fire Beetle Giant Celestial | Celestial Giant Fire Beetle |
| Monkey Celestial | Celestial Monkey |
| Owl Celestial | Celestial Owl |
| Porpoise Celestial | Celestial Porpoise |
| Rat Dire Fiendish | Fiendish Dire Rat |
| Raven Fiendish | Fiendish Raven |

## Skeletons and zombies

| Before | After |
|---|---|
| Skeleton Ettin | Ettin Skeleton |
| Skeleton Giant Cloud | Cloud Giant Skeleton |
| Skeleton Human | Human Skeleton |
| Skeleton Megaraptor | Megaraptor Skeleton |
| Skeleton Owlbear | Owlbear Skeleton |
| Skeleton Troll | Troll Skeleton |
| Skeleton Wolf | Wolf Skeleton |
| Zombie Kobold | Kobold Zombie |
| Zombie Human | Human Zombie |
| Zombie Troglodyte | Troglodyte Zombie |
| Zombie Bugbear | Bugbear Zombie |
| Zombie Ogre | Ogre Zombie |
| Zombie Minotaur | Minotaur Zombie |
| Zombie Wyvern | Wyvern Zombie |
| Zombie Gray Render | Gray Render Zombie |

## Monstrous spiders

| Before | After |
|---|---|
| Spider Monstrous Colossal | Monstrous Spider, Colossal |
| Spider Monstrous Gargantuan | Monstrous Spider, Gargantuan |
| Spider Monstrous Huge | Monstrous Spider, Huge |
| Spider Monstrous Large | Monstrous Spider, Large |
| Spider Monstrous Medium | Monstrous Spider, Medium |
| Spider Monstrous Small | Monstrous Spider, Small |
| Spider Monstrous Tiny | Monstrous Spider, Tiny |

## By hand

| Before | After |
|---|---|
| Lammasu Golden Protector | Golden Protector Lammasu |
| Pixie With Irresistable Dance | Pixie with Irresistible Dance |
| Sahuagin Chieftan | Sahuagin Chieftain |
| Skeleton Chimera | Chimera Skeleton |
| Skeleton Dragon Red Young Adult | Young Adult Red Dragon Skeleton |
| Unicorn Celestial Charger | Celestial Charger Unicorn |
| Yuan Ti Halfblood | Yuan-ti Halfblood |
