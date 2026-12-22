using System;
using System.Collections.Generic;
using System.Text;

namespace Presistence.Interfaces
{
    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string message);
    }
}
