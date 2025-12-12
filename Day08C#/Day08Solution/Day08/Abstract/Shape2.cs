using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
namespace Day08.Abstract
{
    internal abstract class Shape2 
    {

        public abstract double GetArea();
        public void Display()
        {
            Console.WriteLine($"Area: {GetArea()}");
        }
    }
    class Rectangle : Shape2
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public override double GetArea()
        {
            return Width * Height;
        }
    }
    class Circle : Shape2
    {
        public double Radius { get; set; }
        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
