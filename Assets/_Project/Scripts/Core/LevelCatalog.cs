namespace RewindHeist
{
    /// <summary>
    /// Names and scene names of all levels. Level indexes are zero based everywhere in the code.
    /// </summary>
    public static class LevelCatalog
    {
        public const int Count = 10;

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
            "GRAND HEIST"
        };

        public static string SceneName(int index)
        {
            return $"Level_{index + 1:00}";
        }
    }
}
