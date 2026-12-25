using GameLibrary.Services.Interfaces;
using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Services
{
    public class ReportFactory
    {
        public IReport CreateReport( ReportType reportType, IEnumerable<Player> players, int? gameId = null, GameLibrary? gameLibrary = null)
        {
            if (players == null)
                throw new ArgumentNullException(nameof(players));

            switch (reportType)
            {
                case ReportType.MostActive:
                    return new MostActiveReport(players);

                case ReportType.TopScore:

                    if (!gameId.HasValue)
                        throw new ArgumentException(
                            "Game ID is required for the top score report.",
                            nameof(gameId));

                    if (gameLibrary == null)
                        throw new ArgumentNullException(nameof(gameLibrary));

                    return new TopScoreReport(
                        players,
                        gameId.Value,
                        gameLibrary);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(reportType),
                        "Invalid report type.");
            }
        }
    }
}
