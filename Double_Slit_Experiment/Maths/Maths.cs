using System;

namespace Double_Slit_Experiment
{
    /// Our own mathematical functions, written without the Math class from C#.
    public class Maths
    {
        /// The number pi.
        public const double PI = 3.14159265358979323846;

        /// Throws an error if x is NaN or infinity.
        /// @param x the value to check
        static void CheckNumber(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x))
            {
                throw new ArgumentException("The value must be a finite number.");
            }
        }

        /// Epsilon is the accepted error. Throws an error if it is not between 1e-14 and 1,
        /// because the loops would never end.
        /// @param epsilon the accepted error
        static void CheckEpsilon(double epsilon)
        {
            if (double.IsNaN(epsilon) || epsilon < 1e-14 || epsilon >= 1)
            {
                throw new ArgumentException("Epsilon must be at least 1e-14 and smaller than 1.");
            }
        }

        /// Absolute value of x.
        /// @param x any number
        /// @return x without its sign
        public static double Abs(double x)
        {
            if (x < 0)
            {
                return -x;
            }
            return x;
        }

        /// The bigger of two numbers.
        /// @param a the first number
        /// @param b the second number
        /// @return the bigger number
        public static double Max(double a, double b)
        {
            if (a > b)
            {
                return a;
            }
            return b;
        }

        /// The smaller of two numbers.
        /// @param a the first number
        /// @param b the second number
        /// @return the smaller number
        public static double Min(double a, double b)
        {
            if (a < b)
            {
                return a;
            }
            return b;
        }

        /// Sine, with the Taylor series: x - x^3/3! + x^5/5! - ...
        /// Stops when a term is smaller than epsilon.
        /// @param x the angle, in radians
        /// @param epsilon the accepted error
        /// @return the sine of x, between -1 and 1
        public static double Sin(double x, double epsilon = 1e-12)
        {
            CheckNumber(x);
            CheckEpsilon(epsilon);

            x = x % (2 * PI);
            if (x > PI)
            {
                x = x - 2 * PI;
            }
            if (x < -PI)
            {
                x = x + 2 * PI;
            }

            double sum = 0;
            double term = x;
            double counter = 3;
            while (Abs(term) > epsilon)
            {
                sum += term;
                term *= -(x * x) / ((counter - 1) * counter);
                counter += 2;
            }
            return sum;
        }

        /// Cosine, from the sine: cos(x) = sin(x + pi/2).
        /// @param x the angle, in radians
        /// @param epsilon the accepted error
        /// @return the cosine of x, between -1 and 1
        public static double Cos(double x, double epsilon = 1e-12)
        {
            return Sin(x % (2 * PI) + PI / 2, epsilon);
        }

        /// Square root of x, with Newton's method: g = (g + x / g) / 2, repeated until g * g is close to x.
        /// Throws an error if x is negative.
        /// @param x a number that is not negative
        /// @param epsilon the accepted error, compared with x
        /// @return the square root of x
        public static double Sqrt(double x, double epsilon = 1e-12)
        {
            CheckNumber(x);
            CheckEpsilon(epsilon);
            if (x < 0)
            {
                throw new ArgumentException("The square root of a negative number does not exist.");
            }
            if (x < 1e-300)
            {
                return 0;       // zero, or too close to zero to be measured
            }

            double g = x;
            if (x < 1)
            {
                g = 1;
            }
            while (Abs(g * g - x) > epsilon * x)
            {
                g = (g + x / g) / 2;
            }
            return g;
        }
    }
}