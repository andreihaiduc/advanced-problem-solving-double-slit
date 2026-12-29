using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Double_Slit_Experiment
{
    public struct Complex
    {
        public double Re;
        public double Im;

        public Complex(double re, double im)
        {
            Re = re;
            Im = im;
        }

        public static Complex FromPolar(double r, double theta)
        {
            if (double.IsNaN(r) || r < 0)
            {
                throw new ArgumentException("The length of a complex number cannot be negative.");
            }
            return new Complex(r * Maths.Cos(theta), r * Maths.Sin(theta));
        }

        public double MagnitudeSquared()
        {
            return Re * Re + Im * Im;
        }

        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(a.Re + b.Re, a.Im + b.Im);
        }

        public static Complex operator *(Complex a, Complex b)
        {
            return new Complex(a.Re * b.Re - a.Im * b.Im, a.Re * b.Im + a.Im * b.Re);
        }

        public static Complex operator *(double k, Complex a)
        {
            return new Complex(k * a.Re, k * a.Im);
        }

        public static Complex operator /(Complex a, double k)
        {
            if (k == 0)
            {
                throw new DivideByZeroException("A complex number cannot be divided by zero.");
            }
            return new Complex(a.Re / k, a.Im / k);
        }
    }
}