using GameLibrary.Persistence.DTOs;
using GameLibrary.Persistence.Interfaces;
using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GameLibrary.Persistence
{
    /// <summary>
    /// Handles loading and saving player data using JSON file storage.
    /// </summary>
    public class JsonDataStore : IDataStore
    {

        private readonly string _filePath;

        /// <summary>
        /// Initialises the JSON data store with the specified file path.
        /// Uses the default application data directory when no path is provided.
        /// </summary>
        /// <param name="filePath">Optional path to the player data file.</param>
        public JsonDataStore(string? filePath = null)
        {
            _filePath = Path.GetFullPath(filePath ?? Path.Combine(AppContext.BaseDirectory, "Data", "players.json"));
        }

        /// <summary>
        /// Loads player records from the JSON file and reconstructs their domain objects.
        /// </summary>
        /// <returns>A list of loaded players, or an empty list if the file does not exist.</returns>
        /// <exception cref="JsonException">The JSON data is malformed or contains invalid entries.</exception>
        /// <exception cref="ArgumentException">A reconstructed player or gameplay statistic contains invalid values.</exception>
        public List<Player> LoadPlayers()
        {
            // Return an empty collection when no saved data file exists.
            if (!File.Exists(_filePath))
                return new List<Player>();

            // Read and deserialize the saved JSON data.
            string jsonData = File.ReadAllText(_filePath);

            List<PlayerDto> loadedPlayers = JsonSerializer.Deserialize<List<PlayerDto>>(jsonData) ?? new List<PlayerDto>();

            // Reconstruct the domain objects from the loaded DTOs.
            List<Player> players = new List<Player>();

            foreach (var playerDto in loadedPlayers)
            {
                // Check for null player entries.
                if (playerDto == null)
                    throw new JsonException("Player data contains a null entry.");

                // Check for null gameplay statistics collection.
                if (playerDto.PlayerStats == null)
                    throw new JsonException("Player statistics collection cannot be null.");

                // Reconstruct the Player object.
                var player = new Player(
                    playerDto.PlayerId,
                    playerDto.Username);

                // Reconstruct the player's gameplay statistics.
                foreach (var statsDto in playerDto.PlayerStats)
                {
                    // Check for null statistics entries.
                    if (statsDto == null)
                        throw new JsonException("Player statistics contain a null entry.");

                    var stats = new PlayerStats(
                        statsDto.GameId,
                        statsDto.HoursPlayed,
                        statsDto.HighScore);

                    // Add the reconstructed stats to the player.
                    player.LoadStats(stats);
                }

                // Add the completed player to the collection.
                players.Add(player);
            }

            return players;
        }

        /// <summary>
        /// Converts player records into DTOs and saves them to the JSON file.
        /// </summary>
        /// <param name="players">The player records to save.</param>
        /// <exception cref="ArgumentNullException">The player collection is null.</exception>
        /// <exception cref="ArgumentException">The collection contains null player or statistics entries.</exception>
        public void SavePlayers(IEnumerable<Player> players)
        {
            // Check that the player collection is not null.
            if (players == null)
                throw new ArgumentNullException(nameof(players));

            // Convert player records into DTOs for JSON serialization.
            List<PlayerDto> playersToSave = new List<PlayerDto>();

            foreach (var existingPlayer in players)
            {
                // Check for null player entries.
                if (existingPlayer == null)
                    throw new ArgumentException(
                        "Player collection cannot contain null entries.",
                        nameof(players));

                // Copy the player's basic information into a DTO.
                var playerDto = new PlayerDto
                {
                    PlayerId = existingPlayer.PlayerId,
                    Username = existingPlayer.Username
                };
                

                // Convert the player's gameplay statistics into DTOs.
                foreach (var existingStats in existingPlayer.GetAllStats())
                {
                    // Check for null statistics entries.
                    if (existingStats == null)
                        throw new ArgumentException(
                            "Player statistics cannot contain null entries.",
                            nameof(players));

                    var statsDto = new PlayerStatsDto
                    {
                        GameId = existingStats.GameId,
                        HoursPlayed = existingStats.HoursPlayed,
                        HighScore = existingStats.HighScore
                    };

                    playerDto.PlayerStats.Add(statsDto);
                }

                playersToSave.Add(playerDto);
            }

            // Configure JSON formatting to make the saved file readable.
            var options = new JsonSerializerOptions {WriteIndented = true};

            // Serialize the player DTO collection into JSON.
            string json = JsonSerializer.Serialize(playersToSave, options);

            // Create the data directory if it does not already exist.
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

            // Write the serialized data to the file.
            File.WriteAllText(_filePath, json);
        }
    }
}
