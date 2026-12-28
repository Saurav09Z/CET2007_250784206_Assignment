using GameLibrary.Persistence.Interfaces;
using GameLibrary.Presentation.Helpers;
using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Presentation
{
    /// <summary>
    /// Handles player searches by ID and username and displays the results.
    /// </summary>
    internal class SearchMenu
    {
        private readonly PlayerManager _playerManager;
        private readonly ILogger _logger;

        /// <summary>
        /// Initialises the search menu with the player manager and logger.
        /// </summary>
        /// <param name="playerManager">Provides access to player records.</param>
        /// <param name="logger">Records player search events.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when either dependency is null.
        /// </exception>
        public SearchMenu(PlayerManager playerManager, ILogger logger)
        {
            _playerManager = playerManager ?? throw new ArgumentNullException(nameof(playerManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Displays the player search menu and handles user selections.
        /// </summary>
        public void ShowSearchMenu()
        {
            while (true)
            {
                Console.WriteLine("========= Search Players =========");
                Console.WriteLine("1. Search by ID");
                Console.WriteLine("2. Search by Username");
                Console.Write("Enter your choice (or 0 to Go Back): ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                // Handle the selected search option.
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
                        ConsoleHelper.ShowMessage("Invalid choice. Please select 1, 2 or 0.");
                        if (ConsoleHelper.WaitForUser())
                            return;
                        break;
                }
            }
        }

        /// <summary>
        /// Searches for a player using their ID.
        /// </summary>
        private bool SearchById()
        {
            // Read and validate the player ID.
            int playerId = ConsoleHelper.ReadInt("Player ID: ");

            if (playerId <= 0)
            {
                ConsoleHelper.ShowMessage("Player ID must be greater than zero.");
                return true;
            }

            // Search for the player using their ID.
            Player? player = _playerManager.GetPlayerById(playerId);

            if (player is null)
            {
                ConsoleHelper.ShowMessage("No player found with that ID.");
                _logger.LogInfo($"Player search unsuccessful. Player ID: {playerId}.");
                return true;
            }

            DisplayFoundPlayer(player);
            return true;
        }

        /// <summary>
        /// Searches for a player using their username.
        /// </summary>
        private bool SearchByUsername()
        {
            // Read and validate the username.
            Console.Write("Enter Username: ");
            string username = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(username))
            {
                ConsoleHelper.ShowMessage("Username cannot be empty.");
                return true;
            }

            // Search for the player using their username.
            Player? player = _playerManager.GetPlayerByUsername(username);

            if (player is null)
            {
                ConsoleHelper.ShowMessage($"No player found with username '{username}'.");
                _logger.LogInfo($"Player search unsuccessful. Username: {username}.");
                return true;
            }

            DisplayFoundPlayer(player);
            return true;
        }

        /// <summary>
        /// Displays the details and gameplay statistics of a found player.
        /// </summary>
        private void DisplayFoundPlayer(Player player)
        {
            ConsoleHelper.ShowMessage($"Player found: {player}");

            // Log the successful search.
            _logger.LogInfo($"Player search successful. Player ID: {player.PlayerId}.");

            ConsoleHelper.DisplayPlayerStats(player);
        }
    }
}
