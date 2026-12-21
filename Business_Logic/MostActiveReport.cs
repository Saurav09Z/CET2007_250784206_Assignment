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
        /// Calculates each player's total gameplay hours and displays
        /// the players in descending order of activity.
        /// </summary>
        public override void GenerateReport()
        {
            if (!Players.Any())
            {
                Console.WriteLine("No players available to generate the report.");
                return;
            }
            int count = 1;
            var sortedPlayers = Players.OrderByDescending(p => p.GetTotalHoursPlayed()).ToList();
            Console.WriteLine("===========Most Active Players ============");
            foreach (var player in sortedPlayers)
            {
                Console.WriteLine(
                  $"{count}. {player.Username} - {player.GetTotalHoursPlayed():F2} hours");
                count++;
            }
            Console.WriteLine("=========== ===================== ============");
        }
    }
}
