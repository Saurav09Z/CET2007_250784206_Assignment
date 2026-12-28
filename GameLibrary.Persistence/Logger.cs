using GameLibrary.Persistence.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Persistence
{
    /// <summary>
    /// Provides application logging using the Singleton design pattern.
    /// </summary>
    public class Logger : ILogger
    {
        // Singleton instance.
        private static readonly Logger _instance = new Logger();

        // Log file location.
        private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "Data", "application.log");

        /// <summary>
        ///  Private constructor prevents external instantiation.
        /// </summary>
        private Logger()
        {
        }

        /// <summary>
        /// Returns the shared instance of the Logger.
        /// </summary>
        /// <returns>The single Logger instance.</returns>
        public static Logger GetInstance()
        {
            return _instance;
        }

        /// <summary>
        /// Records an informational message in the application log.
        /// </summary>
        /// <param name="message">The informational message to record.</param>
        /// <exception cref="ArgumentException">The message is null, empty or whitespace.</exception>
        public void LogInfo(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Log message cannot be empty.", nameof(message));
            WriteLog("INFO", message);
        }

        /// <summary>
        /// Records an error message in the application log.
        /// </summary>
        /// <param name="message">The error message to record.</param>
        /// <exception cref="ArgumentException">The message is null, empty or whitespace.</exception>
        public void LogError(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Log message cannot be empty.", nameof(message));
            WriteLog("ERROR", message);
        }

        /// <summary>
        /// Writes the log entry to the text file.
        /// </summary>
        /// <param name="level">Type of Message</param>
        /// <param name="message">Message to log</param>
        private void WriteLog(string level, string message)
        {
            // Format the message with its timestamp and log level.
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {level}: {message}{Environment.NewLine}";

            try
            {
                // Create the log directory if it does not already exist.
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

                // Append the entry to the log file.
                File.AppendAllText(_filePath, logEntry);
            }
            catch (IOException)
            {
                Console.WriteLine("\nWarning: Unable to write to the application log file.\n");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("\nWarning: Access denied when writing to the application log file.\n");
            }
        }
      
    }
}
