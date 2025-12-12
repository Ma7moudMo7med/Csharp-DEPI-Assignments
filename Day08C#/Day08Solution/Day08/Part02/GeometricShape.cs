using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Part02
{
    internal abstract class GeometricShape
    {
        public double Dimension1 { get; set; }
        public double Dimension2 { get; set; }


        public abstract double CalculateArea();
        public abstract double Perimeter { get; }
    }
    class Triangle : GeometricShape
    {
        double area;
        public override double CalculateArea()
        {
            return  area = 0.5 * Dimension1 * Dimension2;
        }
        public override double Perimeter
        {
            get
            {
                // Assuming it's a right-angled triangle for simplicity
                double hypotenuse = Math.Sqrt(Dimension1 * Dimension1 + Dimension2 * Dimension2);
                return Dimension1 + Dimension2 + hypotenuse;
            }
        }
        override public string ToString()
        {
            return $"Triangle with base {Dimension1} and height {Dimension2}  Area : {area}  and  Perimeter : {Perimeter}";
        }
    }
    class Rectang : GeometricShape
    {
        double area;
        public override double CalculateArea()
        {
            return area = Dimension1 * Dimension2;
        }
        public override double Perimeter
        {
            get
            {
                return 2 * (Dimension1 + Dimension2);
            }
        }
        override public string ToString()
        {
            return $"Rectangle with length {Dimension1} and width {Dimension2}  Area : {area}  and  Perimeter : {Perimeter}";
        }
    }

}
