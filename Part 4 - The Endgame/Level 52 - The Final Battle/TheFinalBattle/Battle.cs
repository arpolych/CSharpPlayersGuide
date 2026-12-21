using TheFinalBattle.BattleStatus;

namespace TheFinalBattle
{
    /// <summary>
    /// Creates and manages battles between heroes and monsters in our final game.
    /// </summary>
    public class Battle
    {
        /// <summary>
        /// Wait time for PC decision making.
        /// </summary>
        public const int ChoiceTimeForPC = 100;
        /// <summary>
        /// Random object of the entire game project.
        /// </summary>
        public static Random Randomness { get; } = new Random();
        /// <summary>
        /// The heroes party of the battle.
        /// </summary>
        public Party Heroes { get; }
        /// <summary>
        /// The monsters party of the battle.
        /// </summary>
        public Party Monsters { get; private set; }
        /// <summary>
        /// The monster wave list of the game.
        /// </summary>
        public Party[] MonsterWaves { get; }
        /// <summary>
        /// Indicates if more monster waves are available.
        /// </summary>
        private bool HasMoreMonsterWaves => _currentWaveIndex < MonsterWaves.Length;
        /// <summary>
        /// Current monster wave index from all waves found in <seealso cref="MonsterWaves"/>.
        /// </summary>
        private int _currentWaveIndex = 0;

        /// <summary>
        /// Creates a battle with specific heroes party and monster waves.
        /// </summary>
        /// <param name="heroes">The heroes party.</param>
        /// <param name="monsterWaves">THe monster party waves.</param>
        public Battle(Party heroes, params Party[] monsterWaves)
        {
            Heroes = heroes;
            MonsterWaves = monsterWaves;
            Monsters = MonsterWaves[_currentWaveIndex];
        }

        /// <summary>
        /// Runs the battle from the specified monster wave index.
        /// </summary>
        /// <param name="waveIndex">The monster wave index from which the battle is going to start from.</param>
        public void Run(int waveIndex)
        {
            Monsters = MonsterWaves[waveIndex];
            _currentWaveIndex = waveIndex;
            Run();
        }

        /// <summary>
        /// Runs the battle from the first monster wave index until the last.
        /// </summary>
        /// <exception cref="Exception">"Unable to retrieve next playing party!"</exception>
        public void Run()
        {
            bool gameOver = false;
            (Party Name, Func<bool> WinningCondition) playingParty = (Name: Heroes,
                                                                      WinningCondition: HeroesWinningCondition);

            do
            {
                TraversePartyUnits(playingParty.Name, playingParty.WinningCondition);

                if (!gameOver) NextPlayingParty();
                else return;
            } while (true);

            #region - Helper methods in cycling units, parties, as well as the winning conditions...
            void TraversePartyUnits(Party p, Func<bool> winningCondition)
            {
                var partyPlayer = p.Player;

                foreach (Character unit in p.Units)
                {
                    DisplayBattleStatus(unit);

                    ColoredConsole.WriteLine($"It is {unit.Name}'s turn...", partyPlayer.PrimaryColor);

                    if (unit.Taunt is string)
                        ColoredConsole.WriteLine($" >> {unit.Taunt}", partyPlayer.PrimaryColor);

                    p.Player.ChooseAction(unit, this).Run(unit, this);
                    gameOver = winningCondition.Invoke();
                    Console.WriteLine();
                    if (gameOver) return;
                }
            }

            void NextPlayingParty()
            {
                var currentParty = playingParty.Name;

                if (currentParty == Heroes) playingParty = (Monsters, MonstersWinningCondition);
                else if (currentParty == Monsters) playingParty = (Heroes, HeroesWinningCondition);
                else throw new Exception("Unable to retrieve next playing party!");
            }

            bool HeroesWinningCondition()
            {
                if (Monsters.Units.Count == 0)
                {
                    _currentWaveIndex++;

                    if (HasMoreMonsterWaves)
                    {
                        ColoredConsole.WriteLine("The heroes won this monster wave!", ConsoleColor.Green);
                        Monsters = MonsterWaves[_currentWaveIndex];
                        return false;
                    }
                    else
                    {
                        ColoredConsole.WriteLine("The heroes won, and the Uncoded One was defeated!", ConsoleColor.Green);
                        return true;
                    }
                }

                return false;
            }

            bool MonstersWinningCondition()
            {
                if (Heroes.Units.Count == 0)
                {
                    ColoredConsole.WriteLine("The heroes lost and the Uncoded One's forces have prevailed!", ConsoleColor.Red);
                    return true;
                }

                return false;
            }
            #endregion
        }

        /// <summary>
        /// Retrieves the name of the party parameter.
        /// </summary>
        /// <param name="party">The party whose name must be found.</param>
        /// <returns>Heroes -- if Heroes party;<br />Monsters -- if Monster party;<br />Throws exception -- if invalid party parameter.</returns>
        /// <exception cref="Exception">In case of invalid party input.</exception>
        public string GetBattlePartyName(Party party)
        {
            if (party == Heroes) return "Heroes";
            else if (party == Monsters) return "Monsters";
            else throw new Exception("Can't match this party to retrieve a name!");
        }

        /// <summary>
        /// Retrieves the party object of a specific unit.
        /// </summary>
        /// <param name="unit">The unit whose the party must be found.</param>
        /// <returns>
        /// Heroes party -- if unit contained in heroes party of the battle;<br />
        /// Monster party -- if unit contained in the monsters party of the battle;<br />
        /// null -- if unit is not contained in any of the battle parties.
        /// </returns>
        public Party? GetPartyFor(Character unit)
        {
            if (Heroes.Units.Contains(unit)) return Heroes;
            else if (Monsters.Units.Contains(unit)) return Monsters;
            else return null;
        }

        /// <summary>
        /// Retrieves the enemy party object of a specific unit.
        /// </summary>
        /// <param name="unit">The unit whose the enemy party must be found.</param>
        /// <returns>
        /// Heroes party -- if unit is not contained in heroes party of the battle;<br />
        /// Monster party -- if unit is not contained in the monsters party of the battle;<br />
        /// null -- error case.
        /// </returns>
        public Party? GetEnemyPartyFor(Character unit)
        {
            if (Heroes.Units.Contains(unit)) return Monsters;
            else if (Monsters.Units.Contains(unit)) return Heroes;
            else return null;
        }

        /// <summary>
        /// Gets the player for whom the unit belongs to,.
        /// </summary>
        /// <param name="unit">The unit whose player needs to be found.</param>
        /// <returns>The player/owner of the parameter unit.</returns>
        public IPlayer? GetPlayerFor(Character unit) => GetPartyFor(unit)?.Player;

        /// <summary>
        /// Retrieves all available player console actions based on his/her unit.
        /// </summary>
        /// <param name="playerUnit">Unit that will be used to retrieve the player console actions.</param>
        /// <returns>The available player console actions.</returns>
        public IEnumerable<ActionConsoleMenuItem> GetAvailablePlayerConsoleActions(Character playerUnit)
        {
            var availableActions = new List<ActionConsoleMenuItem>();
            var unitParty = GetPartyFor(playerUnit)!;

            // Add special attack action...
            if (playerUnit.SpecialGearInventory.Count != 0)
            {
                var gearChosen = playerUnit.SpecialGearInventory.ElementAt(Battle.Randomness.Next(0, playerUnit.SpecialGearInventory.Count));
                var specialAttackType = gearChosen.GearAttackType;

                availableActions.Add(new ActionConsoleMenuItem(
                                     new AttackAction(specialAttackType),
                                                      $"Special Attack ({gearChosen.Name} with {specialAttackType.Name})"));
            }

            // Adds standard attack action...
            availableActions.Add(new ActionConsoleMenuItem(
                                 new AttackAction(playerUnit.NormalWeapon),
                                                  $"Standard Attack ({playerUnit.NormalWeapon.Name})"));

            // Adds the equip gear action...
            if (unitParty.UnequippedGear is List<EquippableGearItem> partyGear && partyGear.Count > 0)
            {
                var equipGearAction = new UseInventoryItemAction<EquippableGearItem>(partyGear);
                int gearNum = partyGear.Count;

                availableActions.Add(new ActionConsoleMenuItem(equipGearAction,
                                     $"Equip Gear{(gearNum == 1 ? string.Empty : $" ({gearNum})")}"));
            }

            // Adds the use consumables action...
            if (unitParty.ConsumablesInventory is List<ConsumableItem> partyConsumables
                && partyConsumables.Count > 0)
            {
                var useConsumablesAction = new UseInventoryItemAction<ConsumableItem>(partyConsumables);
                int consumableNum = partyConsumables.Count;

                availableActions.Add(new ActionConsoleMenuItem(useConsumablesAction,
                                     $"Use Consumables{(consumableNum == 1 ? string.Empty : $" ({consumableNum})")}"));
            }

            // Adds the do-nothing action...
            availableActions.Add(new ActionConsoleMenuItem(
                                 new DoNothingAction(), "Do Nothing"));

            return availableActions;
        }

        /// <summary>
        /// Displays the battle status in a formatted way + sections.
        /// </summary>
        /// <param name="unitInTurn">Unit to highlight -- unit order.</param>
        public void DisplayBattleStatus(Character unitInTurn)
        {
            string topLines = "================================ *** BATTLE *** ================================";
            string middleLines = "====================================   VS   ====================================";
            string bottomLines = "==================================== ****** ====================================";
            InfoLog battleLog = new();
            var heroesPlayer = Heroes.Player;
            var monstersPlayer = Monsters.Player;

            battleLog.Append(new Info($"\n{topLines}\n\n", ConsoleColor.Gray));

            battleLog.Append(new Info($"*** The Heroes ***\n", heroesPlayer.PrimaryColor));
            AppendPartyUnitsInfoToLog(Heroes, whitespace: 0);
            battleLog.Append(new Info($"\n>> Heroes' Inventory <<", heroesPlayer.PrimaryColor));
            AppenedPartyInventoryToLog(Heroes, whitespace: 0);

            battleLog.Append(new Info($"\n\n{middleLines}\n\n", ConsoleColor.Gray));

            battleLog.AppendWithinWhitespace(new Info($"*** The Monsters ***\n", monstersPlayer.PrimaryColor), whitespace: 80);
            AppendPartyUnitsInfoToLog(Monsters, whitespace: 80);
            battleLog.Append(new Info($"\n"));
            battleLog.Append(new Info($">> Monsters' Inventory <<", monstersPlayer.PrimaryColor));
            AppenedPartyInventoryToLog(Monsters, whitespace: 80);

            battleLog.Append(new Info($"\n\n{bottomLines}\n\n", ConsoleColor.Gray));
            battleLog.PrintToConsole();

            void AppendPartyUnitsInfoToLog(Party p, int whitespace)
            {
                foreach (Character unit in p.Units)
                {
                    string unitInfo = $"{unit} >> ( {unit.GetHPStatus()} )";
                    var unitInfoColor = unit.Equals(unitInTurn) ? p.Player.SecondaryColor : ConsoleColor.White;
                    bool isUnitBelow25PerHP = unit.IsHPAtOrBelow(percentage: 25);
                    bool isUnitBelow50PerHP = unit.IsHPAtOrBelow(percentage: 50);
                    int currentWhitespace = whitespace;

                    currentWhitespace -= unitInfo.Length;
                    if (isUnitBelow25PerHP)
                    {
                        string hpWarning = $" [ !!! ]\n";

                        currentWhitespace -= (hpWarning.Length - 1);
                        battleLog.Append(new Info($"{unitInfo}", unitInfoColor, currentWhitespace));
                        battleLog.Append(new Info($" [ !!! ]\n", ConsoleColor.DarkRed));
                    }
                    else if (isUnitBelow50PerHP)
                    {
                        string hpWarning = $" [ !! ]\n";

                        currentWhitespace -= (hpWarning.Length - 1);
                        battleLog.Append(new Info($"{unitInfo}", unitInfoColor, currentWhitespace));
                        battleLog.Append(new Info($" [ !! ]\n", ConsoleColor.DarkYellow));
                    }
                    else
                    {
                        battleLog.Append(new Info($"{unitInfo}\n", unitInfoColor, currentWhitespace));
                    }
                }
            }

            void AppenedPartyInventoryToLog(Party p, int whitespace)
            {
                string unequippedGear = IUnitItem.GetGearNamesUnique<EquippableGearItem>(p.UnequippedGear);
                string consumables = IUnitItem.GetGearNamesUnique<ConsumableItem>(p.ConsumablesInventory);

                if (!unequippedGear.Equals(string.Empty))
                    battleLog.Append(new Info($"\n   - Unequipped Gear: {unequippedGear}"));

                if (!consumables.Equals(string.Empty))
                    battleLog.Append(new Info($"\n   - Consumables: {consumables}"));
            }
        }
    }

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
