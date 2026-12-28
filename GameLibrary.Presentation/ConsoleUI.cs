using GameLibrary.Persistence.Interfaces;
using GameLibrary.Presentation.Helpers;
using GameLibrary.Services;
using GameLibrary.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Presentation
{
    /// <summary>
    /// Shows the main menu and passes each choice to the matching screen.
    /// </summary>
    internal class ConsoleUI
    {
        private readonly PlayerManager _playerManager;
        private readonly Services.GameLibrary _gameLibrary;
        private readonly ILogger _logger;
        private readonly PlayerMenu _playerMenu;
        private readonly SearchMenu _searchMenu;
        private readonly ReportMenu _reportMenu;

        /// <summary>
        /// Initialises the main console interface with the required services
        /// and creates the corresponding sub-menus.
        /// </summary>
        /// <param name="playerManager">The service responsible for managing players.</param>
        /// <param name="gameLibrary">The library containing the available games.</param>
        /// <param name="logger">The service responsible for application logging.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when any required service is null.
        /// </exception>
        public ConsoleUI(PlayerManager playerManager, Services.GameLibrary gameLibrary, ILogger logger)
        {
            _playerManager = playerManager ?? throw new ArgumentNullException(nameof(playerManager));
            _gameLibrary = gameLibrary ?? throw new ArgumentNullException(nameof(gameLibrary));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _playerMenu = new PlayerMenu(playerManager, gameLibrary, logger);
            _searchMenu = new SearchMenu(playerManager, logger);
            _reportMenu = new ReportMenu(playerManager, gameLibrary, logger);
        }

        /// <summary>
        /// Runs the main menu until the user chooses to exit.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                ShowMainMenu();

                // Reject non-numeric input before checking the menu choice.
                if (!int.TryParse(Console.ReadLine()?.Trim(), out int choice))
                {
                    ConsoleHelper.ShowMessage("Please enter a valid number.");
                    ConsoleHelper.WaitForMainMenu();
                    continue;
                }        

                switch (choice)
                {
                    case 1:
                        Console.Clear();
                        _playerMenu.ShowAddPlayer();
                        break;
                    case 2:
                        Console.Clear();
                        DisplayGames();
                        break;
                    case 3:
                        Console.Clear();
                        DisplayPlayers();
                        break;
                    case 4:
                        Console.Clear();
                        _playerMenu.ShowManageMenu();
                        break;
                    case 5:
                        Console.Clear();
                        _searchMenu.ShowSearchMenu();
                        break;
                    case 6:
                        Console.Clear();
                        _reportMenu.GenerateMostActiveReport();
                        break;
                    case 7:
                        Console.Clear();
                        _reportMenu.ShowTopScoreMenu();
                        break;
                    case 8:
                        Console.Clear();
                        ConsoleHelper.ShowMessage("Thank you for using the Game Library & Player Stats Manager. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("\n====================================================");
                        Console.WriteLine("     Please enter a valid choice from the menu.");
                        Console.WriteLine("====================================================");
                        ConsoleHelper.WaitForMainMenu();
                        break;
                }
            }
        }

        /// <summary>
        /// Clears the screen and displays the main menu options.
        /// </summary>
        private void ShowMainMenu()
        {
            Console.Clear();

            Console.WriteLine("==========================================================");
            Console.WriteLine("   Welcome to the Game Library & Player Stats Manager!");
            Console.WriteLine("==========================================================");
            Console.WriteLine("1. Add Player");
            Console.WriteLine("2. List All Games");
            Console.WriteLine("3. List All Players");
            Console.WriteLine("4. Manage Players");
            Console.WriteLine("5. Search Players");
            Console.WriteLine("6. Generate Most Active Players Report");
            Console.WriteLine("7. Generate Top Score Report");
            Console.WriteLine("8. Exit");
            Console.Write("\nEnter your choice: ");
        }

        /// <summary>
        /// Lists all games in the game library.
        /// </summary>
        private void DisplayGames()
        {
            Console.WriteLine("========================== All games ===========================");

            foreach (var game in _gameLibrary.GetAllGames())
                Console.WriteLine($" {game}");

            Console.WriteLine("================================================================");
            _logger.LogInfo("Displayed all games in the game library.");
            ConsoleHelper.WaitForMainMenu();
        }

        /// <summary>
        /// Lists all registered players, or says if there are none.
        /// </summary>
        private void DisplayPlayers()
        {
            Console.WriteLine("============ All players ============");

            if (!_playerManager.GetAllPlayers().Any())
            {
                ConsoleHelper.ShowMessage("No players are registered.");
                _logger.LogInfo("No Players registered to display.");
            }
            else
            {
                foreach (var player in _playerManager.GetAllPlayers())
                    Console.WriteLine($"  {player}");
                
                _logger.LogInfo("Displayed all registered players.");
                Console.WriteLine("===================================");
            }
            
            ConsoleHelper.WaitForMainMenu();
        }
    }

}


