using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace GameLibrary.Services
{
    /// <summary>
    /// Represents a player and manages their individual gameplay statistics across different games.
    /// </summary>
    public class Player
    {
        public int PlayerId { get; private set; }
        public string Username { get; private set; }

        private readonly List<PlayerStats> _playerStats = new List<PlayerStats>();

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
            _playerStats.Add(stats);
        }

        /// <summary>
        /// Calculates the total number of gameplay hours across all games.
        /// </summary>
        /// <returns>The player's combined gameplay hours.</returns>
        public double GetTotalHoursPlayed()
        {
            double totalHours = 0;
            foreach (var stats in _playerStats)
            {
                totalHours += stats.HoursPlayed;
            }
            return totalHours;

            
        }

        /// <summary>
        /// Retrieves the high score recorded by the player for a specific game.
        /// </summary>
        /// <param name="gameId">The ID of the game to retrieve the score for.</param>
        /// <returns>The high score if statistics exist for the game; otherwise, null.</returns>
        public int? GetScoreByGame(int gameId)
        {
            foreach (var stats in _playerStats)
            {
                if (stats.GameId == gameId)
                    return stats.HighScore;
            }

            return null;
        }


        /// <summary>
        /// Updates the gameplay hours and high score for an existing game record.
        /// </summary>
        /// <param name="gameId">The ID of the game to update.</param>
        /// <param name="hours">The additional gameplay hours.</param>
        /// <param name="score">The newly recorded score.</param>
        /// <param name="newHighScore">Indicates whether a new high score was achieved.</param>
        /// <returns>True if the stats were updated; otherwise, false.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The gameplay hours or score are invalid.
        /// </exception>
        public bool UpdateStats(int gameId, double hours, int score, out bool newHighScore)
        {
            newHighScore = false;
            var stats = _playerStats.FirstOrDefault(s => s.GameId == gameId);

            if (stats == null)
                return false;

            newHighScore = stats.RecordGameplay(hours, score);
            return true;
        }


        /// <summary>
        /// Checks whether the player already has a statistics record for a game.
        /// </summary>
        /// <param name="gameId">The ID of the game to check.</param>
        /// <returns>True if a statistics record exists; otherwise, false.</returns>
        public bool HasStatsForGame(int gameId)
        {
            return _playerStats.Any(s => s.GameId == gameId);
        }

        /// <summary>
        /// Returns a string representation of the player containing their ID and username.
        /// </summary>
        /// <returns>The player's ID and username as a formatted string.</returns>
        public override string ToString()
        {
            return $"Id: {PlayerId}, Username: {Username}";
        }

        /// <summary>
        /// Retrieves the player's gameplay statistics.
        /// </summary>
        /// <returns>A read-only collection of the player's gameplay statistics.</returns>
        public IReadOnlyList<PlayerStats> GetAllStats()
        {
            return _playerStats.AsReadOnly();
        }

        /// <summary>
        /// Loads an existing gameplay statistics record into the player.
        /// Used when restoring player data from persistent storage.
        /// </summary>
        /// <param name="stats">The gameplay statistics to load.</param>
        /// <exception cref="ArgumentNullException">The statistics object is null.</exception>
        /// <exception cref="InvalidOperationException">The player already has statistics for this game.</exception>
        public void LoadStats(PlayerStats stats)
        {
            if (stats == null)
                throw new ArgumentNullException(nameof(stats));

            if (HasStatsForGame(stats.GameId))
                throw new InvalidOperationException(
                    "Statistics already exist for this game.");

            _playerStats.Add(stats);
        }

        /// <summary>
        /// Changes the player's username.
        /// </summary>
        /// <param name="newUsername">The new username.</param>
        /// <exception cref="ArgumentException">The username is null, empty or whitespace.</exception>
        public void ChangeUsername(string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername))
                throw new ArgumentException("Username cannot be empty.", nameof(newUsername));

            Username = newUsername.Trim();

        }
    }
}   




