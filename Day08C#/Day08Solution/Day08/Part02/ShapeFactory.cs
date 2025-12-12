using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Part02
{
    internal class ShapeFactory
    {
        public void CreateShape(string shapeType, double dim1, double dim2)
        {
            GeometricShape shape = shapeType.ToLower() switch
            {
                "triangle" => new Triangle { Dimension1 = dim1, Dimension2 = dim2 },
                "rectangle" => new Rectang { Dimension1 = dim1, Dimension2 = dim2 },
                _ => throw new ArgumentException("Invalid shape type")
            };
            shape.CalculateArea();
            Console.WriteLine(shape.ToString());
        }
    }
}
