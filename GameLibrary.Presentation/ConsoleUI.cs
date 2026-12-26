using GameLibrary.Persistence.Interfaces;
using GameLibrary.Presentation.Helpers;
using GameLibrary.Services;
using GameLibrary.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Presentation
{
    internal class ConsoleUI
    {
        private readonly PlayerManager _playerManager;
        private readonly Services.GameLibrary _gameLibrary;
        private readonly ILogger _logger;
        private readonly PlayerMenu _playerMenu;
        private readonly SearchMenu _searchMenu;
        private readonly ReportMenu _reportMenu;


        public ConsoleUI(PlayerManager playerManager, Services.GameLibrary gameLibrary, ILogger logger)
        {
            _playerManager = playerManager ?? throw new ArgumentNullException(nameof(playerManager));
            _gameLibrary = gameLibrary ?? throw new ArgumentNullException(nameof(gameLibrary));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _playerMenu = new PlayerMenu(playerManager, gameLibrary, logger);
            _searchMenu = new SearchMenu(playerManager, logger);
            _reportMenu = new ReportMenu(playerManager, gameLibrary, logger);
        }

        public void Run()
        {
            while (true)
            {
                ShowMainMenu();

                if (!int.TryParse(Console.ReadLine()?.Trim(), out int choice))
                {
                    Console.WriteLine("\n[Error] Please enter a valid number.");
                    ConsoleHelper.WaitForMainMenu();
                    continue;
                }

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        _playerMenu.ShowAddPlayer();
                        break;
                    case 2:
                        DisplayGames();
                        break;
                    case 3:
                        DisplayPlayers();
                        break;
                    case 4:
                        _playerMenu.ShowManageMenu();
                        break;
                    case 5:
                        _searchMenu.ShowSearchMenu();
                        break;
                    case 6:
                        _reportMenu.GenerateMostActiveReport();
                        break;
                    case 7:
                        _reportMenu.ShowTopScoreMenu();
                        break;
                    case 8:
                        Console.WriteLine("Thank you for using the Game Library & Player Stats Manager. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("====================================================");
                        Console.WriteLine("[Error] Please enter a valid choice from the menu.");
                        Console.WriteLine("====================================================");
                        ConsoleHelper.WaitForMainMenu();
                        break;
                }
            }
        }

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

        private void DisplayGames()
        {
            Console.WriteLine("========= All games =========");

            foreach (var game in _gameLibrary.GetAllGames())
                Console.WriteLine(game);

            _logger.LogInfo("Displayed all games in the game library.");
            ConsoleHelper.WaitForMainMenu();
        }

        private void DisplayPlayers()
        {
            Console.WriteLine("========= All players =========");

            if (!_playerManager.GetAllPlayers().Any())
            {
                Console.WriteLine("No players are registered.");
                _logger.LogInfo("No Players registered to display.");
            }
            else
            {
                foreach (var player in _playerManager.GetAllPlayers())
                    Console.WriteLine(player);

                _logger.LogInfo("Displayed all registered players.");
            }

            ConsoleHelper.WaitForMainMenu();
        }
    }

}


