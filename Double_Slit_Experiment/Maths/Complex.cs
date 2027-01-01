using System;

namespace Double_Slit_Experiment
{
    /// A complex number, Re + Im * i. It stores the light wave in one point.
    public struct Complex
    {
        public double Re;
        public double Im;

        /// Creates a number from its real and imaginary parts.
        /// @param re the real part
        /// @param im the imaginary part
        public Complex(double re, double im)
        {
            Re = re;
            Im = im;
        }

        /// Creates a number from its length r (amplitude) and angle theta (phase).
        /// Throws an error if r is negative.
        /// @param r the length
        /// @param theta the angle, in radians
        /// @return the complex number
        public static Complex FromPolar(double r, double theta)
        {
            if (double.IsNaN(r) || r < 0)
            {
                throw new ArgumentException("The length of a complex number cannot be negative.");
            }
            return new Complex(r * Maths.Cos(theta), r * Maths.Sin(theta));
        }

        /// Squared length. For a wave, this is the intensity of the light.
        /// @return Re * Re + Im * Im
        public double MagnitudeSquared()
        {
            return Re * Re + Im * Im;
        }

        /// Sum of two numbers. For waves, this is the interference.
        /// @param a the first number
        /// @param b the second number
        /// @return the sum
        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(a.Re + b.Re, a.Im + b.Im);
        }

        /// Product of two complex numbers.
        /// @param a the first number
        /// @param b the second number
        /// @return the product
        public static Complex operator *(Complex a, Complex b)
        {
            return new Complex(a.Re * b.Re - a.Im * b.Im, a.Re * b.Im + a.Im * b.Re);
        }

        /// Product of a real number and a complex number.
        /// @param k the real number
        /// @param a the complex number
        /// @return the product
        public static Complex operator *(double k, Complex a)
        {
            return new Complex(k * a.Re, k * a.Im);
        }

        /// Division by a real number. Throws an error if k is 0.
        /// @param a the complex number
        /// @param k the real number, different from 0
        /// @return the result of the division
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