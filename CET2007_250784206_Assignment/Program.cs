using Presistence;
using Services;
using System.Numerics;
using System.Text.Json;
using System.Xml.Serialization;
using Presistence.Interfaces;
namespace CET2007_250784206_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create the JsonDatastore for loading and saving data, and Logger to log important
            ILogger logger = Logger.GetInstance();
            IDataStore dataStore = new JsonDataStore();

            logger.LogInfo("Application started.");

            // Create the player manager and game library used throughout the application.
            PlayerManager playerManager = new PlayerManager();
            GameLibary gameLibary = new GameLibary();
            

            // Load previously saved players.
            if (!LoadSavedPlayers(dataStore, playerManager,logger))
                return;

            while (true)
            {


                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("   Welcome to the Game Library & Players Stat Manager!  ");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Add Player");
                Console.WriteLine("2. List All Games");
                Console.WriteLine("3. List All Players");
                Console.WriteLine("4. Record Gameplay Statistics");
                Console.WriteLine("5. Update Gameplay Statistics");
                Console.WriteLine("6. Search Players");
                Console.WriteLine("7. Generate Most Active Players Report");
                Console.WriteLine("8. Generate Top Score Report");
                Console.WriteLine("9. Exit");
                Console.Write("\nEnter your choice: ");

                // Check whether the user entered a valid number.
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {

                    Console.WriteLine("\n[Error] Please enter a valid number.");
                    PromptGoBack();
                    continue;
                }

                // Check whether the selected menu option is within the available range.
                if (choice < 1 || choice > 9)
                {
                    Console.WriteLine("\n[Error] Please enter a valid choice (1-9).");
                    PromptGoBack();
                    continue;
                }

                Console.Clear();

                // Execute the selected menu option.
                switch (choice)
                {
                    case 1:
                        AddPlayer(playerManager, logger);
                        break;
                    case 2:
                        // Display all games available in the game library.
                        Console.WriteLine("========= All games =========");
                        foreach (var game in gameLibary.GetAllGames())
                        {
                            Console.WriteLine(game);
                        }
                        logger.LogInfo("Displayed all games in the game library.");
                        PromptGoBack();
                        break;
                    case 3:
                        // Display all registered players.
                        Console.WriteLine("========= All players =========");
                        foreach (var player in playerManager.GetAllPlayers())
                        {
                            Console.WriteLine(player);
                        }
                        logger.LogInfo("Displayed all registered players.");
                        PromptGoBack();
                        break;
                    case 4:
                        RecordGameplayStats(playerManager, logger);
                        break;
                    case 5:
                        UpdateGameplayStats(playerManager, logger);
                        break;
                    case 6:
                        SearchPlayers(playerManager, logger);
                        break;
                    case 7:
                        // Generate a report ranking players by total gameplay hours.
                        var report = new MostActiveReport(playerManager.GetAllPlayers());
                        report.GenerateReport();
                        logger.LogInfo("Most active players report generated.");
                        PromptGoBack();
                        break;
                    case 8:
                        // Allow the user to select a game and generate its top score report.
                        GenerateTopScoreReport(playerManager, gameLibary, logger);
                        break;
                    case 9:
                        SavePlayers(dataStore, playerManager, logger);
                        Console.WriteLine("Thank you for using the Player Stats Manager. Goodbye!");
                        logger.LogInfo("Application closed successfully.");
                        return;

                }
            }



        }

        private static bool LoadSavedPlayers(IDataStore dataStore,PlayerManager playerManager,ILogger logger)
        {
            try
            {
                List<Player> loadedPlayers = dataStore.LoadPlayers();
                playerManager.RestorePlayers(loadedPlayers);
                if (loadedPlayers.Count == 0)
                {
                    logger.LogInfo("Player collection initialised with no existing players.");
                }
                else
                {
                    logger.LogInfo("Player data loaded successfully.");
                }
                return true;
            }
            catch (JsonException ex)
            {
                Console.WriteLine("Error: Saved player data is corrupted or invalid.");
                logger.LogError($"Failed to load player data. Invalid or corrupted JSON: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error: Unable to read the player data file.");
                logger.LogError($"Failed to read the player data file: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Error: No permission to access the player data file.");
                logger.LogError($"Access denied when reading the player data file: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: Saved player data contains invalid values.");
                logger.LogError($"Failed to restore players. Saved data contains invalid values: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Error: Saved player data contains duplicate records.");
                logger.LogError($"Failed to restore players. Saved data contains duplicate records: {ex.Message}");
            }

            return false;
        }

        private static void SavePlayers(IDataStore dataStore, PlayerManager playerManager, ILogger logger)
        {
            try
            {
                dataStore.SavePlayers(playerManager.GetAllPlayers());
                Console.WriteLine("Player data saved successfully.");
                logger.LogInfo("Player data saved successfully.");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Error: No permission to save player data.");
                logger.LogError($"Access denied when saving player data: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error: Unable to save player data.");
                logger.LogError($"Failed to save player data: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine("Error: Unable to convert player data into JSON.");
                logger.LogError($"Failed to serialize player data: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: Player data contains invalid values.");
                logger.LogError($"Invalid player data supplied for saving: {ex.Message}");
            }
        }

        private static void GenerateTopScoreReport(PlayerManager playerManager, GameLibary gameLibary, ILogger logger)
        {
            while (true)
            {
                Console.WriteLine("========= Top Score Report for Game =========");

                // Check whether players exist
                if (!playerManager.GetAllPlayers().Any())
                {
                    Console.WriteLine("\nNo players available to generate a report.");

                    PromptGoBack();
                    return;

                }

                // Display available games
                foreach (var game in gameLibary.GetAllGames())
                {
                    Console.WriteLine($"{game.GameId}. {game.Title}");
                }

                // Get Game ID
                int selectedGameId = ReadInt("Enter Game ID to generate report (or 0 to cancel): ");

                if (selectedGameId == 0)
                    return;

                //Validate Game ID
                Game? selectedGame = gameLibary.GetGameById(selectedGameId);

                if (selectedGame == null)
                {
                    Console.WriteLine("\nInvalid Game ID. Please select a game from the list.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                //Generate report
                var topScoreReport = new TopScoreReport(
                    playerManager.GetAllPlayers(),
                    selectedGameId,
                    gameLibary);

                topScoreReport.GenerateReport();

                logger.LogInfo($"Top score report generated for game {gameLibary.GetAllGames().FirstOrDefault(g => g.GameId == selectedGameId)?.Title}.");

                //Wait for user
                if (WaitForUser())
                    return;
            }
        }
        public static void UpdateGameplayStats(PlayerManager playerManager, ILogger logger)
        {
            while (true)
            {
                Console.WriteLine("========= Update Gameplay Statistics =========");

                // Get player ID
                int playerId = ReadInt("Player ID: ");

                Player? player = playerManager.GetPlayerById(playerId);

                if (player == null)
                {
                    Console.WriteLine("No player found with that ID.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Validate game ID
                int gameId = ReadInt("Game ID (1. Shiva, 2. Star Crusher): ");

                if (gameId != 1 && gameId != 2)
                {
                    Console.WriteLine("Invalid Game ID. Please enter 1 or 2.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Check existing gameplay statistics
                if (!player.HasStatsForGame(gameId))
                {
                    Console.WriteLine("No existing statistics found for this game to update.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Get and validate additional hours
                double hours = ReadDouble("Additional Hours Played: ");

                if (hours <= 0)
                {
                    Console.WriteLine("Additional hours must be greater than zero.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Get and validate new score
                int score = ReadInt("New Score: ");

                if (score < 0)
                {
                    Console.WriteLine("Score cannot be negative.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Update gameplay statistics
                bool updated = player.UpdateStats(gameId, hours, score, out bool newHighScore);

                if (!updated)
                {
                    Console.WriteLine("Failed to update gameplay statistics. No existing statistics found.");
                    if (WaitForUser())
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

                player.DisplayAllStats();
                logger.LogInfo($"Gameplay updated for player ID {playerId}, game ID {gameId}.");

                if (WaitForUser())
                    return;
            }
        }
        public static void RecordGameplayStats(PlayerManager playerManager,ILogger logger)
        {
            while (true)
            {
                Console.WriteLine("========= Record Gameplay Statistics =========");

                // Get player ID
                int playerId = ReadInt("Player ID: ");

                Player? player = playerManager.GetPlayerById(playerId);

                if (player == null)
                {
                    Console.WriteLine("No player found with that ID.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Validate game ID
                int gameId = ReadInt("Game ID (1. Shiva, 2. Star Crusher): ");

                if (gameId != 1 && gameId != 2)
                {
                    Console.WriteLine("Invalid Game ID. Please enter 1 or 2.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Check existing gameplay statistics
                if (player.HasStatsForGame(gameId))
                {
                    Console.WriteLine("Player already has stats recorded for this game.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Get and validate hours
                double hours = ReadDouble("Hours Played: ");

                if (hours <= 0)
                {
                    Console.WriteLine("Hours played must be greater than zero.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Get and validate score
                int score = ReadInt("Score: ");

                if (score < 0)
                {
                    Console.WriteLine("Score cannot be negative.");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Record gameplay
                try
                {
                    player.RecordStats(gameId, hours, score);

                    Console.WriteLine("\nGameplay statistics recorded successfully.");
                    player.DisplayAllStats();

                    logger.LogInfo($"Gameplay recorded for player ID {playerId}, game ID {gameId}.");
                    
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Unable to record gameplay: {ex.Message}");
                }

                if (WaitForUser())
                    return;
            }

        }

        public static void SearchPlayers(PlayerManager playerManager,ILogger logger)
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
                        SearchById(playerManager, logger);
                        break;

                    case "2":
                        Console.Clear();
                        SearchByUsername(playerManager, logger);
                        break;

                    case "0":
                        // Return to the main menu.
                        return;

                    default:
                        Console.WriteLine("\nInvalid choice. Please select 1, 2 or 0.\n");
                        if (WaitForUser())
                            return;
                        break;
                }
            }
        }

        public static void SearchByUsername(PlayerManager playerManager, ILogger logger)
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

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Search for player
                Player? player = playerManager.GetPlayerByUsername(username);

                if (player == null)
                {
                    Console.WriteLine($"\nNo player found with username '{username}'.\n");
                    logger.LogInfo($"Player search unsuccessful. Username: {username}.");
                    if (WaitForUser())
                        return;

                    continue;
                }

                // Display search result
                Console.WriteLine($"\nPlayer found: {player}");
                logger.LogInfo($"Player search successful. Username: {username}.");
                player.DisplayAllStats();

                // Wait for user
                if (WaitForUser())
                    return;
            }
        }

        public static void SearchById(PlayerManager playerManager,ILogger logger)
        {
            while (true)
            {
                Console.WriteLine("========= Search by ID =========");

                // Get and validate Player ID
                int playerId = ReadInt("Enter Player ID: ");

                if (playerId <= 0)
                {
                    Console.WriteLine("\nPlayer ID must be greater than zero.\n");

                    if (WaitForUser())
                        return;

                    continue;
                }

                // Search for player
                Player? player = playerManager.GetPlayerById(playerId);

                if (player == null)
                {
                    Console.WriteLine($"\nPlayer not found for ID '{playerId}'.\n");
                    logger.LogInfo($"Player search unsuccessful. Player ID: {playerId}.");
                    if (WaitForUser())
                        return;

                    continue;
                }

                // Display search result
                Console.WriteLine($"\nPlayer found: {player}");
                logger.LogInfo($"Player search successful. Player ID: {playerId}.");
                // Display the player's statistics
                player.DisplayAllStats();

                // Wait for user
                if (WaitForUser())
                    return;
            }
        }
        public static void PromptGoBack()
        {
            Console.WriteLine("\n------------------------------------");
            Console.Write("Press 0 to go back to the main menu: ");

            // Loop until the user specifically presses '0'
            while (Console.ReadKey(true).KeyChar != '0')
            {
                // Ignore any other accidental key presses
            }
        }
        private static int ReadInt(string prompt)
        {

            int promptLine = Console.CursorTop;
            int? errorLine = null;

            while (true)
            {
                // Clear the previous prompt and invalid input
                ClearLine(promptLine);

                Console.SetCursorPosition(0, promptLine);
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";

                if (int.TryParse(input, out int result))
                {
                    // Clear the error message after valid input
                    if (errorLine.HasValue)
                    {
                        Console.SetCursorPosition(0, errorLine.Value);
                        Console.Write(new string(' ', Console.WindowWidth - 1));

                        // Move cursor back to the line after the accepted input
                        Console.SetCursorPosition(0, promptLine + 1);
                    }

                    return result;
                }

                // Display error below the prompt
                errorLine = Console.CursorTop;
                Console.WriteLine("Invalid input. Please enter a valid integer.Try again.");
            }

        }

        private static double ReadDouble(string prompt)
        {
            int promptLine = Console.CursorTop;
            int? errorLine = null;   

            while (true)
            {
                // Clear the previous prompt and invalid input
                ClearLine(promptLine);

                Console.SetCursorPosition(0, promptLine);
                Console.Write(prompt);

                string input = Console.ReadLine()?.Trim() ?? "";

                if (double.TryParse(input, out double result))
                {
                    // Clear the error message after valid input
                    if (errorLine.HasValue)
                    {
                        Console.SetCursorPosition(0, errorLine.Value);
                        Console.Write(new string(' ', Console.WindowWidth - 1));

                        // Move cursor back to the line after the accepted input
                        Console.SetCursorPosition(0, promptLine + 1);
                    }

                    return result;
                }
               
                // Display error below the prompt
                errorLine = Console.CursorTop;
                Console.WriteLine("Invalid input. Please enter a valid number. Try again.");
            }
        }

        private static bool WaitForUser()
        {
            Console.Write("Press any key to continue or '0' to exit: ");

            bool shouldExit = Console.ReadKey(true).KeyChar == '0';

            Console.Clear();

            return shouldExit;
        }

        private static void ClearLine(int line)
        {
            Console.SetCursorPosition(0, line);
            Console.Write(new string(' ', Console.WindowWidth - 1));
            Console.SetCursorPosition(0, line);
        }

        private static void AddPlayer(PlayerManager playerManager,ILogger logger)
        {
            while (true)
            {
                Console.WriteLine("========= Add Player =========");

                Console.Write("Enter username (or 0 to cancel): ");
                string username = Console.ReadLine() ?? "";

                

                if (username.Trim() == "0")
                    return;

                if (string.IsNullOrWhiteSpace(username))
                {
                    Console.WriteLine("\nUsername cannot be empty.");
                }
                else 
                {
                    try
                    {
                        Player newPlayer = playerManager.AddPlayer(username);
                        Console.WriteLine($"\nAdded: {newPlayer}");
                        logger.LogInfo($"Player added: {newPlayer.Username} (ID: {newPlayer.PlayerId})");
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"Unable to add player: {ex.Message}");
                    }
                   
                }

                if (WaitForUser())
                {
                    return;
                }
            }
        }

       
    }
}
