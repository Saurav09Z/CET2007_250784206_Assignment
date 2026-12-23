using GameLibrary.Services;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace GameLibrary.Persistence.Interfaces
{
    public interface IDataStore
    {
        void SavePlayers(IEnumerable<Player> players);

        List<Player> LoadPlayers();
    }
}
