using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    /// <summary>
    /// Manages the collection of players, including registering new players
    /// and searching for existing players.
    /// </summary>
    public class PlayerManager
    {
        private readonly List<Player> players = new List<Player>();
        private int nextPlayerId = 1;

        /// <summary>
        /// Registers a new player and assigns them a unique player ID.
        /// </summary>
        /// <param name="username">The username for the new player.</param>
        /// <returns>The newly created Player object.</returns>
        /// <exception cref="ArgumentException">Thrown when the username is null, empty or contains only whitespace..</exception>
        /// <exception cref="InvalidOperationException">Thrown when the username is already taken.</exception>
        public Player AddPlayer(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be null, empty or contain only whitespace.");

            string cleanName = username.Trim();

            // Prevent duplicate usernames (case-insensitive)
            foreach (Player p in players)
            {
                if (p.Username.Equals(cleanName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException($"Username '{cleanName}' is already taken.");
                }
            }

            var player = new Player(nextPlayerId++, cleanName);
            players.Add(player);
            return player;
        }

        /// <summary>
        /// Searches for a player using their unique player ID.
        /// </summary>
        /// <param name="playerId">The ID of the player to find.</param>
        /// <returns>The matching Player object, or null if no player is found.</returns>
        public Player? GetPlayerById(int playerId)
        {
            return players.FirstOrDefault(p => p.PlayerId == playerId);
        }

        /// <summary>
        /// Searches for a player using their username.
        /// The search is case-insensitive.
        /// </summary>
        /// <param name="username">The username of the player to find.</param>
        /// <returns>The matching Player object, or null if no player is found.</returns>
        public Player? GetPlayerByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            string cleanName = username.Trim();

            return players.FirstOrDefault(p =>
                p.Username.Equals(cleanName, StringComparison.OrdinalIgnoreCase));

        }

        /// <summary>
        /// Retrieves the collection of all registered players.
        /// </summary>
        /// <returns>A collection containing all registered players.</returns>
        public IEnumerable<Player> GetAllPlayers()
        {
            return players.AsReadOnly();
        }

    }
}
