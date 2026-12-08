using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace CET2007_250784206_Assignment
{
    internal class Player
    {
        public int PlayerId { get; private set; }
        public string Username { get; private set; }
       
        List<PlayerStats> playerStats = new List<PlayerStats>();

        public Player( string username)
        {
            PlayerId = Random.Shared.Next(100000, 999999); ;
            Username = username;
            
        }

        public void RecordStats(int gameId, double hours, int score)
        {
            var stats = new PlayerStats(gameId, hours, score);
           
            playerStats.Add(stats);
        }

        public void UpdateStats(int gameId, double hours, int score)
        {
            var stats = playerStats.FirstOrDefault(s => s.GameId == gameId);
            if (stats != null)
            {
                stats.RecordGameplay(hours, score);
               
            }
        }

        public void DisplayAllStats()
        {
            Console.WriteLine($"Stats for Player: {Username} (ID: {PlayerId})");
            foreach (var stats in playerStats)
            {
                Console.WriteLine(stats.ToString());
            }
        }

        public override string ToString()
        {
            return $"PlayerId: {PlayerId}, Username: {Username} Total Hours Played: {playerStats.Sum(s => s.HoursPlayed)}";
        }

    }
}   




