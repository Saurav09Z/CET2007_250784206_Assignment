using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    internal class PlayerStats
    {
        public int GameId { get; set; }
        public double HoursPlayed { get; set; }

        public int HighScore { get; set; }

        public PlayerStats(int gameId, double hoursPlayed, int highScore)
        {
            GameId = gameId;
            HoursPlayed = hoursPlayed;
            HighScore = highScore;
        }

        public void RecordGameplay(double hours, int score)
        {
            HoursPlayed += hours;

            if (score > HighScore)
            {
                HighScore = score;
            }
            else
            { 
                Console.WriteLine($"\nScore {score} is not higher than the current high score {HighScore}. High score remains unchanged.\n");
            }
        
        }





        public override string ToString()
        {
            return $"GameId: {GameId}, Hours Played: {HoursPlayed}, High Score: {HighScore}";
        }
    }
}
