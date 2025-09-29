using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba3
{
    public class OrdinaryFraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        public OrdinaryFraction(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public void Reduce()
        {
            int gcd = GetGCD(Numerator, Denominator);
            Numerator /= gcd;
            Denominator /= gcd;
        }

        public decimal ToDecimal(int precision = 2)
        {
            decimal result = (decimal)Numerator / Denominator;
            return Math.Round(result, precision);
        }

        private int GetGCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
    }
}

