using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day09.Class_Static
{
    internal class ComplexNumber
    {
        public int Real { get; set; }
        public int Imaginary { get; set; }

        //public ComplexNumber(int _Real, int _Imaginary)
        //{
        //    Real = _Real;
        //    Imaginary = _Imaginary;
        //}

        public static ComplexNumber operator *(ComplexNumber c1  ,ComplexNumber c2)
        {
            return new ComplexNumber()
            {
                Real =((c1?.Real?? 0 )*(c2?.Real?? 0) ) - ( (c1?.Imaginary ?? 0 ) * (c2?.Imaginary?? 0) ),
                Imaginary =  ( (c1?.Real ?? 0) * (c2?.Imaginary ?? 0) ) + ((c1?.Imaginary ?? 0) * (c2?.Real ?? 0))
            };
        }

        public override string ToString()
        {
            return $"{Real} + {Imaginary}i";
        }
    }
}
