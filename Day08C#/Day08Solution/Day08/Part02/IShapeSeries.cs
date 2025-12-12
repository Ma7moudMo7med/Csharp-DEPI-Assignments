using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Part02
{
    internal interface IShapeSeries
    {
        public int CurrentShapeArea { get; set; }
        void GetNextArea();
        public void ResetSeries()
        {
            CurrentShapeArea = 0;
        }
    }
   
    class SquareSeries : IShapeSeries
    {
        private int currentShapeArea = 0;
        public int CurrentShapeArea { get; set; }
        public void GetNextArea()
        {
            currentShapeArea += 1;
            CurrentShapeArea = currentShapeArea * currentShapeArea;
            Console.WriteLine($"Square Area: {currentShapeArea} * {currentShapeArea} = {CurrentShapeArea}");
        }
        
    }
    class CircleSeries : IShapeSeries
    {
        private int radius = 0;
        public int CurrentShapeArea { get; set; }
        public void GetNextArea()
        {
            radius += 1;
            CurrentShapeArea = (int)(Math.PI * radius * radius);
            Console.WriteLine($"Circle Area: π * {radius} * {radius} = {CurrentShapeArea}");
        }
    }
}
