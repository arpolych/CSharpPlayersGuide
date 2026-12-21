namespace TheFinalBattle
{
    /// <summary>
    /// Battle colors of the game.
    /// </summary>
    public static class BattleConsoleColors
    {
        /// <summary>
        /// Light game colors.
        /// </summary>
        private static readonly ConsoleColor[] LightColors =
        {
            ConsoleColor.Blue, ConsoleColor.Red, ConsoleColor.Yellow, ConsoleColor.Green, ConsoleColor.Cyan, ConsoleColor.Magenta, ConsoleColor.Gray
        };

        /// <summary>
        /// Dark game colors.
        /// </summary>
        private static readonly ConsoleColor[] DarkColors =
        {
            ConsoleColor.DarkBlue, ConsoleColor.DarkRed, ConsoleColor.DarkYellow, ConsoleColor.DarkGreen, ConsoleColor.DarkCyan, ConsoleColor.DarkMagenta, ConsoleColor.DarkGray
        };

        /// <summary>
        /// Total game colors.
        /// </summary>
        public static int TotalColors { get; }

        /// <summary>
        /// Creates battle console colors.
        /// </summary>
        static BattleConsoleColors()
        {
            TotalColors = LightColors.Length;
        }

        /// <summary>
        /// Retrieves a light console color.
        /// </summary>
        /// <param name="colorChoice">A specific battle color choice.</param>
        /// <returns>Returns the light console color based on the parameter.</returns>
        /// <exception cref="Exception"></exception>
        public static ConsoleColor GetLightConsoleColor(BattleColors colorChoice)
        {
            foreach (var lightColor in LightColors)
            {
                if (lightColor.ToString().Equals(colorChoice.ToString()))
                {
                    return lightColor;
                }
            }

            throw new Exception("Unable to retrieve light color!");
        }

        /// <summary>
        /// Retrieves a dark console color.
        /// </summary>
        /// <param name="colorChoice">A specific battle color choice.</param>
        /// <returns>Retrns the dark console color based on the parameter.</returns>
        /// <exception cref="Exception"></exception>
        public static ConsoleColor GetDarkConsoleColor(BattleColors colorChoice)
        {
            foreach (var darkColor in DarkColors)
            {
                if (darkColor.ToString().Contains(colorChoice.ToString()))
                {
                    return darkColor;
                }
            }

            throw new Exception("Unable to retrieve dark color!");
        }

        /// <summary>
        /// Retrieves the battle color based on the color list index.
        /// </summary>
        /// <param name="colorListIndex">A color list index.</param>
        /// <returns>The chosen battle color.</returns>
        public static BattleColor GetBattleColor(int colorListIndex)
        {
            // Reminder: Color index presented to user started from 1.
            --colorListIndex;

            var lightColor = LightColors[colorListIndex];
            var darkColor = DarkColors[colorListIndex];

            return new BattleColor(lightColor, darkColor);
        }

        /// <summary>
        /// Gives a random battle color choice.
        /// </summary>
        /// <returns>Random battle color.</returns>
        public static BattleColor GetRandomBattleColor()
            => GetBattleColor(Battle.Randomness.Next(TotalColors + 1));

        /// <summary>
        /// Prints the color list.
        /// </summary>
        public static void PrintColorList()
        {
            int totalColors = LightColors.Length;

            for (int i = 0; i < totalColors; i++)
            {
                ColoredConsole.Write($" {i + 1}. {LightColors[i]}", LightColors[i]);
                ColoredConsole.WriteLine($" and {DarkColors[i]}", DarkColors[i]);
            }
        }
    }

    /// <summary>
    /// Battle color functionality of the game.
    /// </summary>
    public sealed class BattleColor
    {
        /// <summary>
        /// Main color.
        /// </summary>
        public ConsoleColor Primary { get; }

        /// <summary>
        /// Secondary color.
        /// </summary>
        public ConsoleColor Secondary { get; }

        /// <summary>
        /// Creates a battle color based on a battle color choice.
        /// </summary>
        /// <param name="aColor">A battle color choice.</param>
        public BattleColor(BattleColors aColor)
        {
            Primary = BattleConsoleColors.GetLightConsoleColor(aColor);
            Secondary = BattleConsoleColors.GetDarkConsoleColor(aColor);
        }

        /// <summary>
        /// Creates a battle color based on 2 settings.
        /// </summary>
        /// <param name="primary">Main color.</param>
        /// <param name="secondary">Secondary color.</param>
        public BattleColor(ConsoleColor primary, ConsoleColor secondary)
        {
            Primary = primary;
            Secondary = secondary;
        }
    }

    /// <summary>
    /// All available battle color choices.
    /// </summary>
    public enum BattleColors
    {
        Blue, Red, Yellow, Green, Cyan, Magenta, Gray
    }
}
