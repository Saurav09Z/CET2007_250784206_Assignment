using GameLibrary.Services;

namespace GameLibrary.Tests;

[TestClass]
public class TestFixture_MostActiveReportTests
{
    [TestMethod]
    public void GenerateReport_TestPlayersWithDifferentHours_ReturnsPlayersInDescendingOrder()
    {
        // Arrange
        var player1 = new Player(1, "Alex");
        player1.RecordStats(1, 5, 100);

        var player2 = new Player(2, "Saurav");
        player2.RecordStats(1, 10, 200);

        var player3 = new Player(3, "John");
        player3.RecordStats(1, 3, 150);

        var players = new List<Player> { player1, player2, player3 };
        var report = new MostActiveReport(players);

        // Act
        var result = report.GenerateReport();

        // Assert
        Assert.AreEqual(3, result.Count);
        Assert.AreSame(player2, result[0]);
        Assert.AreSame(player1, result[1]);
        Assert.AreSame(player3, result[2]);
    }

    [TestMethod]
    public void GenerateReport_TestEmptyPlayerList_ReturnsEmptyList()
    {
        // Arrange
        var players = new List<Player>();
        var report = new MostActiveReport(players);

        // Act
        var result = report.GenerateReport();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }
}
