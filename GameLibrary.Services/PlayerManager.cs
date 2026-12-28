using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Services
{
    /// <summary>
    /// Manages the collection of players, including registering new players
    /// and searching for existing players.
    /// </summary>
    public class PlayerManager
    {
        private readonly List<Player> _players = new List<Player>();
        private int _nextPlayerId = 1;

        /// <summary>
        /// Registers a new player and assigns them a unique player ID.
        /// </summary>
        /// <param name="username">The username for the new player.</param>
        /// <returns>The newly created Player object.</returns>
        /// <exception cref="ArgumentException">Thrown when the username is null, empty or contains only whitespace.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the username is already taken.</exception>
        public Player AddPlayer(string username)
        {
            string cleanName = ValidateUsername(username);
            EnsureUsernameAvailable(cleanName);

            var player = new Player(_nextPlayerId++, cleanName);
            _players.Add(player);
            return player;
        }

        /// <summary>
        /// Searches for a player by their unique player ID using linear search.
        /// </summary>
        /// <param name="playerId">The ID of the player to find.</param>
        /// <returns>The matching Player object, or null if no player is found.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The player ID is zero or negative.</exception>
        public Player? GetPlayerById(int playerId)
        {
            if (playerId <= 0)
                throw new ArgumentOutOfRangeException( nameof(playerId), "Player ID must be greater than zero.");

            // Search through the player collection for a matching ID.
            foreach (var player in _players)
            {
                if (playerId == player.PlayerId)
                {
                    return player;
                }
            }

            // Return null if no matching player is found.
            return null;
            
        }

        /// <summary>
        /// Searches for a player by username using binary search.
        /// A sorted copy of the player collection is created before searching.
        /// The search is case-insensitive.
        /// </summary>
        /// <param name="username">The username of the player to find.</param>
        /// <returns>The matching Player object, or null if no player is found.</returns>
        public Player? GetPlayerByUsername(string username)
        {
            // Validate the username input.
            if (string.IsNullOrWhiteSpace(username))
                return null;

            string cleanUsername = username.Trim();

            // Create a sorted copy of players by username for binary search.
            List<Player> sortedPlayers = _players.OrderBy(p => p.Username, StringComparer.OrdinalIgnoreCase).ToList();

            // Set the initial search boundaries.
            int low = 0;
            int high = sortedPlayers.Count - 1;

            // Perform binary search on the sorted player list.
            while (low <= high)
            {
                // Find the middle position of the current search range.
                int mid = low + (high - low) / 2;

                // Compare the middle username with the username being searched.
                int comparison = string.Compare(sortedPlayers[mid].Username, cleanUsername,StringComparison.OrdinalIgnoreCase);

                if (comparison == 0)
                {
                    // Return the player if the username matches.
                    return sortedPlayers[mid];
                }
                else if (comparison < 0)
                {
                    // Search the right half if the middle username comes before the target.
                    low = mid + 1;
                }   
                else
                {
                    // Search the left half if the middle username comes after the target.
                    high = mid - 1;
                }
                    
            }

            // Return null if no matching username is found.
            return null;

        }

        /// <summary>
        /// Retrieves the collection of all registered players.
        /// </summary>
        /// <returns>A collection containing all registered players.</returns>
        public IEnumerable<Player> GetAllPlayers()
        {
            return _players.AsReadOnly();
        }


        /// <summary>
        /// Restores players from saved data after validating the collection.
        /// Checks for null entries, invalid IDs, and duplicate player IDs or usernames.
        /// Updates the next player ID based on the restored players.
        /// </summary>
        /// <param name="loadedPlayers">The collection of players to restore.</param>
        /// <exception cref="ArgumentNullException">Thrown when the collection is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the collection contains null entries or invalid player IDs.</exception>
        /// <exception cref="InvalidOperationException">Thrown when duplicate player IDs or usernames are found.</exception>
        public void RestorePlayers(IEnumerable<Player> loadedPlayers)
        {
            // Check for null player collection.
            if (loadedPlayers == null)
                throw new ArgumentNullException(nameof(loadedPlayers));

            List<Player> restoredPlayers = loadedPlayers.ToList();

            // Check for null player entries.
            if (restoredPlayers.Any(p => p == null))
                throw new ArgumentException(
                    "Loaded player collection cannot contain null entries.",
                    nameof(loadedPlayers));

            // Check for invalid player IDs.
            if (restoredPlayers.Any(p => p.PlayerId <= 0))
                throw new ArgumentException(
                    "All player IDs must be greater than zero.",
                    nameof(loadedPlayers));

            // Check for duplicate player IDs.
            if (restoredPlayers.Select(p => p.PlayerId).Distinct().Count() != restoredPlayers.Count)
                throw new InvalidOperationException(
                    "Duplicate player IDs found in loaded data.");

            // Check for duplicate usernames.
            if (restoredPlayers.Select(p => p.Username.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != restoredPlayers.Count)
                throw new InvalidOperationException(
                    "Duplicate usernames found in loaded data.");

            // Replace existing players only after validation succeeds.
            _players.Clear();
            _players.AddRange(restoredPlayers);

            // Generate the next ID based on the highest existing ID.
            _nextPlayerId = _players.Count == 0 ? 1 : _players.Max(p => p.PlayerId) + 1;

        }

        /// <summary>
        /// Changes the username of an existing player after validating its availability.
        /// </summary>
        /// <param name="playerId">The ID of the player whose username will be changed.</param>
        /// <param name="newUsername">The new username.</param>
        /// <exception cref="InvalidOperationException">The player does not exist or the username is already taken.</exception>
        /// <exception cref="ArgumentException">The new username is invalid.</exception>
        public void ChangeUsername(int playerId, string newUsername)
        {
            Player player = GetPlayerById(playerId)
                ?? throw new InvalidOperationException("Player not found.");

            string cleanName = ValidateUsername(newUsername);

            EnsureUsernameAvailable(cleanName, player);

            player.ChangeUsername(cleanName);
        }

        /// <summary>
        /// Removes a player from the collection using their player ID.
        /// </summary>
        /// <param name="playerId">The ID of the player to remove.</param>
        /// <returns>True if the player was removed; otherwise, false.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The player ID is not positive.</exception>
        public bool RemovePlayer(int playerId)
        {
            Player? player = GetPlayerById(playerId);

            if (player is null)
                return false;

            return _players.Remove(player);
        }

        private static string ValidateUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");

            string cleanName = username.Trim();

            if (cleanName.Length < 3 || cleanName.Length > 20)
                throw new ArgumentException("Username must be 3 to 20 characters.");

            if (!cleanName.All(c => char.IsLetterOrDigit(c) || c == '_'))
                throw new ArgumentException("Use only letters, numbers and underscores.");

            return cleanName;
        }

        private void EnsureUsernameAvailable(string username, Player? currentPlayer = null)
        {
            bool taken = _players.Any(p => p != currentPlayer &&
                p.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (taken)
                throw new InvalidOperationException($"Username '{username}' is already taken.");
        }

    }
}
