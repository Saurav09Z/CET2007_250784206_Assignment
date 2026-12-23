using GameLibrary.Persistence.DTOs;
using GameLibrary.Persistence.Interfaces;
using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GameLibrary.Persistence
{
    public class JsonDataStore : IDataStore
    {

        //private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "players.json");

        private readonly string filePath;

        public JsonDataStore(string? filePath = null)
        {
            this.filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "Data", "players.json");
        }


        public List<Player> LoadPlayers()
        {
            if (!File.Exists(filePath))
                return new List<Player>();

            string jsonData = File.ReadAllText(filePath);

            List<PlayerDto> loadedPlayers = JsonSerializer.Deserialize<List<PlayerDto>>(jsonData) ?? new List<PlayerDto>();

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

        public void SavePlayers(IEnumerable<Player> players)
        {
            // Check that the player collection is not null.
            if (players == null)
                throw new ArgumentNullException(nameof(players));

            List<PlayerDto> playersToSave = new List<PlayerDto>();

            foreach (var existingPlayer in players)
            {
                // Check for null player entries.
                if (existingPlayer == null)
                    throw new ArgumentException(
                        "Player collection cannot contain null entries.",
                        nameof(players));

                // Create a DTO and copy the player's basic information.
                var player = new PlayerDto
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

                    var stats = new PlayerStatsDto
                    {
                        GameId = existingStats.GameId,
                        HoursPlayed = existingStats.HoursPlayed,
                        HighScore = existingStats.HighScore
                    };

                    player.PlayerStats.Add(stats);
                }

                // Add the converted player to the collection.
                playersToSave.Add(player);
            }

            // Configure JSON formatting to make the file readable.
            var options = new JsonSerializerOptions {WriteIndented = true};

            // Serialize the player DTO collection into JSON.
            string json = JsonSerializer.Serialize(playersToSave, options);

            // Ensure the directory exists before saving.
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            // Write the JSON data to the file.
            File.WriteAllText(filePath, json);
        }
    }
}
