using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Double_Slit_Experiment
{
    public class Maths
    {

        public const double PI = 3.14159265358979323846;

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
            if (x <= 0)
            {
                return 0;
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
