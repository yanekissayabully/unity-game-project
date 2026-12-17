namespace RewindHeist
{
    /// <summary>
    /// Names and scene names of all levels. Level indexes are zero based everywhere in the code.
    /// </summary>
    public static class LevelCatalog
    {
        public const int Count = 23;

        /// <summary>Beating this level unlocks the double jump gadget.</summary>
        public const int GadgetLevel = 3;

        public const string MenuScene = "MainMenu";

        public static readonly string[] Names =
        {
            "FIRST LOOP",
            "TWO KEYS",
            "HIGH LEDGE",
            "LASER HALL",
            "GUARD DUTY",
            "THE VAULT",
            "BLINK",
            "BOUNCE",
            "THREE'S A CROWD",
            "GRAND HEIST",
            "TWO WORLDS",
            "SPIKE RUN",
            "THIN AIR",
            "ECHO CHAMBER",
            "FLIP SWITCH",
            "BRIDGE OF TIME",
            "ACID LIFT",
            "PULSE",
            "MELTDOWN",
            "TIME BREAKER",
            "EYES UP",
            "DECOY",
            "NIGHT SHIFT"
        };

        /// <summary>Levels that hide an optional memory shard.</summary>
        public static readonly bool[] HasShard =
        {
            false, false, false, false, false, false, false, false, false, false,
            false, true, true, true,
            true, true, true, true, true, true,
            true, true, true
        };

        public static int ShardLevelCount
        {
            get
            {
                int count = 0;
                foreach (bool has in HasShard)
                {
                    if (has)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public static string SceneName(int index)
        {
            return $"Level_{index + 1:00}";
        }
    }
}
