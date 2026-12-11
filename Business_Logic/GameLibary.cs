using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    internal class GameLibary
    {
        private List<Game> games;

        public GameLibary()
        {
            games = new List<Game>();
        }

        public void AddGame(Game game)
        {
            games.Add(game);
        }
    }
}
