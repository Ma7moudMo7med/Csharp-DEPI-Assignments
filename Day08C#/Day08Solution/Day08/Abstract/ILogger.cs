using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Abstract
{
    internal interface ILogger
    {
        void Log(string message)
        {
            Console.WriteLine($"Default Log: {message}");
        }

    }
    class ConsoleLogger : ILogger
    {
        // Using default implementation from interface
        public void Log(string message) {
          Console.WriteLine($"Console Log: {message}");
        }
    }

}
