using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day09
{
    internal  struct Circle
    {
        public string Color { get; set; }
        public double Radius { get; set; }

        public static bool operator ==(Circle c1, Circle c2)
        {
            return (c1.Color == c2.Color && c1.Radius == c2.Radius);

        }
        public static bool operator !=(Circle c1, Circle c2)
        {
            return !(c1.Color == c2.Color && c1.Radius == c2.Radius);
        }


        public static double Area(double radius)
        {
            return Math.PI * radius * radius;
        }
        public override string ToString()
        {
            return $"Color: {Color}, Radius: {Radius}";
        }
    }
}
