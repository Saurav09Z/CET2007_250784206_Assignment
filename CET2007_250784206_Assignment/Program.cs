using System.Numerics;
using Services; 
namespace CET2007_250784206_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
                PlayerManager playerManager = new PlayerManager();


                while (true)
                {


                    Console.Clear();
                    Console.WriteLine("====================================");
                    Console.WriteLine("   Welcome to the Game Library & Players Stat Manager!  ");
                    Console.WriteLine("====================================");
                    Console.WriteLine("1. Add Player");
                    Console.WriteLine("2. List All Games");
                    Console.WriteLine("3. List All Players");
                    Console.WriteLine("4. Record Gameplay Statistics");
                    Console.WriteLine("5. Exit");
                    Console.Write("\nEnter your choice: ");
                    
                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        Console.Clear();
                        Console.WriteLine("[Error] Please enter a valid number.");
                        PromptGoBack();
                        continue;
                    }
                    Console.Clear();

                    switch (choice)
                    {
                        case 1:
                            //Add player logic here
                           
                            Console.WriteLine("========= Add Player =========");
                            Console.Write("Enter username (or 0 to cancel): ");
                            string username = Console.ReadLine()?? "";
                            if (username.Trim() == "0")
                            {
                                Console.WriteLine("Operation cancelled.");
                                break;
                            }
                            try
                            {
                            Player newPlayer = playerManager.AddPlayer(username);
                            Console.WriteLine($"Added: {newPlayer.ToString()}\n");
                             }
                             catch (Exception ex)
                             {
                            Console.WriteLine($"[Caught Error] {ex.Message}");
                             
                             }
                             PromptGoBack();
                        break;
                        case 2:
                            // List all games logic here
                            Console.WriteLine("========= All games =========");
                            GameLibary gameLibrary = new GameLibary();
                            gameLibrary.ListAllGames();
                          
                            PromptGoBack();
                        break;
                        case 3:
                            // List all players logic here
                            Console.WriteLine("========= All players =========");
                            playerManager.GetAllPlayers();
                           
                            PromptGoBack();
                            break;
                        case 4:
                        try
                        {
                            // Record gameplay statistics logic here
                            Console.WriteLine("========= Record Gameplay Statistics =========");
                            Console.Write("Player ID:");
                            int playerId = int.Parse(Console.ReadLine() ?? "0");
                            Player player = playerManager.GetPlayerById(playerId); // This will throw an exception if the player doesn't exist
                            Console.Write("Game ID (1.Shiva, 2.Star Crusher): ");
                            int gameId = int.Parse(Console.ReadLine());
                            Console.Write("Hours Played: ");
                            double hours = double.Parse(Console.ReadLine());
                            Console.Write("Score: ");
                            int score = int.Parse(Console.ReadLine());
                            player.RecordStats(gameId, hours, score);
                            player.DisplayAllStats();
                            Console.WriteLine($"Recorded stats for Player ID {playerId}: Game ID {gameId}, Hours {hours}, Score {score}");

                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[Caught Error] {ex.Message}");
                        }
                            
                            PromptGoBack();
                            break;
                        case 5:
                            Console.WriteLine("Exiting...");
                            return;

                    }
                }
            
            

        }
        static void PromptGoBack()
        {
            Console.WriteLine("\n------------------------------------");
            Console.Write("Press 1 to go back to the main menu: ");

            // Loop until the user specifically presses '0'
            while (Console.ReadKey(true).KeyChar != '1')
            {
                // Ignore any other accidental key presses
            }
        }
    }
}
