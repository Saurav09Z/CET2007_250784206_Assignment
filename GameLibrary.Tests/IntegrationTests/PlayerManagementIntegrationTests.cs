using GameLibrary.Services;

namespace GameLibrary.Tests;

[TestClass]
public class PlayerManagementIntegrationTests
{
    [TestMethod]
    public void AddPlayers_TestStatisticsRemainSeparateForEachPlayer()
    {
        // Arrange
        PlayerManager playerManager = new PlayerManager();

        // Act - Add two players.
        playerManager.AddPlayer("AlphaPlayer");
        playerManager.AddPlayer("BetaPlayer");

        // Retrieve both players.
        Player? firstPlayer = playerManager.GetPlayerByUsername("AlphaPlayer");
        Player? secondPlayer = playerManager.GetPlayerByUsername("BetaPlayer");

        // Verify that both players were retrieved successfully.
        Assert.IsNotNull(firstPlayer);
        Assert.IsNotNull(secondPlayer);

        // Record gameplay statistics for each player.
        firstPlayer!.RecordStats(1, 2.5, 150);
        secondPlayer!.RecordStats(2, 3.0, 250);

        // Assert - Verify each player's gameplay statistics.
        Assert.AreEqual(2.5, firstPlayer.GetTotalHoursPlayed(), 0.001);
        Assert.AreEqual(150, firstPlayer.GetScoreByGame(1));

        Assert.AreEqual(3.0, secondPlayer.GetTotalHoursPlayed(), 0.001);
        Assert.AreEqual(250, secondPlayer.GetScoreByGame(2));

        // Verify that players do not share gameplay statistics.
        Assert.IsFalse(firstPlayer.HasStatsForGame(2));
        Assert.IsFalse(secondPlayer.HasStatsForGame(1));

        // Verify that both players can be retrieved by their IDs.
        Assert.AreSame(
            firstPlayer,
            playerManager.GetPlayerById(firstPlayer.PlayerId));

        Assert.AreSame(
            secondPlayer,
            playerManager.GetPlayerById(secondPlayer.PlayerId));
    }
}
