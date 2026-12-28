using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GameLibrary.Presentation.Helpers
{
    /// <summary>
    /// Provides shared console input, output, validation and navigation methods
    /// used throughout the application.
    /// </summary>
    internal static class ConsoleHelper
    {
        private delegate bool TryParser<T>(string input, out T result);

        /// <summary>
        /// Displays a success or error message between two lines.
        /// </summary>
        public static void ShowMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            const int minimumWidth = 40;
            const int padding = 4;

            // Calculate the required width based on the longest message line.
            int longest = message.Split('\n').Max(text => text.Trim().Length);
            int width = Math.Max(minimumWidth, longest + padding * 2);

            string line = new string('-', width);
            Console.WriteLine($"\n{line}\n    {message}\n{line}\n");
        }

        /// <summary>
        /// Waits until the user presses 0 to return to the main menu.
        /// </summary>
        public static void WaitForMainMenu()
        {
            Console.WriteLine("\n------------------------------------");
            Console.Write("Press 0 to go back to the main menu: ");

            // Loop until the user specifically presses '0'
            while (Console.ReadKey(true).KeyChar != '0')
            {
                // Ignore any other accidental key presses
            }
        }

        /// <summary>
        /// Reads and validates an integer from the user.
        /// </summary>
        /// <param name="prompt">The prompt displayed when requesting an integer.</param>
        /// <returns>The integer entered by the user.</returns>
        public static int ReadInt(string prompt) =>
            ReadValue<int>(prompt, int.TryParse,
                "Invalid input. Please enter a valid integer. Try again.");

        /// <summary>
        /// Reads and validates a finite numeric value from the user.
        /// </summary>
        /// <param name="prompt">The prompt displayed when requesting a numeric value.</param>
        /// <returns>The finite numeric value entered by the user.</returns>
        public static double ReadDouble(string prompt) =>
            ReadValue<double>(prompt,
                (string input, out double value) =>
                    double.TryParse(input, out value) && double.IsFinite(value),
                "Invalid input. Please enter a valid number. Try again.");

        /// <summary>
        /// Reads hours played. Returns null if the value is not greater than zero.
        /// </summary>
        public static double? ReadPositiveHours(string prompt)
        {
            double hours = ReadDouble(prompt);
            if (hours > 0)
                return hours;

            ShowMessage("Hours must be greater than zero.");
            return null;
        }

        /// <summary>
        /// Reads a score. Returns null if the value is negative.
        /// </summary>
        public static int? ReadNonNegativeScore(string prompt)
        {
            int score = ReadInt(prompt);
            if (score >= 0)
                return score;

            ShowMessage("Score cannot be negative.");
            return null;
        }

        /// <summary>
        /// Repeats an action until it returns false (cancel) or the user presses '0'.
        /// </summary>
        public static void RunRepeated(string title, Func<bool> action, string? prompt = null)
        {
            do
            {
                Console.WriteLine($"========= {title} =========");

                // Stop repeating when the action is cancelled.
                if (!action())
                    return;
            }
            while (!WaitForUser(prompt));
        }

        /// <summary>
        /// Repeats an action until the user chooses to go back.
        /// </summary>
        public static void RunUntilBack(string title, Action action) =>
            RunRepeated(title, () => { action(); return true; }, "go back");

        /// <summary>
        /// Waits for user input and determines whether to return to the previous menu.
        /// </summary>
        /// <param name="prompt">The optional action displayed when the user presses 0.</param>
        /// <returns>True if the user presses 0; otherwise, false.</returns>
        public static bool WaitForUser(string? prompt = null)
        {
            if (prompt is null)
            {
                Console.Write("Press any key to continue or '0' to return to the main menu: ");
            }
            else
            {
                Console.Write($"Press any key to continue or '0' to {prompt}");
            }

            bool shouldExit = Console.ReadKey(true).KeyChar == '0';

            Console.Clear();

            return shouldExit;
        }

        /// <summary>
        /// Displays the player's gameplay statistics for all recorded games.
        /// </summary>
        /// <param name="player">The player whose statistics are displayed.</param>
        public static void DisplayPlayerStats(Player player)
        {
            Console.WriteLine($"\nStats for Player: {player.Username} (ID: {player.PlayerId})");

            // Retrieve all gameplay statistics recorded by the player.
            var statsList = player.GetAllStats();

            if (!statsList.Any())
            {
                ShowMessage("No stats available.");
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
                // Display the relevant statistics depending on the report type.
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

        /// <summary>
        /// Validates a username and returns an error message if invalid.
        /// </summary>
        /// <param name="username">The username to validate.</param>
        /// <returns>An error message if invalid; otherwise, null.</returns>
        public static string? GetUsernameError(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return "Username cannot be empty.";

            // Check the username length and allowed characters.
            if (username.Length < 3 || username.Length > 20)
                return "Username must be 3 to 20 characters.";

            // Check for invalid characters.
            if (!username.All(c => char.IsLetterOrDigit(c) || c == '_'))
                return "Use only letters, numbers and underscores.";

            return null;
        }

        /// <summary>
        /// Requests confirmation from the user using Y or N.
        /// </summary>
        /// <param name="prompt">The confirmation question displayed to the user.</param>
        /// <returns>True if the user confirms; otherwise, false.</returns>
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

        /// <summary>
        /// Shared prompt-and-retry logic for ReadInt and ReadDouble.
        /// </summary>
        /// <typeparam name="T">The type of value to parse.</typeparam>
        /// <param name="prompt">The prompt displayed to the user.</param>
        /// <param name="tryParse">The parsing method used to validate the input.</param>
        /// <param name="errorMessage">The message displayed when parsing fails.</param>
        /// <returns>The successfully parsed value.</returns>
        private static T ReadValue<T>(string prompt, TryParser<T> tryParse, string errorMessage)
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

                if (tryParse(input, out T result))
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
                Console.WriteLine(errorMessage);
            }
        }
    }


}
