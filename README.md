# EncounterGen

Generate random Dungeons & Dragons encounters

[![Build Status](https://github.com/DnDGen/DnDGen.EncounterGen/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/DnDGen/DnDGen.EncounterGen/actions/workflows/release.yml?query=branch%3Amain) [![Theme Song](https://img.shields.io/badge/theme_song-Suno-ff69b4)](https://suno.com/s/6bLd9WlrRIXuNcHG)

An encounter is whatever the party runs into: a fight, but also a doctor in a civilized town, a missionary on the road, or a creature that might trade, help, or be talked around. EncounterGen picks the creatures, rolls how many there are, generates full characters for any that are NPCs, and generates their treasure.

## Installing

The project is on [NuGet](https://www.nuget.org/packages/DnDGen.EncounterGen).

```
dotnet add package DnDGen.EncounterGen
```

Version 7 and later require .NET 10. Use version 6.x if you are still on .NET 8.

EncounterGen builds on [DnDGen.RollGen](https://github.com/DnDGen/DnDGen.RollGen), [DnDGen.TreasureGen](https://github.com/DnDGen/DnDGen.TreasureGen), [DnDGen.CharacterGen](https://github.com/DnDGen/DnDGen.CharacterGen), and [DnDGen.Infrastructure](https://github.com/DnDGen/DnDGen.Infrastructure), and on Ninject. They all come with the package and load into the same kernel.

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

### Generating

#### IEncounterGenerator

| Method | Returns |
| --- | --- |
| `Generate(EncounterSpecifications encounterSpecifications)` | An `Encounter` that fits the specifications. Throws `ImpossibleEncounterException` if `ValidEncounterExists` is false for them |

#### IEncounterValidator

| Method | Returns |
| --- | --- |
| `ValidEncounterExists(EncounterSpecifications encounterSpecifications)` | True if the specifications are valid (`IsValid()`) and at least one encounter fits them |

#### EncounterSpecifications

Describes the encounter you want. A new one is not valid until you set at least `Environment`, `Temperature`, `TimeOfDay`, and `Level`.

| Constructor |
| --- |
| `EncounterSpecifications()` |

| Method | Returns |
| --- | --- |
| `IsValid()` | True if `Environment`, `TimeOfDay`, and `Temperature` are set, `Level` is valid, and `CreatureTypeFilters` is not null |
| `LevelIsValid(int level)` | True if the level is from `MinimumLevel` to `MaximumLevel`. Static |
| `Clone()` | A copy of the specifications, with its own copy of the filters |

| Property | Type | Description |
| --- | --- | --- |
| `Environment` | `string` | The environment, from `EnvironmentConstants`. Empty by default |
| `Temperature` | `string` | The temperature, from `EnvironmentConstants.Temperatures`. Empty by default |
| `TimeOfDay` | `string` | The time of day, from `EnvironmentConstants.TimesOfDay`. Empty by default |
| `Level` | `int` | The level of the party, from `MinimumLevel` to `MaximumLevel`. 0 by default. An encounter matches only if its average level is exactly this one |
| `AllowAquatic` | `bool` | Also allows aquatic encounters in a non-aquatic environment. False by default |
| `AllowUnderground` | `bool` | Also allows underground encounters in a non-underground environment. False by default |
| `CreatureTypeFilters` | `IEnumerable<string>` | Creature types, from `EncounterCreatureConstants.Types`. When there are any, an encounter must include at least one of them. Empty by default, and must not be null |
| `MinimumLevel` | `int` | A constant: 1, the lowest level any encounter has |
| `MaximumLevel` | `int` | A constant: 29, the highest level any encounter has |
| `SpecificEnvironment` | `string` | The temperature followed by the environment, such as `TemperateForest`. Read only |
| `Summary` | `string` | A sentence that describes the specifications, such as `Level 15 Temperate Forest Night, allowing aquatic, allowing [Undead]`. Read only |

How the specifications are used:

- Underground, it is always night, whatever `TimeOfDay` says.
- In the `Civilized` environment, encounters that only happen in the wilderness are left out.
- Encounters with extraplanar creatures are always possible, but rare. Character encounters outside the `Civilized` environment, and aquatic-only or underground-only encounters outside their environments, are uncommon.
- The generator rolls a small modifier (from -5 to +5, and 0 half the time) onto `Level` to choose the encounter, so the result can be easier or harder than asked. If no encounter exists at the modified level, it uses `Level`.

#### ImpossibleEncounterException

Thrown by `Generate` when no encounter fits the specifications. It has no message.

| Constructor |
| --- |
| `ImpossibleEncounterException()` |

#### EncounterGenModuleLoader

Loads EncounterGen, and its dependencies, into a Ninject kernel. Its only method is static, so there is nothing to construct.

| Method | Returns |
| --- | --- |
| `LoadModules(IKernel kernel)` | Nothing; the generators can then be taken from the kernel. Static |

### The Encounter

#### Encounter

The generated encounter. Collections are empty, not null, when the encounter has none.

| Constructor |
| --- |
| `Encounter()` |

| Property | Type | Description |
| --- | --- | --- |
| `Description` | `string` | The encounter that was chosen, one of `EncounterConstants`, such as `Doctor [Level 3 Adept] (Solitary)`. Null by default |
| `Creatures` | `IEnumerable<EncounterCreature>` | The creatures |
| `Characters` | `IEnumerable<Character>` | A [CharacterGen](https://github.com/DnDGen/DnDGen.CharacterGen) `Character` for each NPC in the encounter |
| `Treasures` | `IEnumerable<Treasure>` | A [TreasureGen](https://github.com/DnDGen/DnDGen.TreasureGen) `Treasure` for each creature that has any |
| `TargetEncounterLevel` | `int` | The `Level` that was asked for |
| `AverageEncounterLevel` | `int` | The level used to choose the encounter: `TargetEncounterLevel` plus the rolled modifier |
| `ActualEncounterLevel` | `int` | The level of the creatures and characters as generated, which can differ from the average |
| `AverageDifficulty` | `string` | The difficulty of `AverageEncounterLevel` against `TargetEncounterLevel`, from `DifficultyConstants`. Read only |
| `ActualDifficulty` | `string` | The difficulty of `ActualEncounterLevel` against `TargetEncounterLevel`, from `DifficultyConstants`. Read only |

Difficulty compares an encounter level to `TargetEncounterLevel`: 5 or more below is `Very Easy`, 1 to 4 below is `Easy`, equal is `Challenging`, 1 to 4 above is `Very Difficult`, and 5 or more above is `Overpowering`.

#### EncounterCreature

| Constructor |
| --- |
| `EncounterCreature()` |

| Property | Type | Description |
| --- | --- | --- |
| `Name` | `string` | The creature's name, from `EncounterCreatureConstants`, such as `Ogre`. Empty by default |
| `Description` | `string` | The variant or group of the creature, if there is one. Empty by default |
| `Quantity` | `int` | How many of the creature are in the encounter. 0 by default |
| `ChallengeRating` | `string` | The creature's challenge rating, from `ChallengeRatingConstants`. Empty by default |

### Constants

| Constants | What it names |
| --- | --- |
| `EncounterConstants` | Every encounter, as `Description` has it: the creature, then its group size in parentheses, such as `Aboleths (Brood)` or `Doctor [Level 3 Adept] (Solitary)`. The constants are the same words joined with underscores, such as `Aboleth_Brood` |
| `EncounterCreatureConstants` | Every creature that can be in an encounter, as `EncounterCreature.Name` has it, such as `Aboleth`. A creature with a profession or level has it in parentheses, such as `Doctor (Adept Level 1)` |
| `EncounterCreatureConstants.Types` | The 15 creature types for `CreatureTypeFilters`, such as `Undead` and `Magical Beast` |
| `EnvironmentConstants` | The environments (`Aquatic`, `Civilized`, `Desert`, `Forest`, `Hills`, `Marsh`, `Mountain`, `Plains`, `Underground`). `Any` and `Land` name the groups of encounters that happen anywhere or on land, and the `Plane_` constants name planes of existence; neither kind is a choice for `Environment` |
| `EnvironmentConstants.Temperatures` | The temperatures: `Cold`, `Temperate`, and `Warm` |
| `EnvironmentConstants.TimesOfDay` | The times of day: `Day` and `Night` |
| `DifficultyConstants` | The difficulties: `Very Easy`, `Easy`, `Challenging`, `Very Difficult`, and `Overpowering` |
| `ChallengeRatingConstants` | The challenge ratings as text: `0`, the fractions (`1/10`, `1/8`, `1/6`, `1/4`, `1/3`, `1/2`), and the whole numbers `1` through `30`, spelled as words, such as `OneHalf` and `TwentyNine` |

#### EncounterConstants

| Method | Returns |
| --- | --- |
| `GetAll()` | Every encounter constant, as an `IEnumerable<string>`. Static |

## Theme Song

DnDGen.EncounterGen has its own theme song: [Who Comes Down the Road -DnDGen.EncounterGen Theme-](https://suno.com/s/6bLd9WlrRIXuNcHG), a slow crossroads blues for the encounter, because an encounter isn't always a fight.
It follows this README, so a change here may need the song updated too.
See the song's [lyrics, notes, and update procedure](https://github.com/DnDGen/DnDGen.EncounterGen/blob/main/docs/theme-song/README.md).
