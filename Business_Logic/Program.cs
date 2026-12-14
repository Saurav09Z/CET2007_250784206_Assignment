namespace Services
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                PlayerManager playerManager = new PlayerManager();
               
               
                while (true)
                {
                   

                    Console.WriteLine("Welcome to the Game Library!");
                    Console.WriteLine("1.Add Player \n 2.List All Games \n 3.List All Players \n 4.Exit ");
                    Console.Write("Enter your choice: ");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            //Add player logic here
                            
                            Console.Write("Enter username: ");
                            string username = Console.ReadLine() ?? "";
                            Player newPlayer = playerManager.AddPlayer(username);
                            Console.WriteLine($"Added: {newPlayer.ToString()}\n");
                            break;
                        case 2:
                            // List all games logic here
                            Console.WriteLine("========= All games =========");
                            GameLibary gameLibrary = new GameLibary();
                            gameLibrary.ListAllGames();
                            Console.WriteLine();
                            break;
                        case 3:
                            // List all players logic here
                            Console.WriteLine("========= All players =========");
                            
                            playerManager.GetAllPlayers();
                            Console.WriteLine();
                            break;
                        case 4:
                            Console.WriteLine("Exiting...");
                            return;
                           
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Caught Error] {ex.Message}");

            }
        }
    }
}
