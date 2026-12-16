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

        
        public void ListAllGames()
        {
            foreach (var game in games)
            {
                Console.WriteLine(game.ToString());
            }
        }

    }
}
