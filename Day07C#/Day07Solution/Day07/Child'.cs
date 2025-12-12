using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day07
{
    internal class Child : Parent
    {
        public int Z{ get; set; }
        
        public Child(int _X, int _Y, int _Z) : base(_X, _Y)
        {
            Z = _Z;
        }
        // 1. Override the Product() method using the new keyword. 
        public new int Product()
        {
            return base.Product() * Z;
        }
        // 2. Override the Product() method using the override keyword.
        //public override int Product()
        //{
        //    return base.Product() * Z;
        //}

        public override string ToString()
        {
            return $"X: {X}, Y: {Y}, Z: {Z}";
        }
    }
}
