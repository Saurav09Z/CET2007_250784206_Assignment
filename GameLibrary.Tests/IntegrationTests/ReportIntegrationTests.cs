using GameLibrary.Services;
using GameLibrary.Services.Interfaces;

namespace GameLibrary.Tests;

[TestClass]
public class ReportIntegrationTests
{
    [TestMethod]
    public void CreateTopScoreReport_ReturnsPlayersInDescendingScoreOrder()
    {
        // Arrange
        PlayerManager playerManager = new PlayerManager();
        Services.GameLibrary gameLibrary = new Services.GameLibrary();
        ReportFactory reportFactory = new ReportFactory();

        // Add players.
        playerManager.AddPlayer("PlayerOne");
        playerManager.AddPlayer("PlayerTwo");
        playerManager.AddPlayer("PlayerThree");

        // Retrieve players.
        Player? firstPlayer = playerManager.GetPlayerByUsername("PlayerOne");
        Player? secondPlayer = playerManager.GetPlayerByUsername("PlayerTwo");
        Player? thirdPlayer = playerManager.GetPlayerByUsername("PlayerThree");

        Assert.IsNotNull(firstPlayer);
        Assert.IsNotNull(secondPlayer);
        Assert.IsNotNull(thirdPlayer);

        // Record scores for the same game.
        firstPlayer!.RecordStats(1, 2.0, 150);
        secondPlayer!.RecordStats(1, 3.0, 300);
        thirdPlayer!.RecordStats(1, 1.5, 200);

        // Act - Create and generate the top score report.
        IReport report = reportFactory.CreateReport(
            ReportType.TopScore,
            playerManager.GetAllPlayers(),
            1,
            gameLibrary);

        var results = report.GenerateReport();

        // Assert - Verify the report is ordered by highest score.
        Assert.AreEqual(3, results.Count);

        Assert.AreSame(secondPlayer, results[0]);
        Assert.AreSame(thirdPlayer, results[1]);
        Assert.AreSame(firstPlayer, results[2]);
    }
}
