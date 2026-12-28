using GameLibrary.Persistence.Interfaces;
using GameLibrary.Presentation.Helpers;
using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Presentation
{
    /// <summary>
    /// Handles player management operations, including registration,
    /// username changes, player removal and gameplay statistics.
    /// </summary>
    internal class PlayerMenu
    {
        private readonly PlayerManager _playerManager;
        private readonly Services.GameLibrary _gameLibrary;
        private readonly ILogger _logger;

        /// <summary>
        /// Initialises the menu with the player manager, game library
        /// and application logger.
        /// </summary>
        /// <param name="playerManager">Manages player records.</param>
        /// <param name="gameLibrary">Provides access to available games.</param>
        /// <param name="logger">Records application events and errors.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when any required dependency is null.
        /// </exception>
        public PlayerMenu(PlayerManager playerManager, Services.GameLibrary gameLibrary,
            ILogger logger)
        {
            _playerManager = playerManager ?? throw new ArgumentNullException(nameof(playerManager));
            _gameLibrary = gameLibrary ?? throw new ArgumentNullException(nameof(gameLibrary));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Displays the Add Player screen until the user returns.
        /// </summary>
        public void ShowAddPlayer() =>
            ConsoleHelper.RunRepeated("Add Player", ProcessAddPlayer);

        /// <summary>
        /// Displays the player management menu and handles user selections.
        /// </summary>
        public void ShowManageMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("========= Manage Players =========");
                Console.WriteLine("1. Record Gameplay Statistics");
                Console.WriteLine("2. Update Gameplay Statistics");
                Console.WriteLine("3. Change Username");
                Console.WriteLine("4. Remove Player");
                Console.WriteLine("0. Main Menu");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        ConsoleHelper.RunUntilBack("Record Gameplay Statistics", RecordGameplayStats);
                        break;
                    case "2":
                        Console.Clear();
                        ConsoleHelper.RunUntilBack("Update Gameplay Statistics", UpdateGameplayStats);
                        break;
                    case "3":
                        Console.Clear();
                        ConsoleHelper.RunRepeated("Change Username", ProcessChangeUsername, "go back");
                        break;
                    case "4":
                        Console.Clear();
                        ConsoleHelper.RunUntilBack("Remove Player", RemovePlayer);
                        break;
                    case "0":
                        return;
                    default:
                        ConsoleHelper.ShowMessage("Invalid choice. Please select (1-4) or 0.");
                        if (ConsoleHelper.WaitForUser())
                            return;
                        break;
                }
            }
        }

        /// <summary>
        /// Processes player registration and returns whether the operation should continue.
        /// </summary>
        private bool ProcessAddPlayer()
        {
            Console.Write("Enter username (or 0 to cancel): ");
            string username = (Console.ReadLine() ?? "").Trim();

            if (username == "0")
                return false;

            // Validate the username before attempting to register the player.
            string? error = ConsoleHelper.GetUsernameError(username);
            if (error is not null)
            {
                ConsoleHelper.ShowMessage(error);
                return true;
            }

            try
            {
                // Register the player and display the result.
                Player newPlayer = _playerManager.AddPlayer(username);
                ConsoleHelper.ShowMessage($"Player added successfully!\n    {newPlayer}");

                // Log the successful registration.
                _logger.LogInfo($"Player added: {newPlayer.Username} (ID: {newPlayer.PlayerId})");
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.ShowMessage($"Unable to add player: {ex.Message}");
                _logger.LogError($"Unable to add player: {ex.Message}");
            }

            return true;
        }

        /// <summary>
        /// Finds a player by ID and processes a username change.
        /// </summary>
        private bool ProcessChangeUsername()
        {
            // Find the player whose username will be changed.
            Player? player = FindPlayerById();
            if (player is null)
                return true;

            Console.Write($"For player '{player.Username}' enter new username (or 0 to cancel): ");
            string username = (Console.ReadLine() ?? "").Trim();

            if (username == "0")
                return false;

            // Validate the new username before updating the player.
            string? error = ConsoleHelper.GetUsernameError(username);
            if (error is not null)
            {
                ConsoleHelper.ShowMessage(error);
                return true;
            }

            // Keep the existing username for the confirmation message and log.
            string oldName = player.Username;

            try
            {
                _playerManager.ChangeUsername(player.PlayerId, username);
                ConsoleHelper.ShowMessage($"Changed username from {oldName} to {player.Username}");
                _logger.LogInfo($"Player with ID {player.PlayerId} changed username from {oldName} to {player.Username}.");
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.ShowMessage($"Unable to change username: {ex.Message}");
                _logger.LogError($"Unable to change username: {ex.Message}");
            }

            return true;
        }

        /// <summary>
        /// Removes a selected player after confirmation.
        /// </summary>
        private void RemovePlayer()
        {
            // Find the player to remove.
            Player? player = FindPlayerById();
            if (player is null)
                return;

            // Ask for confirmation before removing the player.
            if (!ConsoleHelper.ConfirmAction($"Do you want to remove player '{player.Username}'"))
            {
                ConsoleHelper.ShowMessage("Cancelled.");
                return;
            }

            // Store the player's details before removal for the confirmation message and log.
            int playerId = player.PlayerId;
            string username = player.Username;

            if (_playerManager.RemovePlayer(playerId))
            {
                ConsoleHelper.ShowMessage($"Player '{username}' was successfully removed.");
                _logger.LogInfo($"Removed player with ID {playerId} and username '{username}'.");
            }
            else
            {
                ConsoleHelper.ShowMessage("Unable to remove player.");
                _logger.LogError($"Unable to remove player with ID {playerId}.");
            }
        }

        /// <summary>
        /// Records gameplay statistics for a selected player and game.
        /// </summary>
        private void RecordGameplayStats()
        {
            // Find the player and game for which statistics will be recorded.
            Player? player = FindPlayerById();
            if (player is null)
                return;

            Game? game = SelectGame();
            if (game is null)
                return;

            // Prevent recording duplicate statistics for the same game.
            if (player.HasStatsForGame(game.GameId))
            {
                ConsoleHelper.ShowMessage("Player already has stats recorded for this game.");
                return;
            }

            // Collect and validate gameplay hours and score.
            double? hours = ConsoleHelper.ReadPositiveHours("Hours Played: ");
            if (hours is null)
                return;

            int? score = ConsoleHelper.ReadNonNegativeScore("Score: ");
            if (score is null)
                return;

            try
            {
                player.RecordStats(game.GameId, hours.Value, score.Value);
                ConsoleHelper.ShowMessage("Gameplay statistics recorded successfully.");
                ConsoleHelper.DisplayPlayerStats(player);
                _logger.LogInfo($"Gameplay recorded for player ID {player.PlayerId}, game ID {game.GameId}.");
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.ShowMessage($"Unable to record gameplay: {ex.Message}");
                _logger.LogError($"Unable to record gameplay for player ID {player.PlayerId}, game ID {game.GameId}: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates existing gameplay statistics for a selected player and game.
        /// </summary>
        private void UpdateGameplayStats()
        {
            // Find the player and game whose statistics will be updated.
            Player? player = FindPlayerById();
            if (player is null)
                return;

            Game? game = SelectGame();
            if (game is null)
                return;

            // Check that statistics already exist for the selected game.
            if (!player.HasStatsForGame(game.GameId))
            {
                ConsoleHelper.ShowMessage("No existing statistics found for this game to update.");
                return;
            }

            // Collect and validate additional gameplay hours and the new score.
            double? hours = ConsoleHelper.ReadPositiveHours("Additional Hours Played: ");
            if (hours is null)
                return;

            int? score = ConsoleHelper.ReadNonNegativeScore("New Score: ");
            if (score is null)
                return;

            // Update the existing statistics and check whether a new high score was achieved.
            if (!player.UpdateStats(game.GameId, hours.Value, score.Value, out bool newHighScore))
            {
                ConsoleHelper.ShowMessage("Failed to update gameplay statistics. No existing statistics found.");
                return;
            }

            ConsoleHelper.ShowMessage(newHighScore
                ? "Gameplay statistics updated successfully. New personal high score achieved!"
                : "Gameplay statistics updated successfully, but personal high score not beaten.");

            ConsoleHelper.DisplayPlayerStats(player);
            _logger.LogInfo($"Gameplay updated for player ID {player.PlayerId}, game ID {game.GameId}.");
        }

        /// <summary>
        /// Displays the available games and returns the selected game.
        /// </summary>
        /// <returns>The selected game, or null if the ID is invalid.</returns>
        private Game? SelectGame()
        {
            Console.WriteLine("\n========= Games =========");

            // Display the available games.
            foreach (var game in _gameLibrary.GetAllGames())
                Console.WriteLine($"{game.GameId}. {game.Title}");

            // Retrieve the selected game using its ID.
            Game? selected = _gameLibrary.GetGameById(ConsoleHelper.ReadInt("Game ID: "));

            if (selected is null)
                ConsoleHelper.ShowMessage("Invalid Game ID. Please select a game from the list.");

            return selected;
        }

        /// <summary>
        /// Finds and returns a player using their ID.
        /// </summary>
        /// <returns>The matching player, or null if no player is found.</returns>
        private Player? FindPlayerById()
        {
            // Read and validate the player ID.
            int playerId = ConsoleHelper.ReadInt("Player ID: ");

            if (playerId <= 0)
            {
                ConsoleHelper.ShowMessage("Player ID must be greater than zero.");
                return null;
            }

            // Retrieve the player using the ID.
            Player? player = _playerManager.GetPlayerById(playerId);

            if (player is null)
            {
                ConsoleHelper.ShowMessage("No player found with that ID.");
            }

            return player;
        }
    }
}

