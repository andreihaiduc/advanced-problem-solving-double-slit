using System;

namespace Double_Slit_Experiment
{
    /// The allowed values for all the parameters, in one single place.
    /// The sliders and the simulation use the same limits.
    public static class Validation
    {
        // light
        public const int MinWavelength = 380;       // nm
        public const int MaxWavelength = 750;
        public const int MinLambda = 20;            // the same wavelength, in pixels
        public const int MaxLambda = 80;
        public const double MinSpeed = 0.2;         // periods per second
        public const double MaxSpeed = 3;

        // slits (in pixels)
        // the minimum distance is bigger than the maximum width, so the slits never overlap
        public const int MinSlits = 2;
        public const int MaxSlits = 3;
        public const int MinSlitWidth = 10;
        public const int MaxSlitWidth = 60;
        public const int MinSlitDistance = 80;
        public const int MaxSlitDistance = 160;

        // simulated area (in pixels): 3 slits need at least 2 * 160 + 60 = 380 rows
        public const int MinWidth = 200;
        public const int MinHeight = 400;
        public const int MaxSize = 4000;

        // the time between two frames (seconds)
        public const double MaxTimeStep = 1;

        /// Throws an error with a clear message if the value is not between min and max.
        /// @param name the name shown in the message
        /// @param value the value to check
        /// @param min the smallest allowed value
        /// @param max the biggest allowed value
        public static void Check(string name, double value, double min, double max)
        {
            // NaN (not a number) is not between any limits, so it needs its own test
            if (double.IsNaN(value) || value < min || value > max)
            {
                throw new ArgumentException(name + " must be between " + min + " and " + max + ", but it is " + value + ".");
            }
        }
    }
}