using GameLibrary.Services;

namespace GameLibrary.Tests;

[TestClass]
public class TestFixture_TopScoreReportTests
{
    [TestMethod]
    public void GenerateReport_TestPlayersWithDifferentScores_ReturnsPlayersInDescendingOrder()
    {
        // Arrange
        var gameLibrary = new Services.GameLibrary();

        var player1 = new Player(1, "Alex");
        player1.RecordStats(1, 5, 100);

        var player2 = new Player(2, "Saurav");
        player2.RecordStats(1, 10, 300);

        var player3 = new Player(3, "John");
        player3.RecordStats(1, 3, 200);

        var players = new List<Player> { player1, player2, player3 };

        var report = new TopScoreReport(players, 1, gameLibrary);

        // Act
        var result = report.GenerateReport();

        // Assert
        Assert.AreEqual(3, result.Count);
        Assert.AreSame(player2, result[0]);
        Assert.AreSame(player3, result[1]);
        Assert.AreSame(player1, result[2]);
    }

    [TestMethod]
    public void GenerateReport_TestNoPlayersWithStats_ReturnsEmptyList()
    {
        // Arrange
        var gameLibrary = new Services.GameLibrary();

        var player1 = new Player(1, "Alex");
        player1.RecordStats(2, 5, 100);

        var player2 = new Player(2, "Saurav");
        player2.RecordStats(2, 10, 300);

        var players = new List<Player> { player1, player2 };

        var report = new TopScoreReport(players, 1, gameLibrary);

        // Act
        var result = report.GenerateReport();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }
}
