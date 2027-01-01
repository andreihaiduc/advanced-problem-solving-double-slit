using System;

namespace Double_Slit_Experiment
{
    /// Our own random numbers (linear congruential generator):
    /// each number is computed from the previous one.
    public class RandomGenerator
    {
        long state;     // the last number, between 0 and 2^31 - 1

        /// The same seed always gives the same numbers. Throws an error if it is negative.
        /// @param seed the number from which the generator starts
        public RandomGenerator(int seed)
        {
            if (seed < 0)
            {
                throw new ArgumentException("The seed cannot be negative.");
            }
            state = seed;
        }

        /// Computes the next random number.
        /// @return a number between 0 and 1 (1 is never reached)
        public double Next()
        {
            state = (state * 1103515245 + 12345) % 2147483648;
            return state / 2147483648.0;
        }
    }
}