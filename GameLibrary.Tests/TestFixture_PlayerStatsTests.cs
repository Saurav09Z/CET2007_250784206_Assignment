using GameLibrary.Services;
namespace GameLibrary.Tests;

[TestClass]
public class TestFixture_PlayerStatsTests
{
    [TestMethod]
    public void PlayerStats_TestValidDetails_StatsCreatedSuccessfully()
    {
        var stats = new PlayerStats(1,5.5,100);

        Assert.IsNotNull(stats);
        Assert.AreEqual(1, stats.GameId);
        Assert.AreEqual(5.5, stats.HoursPlayed);
        Assert.AreEqual(100, stats.HighScore);
    }


    [TestMethod]
    public void PlayerStats_TestNegativeHours_ThrowsArgumentOutOfRangeException()
    {
      

        Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerStats(1, -5.0, 100));
    }

    [TestMethod]
    public void RecordGameplay_TestHigherScore_HoursAndHighScoreUpdated()
    {
        var stats = new PlayerStats(1, 5.0, 100);

        bool result = stats.RecordGameplay(2.0, 150);

        Assert.AreEqual(7.0, stats.HoursPlayed);
        Assert.AreEqual(150, stats.HighScore);
        Assert.IsTrue(result);
    }
}
