using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day09
{
    internal struct Rectangle
    {
        public int Length { get; set; }
        public int Width { get; set; }

        public override string ToString()
        {
            return $"Length: {Length}, Width: {Width}";
        }
       
    }
}
