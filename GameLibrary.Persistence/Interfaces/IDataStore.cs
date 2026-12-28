using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace GameLibrary.Persistence.Interfaces
{
    /// <summary>
    /// Defines methods for saving and loading player data.
    /// </summary>
    public interface IDataStore
    {
        /// <summary>
        /// Saves the supplied player records to persistent storage.
        /// </summary>
        /// <param name="players">The player records to save.</param>
        void SavePlayers(IEnumerable<Player> players);

        /// <summary>
        /// Loads player records from persistent storage.
        /// </summary>
        /// <returns>A list of loaded players.</returns>
        List<Player> LoadPlayers();
    }
}
