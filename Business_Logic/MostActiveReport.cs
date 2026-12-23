using System;
using System.Collections.Generic;
using System.Text;
using Services.Abstract;

namespace Services
{
    /// <summary>
    /// Generates a report ranking players by their total gameplay hours
    /// across all games.
    /// </summary>
    public class MostActiveReport : Report
    {
        /// <summary>
        /// Initialises the most active players report with a collection of players.
        /// </summary>
        /// <param name="players">The collection of players to include in the report.</param>
        public MostActiveReport(IEnumerable<Player> players) : base(players)
        {
        }

        /// <summary>
        /// Generates a report displaying players ordered by their
        /// total gameplay hours in descending order.
        /// </summary>
        public override void GenerateReport()
        {
            if (!Players.Any())
            {
                Console.WriteLine("No players available to generate the report.");
                return;
            }

            int count = 1;

            var sortedPlayers = InsertionSort();

            Console.WriteLine("===========Most Active Players ============");
            foreach (var player in sortedPlayers)
            {
                Console.WriteLine(
                  $"{count}. {player.Username} - {player.GetTotalHoursPlayed():F2} hours");
                count++;
            }
            Console.WriteLine("=========== ===================== ============");
        }

        /// <summary>
        /// Sorts players by their total gameplay hours in descending order
        /// using the Insertion Sort algorithm.
        /// </summary>
        /// <returns>A sorted copy of the player collection.</returns>
        private List<Player> InsertionSort()
        {
            // Create a copy so the original player collection is not changed.
            List<Player> sortedPlayers = Players.ToList();

            // Start from the second player.
            for (int i = 1; i < sortedPlayers.Count; i++)
            {
                // Store the current player and their total hours.
                Player currentPlayer = sortedPlayers[i];
                double currentHours = currentPlayer.GetTotalHoursPlayed();

                // Compare with the players before the current position.
                int j = i - 1;

                // Move players with fewer hours one position to the right.
                while (j >= 0 && sortedPlayers[j].GetTotalHoursPlayed() < currentHours)
                {
                    sortedPlayers[j + 1] = sortedPlayers[j];
                    j--;
                }

                // Insert the current player into the correct position.
                sortedPlayers[j + 1] = currentPlayer;
            }

            return sortedPlayers;
        }
    }
}
