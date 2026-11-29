using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4_OOp
{
    public class MyComplex : IMyNumber<MyComplex>
    {
        public double Re { get; }
        public double Im { get; }

        public MyComplex()
        {
            Re = 0.0;
            Im = 0.0;
        }

        public MyComplex(double re, double im)
        {
            Re = re;
            Im = im;
        }

        public MyComplex Add(MyComplex other)   
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            return new MyComplex(this.Re + other.Re, this.Im + other.Im);
        }

        public MyComplex Subtract(MyComplex other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            return new MyComplex(this.Re - other.Re, this.Im - other.Im);
        }

        public MyComplex Multiply(MyComplex other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            return new MyComplex(this.Re * other.Re - this.Im * other.Im, this.Re * other.Im + other.Re * this.Im);
        }

        public MyComplex Divide(MyComplex other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            double denominator = other.Re * other.Re + other.Im * other.Im;

            if (denominator == 0)
            {
                throw new DivideByZeroException();
            }

            double newRe = (this.Re * other.Re + this.Im * other.Im) / denominator;
            double newIm = (this.Im * other.Re - this.Re * other.Im) / denominator;

            return new MyComplex(newRe, newIm);
        }

        public override string ToString()
        {
            return Im >= 0 ? $"{Re}+{Im}i" : $"{Re}{Im}i";
        }
    }
}               
