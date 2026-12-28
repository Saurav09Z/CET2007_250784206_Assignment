using System;
using System.Collections.Generic;
using System.Text;
using GameLibrary.Services.Abstract;

namespace GameLibrary.Services
{
    /// <summary>
    /// Generates a leaderboard showing players ranked by their highest score
    /// for a selected game.
    /// </summary>
    public class TopScoreReport : Report
    {
        private readonly Game _game;
        public int GameId { get; }

        /// <summary>
        /// Initialises the top score report for a specific game.
        /// Retrieves the selected game from the game library.
        /// </summary>
        /// <param name="players">The collection of players to include in the report.</param>
        /// <param name="gameId">The ID of the game for which the leaderboard is generated.</param>
        /// <param name="gameLibrary">The library containing the available games.</param>
        /// <exception cref="ArgumentException">Thrown when the specified game ID does not exist in the game library.</exception>
        public TopScoreReport(IEnumerable<Player> players, int gameId, GameLibrary gameLibrary) : base(players)
        {
            if (gameLibrary == null)
                throw new ArgumentNullException(nameof(gameLibrary));

            Game? selectedGame = gameLibrary.GetGameById(gameId);

            if (selectedGame == null)
                throw new ArgumentException("Invalid Game ID.", nameof(gameId));

            GameId = gameId;
            _game = selectedGame;
        }

        /// <summary>
        /// Generates a leaderboard of players who have recorded statistics
        /// for the selected game, ordered by high score in descending order.
        /// </summary>
        /// <returns>
        /// A list of players with statistics for the selected game,
        /// sorted by high score in descending order.
        /// </returns>
        public override List<Player> GenerateReport()
        {
            // Filter players who have statistics for the selected game,
            // then sort them by high score in descending order.
            return Players.Where(p => p.HasStatsForGame(GameId)).OrderByDescending(p => p.GetScoreByGame(GameId)).ToList();

        }
    }
}
