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
        private readonly ReportFactory _reportFactory;

        public ConsoleUI(PlayerManager playerManager, Services.GameLibrary gameLibrary, ILogger logger)
        {
            this._playerManager = playerManager ?? throw new ArgumentNullException(nameof(playerManager));
            this._gameLibrary = gameLibrary ?? throw new ArgumentNullException(nameof(gameLibrary));
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this._reportFactory = new ReportFactory();
        }

        public void Start()
        {
            while (true)
            {

                ShowMainMenu();

                // Check whether the user entered a valid number.
                if (!int.TryParse(Console.ReadLine()?.Trim(), out int choice))
                {

                    Console.WriteLine("\n[Error] Please enter a valid number.");
                    ConsoleHelper.PromptGoBack();
                    continue;
                }

                // Check whether the selected menu option is within the available range.
                if (choice < 1 || choice > 8)
                {
                    Console.WriteLine("\n[Error] Please enter a valid choice (1-8).");
                    ConsoleHelper.PromptGoBack();
                    continue;
                }

                Console.Clear();

                // Execute the selected menu option.
                switch (choice)
                {
                    case 1:
                        HandleAddPlayer();
                        break;
                    case 2:
                        // Display all games available in the game library.
                        Console.WriteLine("========= All games =========");
                        foreach (var game in _gameLibrary.GetAllGames())
                        {
                            Console.WriteLine(game);
                        }
                        _logger.LogInfo("Displayed all games in the game library.");
                        ConsoleHelper.PromptGoBack();
                        break;
                    case 3:
                        // Display all registered players.
                        Console.WriteLine("========= All players =========");
                        if (!_playerManager.GetAllPlayers().Any())
                        {
                            Console.WriteLine("No players are registered.");
                            _logger.LogInfo("No Players registered to display.");
                        }
                        else
                        {
                            foreach (var player in _playerManager.GetAllPlayers())
                            {

                                Console.WriteLine(player);
                            }
                            _logger.LogInfo("Displayed all registered players.");
                        }
                        ConsoleHelper.PromptGoBack();
                        break;
                    case 4:
                        HandleManagePlayers();
                        break;
                    case 5:
                        HandleSearchPlayers();
                        break;
                    case 6:
                        HandleMostActiveReport();
                        ConsoleHelper.PromptGoBack();
                        break;
                    case 7:
                        // Allow the user to select a game and generate its top score report.
                        HandleTopScoreReport();
                        break;
                    case 8:
                        Console.WriteLine("Thank you for using the Game Library & Player Stats Manager. Goodbye!");
                        return;


                }
            }
        }

        private void ShowMainMenu()
        {
            Console.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine("   Welcome to the Game Library & Players Stat Manager!");
            Console.WriteLine("====================================");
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

        private void HandleAddPlayer()
        {
            while (true)
            {
                Console.WriteLine("========= Add Player =========");

                Console.Write("Enter username (or 0 to cancel): ");
                string username = (Console.ReadLine() ?? "").Trim();

                if (username == "0")
                    return;

                string? error = ConsoleHelper.GetUsernameError(username);


                if (error is not null)
                {
                    Console.WriteLine($"\n{error}\n");
                }
                else
                {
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

                }

                if (ConsoleHelper.WaitForUser())
                {
                    return;
                }
            }
        }

        private void HandleSearchPlayers()
        {
            while (true)
            {
                // Display the available player search options.
                Console.WriteLine("========= Search Players =========");
                Console.WriteLine("1. Search by ID");
                Console.WriteLine("2. Search by Username");
                Console.Write("Enter your choice (or 0 to exit): ");

                string choice = Console.ReadLine()?.Trim() ?? "";


                // Execute the selected search option.
                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        HandleSearchPlayerById();
                        break;

                    case "2":
                        Console.Clear();
                        HandleSearchPlayerByUsername();
                        break;

                    case "0":
                        // Return to the main menu.
                        return;

                    default:
                        Console.WriteLine("\nInvalid choice. Please select 1, 2 or 0.\n");
                        if (ConsoleHelper.WaitForUser())
                            return;
                        break;
                }
            }
        }

        private void HandleSearchPlayerByUsername()
        {
            while (true)
            {
                Console.WriteLine("========= Search by Username =========");

                // Get and validate username
                Console.Write("Enter Username: ");
                string username = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(username))
                {
                    Console.WriteLine("\nUsername cannot be empty.\n");

                    if (ConsoleHelper.WaitForUser())
                        return;

                    continue;
                }

                // Search for player
                Player? player = _playerManager.GetPlayerByUsername(username);

                if (player == null)
                {
                    Console.WriteLine($"\nNo player found with username '{username}'.\n");
                    _logger.LogInfo($"Player search unsuccessful. Username: {username}.");
                    if (ConsoleHelper.WaitForUser())
                        return;

                    continue;
                }

                // Display search result
                Console.WriteLine($"\nPlayer found: {player}");
                _logger.LogInfo($"Player search successful. Username: {username}.");
                ConsoleHelper.DisplayPlayerStats(player);

                // Wait for user
                if (ConsoleHelper.WaitForUser())
                    return;
            }
        }

        private void HandleSearchPlayerById()
        {
            while (true)
            {
                Console.WriteLine("========= Search by ID =========");

                // Get and validate Player ID
                int playerId = ConsoleHelper.ReadInt("Enter Player ID: ");

                if (playerId <= 0)
                {
                    Console.WriteLine("\nPlayer ID must be greater than zero.\n");

                    if (ConsoleHelper.WaitForUser())
                        return;

                    continue;
                }

                // Search for player
                Player? player = _playerManager.GetPlayerById(playerId);

                if (player == null)
                {
                    Console.WriteLine($"\nPlayer not found for ID '{playerId}'.\n");
                    _logger.LogInfo($"Player search unsuccessful. Player ID: {playerId}.");
                    if (ConsoleHelper.WaitForUser())
                        return;

                    continue;
                }

                // Display search result
                Console.WriteLine($"\nPlayer found: {player}");
                _logger.LogInfo($"Player search successful. Player ID: {playerId}.");
                // Display the player's statistics

                ConsoleHelper.DisplayPlayerStats(player);

                // Wait for user
                if (ConsoleHelper.WaitForUser())
                    return;
            }
        }

        private void HandleTopScoreReport()
        {
            while (true)
            {
                Console.WriteLine("========= Top Score Report for Game =========");

                // Check whether players exist
                if (!_playerManager.GetAllPlayers().Any())
                {
                    Console.WriteLine("\nNo players available to generate a report.");

                    ConsoleHelper.PromptGoBack();
                    return;

                }

                // Display available games
                foreach (var game in _gameLibrary.GetAllGames())
                {
                    Console.WriteLine($"{game.GameId}. {game.Title}");
                }

                // Get Game ID
                int selectedGameId = ConsoleHelper.ReadInt("Enter Game ID to generate report (or 0 to cancel): ");

                if (selectedGameId == 0)
                    return;

                //Validate Game ID
                Game? selectedGame = _gameLibrary.GetGameById(selectedGameId);

                if (selectedGame == null)
                {
                    Console.WriteLine("\nInvalid Game ID. Please select a game from the list.");

                    if (ConsoleHelper.WaitForUser())
                        return;

                    continue;
                }

                //Generate report
                IReport report = _reportFactory.CreateReport(ReportType.TopScore, _playerManager.GetAllPlayers(), selectedGameId, _gameLibrary);

                var sortedPlayers = report.GenerateReport();

                if (!sortedPlayers.Any())
                {
                    Console.WriteLine("No players have recorded statistics for this game.");
                    if (ConsoleHelper.WaitForUser())
                    return;
                }

                ConsoleHelper.DisplayReport( sortedPlayers, $"Top High Scores for Game: {selectedGame.Title}", selectedGameId);

                _logger.LogInfo($"Top score report generated for game {selectedGame.Title}.");

                //Wait for user
                if (ConsoleHelper.WaitForUser())
                    return;
            }
        }

        private void HandleMostActiveReport() 
        {
            // Generate a report ranking players by total gameplay hours.
            IReport report = _reportFactory.CreateReport(ReportType.MostActive, _playerManager.GetAllPlayers());

            var sortedPlayers = report.GenerateReport();
            if (!sortedPlayers.Any())
            {
                Console.WriteLine("No players are registered.");
              
                return;
            }

            ConsoleHelper.DisplayReport(sortedPlayers, "Most Active Players");

            _logger.LogInfo("Most active players report generated.");
            
        }

        private void HandleManagePlayers()
        {
            while (true)
            {
                // Display the available player search options.
                Console.WriteLine("========= Manage Players =========");
                Console.WriteLine("1. Record Gameplay Statistics");
                Console.WriteLine("2. Update Gameplay Statistics");
                Console.WriteLine("3. Change Username");
                Console.WriteLine("4. Remove Player");
                Console.WriteLine("0. Main Menu");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine()?.Trim() ?? "";


                // Execute the selected search option.
                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        HandleRecordGameplayStats();
                        break;

                    case "2":
                        Console.Clear();
                        HandleUpdateGameplayStats();
                        break;

                    case "3":
                        Console.Clear();
                        HandleChangeUsername();
                        break;

                    case "4":
                        Console.Clear();
                        HandleRemovePlayer();
                        break;

                    case "0":
                        // Return to the main menu.
                        return;

                    default:
                        Console.WriteLine("\nInvalid choice. Please select (1-4) or 0.\n");
                        if (ConsoleHelper.WaitForUser())
                            return;
                        break;
                }
            }
        }

        private void HandleRecordGameplayStats()
        {
            while (true)
            {
                Console.WriteLine("========= Record Gameplay Statistics =========");

                // Get player ID
                int playerId = ConsoleHelper.ReadInt("Player ID: ");

                if (playerId <= 0)
                {
                    Console.WriteLine("\nPlayer ID must be greater than zero.\n");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                Player? player = _playerManager.GetPlayerById(playerId);

                if (player == null)
                {
                    Console.WriteLine("No player found with that ID.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                // Validate game ID
                int gameId = ConsoleHelper.ReadInt("Game ID (1. Shiva, 2. Star Crusher): ");

                if (gameId != 1 && gameId != 2)
                {
                    Console.WriteLine("Invalid Game ID. Please enter 1 or 2.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                // Check existing gameplay statistics
                if (player.HasStatsForGame(gameId))
                {
                    Console.WriteLine("Player already has stats recorded for this game.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                // Get and validate hours
                double hours = ConsoleHelper.ReadDouble("Hours Played: ");

                if (hours <= 0)
                {
                    Console.WriteLine("Hours played must be greater than zero.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                // Get and validate score
                int score = ConsoleHelper.ReadInt("Score: ");

                if (score < 0)
                {
                    Console.WriteLine("Score cannot be negative.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                // Record gameplay
                try
                {
                    player.RecordStats(gameId, hours, score);

                    Console.WriteLine("\nGameplay statistics recorded successfully.");
                    ConsoleHelper.DisplayPlayerStats(player);

                    _logger.LogInfo($"Gameplay recorded for player ID {playerId}, game ID {gameId}.");

                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Unable to record gameplay: {ex.Message}");
                }

                if (ConsoleHelper.WaitForUser("go back"))
                    return;
            }

        }

        private void HandleUpdateGameplayStats()
        {
            while (true)
            {
                Console.WriteLine("========= Update Gameplay Statistics =========");

                // Get player ID
                int playerId = ConsoleHelper.ReadInt("Player ID: ");

                if (playerId <= 0)
                {
                    Console.WriteLine("\nPlayer ID must be greater than zero.\n");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                Player? player = _playerManager.GetPlayerById(playerId);

                if (player == null)
                {
                    Console.WriteLine("No player found with that ID.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                // Validate game ID
                int gameId = ConsoleHelper.ReadInt("Game ID (1. Shiva, 2. Star Crusher): ");

                if (gameId != 1 && gameId != 2)
                {
                    Console.WriteLine("Invalid Game ID. Please enter 1 or 2.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                // Check existing gameplay statistics
                if (!player.HasStatsForGame(gameId))
                {
                    Console.WriteLine("No existing statistics found for this game to update.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                // Get and validate additional hours
                double hours = ConsoleHelper.ReadDouble("Additional Hours Played: ");

                if (hours <= 0)
                {
                    Console.WriteLine("Additional hours must be greater than zero.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                // Get and validate new score
                int score = ConsoleHelper.ReadInt("New Score: ");

                if (score < 0)
                {
                    Console.WriteLine("Score cannot be negative.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                // Update gameplay statistics
                bool updated = player.UpdateStats(gameId, hours, score, out bool newHighScore);

                if (!updated)
                {
                    Console.WriteLine("Failed to update gameplay statistics. No existing statistics found.");
                    if (ConsoleHelper.WaitForUser("go back"))
                        return;
                    continue;
                }

                if (newHighScore)
                {
                    Console.WriteLine("\nGameplay statistics updated successfully. New personal high score achieved!");

                }
                else
                {
                    Console.WriteLine("\nGameplay statistics updated successfully, but personal high score not beaten.");
                }

                ConsoleHelper.DisplayPlayerStats(player);
                _logger.LogInfo($"Gameplay updated for player ID {playerId}, game ID {gameId}.");

                if (ConsoleHelper.WaitForUser("go back"))
                    return;
            }
        }

        private void HandleChangeUsername() 
        {
            

            while (true)
            {
                Console.WriteLine("========= Change Username =========");

                // Get player ID
                int playerId = ConsoleHelper.ReadInt("Player ID: ");

                if (playerId <= 0)
                {
                    Console.WriteLine("\nPlayer ID must be greater than zero.\n");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                Player? player = _playerManager.GetPlayerById(playerId);

                if (player == null)
                {
                    Console.WriteLine("No player found with that ID.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                string oldName = player.Username;

                Console.Write("Enter username (or 0 to cancel): ");
                string username = (Console.ReadLine() ?? "").Trim();

                if (username == "0")
                    return;

                string? error = ConsoleHelper.GetUsernameError(username);


                if (error is not null)
                {
                    Console.WriteLine($"\n{error}\n");
                }
                else
                {
                    try
                    {
                        _playerManager.ChangeUsername(playerId,username);
                        Console.WriteLine($"\nChanged username from {oldName} to {player.Username}\n");
                        _logger.LogInfo($"Player with ID {player.PlayerId} changed username from {oldName} to {player.Username}.");
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"\nUnable to change username: {ex.Message}\n");
                    }

                }

                if (ConsoleHelper.WaitForUser("go back"))
                {
                    return;
                }
            }
        }

        private void HandleRemovePlayer() 
        {
            while (true)
            {
                Console.WriteLine("========= Remove Player =========");

                // Get player ID
                int playerId = ConsoleHelper.ReadInt("Player ID: ");

                if (playerId <= 0)
                {
                    Console.WriteLine("\nPlayer ID must be greater than zero.\n");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                Player? player = _playerManager.GetPlayerById(playerId);

                if (player == null)
                {
                    Console.WriteLine("No player found with that ID.");

                    if (ConsoleHelper.WaitForUser("go back"))
                        return;

                    continue;
                }

                if (ConsoleHelper.ConfirmAction($"Do you want to remove player '{player.Username}'"))
                {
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
                else
                {
                    Console.WriteLine("\nCancelled.\n");
                }

                if (ConsoleHelper.WaitForUser("go back"))
                {
                    return;
                }
            }
        }



    }
}
