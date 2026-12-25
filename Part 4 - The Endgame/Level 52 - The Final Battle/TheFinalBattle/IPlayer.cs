namespace TheFinalBattle
{
    /// <summary>
    /// Declares the main components of a player in our game.
    /// </summary>
    public interface IPlayer
    {
        /// <summary>
        /// Player's battle color that will appear in the console.
        /// </summary>
        BattleColor GameColor { get; set; }
        /// <summary>
        /// Primary color.
        /// </summary>
        ConsoleColor PrimaryColor { get => GameColor.Primary; }
        /// <summary>
        /// Secondary color.
        /// </summary>
        ConsoleColor SecondaryColor { get => GameColor.Secondary; }
        /// <summary>
        /// Picks an action.
        /// </summary>
        /// <param name="playerUnit">The acting unit.</param>
        /// <param name="gameState">The current game state.</param>
        /// <returns>The chosen action.</returns>
        IAction ChooseAction(Character playerUnit, Battle gameState);
        /// <summary>
        /// Chooses an item from the group.
        /// </summary>
        /// <param name="itemTypeGroups">The set of items.</param>
        /// <returns>A specific item group.</returns>
        ItemGroupTypeInfo ChooseItemTypeGroup(IEnumerable<ItemGroupTypeInfo> itemTypeGroups);
    }
}
