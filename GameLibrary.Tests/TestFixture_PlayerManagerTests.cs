using GameLibrary.Services;
namespace GameLibrary.Tests;


[TestClass]
public class TestFixture_PlayerManagerTests
{
    [TestMethod]
    public void AddPlayer_TestValidUsername_PlayerAddedSuccessfully()
    {
        // Arrange
        var manager = new PlayerManager();

        // Act
        var player = manager.AddPlayer("saurav");

        //Assert
        Assert.IsNotNull(player);
        Assert.AreEqual(1, player.PlayerId);
        Assert.AreEqual("saurav", player.Username);
        Assert.AreSame(player, manager.GetPlayerById(1));
    }

    [TestMethod]
    public void AddPlayer_TestDuplicateUsername_ThrowsInvalidOperationException()
    {
        // Arrange
        var manager = new PlayerManager();
        manager.AddPlayer("Saurav");

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() => manager.AddPlayer("saurav"));
    }

    [TestMethod]
    public void GetPlayerById_TestExistingId_ReturnsPlayer()
    {
        // Arrange
        var manager = new PlayerManager();
        var player = manager.AddPlayer("saurav");

        // Act
        var result = manager.GetPlayerById(1);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreSame(player, result);
    }

    [TestMethod]
    public void GetPlayerByUsername_TestExistingUsername_ReturnsPlayer()
    {
        // Arrange
        var manager = new PlayerManager();
        manager.AddPlayer("Alex");
        var player = manager.AddPlayer("Saurav");
        manager.AddPlayer("John");

        // Act
        var result = manager.GetPlayerByUsername("saurav");

        // Assert
        Assert.IsNotNull(result);
        Assert.AreSame(player, result);
    }

    [TestMethod]
    public void RestorePlayers_TestValidPlayers_NextPlayerIdUpdated()
    {
        // Arrange
        var manager = new PlayerManager();

        var loadedPlayers = new List<Player>
        {
        new Player(3, "Alex"),
        new Player(5, "Saurav")
         };

        // Act
        manager.RestorePlayers(loadedPlayers);
        var newPlayer = manager.AddPlayer("John");

        // Assert
        Assert.AreEqual(3, manager.GetAllPlayers().Count());
        Assert.AreEqual(6, newPlayer.PlayerId);
    }

    [TestMethod]
    public void RestorePlayers_TestDuplicatePlayerIds_ThrowsInvalidOperationException()
    {
        // Arrange
        var manager = new PlayerManager();

        var loadedPlayers = new List<Player>
    {
        new Player(1, "Alex"),
        new Player(1, "Saurav")
    };

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() => manager.RestorePlayers(loadedPlayers));
    }

    [TestMethod]
    public void RestorePlayers_TestDuplicateUsernames_ThrowsInvalidOperationException()
    {
        // Arrange
        var manager = new PlayerManager();

        var loadedPlayers = new List<Player>
        {
        new Player(1, "Alex"),
        new Player(2, "alex")
        };

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() => manager.RestorePlayers(loadedPlayers));
    }
}
