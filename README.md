EncounterGen
============

Generate random Dungeons & Dragons encounters

[![Build Status](https://github.com/DnDGen/DnDGen.EncounterGen/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/DnDGen/DnDGen.EncounterGen/actions/workflows/release.yml?query=branch%3Amain)

### Use

To use EncounterGen, describe the encounter you want with `EncounterSpecifications` and pass it to the `IEncounterGenerator`. Environments, temperatures, and times of day are in `EnvironmentConstants`, and creature types for filtering are in `EncounterCreatureConstants.Types`. Levels from `EncounterSpecifications.MinimumLevel` to `MaximumLevel` (1 to 29) are supported.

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

Use `IEncounterValidator` first if the specifications come from a user: some combinations, especially with creature type filters, have no encounters, and `Generate` throws an `ImpossibleEncounterException` for them.

### Getting the Generators

You can obtain generators from the bootstrapper project.  Because the generators are very complex and are decorated in various ways, there is not a (recommended) way to build these generator manually.  Please use the Bootstrapper package.  **Note:** if using the EncounterGen bootstrapper, be sure to also load modules for RollGen, TreasureGen, and CharacterGen, as it is dependent on those modules

```C#
var kernel = new StandardKernel();
EncounterGenModuleLoader.LoadModules(kernel);
```

Your particular syntax for how the Ninject injection should work will depend on your project (class library, web site, etc.)

### Installing EncounterGen

The project is on [Nuget](https://www.nuget.org/packages/DnDGen.EncounterGen). Install via the NuGet Package Manager.

    PM > Install-Package DnDGen.EncounterGen
