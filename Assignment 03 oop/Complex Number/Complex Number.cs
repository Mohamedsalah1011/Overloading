using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_03_oop
{
    internal class ComplexNumber
    {
        #region Q3) Define a class Complex Number that represents a complex number with real and imaginary parts.
       
        public int Real;
        public int Img;

        public ComplexNumber(int r, int i)
        {
            Real = r;
            Img = i;
        }

        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real + b.Real, a.Img + b.Img);
        }

        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real - b.Real, a.Img - b.Img);
        }

        public override string ToString()
        {
            return $"{Real} + {Img}i";
        } 
        #endregion

    }
}
