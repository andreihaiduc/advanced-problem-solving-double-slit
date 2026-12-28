using System.Drawing;

namespace Double_Slit_Experiment
{
    // Converts a wavelength in nm into a color and into pixels.
    public static class LightConverter
    {
        // Color of the light for a wavelength between 380 and 750 nm
        public static Color WavelengthToColor(int nm)
        {
            // keep the wavelength inside the visible range, so the color is always valid
            if (nm < 380)
            {
                nm = 380;
            }
            if (nm > 750)
            {
                nm = 750;
            }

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

        // Converts the wavelength from nm to pixels: 380 nm -> 20 px, 750 nm -> 80 px
        public static int NmToPixels(int nm)
        {
            // keep the wavelength inside the visible range
            if (nm < 380)
            {
                nm = 380;
            }
            if (nm > 750)
            {
                nm = 750;
            }
            return 20 + (nm - 380) * 60 / 370;
        }
    }
}