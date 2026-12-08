namespace CET2007_250784206_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<Player> players = new List<Player>();
            //while (true)
            //{
            //    Console.WriteLine("Welcome to the Player Management System!");
            //    Console.Write("1.Add Player\n2.View Players\n3.Edit Player Scores\n4.Exit\nChoose an option: ");

            //    switch (Console.ReadLine())
            //    {
            //        case "1":
            //            Console.WriteLine("\nEnter player details:");
            //            Console.Write("Username: ");
            //            string username = Console.ReadLine() ?? "Unknown";
            //            Console.Write("Hours Played: ");
            //            int hoursPlayed = int.Parse(Console.ReadLine() ?? "0");
            //            Console.Write("High Score: ");
            //            int highScore = int.Parse(Console.ReadLine() ?? "0");
                        
            //            Player player = new Player(username, hoursPlayed, highScore);
            //            players.Add(player);
            //            Console.WriteLine($"\nPlayer {username} added successfully with ID: {player.PlayerId}\n");
            //            break;
            //        case "2":
            //            if (players.Count > 0)
            //            {
            //                Console.WriteLine("\nPlayer List:");
            //                foreach (var p in players)
            //                {
            //                    Console.WriteLine($"ID: {p.PlayerId}, Username: {p.Username}, Hours Played: {p.HoursPlayed}, High Score: {p.HighScore}\n");
            //                }

            //            }
            //            else
            //            {
            //                Console.WriteLine("\nNo players found.\n");
            //            }
            //            break;
            //        case"3":
            //            Console.WriteLine("\nEnter the Player ID to edit:");
            //            int playerIdToEdit = int.Parse(Console.ReadLine() ?? "0");
            //            Player playerToEdit = players.Find(p => p.PlayerId == playerIdToEdit);
            //            if (playerToEdit != null)
            //            {
            //                Console.WriteLine($"\nEditing {playerToEdit.Username}'s score");
                           
            //                Console.Write("Enter new high score (or press Enter to skip): ");
            //                string newScoreInput = Console.ReadLine()?? "0";
            //                if (!string.IsNullOrEmpty(newScoreInput))
            //                {
            //                    int newScore = int.Parse(newScoreInput);
            //                    playerToEdit.UpdateHighScore(newScore);
            //                    Console.WriteLine($"Updated High Score: {playerToEdit.HighScore}");
            //                    break;
            //                }
            //            }
            //            else
            //            {
            //                Console.WriteLine("\nPlayer not found.\n");
            //            }
            //            break;
            //        case "4":
            //            Console.WriteLine("\nExiting the program. Goodbye!");
            //            return;
            //    }
            //}
            
            var player1= new Player("Saurav");
            player1.ToString();
            player1.RecordStats(1, 5.5, 200);
            player1.RecordStats(2, 3.0, 150); // checking if player stats can be recorded for multiple games
            player1.DisplayAllStats();
            Console.WriteLine(player1.ToString());

            var player2 = new Player("John");
            player2.ToString();
            player2.RecordStats(1, 4.0, 180);
            player2.UpdateStats(1, 2.0, 220); // Update John's stats for game 1
            player2.DisplayAllStats();

        }
    }
}
