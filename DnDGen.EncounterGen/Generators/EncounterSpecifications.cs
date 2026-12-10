using System.Collections.Generic;
using System.Linq;

namespace DnDGen.EncounterGen.Generators
{
    public class EncounterSpecifications
    {
        //INFO: The lowest and highest average levels any encounter has, so every level in the range can have an encounter.
        //The tables tests fail if the tables change either end
        public const int MinimumLevel = 1;
        public const int MaximumLevel = 29;

        public string Environment { get; set; }
        public int Level { get; set; }
        public string TimeOfDay { get; set; }
        public string Temperature { get; set; }
        public bool AllowAquatic { get; set; }
        public bool AllowUnderground { get; set; }
        public IEnumerable<string> CreatureTypeFilters { get; set; }

        public string SpecificEnvironment
        {
            get { return Temperature + Environment; }
        }

        public string Summary
        {
            get
            {
                var description = $"Level {Level} {Temperature} {Environment} {TimeOfDay}";

                if (AllowAquatic)
                    description += $", allowing aquatic";

                if (AllowUnderground)
                    description += $", allowing underground";

                if (CreatureTypeFilters.Any())
                    description += $", allowing [{string.Join(", ", CreatureTypeFilters)}]";

                return description;
            }
        }

        public EncounterSpecifications()
        {
            Environment = string.Empty;
            TimeOfDay = string.Empty;
            Temperature = string.Empty;
            CreatureTypeFilters = [];
        }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(Environment)
                && !string.IsNullOrEmpty(TimeOfDay)
                && !string.IsNullOrEmpty(Temperature)
                && LevelIsValid(Level)
                && CreatureTypeFilters != null;
        }

        public static bool LevelIsValid(int level)
        {
            return level >= MinimumLevel && level <= MaximumLevel;
        }

        public EncounterSpecifications Clone()
        {
            var clone = new EncounterSpecifications
            {
                AllowAquatic = AllowAquatic,
                AllowUnderground = AllowUnderground,
                CreatureTypeFilters = [.. CreatureTypeFilters],
                Environment = Environment,
                Level = Level,
                Temperature = Temperature,
                TimeOfDay = TimeOfDay
            };

            return clone;
        }
    }
}
