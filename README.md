# EncounterGen

Generate random Dungeons & Dragons encounters

[![Build Status](https://github.com/DnDGen/DnDGen.EncounterGen/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/DnDGen/DnDGen.EncounterGen/actions/workflows/release.yml?query=branch%3Amain)

An encounter is whatever the party runs into: a fight, but also a doctor in a civilized town, a missionary on the road, or a creature that might trade, help, or be talked around. EncounterGen picks the creatures, rolls how many there are, generates full characters for any that are NPCs, and generates their treasure.

## Installing

The project is on [NuGet](https://www.nuget.org/packages/DnDGen.EncounterGen).

```
dotnet add package DnDGen.EncounterGen
```

Version 7 and later require .NET 10. Use version 6.x if you are still on .NET 8.

EncounterGen depends on these DnDGen packages, so your project loads them too, in the versions listed (a different major version of any of them needs a different major version of EncounterGen), and on Ninject:

| Package | Version |
| --- | --- |
| DnDGen.Infrastructure | 8 |
| DnDGen.RollGen | 18 |
| DnDGen.TreasureGen | 13 |
| DnDGen.CharacterGen | 17 |

## Getting the Generators

The generators are built from many decorated parts, so there is no recommended way to build them by hand. Load the modules into your Ninject kernel with `EncounterGenModuleLoader`, then ask the kernel for them:

```C#
var kernel = new StandardKernel();
EncounterGenModuleLoader.LoadModules(kernel);

var encounterGenerator = kernel.Get<IEncounterGenerator>();
var encounterValidator = kernel.Get<IEncounterValidator>();
```

`EncounterGenModuleLoader.LoadModules(IKernel kernel)` is static. It also loads the modules of DnDGen.Infrastructure, RollGen, TreasureGen, and CharacterGen, so you don't. How the kernel is injected into the rest of your code depends on your project (class library, web site, and so on).

## Use

Describe the encounter you want with `EncounterSpecifications`, check it with `IEncounterValidator`, and pass it to `IEncounterGenerator`:

```C#
var specifications = new EncounterSpecifications
{
    Environment = EnvironmentConstants.Forest,
    Temperature = EnvironmentConstants.Temperatures.Temperate,
    TimeOfDay = EnvironmentConstants.TimesOfDay.Night,
    Level = 15,
    AllowAquatic = true,
    CreatureTypeFilters = [EncounterCreatureConstants.Types.Undead],
};

if (encounterValidator.ValidEncounterExists(specifications))
{
    var encounter = encounterGenerator.Generate(specifications);
}
```

Always validate first if the specifications come from a user: some combinations, especially with creature type filters, have no encounters, and `Generate` throws an `ImpossibleEncounterException` for them.

### IEncounterGenerator

| Member | Returns | Description |
| --- | --- | --- |
| `Generate(EncounterSpecifications encounterSpecifications)` | `Encounter` | Generates a random encounter that fits the specifications. Throws `ImpossibleEncounterException` if `ValidEncounterExists` is false for them. |

### IEncounterValidator

| Member | Returns | Description |
| --- | --- | --- |
| `ValidEncounterExists(EncounterSpecifications encounterSpecifications)` | `bool` | True if the specifications are valid (`IsValid()`) and at least one encounter fits them. |

### EncounterSpecifications

All properties can be read and set. A new `EncounterSpecifications` has the defaults below, which are not valid until you set at least `Environment`, `Temperature`, `TimeOfDay`, and `Level`.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Environment` | `string` | empty | The environment, from `EnvironmentConstants`. |
| `Temperature` | `string` | empty | The temperature, from `EnvironmentConstants.Temperatures`. |
| `TimeOfDay` | `string` | empty | The time of day, from `EnvironmentConstants.TimesOfDay`. |
| `Level` | `int` | 0 | The level of the party. An encounter matches only if its average level is exactly this one. Must be from `MinimumLevel` to `MaximumLevel`. |
| `AllowAquatic` | `bool` | `false` | Also allows aquatic encounters in a non-aquatic environment. |
| `AllowUnderground` | `bool` | `false` | Also allows underground encounters in a non-underground environment. |
| `CreatureTypeFilters` | `IEnumerable<string>` | empty | Creature types, from `EncounterCreatureConstants.Types`. When there are any, an encounter must include at least one of those types. Must not be null. |

| Member | Description |
| --- | --- |
| `MinimumLevel` (const `int`) | 1, the lowest level any encounter has. |
| `MaximumLevel` (const `int`) | 29, the highest level any encounter has. |
| `SpecificEnvironment` (`string`, read-only) | `Temperature` followed by `Environment`, such as `TemperateForest`. |
| `Summary` (`string`, read-only) | A sentence that describes the specifications, such as `Level 15 Temperate Forest Night, allowing aquatic, allowing [Undead]`. |
| `IsValid()` | True if `Environment`, `TimeOfDay`, and `Temperature` are set, `Level` is valid, and `CreatureTypeFilters` is not null. |
| `LevelIsValid(int level)` (static) | True if the level is from `MinimumLevel` to `MaximumLevel`. |
| `Clone()` | Returns a copy of the specifications, with its own copy of the filters. |

How the specifications are used:

- Underground, it is always night, whatever `TimeOfDay` says.
- In the `Civilized` environment, encounters that only happen in the wilderness are left out.
- Encounters with extraplanar creatures are always possible, but rare. Character encounters outside the `Civilized` environment, and aquatic-only or underground-only encounters outside their environments, are uncommon.
- The generator rolls a small modifier (from -5 to +5, and 0 half the time) onto `Level` to choose the encounter, so the result can be easier or harder than asked. If no encounter exists at the modified level, it uses `Level`.

### Encounter

The generated encounter. All properties can be read and set.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Description` | `string` | null | The encounter that was chosen, one of `EncounterConstants`, such as `Doctor [Level 3 Adept] (Solitary)`. |
| `Creatures` | `IEnumerable<EncounterCreature>` | empty | The creatures. |
| `Characters` | `IEnumerable<Character>` | empty | A full character from CharacterGen for each NPC in the encounter. |
| `Treasures` | `IEnumerable<Treasure>` | empty | A treasure from TreasureGen for each creature that has any. |
| `TargetEncounterLevel` | `int` | 0 | The `Level` that was asked for. |
| `AverageEncounterLevel` | `int` | 0 | The level used to choose the encounter, which is `TargetEncounterLevel` plus the rolled modifier. |
| `ActualEncounterLevel` | `int` | 0 | The level of the creatures and characters as generated, which can differ from the average. |

| Member | Returns | Description |
| --- | --- | --- |
| `AverageDifficulty` | `string` | The difficulty of `AverageEncounterLevel` against `TargetEncounterLevel`, from `DifficultyConstants`. Read-only. |
| `ActualDifficulty` | `string` | The difficulty of `ActualEncounterLevel` against `TargetEncounterLevel`, from `DifficultyConstants`. Read-only. |

Difficulty compares an encounter level to `TargetEncounterLevel`: 5 or more below is `Very Easy`, 1 to 4 below is `Easy`, equal is `Challenging`, 1 to 4 above is `Very Difficult`, and 5 or more above is `Overpowering`.

### EncounterCreature

All properties can be read and set.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Name` | `string` | empty | The creature's name, such as `Ogre`. |
| `Description` | `string` | empty | The variant or group of the creature, if there is one. |
| `Quantity` | `int` | 0 | How many of the creature are in the encounter. |
| `ChallengeRating` | `string` | empty | The creature's challenge rating, from `ChallengeRatingConstants`. |

### ImpossibleEncounterException

Thrown by `Generate` when no encounter fits the specifications. It has no properties of its own and is created with no message.

### EncounterGenModuleLoader

| Member | Description |
| --- | --- |
| `LoadModules(IKernel kernel)` (static) | Loads EncounterGen's modules, and its dependencies' modules, into the kernel. |

### Constants

| Class | What its constants name |
| --- | --- |
| `EncounterConstants` | Every encounter, as `Description` has it: the creature, then its group size in parentheses, such as `Aboleths (Brood)` or `Doctor [Level 3 Adept] (Solitary)`. The constant names are the same words joined with underscores, such as `Aboleth_Brood`. `GetAll()` (static) returns all of them as an `IEnumerable<string>`. |
| `EncounterCreatureConstants` | Every creature that can be in an encounter, as `EncounterCreature.Name` has it, such as `Aboleth`. A creature with a profession or level has it in parentheses, such as `Doctor (Adept Level 1)`. |
| `EncounterCreatureConstants.Types` | The 15 creature types for `CreatureTypeFilters`, such as `Undead` and `Magical Beast`. |
| `EnvironmentConstants` | The environments (`Aquatic`, `Civilized`, `Desert`, `Forest`, `Hills`, `Marsh`, `Mountain`, `Plains`, `Underground`). `Any` and `Land` name the groups of encounters that happen anywhere or on land, and the `Plane_` constants name planes of existence; neither kind is a choice for `Environment`. |
| `EnvironmentConstants.Temperatures` | The temperatures: `Cold`, `Temperate`, and `Warm`. |
| `EnvironmentConstants.TimesOfDay` | The times of day: `Day` and `Night`. |
| `DifficultyConstants` | The difficulties: `Very Easy`, `Easy`, `Challenging`, `Very Difficult`, and `Overpowering`. |
| `ChallengeRatingConstants` | The challenge ratings as text: `0`, the fractions (`1/10`, `1/8`, `1/6`, `1/4`, `1/3`, `1/2`), and the whole numbers `1` through `30`. Spelled as words, such as `OneHalf` and `TwentyNine`. |
