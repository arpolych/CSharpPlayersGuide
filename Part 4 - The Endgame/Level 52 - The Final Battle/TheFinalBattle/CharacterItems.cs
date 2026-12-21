namespace TheFinalBattle
{
    /// <summary>
    /// The interface all unit items use in the final game.
    /// Forces all unit items to have a name and a function that 
    /// applies the unit item onto a player unit (this takes in account
    /// the battle game state).
    /// </summary>
    public interface IUnitItem
    {
        /// <summary>
        /// Name of the unit item.
        /// </summary>
        string Name { get; }
        /// <summary>
        /// Applies the item onto the player unit, while taking in account
        /// the battle game state.
        /// </summary>
        /// <param name="playerUnit">Player unit the item will apply on.</param>
        /// <param name="gameState">Current battle game state.</param>
        void Apply(Character playerUnit, Battle gameState);

        /// <summary>
        /// Retrieves uniquely identified gear names found in the gear inventory parameter.
        /// </summary>
        /// <typeparam name="T">Inventory gear type.</typeparam>
        /// <param name="gearInventory">Gear inventory to investigate.</param>
        /// <returns>String text with the uniquely identified gear names found in the gear inventory.</returns>
        /// <exception cref="Exception">Error case of gear quantity.</exception>
        public static string GetGearNamesUnique<T>(List<T> gearInventory)
            where T : IUnitItem
        {
            if (gearInventory.Count == 0) return string.Empty;
            else
            {
                var itemTypeGroup = UseInventoryItemAction<T>.GetDistinctItemGroups(gearInventory);
                string gearItemsToString = "";

                foreach (var gearItem in itemTypeGroup)
                {
                    if (gearItem.Quantity > 1)
                    {
                        gearItemsToString += $"{gearItem.Name} ({gearItem.Quantity}), ";
                    }
                    else if (gearItem.Quantity == 1)
                    {
                        gearItemsToString += $"{gearItem.Name}, ";
                    }
                    else
                    {
                        throw new Exception("What's the quantity of this gear type!?");
                    }
                }
                gearItemsToString = gearItemsToString[..^2];

                return $"{gearItemsToString}.";
            }
        }
    }

    #region - Consumable items for player units/characters.
    /// <summary>
    /// Consumable artifacts in the final game.
    /// </summary>
    public abstract class ConsumableItem : IUnitItem
    {
        /// <summary>
        /// Consumable name.
        /// </summary>
        public abstract string Name { get; }

        public abstract void Apply(Character playerUnit, Battle gameState);

        /// <summary>
        /// Retrieves consumable names.
        /// </summary>
        /// <param name="consumablesInventory">Consumable inventory to examine.</param>
        /// <returns>String text with all the consumable names of the consumable inventory.</returns>
        public static string GetConsumableNames(List<ConsumableItem> consumablesInventory)
        {
            if (consumablesInventory.Count == 0) return string.Empty;
            else
            {
                string consumableItemsString = "[";

                foreach (ConsumableItem consumableItem in consumablesInventory)
                {
                    consumableItemsString += $"{consumableItem.Name}, ";
                }
                consumableItemsString = consumableItemsString[..^2];

                return $"{consumableItemsString}]";
            }
        }
    }

    /// <summary>
    /// The health potion - consumable item - found in the final game.
    /// </summary>
    public class HealthPotion : ConsumableItem
    {
        /// <summary>
        /// "Health Potion".
        /// </summary>
        public override string Name => "Health Potion";
        /// <summary>
        /// Health potion's healing value.
        /// </summary>
        public int HealingValue { get; }

        /// <summary>
        /// Creates a potion with 10 healing value.
        /// </summary>
        public HealthPotion() => HealingValue = 10;

        public override void Apply(Character playerUnit, Battle gameState)
        {
            var message = $" >> {playerUnit.Name} has used a healing potion! (+{HealingValue} HP)";

            playerUnit.ApplyHeal(HealingValue);
            gameState.GetPartyFor(playerUnit)!.ConsumablesInventory.Remove(this);
            ColoredConsole.WriteLine(message, ConsoleColor.Magenta);
        }
    }

    /// <summary>
    /// Simulas' soup - consumable item. Heals fully a unit.
    /// </summary>
    public class SimulasSoup : ConsumableItem
    {
        /// <summary>
        /// "Simula's Soup".
        /// </summary>
        public override string Name { get; } = "Simula's Soup";

        public override void Apply(Character playerUnit, Battle gameState)
        {
            var message = $" >> {playerUnit.Name} has consumed simulas' soup and is now back to full HP!";

            playerUnit.ApplyHeal(playerUnit.MaxHP);
            gameState.GetPartyFor(playerUnit)!.ConsumablesInventory.Remove(this);
            ColoredConsole.WriteLine(message, ConsoleColor.Magenta);
        }
    }
    #endregion

    #region - Equippable gear items for player units/characters.
    /// <summary>
    /// Equippable gear items used in the game.
    /// </summary>
    public abstract class EquippableGearItem : IUnitItem
    {
        /// <summary>
        /// Equippable gear item name.
        /// </summary>
        public abstract string Name { get; protected set; }
        /// <summary>
        /// The special attack type the gear has.
        /// </summary>
        public abstract SpecialAttackType GearAttackType { get; }
        /// <summary>
        /// Defensive modifier of the gear.
        /// </summary>
        public DefensiveAttackModifier? GearDefenseModifier { get; }
        /// <summary>
        /// Offensive modifier of the gear.
        /// </summary>
        public OffensiveAttackModifier? GearOffenseModifier { get; }

        /// <summary>
        /// Creates a default equippable gear item.
        /// </summary>
        public EquippableGearItem() { }

        /// <summary>
        /// Creates an equippable gear item with modifiers.
        /// </summary>
        /// <param name="defModifier">Defensive modifier of the gear.</param>
        /// <param name="offModifier">Offensive modifier of the gear.</param>
        public EquippableGearItem(DefensiveAttackModifier defModifier,
                                  OffensiveAttackModifier offModifier)
        {
            GearDefenseModifier = defModifier;
            GearOffenseModifier = offModifier;
        }

        /// <summary>
        /// Combines duplicate equippable items into one.
        /// </summary>
        /// <param name="anotherGearItem">The other duplicant.</param>
        /// <returns>True for successful operation;<br />False, for unsuccessful operation.</returns>
        public abstract bool StackDuplicates(EquippableGearItem anotherGearItem);

        /// <summary>
        /// Combines a duplicate equippable item of a specified type.
        /// </summary>
        /// <typeparam name="T">A more specific equippable gear item type.</typeparam>
        /// <param name="anotherGearItem">The other duplicant.</param>
        /// <returns>True for successful operation;<br />False, for unsuccessful operation.</returns>
        protected virtual bool StackDuplicates<T>(EquippableGearItem anotherGearItem)
            where T : EquippableGearItem
        {
            if (anotherGearItem is T)
            {
                this.GearAttackType.Multiplier += anotherGearItem.GearAttackType.Multiplier;

                var examineChar = Name[^1];
                if (Char.IsDigit(examineChar))
                {
                    Name = $"{Name[..^2]}x{GearAttackType.Multiplier}";
                }
                else Name += $"x{GearAttackType.Multiplier}";

                return true;
            }
            else return false;
        }

        public virtual void Apply(Character playerUnit, Battle gameState)
        {
            // Electra Polychronova found a bug in this method! - 13-Oct... #NewDevs
            /*
             * Bug Fix Details
             * 
             * >> Inventory swap of items error! #NotImplemented#Forgot#Hahah^^
             */
            var message = $" >> {playerUnit.Name} ";
            var currentGearInventory = playerUnit.SpecialGearInventory;
            Party unitParty = gameState.GetPartyFor(playerUnit)!;


            if (playerUnit.SpecialGearInventory.Count == 0)
            {
                playerUnit.SpecialGearInventory.Add(this);
                message += $"is now equipped with a gear item - {Name}!";
            }
            else
            {
                message += $"has another gear item, {this.Name}, equipped!";

                bool wasDuplican = false;
                foreach (var gearItem in playerUnit.SpecialGearInventory)
                {
                    if (gearItem.StackDuplicates(this))
                    {
                        wasDuplican = true;
                        message += $"\n >> This gear item got stacked with a previous one!!!";
                        break;
                    }
                }

                if (!wasDuplican)
                    playerUnit.SpecialGearInventory.Add(this);
            }

            unitParty.UnequippedGear.Remove(this);
            ColoredConsole.WriteLine(message, ConsoleColor.Magenta);
        }

        /// <summary>
        /// Retrieves all gear inventory item names.
        /// </summary>
        /// <param name="gearInventory">Gear inventory to examine.</param>
        /// <returns>A text string with all the gear names.</returns>
        public static string GetGearNames(List<EquippableGearItem> gearInventory)
        {
            if (gearInventory.Count == 0) return string.Empty;
            else
            {
                string gearItemsToString = "[";

                foreach (EquippableGearItem gearItem in gearInventory)
                {
                    gearItemsToString += $"{gearItem.Name}, ";
                }
                gearItemsToString = gearItemsToString[..^2];

                return $"{gearItemsToString}]";
            }
        }
    }

    /// <summary>
    /// Sword, an equippable gear item.
    /// </summary>
    public class Sword : EquippableGearItem
    {
        /// <summary>
        /// "SWORD".
        /// </summary>
        public override string Name { get; protected set; } = "SWORD";

        /// <summary>
        /// It's: <seealso cref="SlashAttackType"/>.
        /// </summary>
        public override SpecialAttackType GearAttackType { get; } = new SlashAttackType();

        public override bool StackDuplicates(EquippableGearItem anotherGearItem)
            => StackDuplicates<Sword>(anotherGearItem);
    }

    /// <summary>
    /// Dagger, an equippable gear item.
    /// </summary>
    public class Dagger : EquippableGearItem
    {
        /// <summary>
        /// "DAGGER".
        /// </summary>
        public override string Name { get; protected set; } = "DAGGER";

        /// <summary>
        /// It's: <seealso cref="StabAttackType"/>.
        /// </summary>
        public override SpecialAttackType GearAttackType { get; } = new StabAttackType();

        public override bool StackDuplicates(EquippableGearItem anotherGearItem)
            => StackDuplicates<Dagger>(anotherGearItem);
    }

    /// <summary>
    /// Vin's Bow, an equippable gear item.
    /// </summary>
    public class VinsBow : EquippableGearItem
    {
        /// <summary>
        /// "VIN'S BOW".
        /// </summary>
        public override string Name { get; protected set; } = $"VIN'S BOW";

        /// <summary>
        /// It's: <seealso cref="QuickShotAttackType"/>.
        /// </summary>
        public override SpecialAttackType GearAttackType { get; } = new QuickShotAttackType();

        public override bool StackDuplicates(EquippableGearItem anotherGearItem)
            => StackDuplicates<VinsBow>(anotherGearItem);
    }

    /// <summary>
    /// Binary Blade, an equippable gear item.
    /// </summary>
    public class BinaryBlade : EquippableGearItem
    {
        /// <summary>
        /// "BINARY BLADE".
        /// </summary>
        public override string Name { get; protected set; } = "BINARY BLADE";

        /// <summary>
        /// It's: <seealso cref="BitSlash"/>.
        /// </summary>
        public override SpecialAttackType GearAttackType { get; } = new BitSlash();

        public override bool StackDuplicates(EquippableGearItem anotherGearItem)
            => StackDuplicates<BinaryBlade>(anotherGearItem);
    }

    /// <summary>
    /// Binary Helm, an equippable gear item.
    /// </summary>
    public class BinaryHelm : EquippableGearItem
    {
        /// <summary>
        /// "BINARY HELM".
        /// </summary>
        public override string Name { get; protected set; } = "BINARY HELM";

        /// <summary>
        /// It's: <seealso cref="BinaryHelmPoweredSlash"/>.
        /// </summary>
        public override SpecialAttackType GearAttackType { get; }

        /// <summary>
        /// Creates a binary helm.
        /// </summary>
        public BinaryHelm()
            : base(new BinaryHelmArmor(), new BinaryHelmIron())
        {
            GearAttackType = new BinaryHelmPoweredSlash(this);
        }

        public override bool StackDuplicates(EquippableGearItem anotherGearItem)
            => StackDuplicates<BinaryHelm>(anotherGearItem);
    }
    #endregion
}
