using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Interface
{
    internal interface IShape
    {
        public double Area { get; }

        void Draw();

        public void PrinttDetals()
        {
            Console.WriteLine($"Area Of Shape is : {Area}");
        }
    }
    class Rectangle : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public double Area
        {
            get { return Width * Height; }
        }

        public void Draw()
        {
            Console.WriteLine("Drawing a Rectangle...");
        }
    }
    class Circle : IShape
    {
        public double Radius { get; set; }
        public double Area
        {
            get { return Math.PI * Radius * Radius; }
        }
        public void Draw()
        {
            Console.WriteLine("Drawing a Circle...");
        }
    }
}
