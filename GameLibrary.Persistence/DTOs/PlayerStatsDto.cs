using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Persistence.DTOs
{
    /// <summary>
    /// Represents gameplay statistics for JSON serialization and deserialization.
    /// </summary>
    internal class PlayerStatsDto
    {
        public int GameId { get; set; }
        public double HoursPlayed { get; set; }
        public int HighScore { get; set; }
    }
}
