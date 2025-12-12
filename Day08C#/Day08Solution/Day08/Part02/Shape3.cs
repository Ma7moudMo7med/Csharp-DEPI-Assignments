using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Part02
{
    internal class Shape3 : IComparable
    {
        public string Name { get; set; }
        public double Area { get; set; }

        public Shape3(string _Name , double _Area) 
        { 
            Name = _Name;
            Area = _Area;
        }

        public int CompareTo(object obj)
        {
           Shape3 shape = (Shape3)obj;  
            
            if(Area < shape.Area)
            {
                return -1;
            }
            else if(Area > shape.Area)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
        override public string ToString()
        {
            return $"Name: {Name}, Area: {Area}";
        }
    }
    class Circle3 : Shape3
    {
        public double Radius { get; set; }
        public Circle3(double radius) : base("Circle", Math.PI * radius * radius)
        {
            //Radius = radius;
            //Name = "Circle";
            //Area = Math.PI * Radius * Radius;
        }
    }
    class Rectangle3 : Shape3
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public Rectangle3(double width, double height) : base("Rectangle", width * height)
        {
            //Width = width;
            //Height = height;
            //Name = "Rectangle";
            //Area = Width * Height;
        }
    }
    class Square3 : Shape3
    {
        public double Side { get; set; }
        public Square3(double side) : base("Square", side * side)
        {
            //Side = side;
            //Name = "Square";
            //Area = Side * Side;
        }
    }
}
