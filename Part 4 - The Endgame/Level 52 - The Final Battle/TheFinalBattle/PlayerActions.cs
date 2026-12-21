namespace TheFinalBattle
{
    /// <summary>
    /// Introduces all requirements for player actions.
    /// </summary>
    public interface IAction
    {
        /// <summary>
        /// Runs this action relating to a player unit and takes account the 
        /// current battle state.
        /// </summary>
        /// <param name="unit">Unit of action.</param>
        /// <param name="battle">Current battle game state.</param>
        void Run(Character unit, Battle battle);
    }

    #region - Actions with no extra options when chosen.
    /// <summary>
    /// Do-nothing action of the game.
    /// </summary>
    public class DoNothingAction : IAction
    {
        public void Run(Character unit, Battle battle)
            => ColoredConsole.WriteLine($" >> {unit.Name} did NOTHING.", ConsoleColor.Magenta);
    }

    /// <summary>
    /// Attack action of the game.
    /// </summary>
    public class AttackAction : IAction
    {
        /// <summary>
        /// Type of attack in this action.
        /// </summary>
        public IAttackType AttackType { get; }

        /// <summary>
        /// Attack data relating to this attack action.
        /// </summary>
        private AttackData AttackData { get; set; }

        /// <summary>
        /// Creates an attack action based on an attack type.
        /// </summary>
        /// <param name="attackType">The type of the attack in this action.</param>
        public AttackAction(IAttackType attackType)
        {
            AttackType = attackType;
            AttackData = attackType.GenerateAttackData();
        }

        public void Run(Character playerUnit, Battle gameState)
        {
            var unitParty = gameState.GetPartyFor(playerUnit);

            if (AttackData.HasMissedTarget())
            {
                ColoredConsole.WriteLine($" >> {playerUnit.Name} used {AttackType.Name} and MISSED!", ConsoleColor.Magenta);
                return;
            }

            var enemyParty = gameState.GetEnemyPartyFor(playerUnit)!;
            var target = GetRandomEnemyUnit();

            Character GetRandomEnemyUnit()
            {
                int totalEnemyUnits = enemyParty.Units.Count;
                int enemyUnitIndex = Battle.Randomness.Next(totalEnemyUnits);

                return enemyParty.Units[enemyUnitIndex];
            }

            ColoredConsole.WriteLine($" >> {playerUnit.Name} used {AttackType.Name} on {target.Name}.", ConsoleColor.Magenta);

            if (playerUnit!.Offense != null) AttackData = playerUnit.Offense.ApplyOn(AttackData);

            int targetDamageReceived = target.ApplyEnemyAttack(AttackData);
            Console.WriteLine($"   >> {AttackType.Name} dealt {targetDamageReceived} to {target.Name}.");
            Console.WriteLine($"   >> {target.Name} is now at {target.GetHPStatus()} HP.");

            if (target.CurrentHP == 0)
            {
                ColoredConsole.WriteLine($"   >> {target.Name} has been defeated!", unitParty!.Player.PrimaryColor);

                var acquiredGearItems = target.TransferGear(unitParty.UnequippedGear);
                enemyParty.Units.Remove(target);

                if (acquiredGearItems != null)
                {
                    Console.WriteLine($"   >> {target.Name}'s gear ({EquippableGearItem.GetGearNames(acquiredGearItems)}) was acquired!");
                }

                if (enemyParty.Units.Count == 0)
                {
                    var unitPartyName = gameState.GetBattlePartyName(unitParty);
                    var enemyPartyName = gameState.GetBattlePartyName(enemyParty);

                    bool lootedGear = enemyParty.TransferGearItems(unitParty.UnequippedGear,
                        $"   >> The {enemyPartyName}'s party gear is gone!");
                    bool lootedConsumables = enemyParty.TransferConsumables(unitParty.ConsumablesInventory,
                        $"   >> The {enemyPartyName}'s party consumables are gone!");

                    var message = string.Empty;
                    if (!lootedGear && !lootedConsumables)
                        message = $" >> The {unitPartyName} party had nothing to loot from enemy's inventory!";
                    else if (!lootedGear && lootedConsumables)
                        message = $" >> The {unitPartyName} party looted all the consumables!";
                    else if (lootedGear && !lootedConsumables)
                        message = $" >> The {unitPartyName} party looted all the gear!";
                    else
                        message = $" >> The {unitPartyName} party looted everything!";

                    ColoredConsole.WriteLine(message, ConsoleColor.Magenta);
                }
            }
        }

        /// <summary>
        /// Returns the attack action with the requested attack type.
        /// </summary>
        /// <typeparam name="T">Attack type requested.</typeparam>
        /// <param name="attackActions">List of attack actions.</param>
        /// <returns>The attack action with the requested attack type.</returns>
        /// <exception cref="Exception">Error with find the attack action.</exception>
        public static AttackAction RetrieveAttackActionWithType<T>(List<AttackAction> attackActions) where T : IAttackType
        {
            foreach (var attackAction in attackActions)
            {
                if (attackAction.AttackType is T) return attackAction;
            }

            throw new Exception("This attack doesn't exist yet!");
        }
    }
    #endregion

    /// <summary>
    /// Uses an item in the inventory.
    /// </summary>
    /// <typeparam name="T">Type of unit item.</typeparam>
    public class UseInventoryItemAction<T> : IAction where T : IUnitItem
    {
        /// <summary>
        /// List of inventory items.
        /// </summary>
        public List<T> InventoryItems { get; }

        /// <summary>
        /// Creates an action with specific inventory items.
        /// </summary>
        /// <param name="inventoryItems">Inventory item choices.</param>
        public UseInventoryItemAction(List<T> inventoryItems)
            => InventoryItems = inventoryItems;

        public virtual void Run(Character playerUnit, Battle gameState)
        {
            // Step 1: Retrieve player's item choice for this inventory...
            var itemChoice = RetrievePlayerItemChoice(playerUnit, gameState, gameState.GetPlayerFor(playerUnit)!);

            // Step 2: Apply the item to the player's unit...
            // Step 3: Remove the used item from the unit's party inventory...
            if (itemChoice is T itemToUse)
            {
                itemToUse?.Apply(playerUnit, gameState);
            }
        }

        /// <summary>
        /// Retrieves the player item choice.
        /// </summary>
        /// <param name="playerUnit">Unit of action.</param>
        /// <param name="gameState">Current battle game state.</param>
        /// <param name="player">Unit player.</param>
        /// <returns>Type of unit item retrieved.</returns>
        public T? RetrievePlayerItemChoice(Character playerUnit, Battle gameState, IPlayer player)
        {
            // Step 1: Group the items found in this inventory...
            IEnumerable<ItemGroupTypeInfo> itemGroups = GetDistinctItemGroups(InventoryItems);

            // Step 2: Request the player's choice of item group...
            var itemTypeGroupByPlayer = player.ChooseItemTypeGroup(itemGroups);

            return InventoryItems.Find(item =>
            {
                return item.GetType().Equals(itemTypeGroupByPlayer.Type);
            });
        }

        /// <summary>
        /// Providers distict item group choices.
        /// </summary>
        /// <param name="InventoryItems">Inventory items.</param>
        /// <returns>Distinct list of item groups.</returns>
        public static IEnumerable<ItemGroupTypeInfo> GetDistinctItemGroups(List<T> InventoryItems)
        {
            return from items in InventoryItems
                   let categoryKey = (ItemType: items.GetType(), ItemName: items.Name)
                   group items by categoryKey into itemCategories
                   select new ItemGroupTypeInfo(Type: itemCategories.Key.ItemType,
                                                Name: itemCategories.Key.ItemName,
                                                Quantity: itemCategories.Count());
        }
    }

    /// <summary>
    /// Item group info type (based on 3 settings).
    /// </summary>
    /// <param name="Type">Type of group info.</param>
    /// <param name="Name">Name of group item.</param>
    /// <param name="Quantity">Quantity of item type.</param>
    public record class ItemGroupTypeInfo(Type Type, string Name, int Quantity)
    {
        /// <summary>
        /// String representation of item group types, which is: "{Name} {((Quantity == 1) ? string.Empty : $"({Quantity})")}".
        /// </summary>
        /// <returns>String representation of item group types.</returns>
        public override string ToString()
            => $"{Name} {((Quantity == 1) ? string.Empty : $"({Quantity})")}";
    }
}
