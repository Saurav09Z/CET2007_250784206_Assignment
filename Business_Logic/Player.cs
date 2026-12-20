using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace Services
{
    public class Player
    {
        public int PlayerId { get; private set; }
        public string Username { get; private set; }
       
        List<PlayerStats> playerStats = new List<PlayerStats>();

        public Player( int playerId, string username)
        {
            PlayerId = playerId;
            Username = username;
            
        }

        public void RecordStats(int gameId, double hours, int score)
        {
            var stats = new PlayerStats(gameId, hours, score);
           
            playerStats.Add(stats);
        }

        public double GetTotalHoursPlayed()
        {
            double totalHours = 0;
            foreach (var stats in playerStats)
            {
                totalHours += stats.HoursPlayed;
            }
            return totalHours;

            //return playerStats.Sum(stats => stats.HoursPlayed);
        }

        public int GetScoreByGame(int gameId)
        {
            int score = 0;
            foreach (var stats in playerStats)
            {
                if (stats.GameId == gameId)
                {
                    score = stats.HighScore;
                }

            }
            return score;
        }           
           
        

        public void UpdateStats(int gameId, double hours, int score)
        {
            //PlayerStats stats = null;
            //Console.WriteLine("Old stats: ");
            //foreach (var item in playerStats)
            //{
            //    if(item.GameId == gameId)
            //    {
            //        Console.WriteLine(item.ToString());

            //        stats = item;
            //    }
            //}


            var stats = playerStats.FirstOrDefault(s => s.GameId == gameId);
            if (stats!=null)
            {
                stats.RecordGameplay(hours, score);
                return;
            }

            throw new InvalidOperationException($"No existing stats found for Game ID {gameId} to update.");
        }

        public void DisplayAllStats()
        {
            Console.WriteLine($"\nStats for Player: {Username} (ID: {PlayerId})");
            if (playerStats.Count == 0)
            {
                Console.WriteLine("No stats available.");
            }
            else
            {
                foreach (var stats in playerStats)
                {
                    Console.WriteLine(stats.ToString());
                }
            }
            Console.WriteLine(); // Add an empty line for better readability
        }



        public bool HasStatsForGame(int gameId)
        {
            return playerStats.Any(s => s.GameId == gameId);
        }
        public override string ToString()
        {
            return $"PlayerId: {PlayerId}, Username: {Username}";
        }

    }
}   




