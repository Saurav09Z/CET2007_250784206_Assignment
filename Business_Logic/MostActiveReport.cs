using System;
using System.Collections.Generic;
using System.Text;
using Services.Abstract;

namespace Services
{
    public class MostActiveReport : Report
    {
        public MostActiveReport(List<Player> players) : base(players)
        {
        }

        public override void GenerateReport()
        {
            Players.Sort((p1, p2) => p2.GetTotalHoursPlayed().CompareTo(p1.GetTotalHoursPlayed()));
            Console.WriteLine("===========Most Active Players Report============");
            foreach (var player in Players)
            {
                Console.WriteLine(
                  $"{player.Username} - {player.GetTotalHoursPlayed():F2} hours");
            }
            Console.WriteLine("=========== ===================== ============");
        }
    }
}
