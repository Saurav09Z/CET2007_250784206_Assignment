using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace Services
{
    /// <summary>
    /// Represents a player and manages their individual gameplay statistics across different games.
    /// </summary>
    public class Player
    {
        public int PlayerId { get; private set; }
        public string Username { get; private set; }

        private readonly List<PlayerStats> playerStats = new List<PlayerStats>();

        /// <summary>
        /// Creates a new player with a unique ID and username.
        /// </summary>
        /// <param name="playerId">The unique ID assigned to the player.</param>
        /// <param name="username">The username of the player.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the player ID is zero or negative.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the username is null, empty or contains only whitespace.
        /// </exception>
        public Player( int playerId, string username)
        {
            if (playerId <= 0)
                throw new ArgumentOutOfRangeException(nameof(playerId), "Player ID must be positive.");

            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.", nameof(username));

            PlayerId = playerId;
            Username = username.Trim();

        }

        /// <summary>
        /// Records the initial gameplay statistics for a game.
        /// A player can only have one statistics record per game.
        /// </summary>
        /// <param name="gameId">The ID of the game.</param>
        /// <param name="hours">The initial number of hours played.</param>
        /// <param name="score">The initial high score.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the player already has statistics recorded for the specified game.
        /// </exception>
        public void RecordStats(int gameId, double hours, int score)
        {
            if (HasStatsForGame(gameId))
                throw new InvalidOperationException("Statistics already exist for this game.");

            var stats = new PlayerStats(gameId, hours, score);
            playerStats.Add(stats);
        }

        /// <summary>
        /// Calculates the total number of gameplay hours across all games.
        /// </summary>
        /// <returns>The player's combined gameplay hours.</returns>
        public double GetTotalHoursPlayed()
        {
            double totalHours = 0;
            foreach (var stats in playerStats)
            {
                totalHours += stats.HoursPlayed;
            }
            return totalHours;

            //return playerStats.Sum(stats => stats.HoursPlayed);
        }

        /// <summary>
        /// Retrieves the high score recorded by the player for a specific game.
        /// </summary>
        /// <param name="gameId">The ID of the game to retrieve the score for.</param>
        /// <returns>The high score if statistics exist for the game; otherwise, null.</returns>
        public int? GetScoreByGame(int gameId)
        {
            int? score = null;
            foreach (var stats in playerStats)
            {
                if (stats.GameId == gameId)
                {
                    score = stats.HighScore;
                }

            }
            return score;
        }


        /// <summary>
        /// Updates the gameplay hours and high score for an existing game record.
        /// </summary>
        /// <param name="gameId">The ID of the game to update.</param>
        /// <param name="hours">The additional gameplay hours.</param>
        /// <param name="score">The newly recorded score.</param>
        /// <param name="newHighScore">Indicates whether a new high score was achieved.</param>
        /// <returns>True if the stats were updated; otherwise, false.</returns>
        public bool UpdateStats(int gameId, double hours, int score, out bool newHighScore)
        {
            newHighScore = false;
            var stats = playerStats.FirstOrDefault(s => s.GameId == gameId);

            if (stats == null)
                return false;

            newHighScore = stats.RecordGameplay(hours, score);
            return true;
        }

        /// <summary>
        /// Displays the player's gameplay statistics for all recorded games.
        /// </summary>
        public void DisplayAllStats()
        {
            Console.WriteLine($"\nStats for Player: {Username} (ID: {PlayerId})");
            if (playerStats.Count == 0)
            {
                Console.WriteLine("No stats available.");
            }
            else
            {
                foreach (var stats in playerStats)
                {
                    Console.WriteLine(stats.ToString());
                }
            }
            Console.WriteLine(); // Add an empty line for better readability
        }


        /// <summary>
        /// Checks whether the player already has a statistics record for a game.
        /// </summary>
        /// <param name="gameId">The ID of the game to check.</param>
        /// <returns>True if a statistics record exists; otherwise, false.</returns>
        public bool HasStatsForGame(int gameId)
        {
            return playerStats.Any(s => s.GameId == gameId);
        }

        /// <summary>
        /// Returns a string representation of the player containing their ID and username.
        /// </summary>
        /// <returns>The player's ID and username as a formatted string.</returns>
        public override string ToString()
        {
            return $"PlayerId: {PlayerId}, Username: {Username}";
        }

        public IReadOnlyList<PlayerStats> GetAllStats()
        {
            return playerStats.AsReadOnly();
        }

        public void LoadStats(PlayerStats stats)
        {
            if (stats == null)
                throw new ArgumentNullException(nameof(stats));

            if (HasStatsForGame(stats.GameId))
                throw new InvalidOperationException(
                    "Statistics already exist for this game.");

            playerStats.Add(stats);
        }
    }
}   




