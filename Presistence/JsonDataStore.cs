using Presistence.DTOs;
using Presistence.Interfaces;
using Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Presistence
{
    public class JsonDataStore : IDataStore
    {

        private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "players.json");


        public List<Player> LoadPlayers()
        {
            if (!File.Exists(filePath))
                return new List<Player>();

            string jsonData = File.ReadAllText(filePath);

            List<PlayerDto> loadedPlayers = JsonSerializer.Deserialize<List<PlayerDto>>(jsonData) ?? new List<PlayerDto>();

            List<Player> players = new List<Player>();

            foreach (var playerDto in loadedPlayers)
            {
                // Reconstruct the Player object.
                var player = new Player(
                    playerDto.PlayerId,
                    playerDto.Username);

                // Reconstruct the player's gameplay statistics.
                foreach (var statsDto in playerDto.PlayerStats)
                {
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
            if (players == null)
                throw new ArgumentNullException(nameof(players));

            List<PlayerDto> playersToSave = new List<PlayerDto>();

            foreach (var existingPlayer in players)
            {
                var player = new PlayerDto();
                player.PlayerId = existingPlayer.PlayerId;
                player.Username = existingPlayer.Username;
                foreach (var existingStats in existingPlayer.GetAllStats())
                {
                    var stats = new PlayerStatsDto
                    {
                        GameId = existingStats.GameId,
                        HoursPlayed = existingStats.HoursPlayed,
                        HighScore = existingStats.HighScore
                    };
                    player.PlayerStats.Add(stats);
                }
                playersToSave.Add(player);
            }
            var options = new JsonSerializerOptions {WriteIndented = true};

            string json = JsonSerializer.Serialize(playersToSave, options);

            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            File.WriteAllText(filePath, json);
        }
    }
}
