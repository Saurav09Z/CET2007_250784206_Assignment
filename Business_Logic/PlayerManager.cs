using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class PlayerManager
    {
        private List<Player> players = new List<Player>();
        private int _nextPlayerId = 1;

        /// <summary>
        /// Registers a new player with a unique ID and username. Throws an exception if the username is empty or already taken.
        /// </summary>
        /// <param name="username"></param>
        /// <returns>Player object</returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public Player AddPlayer(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");

            string cleanName = username.Trim();

            // Prevent duplicate usernames (case-insensitive)
            foreach (Player p in players)
            {
                if (p.Username.Equals(cleanName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException($"Username '{cleanName}' is already taken.");
                }
            }

            var player = new Player(_nextPlayerId++, cleanName);
            players.Add(player);
            return player;
        }

        public Player GetPlayerById(int playerId)
        {
            return players.FirstOrDefault(p => p.PlayerId == playerId)
             ?? throw new KeyNotFoundException($"Player with ID {playerId} was not found.");
        }

        public Player GetPlayerByUsername(string username)
        {
            return players.FirstOrDefault(p => p.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
             ?? throw new KeyNotFoundException($"Player with username '{username}' was not found.");
        }

        public IEnumerable<Player> GetAllPlayers()
        {
            //foreach (var player in players)
            //{
            //    Console.WriteLine(player.ToString());
            //}
            return players;
        }

    }
}
