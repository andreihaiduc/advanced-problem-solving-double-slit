using System.Drawing;

namespace Double_Slit_Experiment
{
    // Gives the color of the light for a wavelength.
    public static class LightColor
    {
        /// Color of the light. Throws an error outside 380 - 750 nm.
        /// @param nm the wavelength, in nm
        /// @return the color
        public static Color FromWavelength(int nm)
        {
            Validation.Check("Wavelength", nm, Validation.MinWavelength, Validation.MaxWavelength);

            double r = 0;
            double g = 0;
            double b = 0;

            if (nm < 440)
            {
                r = (440 - nm) / 60.0;
                b = 1;
            }
            else if (nm < 490)
            {
                g = (nm - 440) / 50.0;
                b = 1;
            }
            else if (nm < 510)
            {
                g = 1;
                b = (510 - nm) / 20.0;
            }
            else if (nm < 580)
            {
                r = (nm - 510) / 70.0;
                g = 1;
            }
            else if (nm < 645)
            {
                r = 1;
                g = (645 - nm) / 65.0;
            }
            else
            {
                r = 1;
            }

            return Color.FromArgb((int)(r * 255), (int)(g * 255), (int)(b * 255));
        }
    }
}