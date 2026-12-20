using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class GameLibary
    {
        private List<Game> games;

        public GameLibary()
        {
            games = new List<Game> {
              new Game(1, "Siva: The Third Eye", "Action-Adventure"),
              new Game(2, "Star Crusher", "Action-Arcade"),
            };
                
        }

        public Game GetGameById(int gameId)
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
        public IEnumerable<Game> GetAllGames()
        {
           return games;
        }
        public void ListAllGames()
        {
            foreach (var game in games)
            {
                Console.WriteLine(game.ToString());
            }
        }

    }
}
