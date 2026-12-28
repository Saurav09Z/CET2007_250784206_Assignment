using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Services
{
    /// <summary>
    /// Manages the collection of games available in the application.
    /// </summary>
    public class GameLibrary
    {
        private readonly List<Game> _games;

        /// <summary>
        /// Initialises the game library with the available games.
        /// </summary>
        public GameLibrary()
        {
            // Initialise the library with the predefined games.
            _games = new List<Game> {
              new Game(1, "Siva: The Third Eye", "Action-Adventure"),
              new Game(2, "Star Crusher", "Action-Arcade"),
            };
                
        }

        /// <summary>
        /// Searches for a game using its unique game ID.
        /// </summary>
        /// <param name="gameId">The ID of the game to find.</param>
        /// <returns>The matching Game object, or null if no game is found.</returns>
        public Game? GetGameById(int gameId)
        {
            foreach (var game in _games)
            {
                if (game.GameId == gameId)
                {
                    return game;
                }
            }
            return null;
        }

        /// <summary>
        /// Retrieves all games available in the library.
        /// </summary>
        /// <returns>A collection of all available games.</returns>
        public IEnumerable<Game> GetAllGames()
        {
            return _games.AsReadOnly();
        }


    }
}
