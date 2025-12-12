using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Abstract
{
    internal interface IShape2
    {
        public double GetArea();
        public void Display();
    }
    class Rectangle2 : IShape2
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public double GetArea()
        {
            return Width * Height;
        }
        public void Display()
        {

            Console.WriteLine($"Area of Rectangle: {GetArea()}");
        }
    }
    class Circle2 : IShape2
    {
        public double Radius { get; set; }
        public double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
        public void Display()
        {
            Console.WriteLine($"Area of Circle: {GetArea()}");
        }
    }
}
