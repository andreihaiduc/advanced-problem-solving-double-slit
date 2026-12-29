using System;

namespace Double_Slit_Experiment
{
    public class Maths
    {
        public const double PI = 3.14159265358979323846;

        // Stops if x is not a real number (NaN or infinity).
        static void CheckNumber(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x))
            {
                throw new ArgumentException("The value must be a finite number.");
            }
        }

        // Epsilon is the accepted error. If it is too small, the loops would never end.
        static void CheckEpsilon(double epsilon)
        {
            if (double.IsNaN(epsilon) || epsilon < 1e-14 || epsilon >= 1)
            {
                throw new ArgumentException("Epsilon must be at least 1e-14 and smaller than 1.");
            }
        }

        public static double Abs(double x)
        {
            if (x < 0)
            {
                return -x;
            }
            return x;
        }

        public static double Max(double a, double b)
        {
            if (a > b)
            {
                return a;
            }
            return b;
        }

        public static double Min(double a, double b)
        {
            if (a < b)
            {
                return a;
            }
            return b;
        }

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

        public static double Cos(double x, double epsilon = 1e-12)
        {
            return Sin(x % (2 * PI) + PI / 2, epsilon);
        }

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