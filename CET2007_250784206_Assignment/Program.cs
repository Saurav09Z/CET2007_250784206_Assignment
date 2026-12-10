namespace CET2007_250784206_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Add sample players
                PlayerManager playerManager = new PlayerManager();
                Player p1 = playerManager.AddPlayer("ShadowNinja");
                Player p2 = playerManager.AddPlayer("PixelQueen");
                Console.WriteLine($"Added: {p1.ToString()}");
                Console.WriteLine($"Added: {p2.ToString()}");

                // Display all players
                Console.WriteLine("\n--- All Players ---");
                foreach (var player in playerManager.GetAllPlayers())
                {
                    Console.WriteLine(player.ToString());
                }

                // Verify duplicate check triggers an error
                Console.WriteLine("\nTesting duplicate username...");
                playerManager.AddPlayer("ShadowNinja");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Caught Error] {ex.Message}");
                
            }

        }
    }
}
