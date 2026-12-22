using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_250784206_Assignment.Helpers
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

        public static bool WaitForUser()
        {
            Console.Write("Press any key to continue or '0' to return to the main menu: ");

            bool shouldExit = Console.ReadKey(true).KeyChar == '0';

            Console.Clear();

            return shouldExit;
        }

        
    }
}
