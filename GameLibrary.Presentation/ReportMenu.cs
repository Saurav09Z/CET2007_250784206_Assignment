using GameLibrary.Persistence.Interfaces;
using GameLibrary.Presentation.Helpers;
using GameLibrary.Services;
using GameLibrary.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Presentation
{
    /// <summary>
    /// Handles report generation and displays player performance reports.
    /// </summary>
    internal class ReportMenu
    {
        private readonly PlayerManager _playerManager;
        private readonly Services.GameLibrary _gameLibrary;
        private readonly ILogger _logger;
        private readonly ReportFactory _reportFactory = new ReportFactory();

        /// <summary>
        /// Initialises the report menu with the required services.
        /// </summary>
        /// <param name="playerManager">Provides access to player records.</param>
        /// <param name="gameLibrary">Provides access to available games.</param>
        /// <param name="logger">Records report generation events.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when any required dependency is null.
        /// </exception>
        public ReportMenu(PlayerManager playerManager, Services.GameLibrary gameLibrary, ILogger logger)
        {
            _playerManager = playerManager ?? throw new ArgumentNullException(nameof(playerManager));
            _gameLibrary = gameLibrary ?? throw new ArgumentNullException(nameof(gameLibrary));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Generates and displays the most active players report.
        /// </summary>
        public void GenerateMostActiveReport()
        {
            // Create the report using the factory and generate the sorted results.
            IReport report = _reportFactory.CreateReport(ReportType.MostActive, _playerManager.GetAllPlayers());
            var sortedPlayers = report.GenerateReport();

            // Display the report if players are available.
            if (!sortedPlayers.Any())
            {
                ConsoleHelper.ShowMessage("No players are registered.");
            }
            else
            {
                ConsoleHelper.DisplayReport(sortedPlayers, "Most Active Players");

                // Log successful report generation.
                _logger.LogInfo("Most active players report generated.");
            }

            ConsoleHelper.WaitForMainMenu();
        }

        /// <summary>
        /// Displays the menu for generating a top score report.
        /// </summary>
        public void ShowTopScoreMenu() =>
            ConsoleHelper.RunRepeated("Top Score Report for Game", GenerateTopScoreReport);

        private bool GenerateTopScoreReport()
        {
            // Check whether any players are registered before generating the report.
            if (!_playerManager.GetAllPlayers().Any())
            {
                ConsoleHelper.ShowMessage("No players available to generate a report.");
                ConsoleHelper.WaitForMainMenu();
                return false;
            }

            // Display the available games for selection.
            foreach (var game in _gameLibrary.GetAllGames())
                Console.WriteLine($"{game.GameId}. {game.Title}");

            // Read the selected game ID.
            int gameId = ConsoleHelper.ReadInt("Enter Game ID to generate report (or 0 to Go Back): ");
            if (gameId == 0)
                return false;

            // Validate the selected game.
            Game? selectedGame = _gameLibrary.GetGameById(gameId);
            if (selectedGame is null)
            {
                ConsoleHelper.ShowMessage("Invalid Game ID. Please select a game from the list.");
                return true;
            }

            // Create the report using the factory and generate the sorted results.
            IReport report = _reportFactory.CreateReport(ReportType.TopScore, _playerManager.GetAllPlayers(), gameId, _gameLibrary);
            var sortedPlayers = report.GenerateReport();

            // Display the results when statistics are available.
            if (!sortedPlayers.Any())
            {
                ConsoleHelper.ShowMessage("No players have recorded statistics for this game.");
                return true;
            }

            ConsoleHelper.DisplayReport(sortedPlayers, $"Top High Scores for Game: {selectedGame.Title}", gameId);

            // Log successful report generation.
            _logger.LogInfo($"Top score report generated for game {selectedGame.Title}.");

            return true;
        }
    }
}
