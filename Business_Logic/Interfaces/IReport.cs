using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IReport
    {
        List<Player> GenerateReport();
    }
}
