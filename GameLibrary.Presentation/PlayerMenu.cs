using GameLibrary.Persistence.Interfaces;
using GameLibrary.Presentation.Helpers;
using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Presentation
{
    internal class PlayerMenu
    {
        private readonly PlayerManager _playerManager;
        private readonly Services.GameLibrary _gameLibrary;
        private readonly ILogger _logger;
        

        public PlayerMenu(PlayerManager playerManager, Services.GameLibrary gameLibrary,
            ILogger logger)
        {
            _playerManager = playerManager ?? throw new ArgumentNullException(nameof(playerManager));
            _gameLibrary = gameLibrary ?? throw new ArgumentNullException(nameof(gameLibrary));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        }

        public void ShowAddPlayer() =>
            ConsoleHelper.RunRepeated("Add Player", ProcessAddPlayer);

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
                        Console.WriteLine("\nInvalid choice. Please select (1-4) or 0.\n");
                        if (ConsoleHelper.WaitForUser())
                            return;
                        break;
                }
            }
        }

        private bool ProcessAddPlayer()
        {
            Console.Write("Enter username (or 0 to cancel): ");
            string username = (Console.ReadLine() ?? "").Trim();

            if (username == "0")
                return false;

            string? error = ConsoleHelper.GetUsernameError(username);
            if (error is not null)
            {
                Console.WriteLine($"\n{error}\n");
                return true;
            }

            try
            {
                Player newPlayer = _playerManager.AddPlayer(username);
                Console.WriteLine($"\nAdded: {newPlayer}\n");
                _logger.LogInfo($"Player added: {newPlayer.Username} (ID: {newPlayer.PlayerId})");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"\nUnable to add player: {ex.Message}\n");
            }

            return true;
        }
       
        private bool ProcessChangeUsername()
        {
            Player? player = FindPlayerById();
            if (player is null)
                return true;

            Console.Write("Enter new username (or 0 to cancel): ");
            string username = (Console.ReadLine() ?? "").Trim();

            if (username == "0")
                return false;

            string? error = ConsoleHelper.GetUsernameError(username);
            if (error is not null)
            {
                Console.WriteLine($"\n{error}\n");
                return true;
            }

            string oldName = player.Username;

            try
            {
                _playerManager.ChangeUsername(player.PlayerId, username);
                Console.WriteLine($"\nChanged username from {oldName} to {player.Username}\n");
                _logger.LogInfo($"Player with ID {player.PlayerId} changed username from {oldName} to {player.Username}.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"\nUnable to change username: {ex.Message}\n");
            }

            return true;
        }

        private void RemovePlayer()
        {
            Player? player = FindPlayerById();
            if (player is null)
                return;

            if (!ConsoleHelper.ConfirmAction($"Do you want to remove player '{player.Username}'"))
            {
                Console.WriteLine("\nCancelled.\n");
                return;
            }

            int playerId = player.PlayerId;
            string username = player.Username;

            if (_playerManager.RemovePlayer(playerId))
            {
                Console.WriteLine($"\nPlayer '{username}' was successfully removed.\n");
                _logger.LogInfo($"Removed player with ID {playerId} and username '{username}'.");
            }
            else
            {
                Console.WriteLine("\nUnable to remove player.\n");
            }
        }

        private void RecordGameplayStats()
        {
            Player? player = FindPlayerById();
            if (player is null)
                return;

            Game? game = SelectGame();
            if (game is null)
                return;

            if (player.HasStatsForGame(game.GameId))
            {
                Console.WriteLine("Player already has stats recorded for this game.");
                return;
            }

            double? hours = ConsoleHelper.ReadPositiveHours("Hours Played: ");
            if (hours is null)
                return;

            int? score = ConsoleHelper.ReadNonNegativeScore("Score: ");
            if (score is null)
                return;

            try
            {
                player.RecordStats(game.GameId, hours.Value, score.Value);
                Console.WriteLine("\nGameplay statistics recorded successfully.");
                ConsoleHelper.DisplayPlayerStats(player);
                _logger.LogInfo($"Gameplay recorded for player ID {player.PlayerId}, game ID {game.GameId}.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Unable to record gameplay: {ex.Message}");
            }
        }

        private void UpdateGameplayStats()
        {
            Player? player = FindPlayerById();
            if (player is null)
                return;

            Game? game = SelectGame();
            if (game is null)
                return;

            if (!player.HasStatsForGame(game.GameId))
            {
                Console.WriteLine("No existing statistics found for this game to update.");
                return;
            }

            double? hours = ConsoleHelper.ReadPositiveHours("Additional Hours Played: ");
            if (hours is null)
                return;

            int? score = ConsoleHelper.ReadNonNegativeScore("New Score: ");
            if (score is null)
                return;

            if (!player.UpdateStats(game.GameId, hours.Value, score.Value, out bool newHighScore))
            {
                Console.WriteLine("Failed to update gameplay statistics. No existing statistics found.");
                return;
            }

            Console.WriteLine(newHighScore
                ? "\nGameplay statistics updated successfully. New personal high score achieved!"
                : "\nGameplay statistics updated successfully, but personal high score not beaten.");

            ConsoleHelper.DisplayPlayerStats(player);
            _logger.LogInfo($"Gameplay updated for player ID {player.PlayerId}, game ID {game.GameId}.");
        }

        private Game? SelectGame()
        {
            Console.WriteLine("\n========= Games =========");

            foreach (var game in _gameLibrary.GetAllGames())
                Console.WriteLine($"{game.GameId}. {game.Title}");

            Game? selected = _gameLibrary.GetGameById(ConsoleHelper.ReadInt("\nGame ID: "));

            if (selected is null)
                Console.WriteLine("Invalid Game ID. Please select a game from the list.");

            return selected;
        }
        private Player? FindPlayerById()
        {
            int playerId = ConsoleHelper.ReadInt("Player ID: ");

            if (playerId <= 0)
            {
                Console.WriteLine("\nPlayer ID must be greater than zero.\n");
                return null;
            }

            Player? player = _playerManager.GetPlayerById(playerId);

            if (player is null)
            {
                Console.WriteLine("No player found with that ID.");
                _logger.LogInfo($"Player lookup unsuccessful. Player ID: {playerId}.");
            }

            return player;
        }
    }
}

