namespace TheFinalBattle
{
    /// <summary>
    /// Incorporates the human player functionality of the final game battle.
    /// </summary>
    public class HumanPlayer : Player
    {
        /// <summary>
        /// Creates the human player object.
        /// </summary>
        public HumanPlayer()
            : base() { }

        /// <summary>
        /// Creates the human player object with custom colors.
        /// </summary>
        /// <param name="primaryColor">Primary player color.</param>
        /// <param name="secondaryColor">Secondary player color.</param>
        public HumanPlayer(ConsoleColor primaryColor, ConsoleColor secondaryColor)
            : base(primaryColor, secondaryColor) { }

        /// <summary>
        /// Chooses a console player action based on an active unit and the current
        /// battle game state.
        /// </summary>
        /// <param name="playerUnit">Active player unit.</param>
        /// <param name="gameState">Current battle game state.</param>
        /// <returns>The chosen player console action.</returns>
        public override IAction ChooseAction(Character playerUnit, Battle gameState)
        {
            var availableActions = gameState.GetAvailablePlayerConsoleActions(playerUnit);
            var consoleMenu = new ConsoleMenu<ActionConsoleMenuItem>(availableActions);

            return ChooseFromConsoleMenu(consoleMenu).PlayerAction;
        }

        /// <summary>
        /// Helper method in picking from console choices.
        /// </summary>
        /// <typeparam name="T">Console choice type.</typeparam>
        /// <param name="displayedMenu">Console menu.</param>
        /// <param name="userMessage">Message to user.</param>
        /// <returns>The choice type from the console menu.</returns>
        private T ChooseFromConsoleMenu<T>(ConsoleMenu<T> displayedMenu, string userMessage = "What are you going to choose? ")
        {
            Console.WriteLine(displayedMenu);

            do
            {
                try
                {
                    string playerInput = GetConsoleInput(userMessage);

                    return displayedMenu.RetrieveElement(Convert.ToInt32(playerInput));
                }
                catch (Exception)
                {
                    continue;
                }
            }
            while (true);
        }

        /// <summary>
        /// Helper method in picking a group item type.
        /// </summary>
        /// <param name="itemTypeGroups">Item groups to choose from.</param>
        /// <returns>The chosen item group type.</returns>
        public override ItemGroupTypeInfo ChooseItemTypeGroup(IEnumerable<ItemGroupTypeInfo> itemTypeGroups)
        {
            var consoleMenu = new ConsoleMenu<ItemGroupTypeInfo>(itemTypeGroups);

            return ChooseFromConsoleMenu(consoleMenu, "What item to use? ");
        }

        /// <summary>
        /// Retrieves player's console input.
        /// </summary>
        /// <param name="userMessage">Console message to user.</param>
        /// <returns>String value of the input text.</returns>
        public string GetConsoleInput(string userMessage)
        {
            ColoredConsole.Write(userMessage, ((IPlayer)this).PrimaryColor);

            return ColoredConsole.ReadLine(((IPlayer)this).SecondaryColor);
        }
    }
}
