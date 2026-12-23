using GameLibrary.Persistence;
using GameLibrary.Services;
using System.Text.Json;
namespace GameLibrary.Tests;

[TestClass]
public class TestFixture_JsonDataStoreTests
{
    [TestMethod]
    public void SaveAndLoad_TestValidPlayers_PlayersLoadedSuccessfully()
    {
        //Arrange
        string testFilePath = Path.Combine(Path.GetTempPath(),Guid.NewGuid() + ".json");

        try
        {
            var dataStore = new JsonDataStore(testFilePath);

            var player = new Player(1, "Saurav");
            player.RecordStats(1, 5.5, 250);

            //Act
            dataStore.SavePlayers(new List<Player> { player });

            var loadedPlayers = dataStore.LoadPlayers();

            var loadedStats = loadedPlayers[0].GetAllStats();
            Assert.AreEqual(1, loadedPlayers.Count);
            Assert.AreEqual(1, loadedStats.Count);
            Assert.AreEqual("Saurav", loadedPlayers[0].Username);
            Assert.AreEqual(5.5, loadedStats[0].HoursPlayed);
            Assert.AreEqual(250, loadedStats[0].HighScore);
        }
        finally
        {
            if (File.Exists(testFilePath))
                File.Delete(testFilePath);
        }
    }

    [TestMethod]
    public void LoadPlayers_TestFileDoesNotExist_ReturnsEmptyList()
    {
        string testFilePath = Path.Combine(Path.GetTempPath(),Guid.NewGuid() + ".json");

        var dataStore = new JsonDataStore(testFilePath);

        var players = dataStore.LoadPlayers();

        Assert.IsNotNull(players);
        Assert.AreEqual(0, players.Count);
    }

    [TestMethod]
    public void LoadPlayers_TestInvalidJson_ThrowsJsonException()
    {
        // Arrange
        string testFilePath = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid() + ".json");

        try
        {
            File.WriteAllText(testFilePath, "{ invalid json");

            var dataStore = new JsonDataStore(testFilePath);

            // Act and Assert
            Assert.Throws<JsonException>(() => dataStore.LoadPlayers());
        }
        finally
        {
            if (File.Exists(testFilePath))
                File.Delete(testFilePath);
        }
    }
}
