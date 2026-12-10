using DnDGen.EncounterGen.Selectors;
using DnDGen.EncounterGen.Selectors.Collections;
using DnDGen.EncounterGen.Selectors.Selections;
using DnDGen.Infrastructure.IoC.Modules;
using Ninject.Modules;

namespace DnDGen.EncounterGen.IoC.Modules
{
    internal class SelectorsModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IEncounterLevelSelector>().To<EncounterLevelSelector>();
            Bind<IChallengeRatingSelector>().To<ChallengeRatingSelector>();
            Bind<IEncounterCollectionSelector>().To<EncounterCollectionSelector>();
            Bind<ICreatureTypeFilter>().To<CreatureTypeFilter>();

            Kernel.BindDataSelection<CharacterDataSelection>();
            Kernel.BindDataSelection<CreatureDataSelection>();
            Kernel.BindDataSelection<EncounterDataSelection>();
            Kernel.BindDataSelection<ItemDataSelection>();
        }
    }
}
