using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibrary.Services.Interfaces
{
    public interface IReport
    {
        List<Player> GenerateReport();
    }
}
