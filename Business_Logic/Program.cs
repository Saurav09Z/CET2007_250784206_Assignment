namespace Services
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var players = new List<Player>
            {
                new Player(1, "Alice"),
                new Player(2, "Bob"),
                new Player(3, "Charlie")
            };

            players[0].RecordStats(1, 10.5, 200);
            players[0].RecordStats(2, 5.0, 60);
            players[1].RecordStats(1, 15.5, 20);
            players[1].RecordStats(2, 5.6, 40);
            players[2].RecordStats(1, 10.5, 70);
            players[2].RecordStats(2, 20.0, 100);

            Console.WriteLine($"Alice's score for Game 1: {players[0].GetScoreByGame(1)}");
            Console.WriteLine($"Alice's score for Game 2: {players[0].GetScoreByGame(2)}");

            var report = new MostActiveReport(players);
            var report2 = new TopScoreReport(players, 1);
            var report3 = new TopScoreReport(players, 2);
            report.GenerateReport();
            report2.GenerateReport();
            report3.GenerateReport();
        }
    }
}
