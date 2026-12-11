using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    /// <summary>
    /// Represents a game.
    /// </summary>
    internal class Game
    {
        public int GameId { get; private set; }
        public string Title { get; set; }
        public string Genre { get; set; }

        public Game()
        {
            
        }

        public Game(int gameId, string title, string genre)
        {
            GameId = gameId;
            Title = title;
            Genre = genre;
        }

        public override string ToString()
        {
            return $"GameId: {GameId}, Title: {Title}, Genre: {Genre}";
        }
    }
}
