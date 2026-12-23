using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Persistence.DTOs
{
    internal class PlayerStatsDto
    {
        public int GameId { get; set; }
        public double HoursPlayed { get; set; }

        public int HighScore { get; set; }
    }
}
