using GameLibrary.Persistence.Interfaces;
using GameLibrary.Presentation.Helpers;
using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Presentation
{
    internal class SearchMenu
    {
        private readonly PlayerManager _playerManager;
        private readonly ILogger _logger;

        public SearchMenu(PlayerManager playerManager, ILogger logger)
        {
            _playerManager = playerManager ?? throw new ArgumentNullException(nameof(playerManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void ShowSearchMenu()
        {
            while (true)
            {
                Console.WriteLine("========= Search Players =========");
                Console.WriteLine("1. Search by ID");
                Console.WriteLine("2. Search by Username");
                Console.Write("Enter your choice (or 0 to exit): ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        ConsoleHelper.RunRepeated("Search by ID", SearchById, "return to Search Players menu");
                        break;
                    case "2":
                        Console.Clear();
                        ConsoleHelper.RunRepeated("Search by Username", SearchByUsername, "return to Search Players menu");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("\nInvalid choice. Please select 1, 2 or 0.\n");
                        if (ConsoleHelper.WaitForUser())
                            return;
                        break;
                }
            }
        }

        private bool SearchById()
        {
            int playerId = ConsoleHelper.ReadInt("Player ID: ");

            if (playerId <= 0)
            {
                Console.WriteLine("\nPlayer ID must be greater than zero.\n");
                return true;
            }

            Player? player = _playerManager.GetPlayerById(playerId);

            if (player is null)
            {
                Console.WriteLine("No player found with that ID.");
                _logger.LogInfo($"Player search unsuccessful. Player ID: {playerId}.");
                return true;
            }

            DisplayFoundPlayer(player);
            return true;
        }

        private bool SearchByUsername()
        {
            Console.Write("Enter Username: ");
            string username = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("\nUsername cannot be empty.\n");
                return true;
            }

            Player? player = _playerManager.GetPlayerByUsername(username);

            if (player is null)
            {
                Console.WriteLine($"\nNo player found with username '{username}'.\n");
                _logger.LogInfo($"Player search unsuccessful. Username: {username}.");
                return true;
            }

            DisplayFoundPlayer(player);
            return true;
        }

        private void DisplayFoundPlayer(Player player)
        {
            Console.WriteLine($"\nPlayer found: {player}");
            _logger.LogInfo($"Player search successful. Player ID: {player.PlayerId}.");
            ConsoleHelper.DisplayPlayerStats(player);
        }
    }
}
