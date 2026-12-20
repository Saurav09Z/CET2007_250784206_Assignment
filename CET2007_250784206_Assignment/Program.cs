using System.Numerics;
using System.Xml.Serialization;
using Services;
namespace CET2007_250784206_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            PlayerManager playerManager = new PlayerManager();
            GameLibary gameLibary = new GameLibary();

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
                Console.WriteLine("5. Update Gameplay Statistics");
                Console.WriteLine("6. Search Players");
                Console.WriteLine("7. Generate Most Active Players Report");
                Console.WriteLine("8. Generate Top Score Report");
                Console.WriteLine("9. Exit");
                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {

                    Console.WriteLine("\n[Error] Please enter a valid number.");
                    PromptGoBack();
                    continue;
                }

                if (choice < 1 || choice > 9)
                {
                    Console.WriteLine("\n[Error] Please enter a valid choice (1-9).");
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
                        string username = Console.ReadLine() ?? "";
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
                        foreach (var player in playerManager.GetAllPlayers())
                        {
                            Console.WriteLine(player.ToString());
                        }

                        PromptGoBack();
                        break;
                    case 4:
                        RecordGameplayStats(playerManager);
                        break;
                    case 5:
                        UpdateGameplayStats(playerManager);
                        break;
                    case 6:
                        SearchPlayers(playerManager);
                        break;
                    case 7:
                        var report = new MostActiveReport(playerManager.GetAllPlayers().ToList());
                        report.GenerateReport();
                        PromptGoBack();
                        break;
                    case 8:
                        GenerateTopScoreReport(playerManager, gameLibary);
                        break;
                    case 9:
                        Console.WriteLine("Exiting...");
                        return;

                }
            }



        }

        public static void GenerateTopScoreReport(PlayerManager playerManager, GameLibary gameLibary)
        {
            while (true)
            {
                try
                {
                    // Generate Top Score Report
                    Console.WriteLine("========= Top Score Report for Game =========");
                    foreach (var item in gameLibary.GetAllGames())
                    {
                        Console.WriteLine($"{item.GameId}. {item.Title}");
                    }
                    int selectedGameId = ReadInt("Enter Game ID to generate report (or 0 to cancel): ");
                    if (selectedGameId == 0)
                    {
                        return;
                    }
                    if(selectedGameId < 1 || selectedGameId > gameLibary.GetAllGames().Count())
                    {
                        throw new ArgumentException("Invalid Game ID. Please enter a valid Game ID from the list.");
                    }
                    
                    var topScoreReport = new TopScoreReport(playerManager.GetAllPlayers().ToList(), selectedGameId);
                    topScoreReport.GenerateReport();
                    Console.Write("\nPress any key to generate another report or '0' to exit: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        return;
                    }
                    Console.Clear();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Caught Error] {ex.Message}");
                    Console.Write("\nPress any key to continue or '0' to exit: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        return;
                    }
                    Console.Clear();
                }
            }
        }
        public static void UpdateGameplayStats(PlayerManager playerManager)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("========= Update Gameplay Statistics =========");
                    int playerId = ReadInt("Player ID: ");

                    Player player = playerManager.GetPlayerById(playerId); // This will throw an exception if the player doesn't exist

                    int gameId = ReadInt("Game ID (1.Shiva, 2.Star Crusher): ");
                    if (gameId != 1 && gameId != 2)
                    {
                        throw new ArgumentException("Invalid Game ID. Please enter 1 or 2.");
                    }
                    if (!player.HasStatsForGame(gameId))
                    {
                        throw new InvalidOperationException("No existing stats found for this game to update.");
                    }

                    Console.Write("Additional Hours Played: ");
                    double hours = double.Parse(Console.ReadLine());

                    int score = ReadInt("New Score: ");

                    player.UpdateStats(gameId, hours, score);

                    player.DisplayAllStats();



                    Console.Write("Press any key to continue or '0' to exit: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        return;
                    }
                    Console.Clear();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Caught Error] {ex.Message}");
                    Console.Write("Press any key to continue or '0' to exit: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        return;
                    }
                    Console.Clear();
                }
            }
        }
        public static void RecordGameplayStats(PlayerManager playerManager)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("========= Record Gameplay Statistics =========");
                    int playerId = ReadInt("Player ID: ");
                    Player player = playerManager.GetPlayerById(playerId); // This will throw an exception if the player doesn't exist

                    int gameId = ReadInt("Game ID (1.Shiva, 2.Star Crusher): ");
                    if (gameId != 1 && gameId != 2)
                    {
                        throw new ArgumentException("Invalid Game ID. Please enter 1 or 2.");
                    }
                    if (player.HasStatsForGame(gameId))
                    {
                        throw new InvalidOperationException("Player already has stats recorded for this game.");
                    }
                    Console.Write("Hours Played: ");
                    double hours = double.Parse(Console.ReadLine());

                    Console.Write("Score: ");
                    int score = int.Parse(Console.ReadLine());

                    player.RecordStats(gameId, hours, score);

                    player.DisplayAllStats();

                    Console.Write("Press any key to continue or '0' to exit: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        return;
                    }
                    Console.Clear();

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Caught Error] {ex.Message}");
                    Console.Write("Press any key to continue or '0' to exit: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        return;
                    }
                    Console.Clear();
                }
            }

        }

        public static void SearchPlayers(PlayerManager playerManager)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("========= Search Players =========");
                    Console.WriteLine("1. Search by ID");
                    Console.WriteLine("2. Search by Username");
                    Console.Write("Enter your choice (or 0 to exit): ");
                    string choice = Console.ReadLine()?.Trim() ?? "";
                    Console.Clear();
                    switch (choice)
                    {
                        case "1":
                            SearchById(playerManager);
                            break;

                        case "2":
                            SearchByUsername(playerManager);
                            break;
                        case "0":
                            return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Caught Error] {ex.Message}");
                    Console.Write("Press any key to continue or '0' to Exit: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        return;
                    }
                    Console.Clear();
                }
            }
        }

        public static void SearchByUsername(PlayerManager playerManager)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("========= Search by Username =========");
                    Console.Write("Enter Username: ");
                    string username = Console.ReadLine()?.Trim() ?? "";
                    Player? playerByUsername = playerManager.GetPlayerByUsername(username);
                    if (playerByUsername == null)
                    {
                        Console.WriteLine($"\nNo player found with username '{username}'.");
                        Console.Write("\nPress any key to continue or '0' to go back: ");
                        if (Console.ReadKey(true).KeyChar == '0')
                        {
                            Console.Clear();
                            return;
                        }
                        Console.Clear();
                        continue;
                    }
                    Console.WriteLine($"Found: {playerByUsername.ToString()}\n");
                    playerByUsername.DisplayAllStats();
                    Console.Write("\nPress any key to continue or '0' to go back: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        Console.Clear();
                        return;
                    }
                    Console.Clear();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Caught Error] {ex.Message}");
                    Console.Write("Press any key to continue or '0' to go back: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        Console.Clear();
                        return;
                    }
                    Console.Clear();
                }
            }
        }

        public static void SearchById(PlayerManager playerManager)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("========= Search by ID =========");
                    int playerId = ReadInt("Enter Player ID: ");
                    Player? playerById = playerManager.GetPlayerById(playerId);
                    if (playerById == null)
                    {
                        Console.WriteLine($"\nPlayer not found for ID '{playerId}'.");
                        Console.Write("\nPress any key to continue or '0' to go back: ");
                        if (Console.ReadKey(true).KeyChar == '0')
                        {
                            Console.Clear();
                            return;
                        }
                        Console.Clear();
                        continue;
                    }   
                    Console.WriteLine($"Found: {playerById.ToString()}\n");
                    playerById.DisplayAllStats();
                    Console.Write("\nPress any key to continue or '0' to go back: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        Console.Clear();
                        return;
                    }
                    Console.Clear();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Caught Error] {ex.Message}");
                    Console.Write("Press any key to continue or '0' to go back: ");
                    if (Console.ReadKey(true).KeyChar == '0')
                    {
                        Console.Clear();
                        return;
                    }
                    Console.Clear();
                }
            }
        }
        public static void PromptGoBack()
        {
            Console.WriteLine("\n------------------------------------");
            Console.Write("Press 1 to go back to the main menu: ");

            // Loop until the user specifically presses '0'
            while (Console.ReadKey(true).KeyChar != '1')
            {
                // Ignore any other accidental key presses
            }
        }
        public static int ReadInt(string prompt)
        {

            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? "";

            if (int.TryParse(input, out int result))
            {
                return result;
            }

            throw new ArgumentException("Invalid input. Please enter a valid integer.");

        }
    }
}
