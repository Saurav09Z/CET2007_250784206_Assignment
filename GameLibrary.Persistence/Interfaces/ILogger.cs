using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Persistence.Interfaces
{
    /// <summary>
    /// Defines methods for recording application information and errors.
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Records an informational message.
        /// </summary>
        /// <param name="message">The message to record.</param>
        void LogInfo(string message);

        /// <summary>
        /// Records an error message.
        /// </summary>
        /// <param name="message">The error message to record.</param>
        void LogError(string message);
    }
}
