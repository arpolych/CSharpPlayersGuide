namespace TheFinalBattle
{
    /// <summary>
    /// Creates organized sections that will show menu items in consoles in an organized manner.
    /// </summary>
    /// <param name="PlayerAction">The player action.</param>
    /// <param name="Description">The description of the player action.</param>
    public record class ActionConsoleMenuItem(IAction PlayerAction, string Description)
    {
        /// <summary>
        /// Simply displays the description of the player action.
        /// </summary>
        /// <returns>Text of the player action.</returns>
        public override string ToString() => Description;

        /// <summary>
        /// Retrieves the action console menu items that are of type T.
        /// </summary>
        /// <typeparam name="T">The action type to investigate.</typeparam>
        /// <param name="collection">Collection of action menu items to investigate.</param>
        /// <returns>Lists of action menu items (of T type) found in the collection parameter.</returns>
        public static List<T> FindAllTypeMatchedActions<T>(IEnumerable<ActionConsoleMenuItem> collection)
            where T : IAction
        {
            var matchedActions = new List<T>();

            foreach (ActionConsoleMenuItem actionMenuItem in collection)
            {
                if (actionMenuItem.PlayerAction is T matchedAction)
                {
                    matchedActions.Add(matchedAction);
                }
            }

            return matchedActions;
        }

        /// <summary>
        /// Retrieves first action console menu item found in the collection parameter.
        /// </summary>
        /// <typeparam name="T">Type used to find the first action console menu item.</typeparam>
        /// <param name="collection">Collection of search.</param>
        /// <returns>Item of type T found in collection parameter.</returns>
        /// <exception cref="Exception">In case of no item found in the collection of action menu items.</exception>
        public static T FindFirstTypeMatchedAction<T>(IEnumerable<ActionConsoleMenuItem> collection)
            where T : IAction
        {
            foreach (ActionConsoleMenuItem actionMenuItem in collection)
            {
                if (actionMenuItem.PlayerAction is T matchedAction)
                {
                    return matchedAction;
                }
            }

            throw new Exception("This action type hasn't been found!");
        }
    }
}
