using GameLibrary.Services;

namespace GameLibrary.Tests;

[TestClass]
public class TestFixture_PlayerTests
{
    [TestMethod]
    public void Player_TestValidDetails_PlayerCreatedSuccessfully()
    {
        // Arrange and Act
        var player = new Player(1,"saurav");

        // Assert
        Assert.IsNotNull(player);
        Assert.AreEqual(1, player.PlayerId);
        Assert.AreEqual("saurav", player.Username);
    }

    [TestMethod]
    public void Player_TestInvalidId_ThrowsArgumentOutOfRangeException()
    {
        //Act and Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Player(0, "saurav"));
    }

    [TestMethod]
    public void Player_TestEmptyUsername_ThrowsArgumentException()
    {
        // Act and Assert
        Assert.Throws<ArgumentException>(() => new Player(1, " "));
    }

    [TestMethod]
    public void RecordStats_TestDuplicateGameId_ThrowsInvalidOperationException()
    {
        // Arrange
        var player = new Player(1, "saurav");

        // Act
        player.RecordStats(1, 2.0, 100);

        // Assert
        Assert.Throws<InvalidOperationException>(() => player.RecordStats(1, 3.0, 150));
    }
}
