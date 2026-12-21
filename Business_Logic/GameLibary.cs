using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    /// <summary>
    /// Manages the collection of games available in the application.
    /// </summary>
    public class GameLibary
    {
        private List<Game> games;

        /// <summary>
        /// Initialises the game library with the available games.
        /// </summary>
        public GameLibary()
        {
            games = new List<Game> {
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
            foreach (var game in games)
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
        /// <returns></returns>
        public IEnumerable<Game> GetAllGames()
        {
           return games;
        }

        /// <summary>
        /// Displays the details of all games in the library.
        /// </summary>
        //public void ListAllGames()
        //{
        //    foreach (var game in games)
        //    {
        //        Console.WriteLine(game.ToString());
        //    }
        //}

    }
}
