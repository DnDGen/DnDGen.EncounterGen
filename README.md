EncounterGen
============

Generate random Dungeons & Dragons encounters

[![Build Status](https://github.com/DnDGen/DnDGen.EncounterGen/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/DnDGen/DnDGen.EncounterGen/actions/workflows/release.yml?query=branch%3Amain)

### Use

To use EncounterGen, simply use the EncounterGenerator.  The environments are listed in the EnvironmentConstants.  Levels up to 20 are supported.

```C#
var encounter = encounterGenerator.GenerateWith(EnvironmentConstants.Dungeon, 15);
```

### Getting the Generators

You can obtain generators from the bootstrapper project.  Because the generators are very complex and are decorated in various ways, there is not a (recommended) way to build these generator manually.  Please use the Bootstrapper package.  **Note:** if using the EnounterGen bootstrapper, be sure to also load modules for RollGen, TreasureGen, and CharacterGen, as it is dependent on those modules

```C#
var kernel = new StandardKernel();
encounterGenModuleLoader.LoadModules(kernel);
```

Your particular syntax for how the Ninject injection should work will depend on your project (class library, web site, etc.)

### Installing EncounterGen

The project is on [Nuget](https://www.nuget.org/packages/DnDGen.EncounterGen). Install via the NuGet Package Manager.

    PM > Install-Package DnDGen.EncounterGen
