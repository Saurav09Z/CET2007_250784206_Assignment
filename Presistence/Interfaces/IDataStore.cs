using Services;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Presistence.Interfaces
{
    internal interface IDataStore
    {
        void SavePlayers(IEnumerable<Player> players);

        List<Player> LoadPlayers();
    }
}
