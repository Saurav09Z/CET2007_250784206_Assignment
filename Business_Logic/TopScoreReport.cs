using System;
using System.Collections.Generic;
using System.Text;
using Services.Abstract;

namespace Services
{
    public class TopScoreReport : Report
    {
        public int GameId { get; set; }
        public TopScoreReport(List<Player> players, int gameId) : base(players)
        {
            GameId = gameId;   
        }
        public override void GenerateReport()
        {
            bool noPlayersHaveGameStats = Players.All(p => !p.HasStatsForGame(GameId));

            if (noPlayersHaveGameStats)
            {
                Console.WriteLine("\nNo players have statistics for the selected game.");
                return;
            }

            int count = 1;
            var libary = new GameLibary();
            Players.Sort((p1, p2) => p2.GetScoreByGame(GameId).CompareTo(p1.GetScoreByGame(GameId)));
            Console.WriteLine($"\n===========Players Top Score for Game {libary.GetGameById(GameId)?.Title} ============");
            foreach (var player in Players)
            {
                if (player.HasStatsForGame(GameId))
                {
                    Console.WriteLine(
                      $"{count}. {player.Username} - {player.GetScoreByGame(GameId)} points");
                    count++;
                }
            }
            Console.WriteLine("=========== ===================== ============");
        }
    }
}
