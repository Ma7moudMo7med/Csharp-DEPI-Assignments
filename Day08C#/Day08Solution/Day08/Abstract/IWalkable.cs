using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Abstract
{
    internal interface IWalkable
    {
        void Walk();

    }
    class Robot : IWalkable
    {
        public void Walk()
        {
            Console.WriteLine("Robot is walking normally (class method).");
        }
        void IWalkable.Walk()
        {
            Console.WriteLine("Robot is walking in IWalkable style (interface method)."); 
        }
    }

}
