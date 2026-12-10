namespace DnDGen.EncounterGen.Tables
{
    internal static class DataIndexConstants
    {
        internal static class CreatureData
        {
            public const int Key = 0;
            public const int Name = 1;
            public const int Description = 2;
            public const int ChallengeRating = 3;
            public const int IsCharacter = 4;
            public const int IsGroup = 5;
            public const int CoinRate = 6;
            public const int GoodsRate = 7;
            public const int ItemsRate = 8;
        }

        internal static class EncounterData
        {
            public const int Name = 0;
            public const int AverageLevel = 1;
            public const int CreatureTypes = 2;
            public const int TimesOfDay = 3;
            public const int IsExtraplanar = 4;
            public const int IsCharacter = 5;
            public const int IsWilderness = 6;
            public const int IsAquaticOnly = 7;
            public const int IsUndergroundOnly = 8;
        }

        internal static class CharacterData
        {
            public const int BaseRace = 0;
            public const int Metarace = 1;
            public const int Classes = 2;
            public const int Level = 3;
        }

        internal static class ItemData
        {
            public const int Name = 0;
            public const int ItemType = 1;
            public const int Traits = 2;
            public const int MagicBonus = 3;
            public const int SpecialAbilities = 4;

            internal static class SpecialAbilityData
            {
                public const int Name = 0;
                public const int BonusEquivalent = 1;
            }
        }
    }
}
