using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Services.Interfaces
{
    /// <summary>
    /// Defines the method required for generating player reports.
    /// </summary>
    public interface IReport
    {
        /// <summary>
        /// Generates a report containing the relevant player records.
        /// </summary>
        /// <returns>A list of players included in the report.</returns>
        List<Player> GenerateReport();
    }
}
