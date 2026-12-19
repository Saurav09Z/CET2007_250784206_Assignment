using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Abstract
{
    public abstract class Report : IReport
    {
        protected List<Player> Players { get; }

        protected Report(List<Player> players)
        {
            Players = players;
        }

        public abstract void GenerateReport();

    }
}
