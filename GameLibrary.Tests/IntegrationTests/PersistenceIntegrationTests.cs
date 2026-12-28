using GameLibrary.Persistence;
using GameLibrary.Services;

namespace GameLibrary.Tests;

[TestClass]
public class PersistenceIntegrationTests
{
    [TestMethod]
    public void SaveAndLoadPlayers_RestoresSavedPlayerData()
    {
        // Arrange
        string testDirectory = Path.Combine(
            Path.GetTempPath(),
            "GameLibraryTests",
            Guid.NewGuid().ToString());

        string filePath = Path.Combine(testDirectory, "players.json");

        try
        {
            PlayerManager playerManager = new PlayerManager();
            JsonDataStore dataStore = new JsonDataStore(filePath);

            // Add a player and record gameplay statistics.
            playerManager.AddPlayer("TestPlayer");

            Player? player = playerManager.GetPlayerByUsername("TestPlayer");

            Assert.IsNotNull(player);

            player!.RecordStats(1, 5.5, 300);

            // Act - Save the player data and load it again.
            dataStore.SavePlayers(playerManager.GetAllPlayers());

            List<Player> loadedPlayers = dataStore.LoadPlayers();

            // Assert - Verify that the player was restored.
            Assert.AreEqual(1, loadedPlayers.Count);

            Player loadedPlayer = loadedPlayers[0];

            Assert.AreEqual(player.PlayerId, loadedPlayer.PlayerId);
            Assert.AreEqual("TestPlayer", loadedPlayer.Username);

            // Verify that gameplay statistics were restored.
            Assert.IsTrue(loadedPlayer.HasStatsForGame(1));
            Assert.AreEqual(5.5, loadedPlayer.GetTotalHoursPlayed(), 0.001);
            Assert.AreEqual(300, loadedPlayer.GetScoreByGame(1));

            // Verify that loading created a separate Player object.
            Assert.AreNotSame(player, loadedPlayer);
        }
        finally
        {
            // Remove the temporary test files.
            if (Directory.Exists(testDirectory))
                Directory.Delete(testDirectory, true);
        }
    }
}
