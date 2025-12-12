using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day06
{
     struct Point1
    {
        internal int X;
        internal int Y;


        public Point1(int _X)
        {
            X = _X;
            Y = 0;
        }
        public Point1(int _X, int _Y)
        {
            X = _X;
            Y = _Y;
        }

        public override string ToString()
        {
            return $"Point -> X: {X}, Y: {Y}";
        }
    }
}
