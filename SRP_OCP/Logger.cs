using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class Logger
    {
        private readonly ILogger _loggers;
        public Logger(ILogger loggers)
        {
            _loggers = loggers;
        }
        public void Log(string message)
        {
            _loggers.Log(message);
        }
    }
}
