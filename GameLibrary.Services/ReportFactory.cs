using GameLibrary.Services.Interfaces;
using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Services
{
    /// <summary>
    /// Creates report objects based on the requested report type.
    /// </summary>
    public class ReportFactory
    {
        /// <summary>
        /// Creates the appropriate report using the supplied player data.
        /// </summary>
        /// <param name="reportType">The type of report to generate.</param>
        /// <param name="players">The players to include in the report.</param>
        /// <param name="gameId">The game ID required for a top score report.</param>
        /// <param name="gameLibrary">The library used to validate the selected game.</param>
        /// <returns>An instance of the requested report.</returns>
        /// <exception cref="ArgumentNullException">The player collection is null, or the game library is null when creating a top score report.</exception>
        /// <exception cref="ArgumentException">A game ID is not supplied for a top score report.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The report type is not supported.</exception>
        public IReport CreateReport( ReportType reportType, IEnumerable<Player> players, int? gameId = null, GameLibrary? gameLibrary = null)
        {
            // Ensure the player collection is provided.
            if (players == null)
                throw new ArgumentNullException(nameof(players));

            switch (reportType)
            {
                case ReportType.MostActive:
                    // Create a report ranking players by total gameplay hours.
                    return new MostActiveReport(players);

                case ReportType.TopScore:

                    // Ensure the required game ID and game library are provided.
                    if (!gameId.HasValue)
                        throw new ArgumentException(
                            "Game ID is required for the top score report.",
                            nameof(gameId));

                    // Create a report ranking players by their high scores for the selected game.
                    if (gameLibrary == null)
                        throw new ArgumentNullException(nameof(gameLibrary));

                    // Create a report ranking players by their high scores for the selected game.
                    return new TopScoreReport(players, gameId.Value, gameLibrary);

                default:
                    // Reject unsupported report types.
                    throw new ArgumentOutOfRangeException(nameof(reportType), "Invalid report type.");
            }
        }
    }
}
