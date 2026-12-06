namespace CET2007_250784206_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Player> players = new List<Player>();

            Console.WriteLine("Welcome to the Player Management System!");
            Console.Write("1.Add Player\n2.View Players\nChoose an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine("Enter player details:");
                    Console.Write("Username: ");
                    string username = Console.ReadLine() ?? "Unknown";
                    Console.Write("Hours Played: ");
                    int hoursPlayed = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("High Score: ");
                    int highScore = int.Parse(Console.ReadLine() ?? "0");

                    Player player = new Player(username, hoursPlayed, highScore);
                    players.Add(player);
                    break;
                case "2":
                    Console.WriteLine("Player List:");
                    foreach (var p in players)
                    {
                        Console.WriteLine($"ID: {p.PlayerId}, Username: {p.Username}, Hours Played: {p.HoursPlayed}, High Score: {p.HighScore}");
                    }
                    break;
            }


            
        }
    }
}
