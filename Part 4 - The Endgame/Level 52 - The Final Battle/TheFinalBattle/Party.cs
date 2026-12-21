namespace TheFinalBattle
{
    /// <summary>
    /// Final game battle party functionality class.
    /// </summary>
    public class Party
    {
        /// <summary>
        /// All units of the party.
        /// </summary>
        public List<Character> Units { get; } = new List<Character>();

        /// <summary>
        /// Player of the party.
        /// </summary>
        public IPlayer Player { get; }

        /// <summary>
        /// Consumables of the party.
        /// </summary>
        public List<ConsumableItem> ConsumablesInventory { get; private set; } = new();

        /// <summary>
        /// Unequipped gear available to the party.
        /// </summary>
        public List<EquippableGearItem> UnequippedGear { get; private set; } = new();

        /// <summary>
        /// Creates a party object for a specified player.
        /// </summary>
        /// <param name="player">Party owner.</param>
        public Party(IPlayer player) => Player = player;

        /// <summary>
        /// Transfers consumables from party's inventory to another one.
        /// </summary>
        /// <param name="otherInventory">Receiver of party's inventory.</param>
        /// <param name="message">Console message.</param>
        /// <returns>Operation success status (true/false).</returns>
        public bool TransferConsumables(List<ConsumableItem> otherInventory, string? message = null)
            => TransferInventoryElements(ConsumablesInventory, otherInventory, message);

        /// <summary>
        /// Transfers gear from party's inventory to another one.
        /// </summary>
        /// <param name="otherInventory">Receiver of party's gear inventory.</param>
        /// <param name="message">Console message.</param>
        /// <returns>Operation success status (true/false).</returns>
        public bool TransferGearItems(List<EquippableGearItem> otherInventory, string? message = null)
            => TransferInventoryElements(UnequippedGear, otherInventory, message);

        /// <summary>
        /// Transfers elements from one list to another.
        /// </summary>
        /// <typeparam name="T">List type.</typeparam>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="message"></param>
        /// <returns>Operation success status (true/false).</returns>
        public static bool TransferInventoryElements<T>(List<T> from, List<T> to, string? message = null)
        {
            // Inventory transfer will execute if there are elements to transfer.
            if (from.Count == 0) return false;
            if (message != null) Console.WriteLine(message);

            foreach (var element in from)
            {
                to.Add(element);
            }
            from.Clear();

            return true;
        }
    }
}
