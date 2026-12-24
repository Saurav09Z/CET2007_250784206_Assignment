using GameLibrary.Persistence.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Persistence
{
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
        /// Provides access to the single Logger instance.
        /// </summary>
        /// <returns>Same instance of Logger class</returns>
        public static Logger GetInstance()
        {
            return _instance;
        }

        /// <summary>
        /// Records an informational message.
        /// </summary>
        /// <param name="message">User action to log</param>
        public void LogInfo(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Log message cannot be empty.", nameof(message));
            WriteLog("INFO", message);
        }

        /// <summary>
        /// Records an error message.
        /// </summary>
        /// <param name="message">Error to log</param>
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
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {level}: {message}{Environment.NewLine}";

            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

            File.AppendAllText(_filePath, logEntry);
        }
      
    }
}
