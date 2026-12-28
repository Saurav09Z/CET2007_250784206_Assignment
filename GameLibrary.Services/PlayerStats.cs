using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Services
{
    /// <summary>
    /// Stores and updates a player's gameplay statistics for a specific game.
    /// </summary>
    public class PlayerStats
    {
        public int GameId { get; private set; }
        public double HoursPlayed { get; private set; }

        public int HighScore { get; private set; }

        /// <summary>
        /// Creates a statistics record for a game with its initial gameplay hours and high score.
        /// </summary>
        /// <param name="gameId">The ID of the game these statistics belong to.</param>
        /// <param name="hoursPlayed">The initial number of hours played.</param>
        /// <param name="highScore">The player's initial high score.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the game ID is not positive, or the hours played or high score is negative.
        /// </exception>
        public PlayerStats(int gameId, double hoursPlayed, int highScore)
        {
            if (gameId <= 0)
                throw new ArgumentOutOfRangeException(nameof(gameId), "Game ID must be greater than zero.");

            if (!double.IsFinite(hoursPlayed) || hoursPlayed < 0)
                throw new ArgumentOutOfRangeException( nameof(hoursPlayed), "Hours played must be a finite, non-negative number.");

            if (highScore < 0)
                throw new ArgumentOutOfRangeException(nameof(highScore), "High score cannot be negative.");

            GameId = gameId;
            HoursPlayed = hoursPlayed;
            HighScore = highScore;
        }

        /// <summary>
        /// Adds gameplay hours and updates the high score if the new score is higher.
        /// </summary>
        /// <param name="hours">The additional number of hours played.</param>
        /// <param name="score">The newly achieved score.</param>
        /// <returns>True if a new high score was achieved; otherwise, false.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the gameplay hours are zero or negative, or the score is negative.
        /// </exception>
        public bool RecordGameplay(double hours, int score)
        {
            if (!double.IsFinite(hours) || hours <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(hours), "Gameplay hours must be a finite number greater than zero.");

            if (score < 0)
                throw new ArgumentOutOfRangeException(nameof(score), "Score cannot be negative.");

            HoursPlayed += hours;

            if (score > HighScore)
            {
                HighScore = score;
                return true; // New high score achieved
            }
                
            return false; // No new high score
        }

        /// <summary>
        /// Returns a formatted string containing the game ID, hours played and high score.
        /// </summary>
        /// <returns>A string representation of the gameplay statistics.</returns>
        public override string ToString()
        {
            return $"GameId: {GameId}, Hours Played: {HoursPlayed:F2}, High Score: {HighScore}";
        }
    }
}
