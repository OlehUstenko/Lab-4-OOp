using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Text;

namespace Lab_4_OOp
{
    public class MyFrac : IMyNumber<MyFrac>, IComparable<MyFrac>
    {
        public BigInteger Nom { get; }
        public BigInteger Denom { get; }


        public MyFrac (BigInteger nom, BigInteger denom)
        {
            if (denom == 0)
            {
                throw new DivideByZeroException();
            }
            if (denom < 1)
            {
                nom = -nom;
                denom = -denom;
            }
            BigInteger gcd = BigInteger.GreatestCommonDivisor(BigInteger.Abs(nom), denom);
            nom /= gcd;
            denom /= gcd;

            this.Nom = nom;
            this.Denom = denom;
        }

        public MyFrac(int nom, int denom) : this((BigInteger)nom, (BigInteger)denom)
        {

        }

        public MyFrac Add(MyFrac other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            return new MyFrac(this.Nom * other.Denom + this.Denom * other.Nom, this.Denom * other.Denom);
        }

        public MyFrac Subtract(MyFrac other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            return new MyFrac(this.Nom * other.Denom - this.Denom * other.Nom, this.Denom * other.Denom);
        }

        public MyFrac Multiply(MyFrac other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            return new MyFrac(this.Nom * other.Nom, this.Denom * other.Denom);
        }

        public MyFrac Divide(MyFrac other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            if (other.Nom == 0 ) throw new DivideByZeroException();

            return new MyFrac(this.Nom * other.Denom, other.Nom * this.Denom);
        }


        public int CompareTo(MyFrac other)
        {
            if (other == null) return 1;

            BigInteger left = this.Nom * other.Denom;
            BigInteger right = other.Nom * this.Denom;
            return left.CompareTo(right);
        }

        public override string ToString()
        {
            return Denom == 1 ? $"{Nom}" : $"{Nom}/{Denom}";
        }

    }
}
