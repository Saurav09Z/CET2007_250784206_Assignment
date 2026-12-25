using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GameLibrary.Presentation.Helpers
{
    internal static class ConsoleHelper
    {
        public static void PromptGoBack()
        {
            Console.WriteLine("\n------------------------------------");
            Console.Write("Press 0 to go back to the main menu: ");

            // Loop until the user specifically presses '0'
            while (Console.ReadKey(true).KeyChar != '0')
            {
                // Ignore any other accidental key presses
            }
        }

        public static int ReadInt(string prompt)
        {

            int promptLine = Console.CursorTop;
            int? errorLine = null;

            while (true)
            {
                // Clear the previous prompt and invalid input
                Console.SetCursorPosition(0, promptLine);
                Console.Write(new string(' ', Console.WindowWidth - 1));
                Console.SetCursorPosition(0, promptLine);

               
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";

                if (int.TryParse(input, out int result))
                {
                    // Clear the error message after valid input
                    if (errorLine.HasValue)
                    {
                        Console.SetCursorPosition(0, errorLine.Value);
                        Console.Write(new string(' ', Console.WindowWidth - 1));

                        // Move cursor back to the line after the accepted input
                        Console.SetCursorPosition(0, promptLine + 1);
                    }

                    return result;
                }

                // Display error below the prompt
                errorLine = Console.CursorTop;
                Console.WriteLine("Invalid input. Please enter a valid integer.Try again.");
            }

        }

        public static double ReadDouble(string prompt)
        {
            int promptLine = Console.CursorTop;
            int? errorLine = null;

            while (true)
            {
                // Clear the previous prompt and invalid input
                Console.SetCursorPosition(0, promptLine);
                Console.Write(new string(' ', Console.WindowWidth - 1));
                Console.SetCursorPosition(0, promptLine);

                
                Console.Write(prompt);

                string input = Console.ReadLine()?.Trim() ?? "";

                if (double.TryParse(input, out double result) && double.IsFinite(result))
                {
                    // Clear the error message after valid input
                    if (errorLine.HasValue)
                    {
                        Console.SetCursorPosition(0, errorLine.Value);
                        Console.Write(new string(' ', Console.WindowWidth - 1));

                        // Move cursor back to the line after the accepted input
                        Console.SetCursorPosition(0, promptLine + 1);
                    }

                    return result;
                }

                // Display error below the prompt
                errorLine = Console.CursorTop;
                Console.WriteLine("Invalid input. Please enter a valid number. Try again.");
            }
        }

        public static bool WaitForUser(string? prompt = null)
        {
            if(prompt is null)
            {
                Console.Write("Press any key to continue or '0' to return to the main menu: ");
            }
            else
            {
                Console.WriteLine($"Press any key to continue or '0' to {prompt}");
            }    

           

            bool shouldExit = Console.ReadKey(true).KeyChar == '0';

            Console.Clear();

            return shouldExit;
        }

        /// <summary>
        /// Displays the player's gameplay statistics for all recorded games.
        /// </summary>
        /// <param name="player"></param>
        public static void DisplayPlayerStats(Player player)
        {
            Console.WriteLine($"\nStats for Player: {player.Username} (ID: {player.PlayerId})");

            var statsList = player.GetAllStats();

            if (!statsList.Any())
            {
                Console.WriteLine("No stats available.");
            }
            else
            {
                foreach (var stats in statsList)
                {
                    Console.WriteLine(stats);
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Displays a generated report showing either players' total gameplay hours
        /// or their high scores for a selected game.
        /// </summary>
        /// <param name="players">The players included in the report.</param>
        /// <param name="reportTitle">The title displayed above the report.</param>
        /// <param name="gameId">The optional game ID used to display high scores.</param>
        public static void DisplayReport(IEnumerable<Player> players, string reportTitle, int? gameId = null)
        {
            Console.WriteLine($"\n=========== {reportTitle} ===========");

            int count = 1;

            foreach (var player in players)
            {
                if (gameId.HasValue)
                {
                    Console.WriteLine(
                        $"{count}. {player.Username} - {player.GetScoreByGame(gameId.Value)}");
                }
                else
                {
                    Console.WriteLine(
                        $"{count}. {player.Username} - {player.GetTotalHoursPlayed():F2} hours");
                }

                count++;
            }

            Console.WriteLine("==========================================");
        }


        public static string? GetUsernameError(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return "Username cannot be empty.";

            if (username.Length < 3 || username.Length > 20)
                return "Username must be 3 to 20 characters.";

            if (!username.All(c => char.IsLetterOrDigit(c) || c == '_'))
                return "Use only letters, numbers and underscores.";

            return null;
        }

        public static bool ConfirmAction(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (Y/N): ");
                string choice = (Console.ReadLine() ?? "").Trim();

                if (choice.Equals("Y", StringComparison.OrdinalIgnoreCase))
                    return true;

                if (choice.Equals("N", StringComparison.OrdinalIgnoreCase))
                    return false;

                Console.WriteLine("\nInvalid choice. Please enter Y or N.\n");
            }
        }
    }
}
