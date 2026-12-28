using GameLibrary.Services;
using GameLibrary.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Services.Abstract
{
    /// <summary>
    /// Provides a base class for different player reports.
    /// Stores the player collection shared by the derived report classes.
    /// </summary>
    public abstract class Report : IReport
    {
        protected IReadOnlyList<Player> Players { get; }

        /// <summary>
        /// Initialises the report with a collection of players.
        /// Creates a separate list so that report operations do not modify
        /// the original collection managed by PlayerManager.
        /// </summary>
        /// <param name="players">The collection of players used to generate the report.</param>
        protected Report(IEnumerable<Player> players)
        {
            if (players == null)
                throw new ArgumentNullException(nameof(players));
            Players = players.ToList();
        }

        /// <summary>
        /// Generates the report using the stored player collection.
        /// Each derived report class provides its own implementation.
        /// </summary>
        public abstract List<Player> GenerateReport();

    }
}
