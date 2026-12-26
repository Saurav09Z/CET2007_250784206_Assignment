using GameLibrary.Persistence.Interfaces;
using GameLibrary.Presentation.Helpers;
using GameLibrary.Services;
using GameLibrary.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Presentation
{
    internal class ReportMenu
    {
        private readonly PlayerManager _playerManager;
        private readonly Services.GameLibrary _gameLibrary;
        private readonly ILogger _logger;
        private readonly ReportFactory _reportFactory = new ReportFactory();

        public ReportMenu(PlayerManager playerManager, Services.GameLibrary gameLibrary, ILogger logger)
        {
            _playerManager = playerManager ?? throw new ArgumentNullException(nameof(playerManager));
            _gameLibrary = gameLibrary ?? throw new ArgumentNullException(nameof(gameLibrary));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void GenerateMostActiveReport()
        {
            IReport report = _reportFactory.CreateReport(ReportType.MostActive, _playerManager.GetAllPlayers());
            var sortedPlayers = report.GenerateReport();

            if (!sortedPlayers.Any())
            {
                Console.WriteLine("No players are registered.");
            }
            else
            {
                ConsoleHelper.DisplayReport(sortedPlayers, "Most Active Players");
                _logger.LogInfo("Most active players report generated.");
            }

            ConsoleHelper.WaitForMainMenu();
        }

        public void ShowTopScoreMenu() =>
            ConsoleHelper.RunRepeated("Top Score Report for Game", GenerateTopScoreReport);

        private bool GenerateTopScoreReport()
        {
            if (!_playerManager.GetAllPlayers().Any())
            {
                Console.WriteLine("\nNo players available to generate a report.");
                ConsoleHelper.WaitForMainMenu();
                return false;
            }

            foreach (var game in _gameLibrary.GetAllGames())
                Console.WriteLine($"{game.GameId}. {game.Title}");

            int gameId = ConsoleHelper.ReadInt("Enter Game ID to generate report (or 0 to cancel): ");
            if (gameId == 0)
                return false;

            Game? selectedGame = _gameLibrary.GetGameById(gameId);
            if (selectedGame is null)
            {
                Console.WriteLine("\nInvalid Game ID. Please select a game from the list.");
                return true;
            }

            IReport report = _reportFactory.CreateReport(ReportType.TopScore, _playerManager.GetAllPlayers(), gameId, _gameLibrary);
            var sortedPlayers = report.GenerateReport();

            if (!sortedPlayers.Any())
            {
                Console.WriteLine("No players have recorded statistics for this game.");
                return true;
            }

            ConsoleHelper.DisplayReport(sortedPlayers, $"Top High Scores for Game: {selectedGame.Title}", gameId);
            _logger.LogInfo($"Top score report generated for game {selectedGame.Title}.");
            return true;
        }
    }
}
