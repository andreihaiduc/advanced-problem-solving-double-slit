namespace Double_Slit_Experiment
{
    // Converts a wavelength in nm into pixels.
    public static class LightConverter
    {
        // Converts the wavelength from nm to pixels: 380 nm -> 20 px, 750 nm -> 80 px
        public static int NmToPixels(int nm)
        {
            Validation.Check("Wavelength", nm, Validation.MinWavelength, Validation.MaxWavelength);
            return 20 + (nm - 380) * 60 / 370;
        }
    }
}