using System;
using System.Collections.Generic;
using System.Text;
using Services.Abstract;

namespace Services
{
    /// <summary>
    /// Generates a leaderboard showing players ranked by their highest score
    /// for a selected game.
    /// </summary>
    public class TopScoreReport : Report
    {

        private readonly Game game;
        public int GameId { get;  }

        /// <summary>
        /// Initialises the top score report for a specific game.
        /// Retrieves the selected game from the game library.
        /// </summary>
        /// <param name="players">The collection of players to include in the report.</param>
        /// <param name="gameId">The ID of the game for which the leaderboard is generated.</param>
        /// <param name="gameLibrary">The library containing the available games.</param>
        /// <exception cref="ArgumentException">Thrown when the specified game ID does not exist in the game library.</exception>
        public TopScoreReport(IEnumerable<Player> players, int gameId, GameLibary gameLibrary) : base(players)
        {
            Game? selectedGame = gameLibrary.GetGameById(gameId);

            if (selectedGame == null)
                throw new ArgumentException("Invalid Game ID.", nameof(gameId));

            GameId = gameId;
            game = selectedGame;
        }

        /// <summary>
        /// Generates and displays a leaderboard of players who have recorded
        /// statistics for the selected game, ordered by their highest score.
        /// </summary>
        public override void GenerateReport()
        {
            var sortedPlayers = Players.Where(p => p.HasStatsForGame(GameId)).OrderByDescending(p => p.GetScoreByGame(GameId)).ToList();

            if (!sortedPlayers.Any())
            {
                Console.WriteLine("\nNo players have statistics for the selected game.");
                return;
            }

            Console.WriteLine(
                $"\n=========== Players Top Score for Game {game.Title} ============");

            int count = 1;

            foreach (var player in sortedPlayers)
            {
                Console.WriteLine(
                    $"{count}. {player.Username} - {player.GetScoreByGame(GameId)} points");

                count++;
            }

            Console.WriteLine("=========== ===================== ============");
        }
    }
}
