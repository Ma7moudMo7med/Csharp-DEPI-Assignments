using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day06
{
    internal class TypeA
    {
        //private int F; // private fields are not accessible outside the class 
        //internal int G; // internal fields are accessible within the same assembly
        //public int H; // public fields are accessible from anywhere
        //public TypeA(int f, int g, int h)
        //{
        //    F = f;
        //    G = g;
        //    H = h;
        //}
        //override public string ToString()
        //{
        //    return $"F: {F}, G: {G}, H: {H}";
        //}
        //public void Print()
        //{
        //    Console.WriteLine(F);// F is private, so this will work
        //    Console.WriteLine(G);// G is internal, so this will work within the same assembly
        //    Console.WriteLine(H); // H is public, so this will work from anywhere
        //}
        //// F is private, so can access by getting and setting methods
        ////public int GetF()
        ////{
        ////    return F; // This method can access the private field F
        ////}
        ////public void SetF(int value)
        ////{
        ////    F = value; // This method can set the private field F

        ////}
        //public int F
        //{
        //    get { return F; } // Property to get the value of F
        //    set { F = value; } // Property to set the value of F
        //}
    }
  }
