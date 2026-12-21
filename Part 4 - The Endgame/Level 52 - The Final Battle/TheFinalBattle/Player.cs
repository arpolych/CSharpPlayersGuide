namespace TheFinalBattle
{
    /// <summary>
    /// Player template of the final game.
    /// </summary>
    public abstract class Player : IPlayer
    {
        /// <summary>
        /// Battle color of the player.
        /// </summary>
        public BattleColor GameColor { get; set; }

        /// <summary>
        /// Creates a player with a random battle color.
        /// </summary>
        public Player()
            => GameColor = BattleConsoleColors.GetRandomBattleColor();

        /// <summary>
        /// Creates a player with a custom battle color.
        /// </summary>
        /// <param name="primaryColor">Primary player color.</param>
        /// <param name="secondaryColor">Secondary player color.</param>
        public Player(ConsoleColor primaryColor, ConsoleColor secondaryColor)
            => GameColor = new(primaryColor, secondaryColor);

        public abstract IAction ChooseAction(Character playerUnit, Battle gameState);

        public abstract ItemGroupTypeInfo ChooseItemTypeGroup(IEnumerable<ItemGroupTypeInfo> itemTypeGroups);
    }
}
