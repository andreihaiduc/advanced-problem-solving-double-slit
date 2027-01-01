namespace Double_Slit_Experiment
{
    /// Converts a wavelength from nm into pixels, so that it is visible.
    public static class LightConverter
    {
        /// 380 nm gives 20 px and 750 nm gives 80 px. Throws an error outside these limits.
        /// @param nm the wavelength, in nm
        /// @return the wavelength, in pixels
        public static int NmToPixels(int nm)
        {
            Validation.Check("Wavelength", nm, Validation.MinWavelength, Validation.MaxWavelength);
            return 20 + (nm - 380) * 60 / 370;
        }
    }
}