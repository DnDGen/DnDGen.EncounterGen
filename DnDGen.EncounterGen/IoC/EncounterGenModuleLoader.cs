using DnDGen.CharacterGen.IoC;
using DnDGen.EncounterGen.IoC.Modules;
using DnDGen.Infrastructure.IoC;
using DnDGen.RollGen.IoC;
using DnDGen.TreasureGen.IoC;
using Ninject;
using System.Linq;

namespace DnDGen.EncounterGen.IoC
{
    public class EncounterGenModuleLoader
    {
        public static void LoadModules(IKernel kernel)
        {
            //Dependencies
            var rollGenLoader = new RollGenModuleLoader();
            rollGenLoader.LoadModules(kernel);

            InfrastructureModuleLoader.LoadModules(kernel);
            TreasureGenModuleLoader.LoadModules(kernel);
            CharacterGenModuleLoader.LoadModules(kernel);

            //EncounterGen
            var modules = kernel.GetModules();

            if (!modules.Any(m => m is GeneratorsModule))
                kernel.Load<GeneratorsModule>();

            if (!modules.Any(m => m is SelectorsModule))
                kernel.Load<SelectorsModule>();
        }
    }
}
