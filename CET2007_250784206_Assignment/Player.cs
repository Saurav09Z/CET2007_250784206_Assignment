using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace CET2007_250784206_Assignment
{
    internal class Player
    {
        public int PlayerId { get; private set; }
        public string Username { get; private set; }
        public int HoursPlayed { get; set; }
        public int HighScore { get; set; }

        public Player( string username, int hoursPlayed, int highScore)
        {
            PlayerId = Random.Shared.Next(100000, 999999); ;
            Username = username;
            HoursPlayed = hoursPlayed;
            HighScore = highScore;
        }

        public void AddHoursPlayed(int hours)
        {
            HoursPlayed += hours;
        }

        public void UpdateHighScore(int newScore)
        {
            if (newScore > HighScore)
            {
                HighScore = newScore;
            }
        }
    }
}   




