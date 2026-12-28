using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Services
{
    /// <summary>
    /// Represents a game available in the game library.
    /// Stores the game's ID, title and genre.
    /// </summary>
    public class Game
    {
        public int GameId { get; }
        public string Title { get; }
        public string Genre { get; }

        /// <summary>
        /// Initialises a game with its ID, title and genre.
        /// </summary>
        /// <param name="gameId">The unique ID assigned to the game.</param>
        /// <param name="title">The title of the game.</param>
        /// <param name="genre">The genre of the game.</param>
        /// <exception cref="ArgumentException">
        /// The game ID is not positive, or the title or genre is empty.
        /// </exception>
        public Game(int gameId, string title, string genre)
        {
            if (gameId <= 0)
                throw new ArgumentException("Game ID must be greater than zero.", nameof(gameId));

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Game title cannot be empty.", nameof(title));

            if (string.IsNullOrWhiteSpace(genre))
                throw new ArgumentException("Game genre cannot be empty.", nameof(genre));

            GameId = gameId;
            Title = title;
            Genre = genre;
        }

        /// <summary>
        /// Returns a formatted string containing the game's details.
        /// </summary>
        /// <returns>A formatted string containing the game ID, title and genre.</returns>
        public override string ToString()
        {
            return $"GameId: {GameId}, Title: {Title}, Genre: {Genre}";
        }
    }
}
