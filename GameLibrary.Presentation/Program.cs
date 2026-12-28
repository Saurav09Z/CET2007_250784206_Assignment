using System.Numerics;
using System.Text.Json;
using System.Xml.Serialization;
using GameLibrary.Persistence.Interfaces;
using GameLibrary.Persistence;
using GameLibrary.Services;
namespace GameLibrary.Presentation
{
    /// <summary>
    /// Serves as the application entry point and coordinates startup,
    /// data loading, menu execution and data saving.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Initialises the application, loads saved player data,
        /// runs the console interface and saves data on exit.
        /// </summary>
        static void Main(string[] args)
        {
            // Create the data store and logger used throughout the application.
            ILogger logger = Logger.GetInstance();
            IDataStore dataStore = new JsonDataStore();

            // Create the player manager and game library used throughout the application.
            PlayerManager playerManager = new PlayerManager();
            Services.GameLibrary gameLibrary = new Services.GameLibrary();

            logger.LogInfo("Application started.");

            // Load previously saved players and stop if loading fails,
            // preventing the saved file from being overwritten.
            if (!LoadSavedPlayers(dataStore, playerManager, logger))
            {
                logger.LogInfo("Application terminated because player data could not be loaded.");
                Console.ReadKey(true);
                return;
            }
                
            ConsoleUI consoleUI = new ConsoleUI(playerManager, gameLibrary, logger);

            consoleUI.Run();

            // Save player data when the user exits.
            SavePlayers(dataStore, playerManager, logger);

            logger.LogInfo("Application closed.");

        }

        /// <summary>
        /// Loads saved players and restores them into the player manager.
        /// </summary>
        /// <param name="dataStore">The data store used to retrieve saved players.</param>
        /// <param name="playerManager">The manager that stores the restored players.</param>
        /// <param name="logger">The service used to record loading results and errors.</param>
        /// <returns>True if loading succeeded, otherwise false.</returns>
        private static bool LoadSavedPlayers(IDataStore dataStore, PlayerManager playerManager, ILogger logger)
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
            // Each error is shown to the user and recorded in the log.
            catch (JsonException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                logger.LogError($"Failed to load player data. {ex.Message}");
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
                Console.WriteLine($"Error: {ex.Message}");
                logger.LogError($"Failed to restore players: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                logger.LogError($"Failed to restore players: {ex.Message}");
            }

            return false;
        }

        /// <summary>
        /// Saves the current player data and handles any errors encountered.
        /// </summary>
        /// <param name="dataStore">The data store used to save player data.</param>
        /// <param name="playerManager">The manager containing the players to save.</param>
        /// <param name="logger">The service used to record saving results and errors.</param>
        private static void SavePlayers(IDataStore dataStore, PlayerManager playerManager, ILogger logger)
        {
            try
            {
                dataStore.SavePlayers(playerManager.GetAllPlayers());
                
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
                Console.WriteLine($"Error: {ex.Message}");
                logger.LogError($"Invalid player data supplied for saving: {ex.Message}");
            }
        }


    }
}
