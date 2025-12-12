using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Interface
{
    internal abstract class Shape
    {
        public int Dim01 { get; set; }
        public int Dim02 { get; set; }
        public virtual void Draw()
        {
            Console.WriteLine("Drawing a Shape...");
        }

        public abstract double CalculateArea();

    }
    class Rect : Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Drawing a Rectangle...");
        }
        public override double CalculateArea()
        {
            return Dim01 * Dim02;
        }
    }
}
