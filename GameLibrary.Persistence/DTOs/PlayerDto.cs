using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Persistence.DTOs
{
    /// <summary>
    /// Represents player data for JSON serialization and deserialization.
    /// </summary>
    internal class PlayerDto
    {
        public int PlayerId { get;  set; }
        public string Username { get; set; } = string.Empty;
        public  List<PlayerStatsDto> PlayerStats { get; set; } = new ();
    }
}
