using System.Numerics;
using System.Text.Json;
using System.Xml.Serialization;
using GameLibrary.Persistence.Interfaces;
using GameLibrary.Persistence;
using GameLibrary.Services;
namespace GameLibrary.Presentation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create the data store and logger used throughout the application.
            ILogger logger = Logger.GetInstance();
            IDataStore dataStore = new JsonDataStore();

            // Create the player manager and game library used throughout the application.
            PlayerManager playerManager = new PlayerManager();
            Services.GameLibrary gameLibrary = new Services.GameLibrary();

            logger.LogInfo("Application started.");

            // Load previously saved players.
            if (!LoadSavedPlayers(dataStore, playerManager, logger))
            {
                logger.LogInfo("Application terminated because player data could not be loaded.");
                return;
            }
                

            ConsoleUI consoleUI = new ConsoleUI(playerManager, gameLibrary, logger);

            consoleUI.Start();

            // Save player data when the user exits.
            SavePlayers(dataStore, playerManager, logger);

            logger.LogInfo("Application closed.");

        }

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


    }
}
